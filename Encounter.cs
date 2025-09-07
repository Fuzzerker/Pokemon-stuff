using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


    public class Encounter
    {
        public string? LocationName { get; set; }
        public string? EncounterType { get; set; }
        public int MinLevel { get; set; }
        public int MaxLevel { get; set; }
        public string? PokemonName { get; set; }
    }

    public class EncounterParser
    {
        private const int _landRoStartIdx = 2;
        private const int _landRoEndIdx = 13;
        private const int _fishingStartIdx = 15;
        private const int _fishingEndIdx = 24;
        private const int _surfStartIdx = 26;
        private const int _surfEndIdx = 30;
        private const int _rockSmashStartIdx = 32;
        private const int _rockSmashEndIdx = 36;
        private const int _otherStartIdx = 38;
        private const int _otherEndIdx = 42;

        private const int _tonStartCol = 2;
        private const int _locationNamesRowIdx = 0;

        private List<Encounter> ParsePokemon(List<string> cols, List<string> locations, string encounterType, int roIdx, string locLimit, int lvlLimit)
        {
            var encounters = new List<Encounter>();
            var locIdx = 0;
            var colIsPkm = false;
            var encounter = new Encounter();

            for (var colIdx = _tonStartCol + 1; colIdx < cols.Count; colIdx++)
            {
                if (locLimit != "" && locIdx < locations.Count && locations[locIdx] == locLimit)
                {
                    break;
                }
                
                colIsPkm = !colIsPkm;
                if (colIsPkm)
                {
                    var pkm = cols[colIdx];
                    if (pkm != "" && locIdx < locations.Count && encounter.MaxLevel <= lvlLimit)
                    {
                        encounters.Add(new Encounter
                        {
                            LocationName = locations[locIdx],
                            EncounterType = encounterType,
                            PokemonName = pkm,
                            MinLevel = encounter.MinLevel,
                            MaxLevel = encounter.MaxLevel
                        });
                    }
                }
                else
                {
                    var levelStr = cols[colIdx];
                    if (levelStr != "")
                    {
                        var split = levelStr.Split("-");
                        encounter = new Encounter
                        {
                            MinLevel = int.Parse(split[0]),
                            MaxLevel = split.Length > 1 ? int.Parse(split[1]) : int.Parse(split[0])
                        };
                    }
                    locIdx++;
                }
            }
            
            return encounters;
        }

        public List<Encounter> Parse(string csvPath, string locLimit = "", int lvlLimit = 100)
        {
            var encounters = new List<Encounter>();
            var ros = File.ReadAllLines(csvPath);
            var locationRo = ros[_locationNamesRowIdx].Split(',');
            var locNames = new List<string>();
            
            for (var i = _tonStartCol; i < locationRo.Length; i += 2)
            {
                locNames.Add(locationRo[i].ToString());
            }

            for (var roIdx = 0; roIdx < ros.Length; roIdx++)
            {
                var ro = ros[roIdx];
                var cols = ro.Split(',');

                switch (roIdx)
                {
                    case >= _landRoStartIdx and <= _landRoEndIdx:
                        encounters.AddRange(ParsePokemon(cols.ToList(), locNames, "Land", roIdx, locLimit, lvlLimit));
                        break;
                    case >= _fishingStartIdx and <= _fishingEndIdx:
                        encounters.AddRange(ParsePokemon(cols.ToList(), locNames, "Fishing", roIdx, locLimit, lvlLimit));
                        break;
                    case >= _surfStartIdx and <= _surfEndIdx:
                        encounters.AddRange(ParsePokemon(cols.ToList(), locNames, "Surf", roIdx, locLimit, lvlLimit));
                        break;
                    case >= _rockSmashStartIdx and <= _rockSmashEndIdx:
                        encounters.AddRange(ParsePokemon(cols.ToList(), locNames, "RockSmash", roIdx, locLimit, lvlLimit));
                        break;
                    case >= _otherStartIdx and <= _otherEndIdx:
                        encounters.AddRange(ParsePokemon(cols.ToList(), locNames, "Other", roIdx, locLimit, lvlLimit));
                        break;
                }
            }
            
            return encounters;
        }
    }
