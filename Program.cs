

using System.ComponentModel;
using Microsoft.VisualBasic;

var getter = new DataGetter();

var encounters = new EncounterParser().Parse("C:\\Users\\aaron\\code\\pokeassessor\\encounters.csv", "", 40);
var notIn = new List<string> { "Caterpie", "Metapod", "Butterfree", "Rattata", "Raticate", "Spearow", "Fearow", "Sandshrew", "Sandslash", "Vulpix", "Ninetales", "Jigglypuff", "Wigglytuff", "Venonat", "Venomoth", "Diglett", "Dugtrio", "Meowth", "Persian", "Mankey", "Primeape", "Poliwag", "Poliwhirl", "Poliwrath", "Machop", "Machoke", "Machamp", "Geodude", "Graveler", "Golem", "Farfetch'd", "Doduo", "Dodrio", "Seel", "Dewgong", "Grimer", "Muk", "Voltorb", "Electrode", "Cubone", "Marowak", "Lickitung", "Chansey", "Tangela", "Goldeen", "Seaking", "Lapras", "Ditto", "Eevee", "Vaporeon", "Jolteon", "Flareon", "Snorlax", "Articuno", "Zapdos", "Moltres", "Mewtwo", "Sentret", "Furret", "Hoothoot", "Noctowl", "Spinarak", "Ariados", "Igglybuff", "Politoed", "Hoppip", "Skiploom", "Jumpluff", "Sunkern", "Sunflora", "Wooper", "Quagsire", "Espeon", "Umbreon", "Misdreavus", "Unown", "Wobbuffet", "Girafarig", "Pineco", "Forretress", "Dunsparce", "Shuckle", "Slugma", "Magcargo", "Corsola", "Delibird", "Mantine", "Skarmory", "Smeargle", "Blissey", "Raikou", "Entei", "Suicune", "Lugia", "Zigzagoon", "Linoone", "Wurmple", "Silcoon", "Beautifly", "Cascoon", "Dustox", "Nincada", "Ninjask", "Shedinja", "Taillow", "Swellow", "Spinda", "Wingull", "Pelipper", "Barboach", "Whiscash", "Luvdisc", "Cacnea", "Cacturne", "Lunatone", "Solrock", "Spoink", "Grumpig", "Plusle", "Minun", "Wynaut", "Duskull", "Dusclops", "Slakoth", "Vigoroth", "Slaking", "Gulpin", "Swalot", "Tropius", "Whismur", "Loudred", "Exploud", "Seviper", "Zangoose", "Volbeat", "Illumise", "Kyogre", "Groudon", "Rayquaza", "Chimecho", "Deoxys", "Deoxys-Attack", "Deoxys-Defense", "Deoxys-Speed", "Bidoof", "Bibarel", "Kricketot", "Kricketune", "Burmy", "Wormadam", "Wormadam-Sandy-Cloak", "Wormadam-Trash-Cloak", "Mothim", "Pachirisu", "Cherubi", "Cherrim", "Mismagius", "Glameow", "Purugly", "Chingling", "Bronzor", "Bronzong", "Happiny", "Chatot", "Munchlax", "Hippopotas", "Hippowdon", "Mantyke", "Lickilicky", "Tangrowth", "Leafeon", "Glaceon", "Dusknoir", "Rotom", "Uxie", "Mesprit", "Azelf", "Dialga", "Palkia", "Heatran", "Regigigas", "Giratina", "Phione", "Manaphy", "Darkrai", "Shaymin", "Arceus", "Patrat", "Watchog", "Purrloin", "Liepard", "Pansage", "Simisage", "Pansear", "Simisear", "Panpour", "Simipour", "Pidove", "Tranquill", "Unfezant", "Blitzle", "Zebstrika", "Woobat", "Swoobat", "Sewaddle", "Swadloon", "Leavanny", "Cottonee", "Whimsicott", "Darumaka", "Darmanitan", "Scraggy", "Scrafty", "Yamask", "Cofagrigus", "Trubbish", "Garbodor", "Minccino", "Cinccino", "Gothita", "Gothorita", "Gothitelle", "Ducklett", "Swanna", "Vanillite", "Vanillish", "Vanilluxe", "Emolga", "Alomomola", "Klink", "Klang", "Klinklang", "Elgyem", "Beheeyem", "Axew", "Fraxure", "Haxorus", "Cubchoo", "Beartic", "Golett", "Golurk", "Pawniard", "Bisharp", "Bouffalant", "Rufflet", "Braviary", "Vullaby", "Mandibuzz", "Heatmor", "Cobalion", "Terrakion", "Virizion", "Reshiram", "Zekrom", "Kyurem", "Kyurem-White", "Kyurem-Black", "Keldeo", "Meloetta", "Genesect", "Floette-Eternal-Flower", "Skiddo", "Gogoat", "Furfrou", "Espurr", "Meowstic", "Honedge", "Doublade", "Aegislash", "Spritzee", "Aromatisse", "Swirlix", "Slurpuff", "Inkay", "Malamar", "Binacle", "Barbaracle", "Helioptile", "Heliolisk", "Sylveon", "Dedenne", "Carbink", "Klefki", "Xerneas", "Yveltal", "Zygarde", "Diancie", "Hoopa", "Volcanion", "Pikipek", "Trumbeak", "Toucannon", "Yungoos", "Gumshoos", "Grubbin", "Charjabug", "Vikavolt", "Crabrawler", "Crabominable", "Oricorio", "Wishiwashi", "Mareanie", "Toxapex", "Fomantis", "Lurantis", "Oranguru", "Passimian", "Sandygast", "Palossand", "Pyukumuku", "Silvally", "Minior", "Komala", "Mimikyu", "Drampa", "Cosmog", "Cosmoem", "Solgaleo", "Lunala", "Nihilego", "Buzzwole", "Pheromosa", "Xurkitree", "Celesteela", "Kartana", "Guzzlord", "Necrozma", "Magearna", "Marshadow", "Poipole", "Naganadel", "Stakataka", "Blacephalon", "Zeraora", "Meltan", "Melmetal", "Rattata-a", "Raticate-a", "Vulpix-a", "Ninetales-a", "Diglett-a", "Dugtrio-a", "Meowth-a", "Persian-a", "Marowak-a", "Skwovet", "Greedent", "Nickit", "Thievul", "Wooloo", "Dubwool", "Rolycoly", "Carkol", "Coalossal", "Applin", "Flapple", "Appletun", "Silicobra", "Sandaconda", "Cramorant", "Clobbopus", "Grapploct", "Sinistea", "Polteageist", "Runerigus", "Milcery", "Alcremie", "Falinks", "Pincurchin", "Snom", "Frosmoth", "Stonjourner", "Eiscue", "Indeedee", "Morpeko", "Dracozolt", "Arctozolt", "Dracovish", "Arctovish", "Duraludon", "Zacian", "Zamazenta", "Eternatus", "Zarude", "Regieleki", "Regidrago", "Glastrier", "Spectrier", "Calyrex", "Calyrex-Ice-Rider", "Calyrex-Shadow-Rider", "Ponyta-g", "Rapidash-g", "Slowpoke-g", "Slowbro-g", "Slowking-g", "Articuno-g", "Zapdos-g", "Moltres-g", "Corsola-g", "Cursola", "Darumaka-g", "Darmanitan-g", "Yamask-g", "Stunfisk-g", "Braviary-h" };
encounters.Add(new Encounter { PokemonName = "piplup" });
encounters.Add(new Encounter { PokemonName = "prinplup" });
encounters.Add(new Encounter { PokemonName = "empoleon" });
//notIn.ForEach(x => encounters.Add(new Encounter { PokemonName = x }));
var allTemp = new List<Pokemon>();
foreach (var enc in encounters)
{
    var pkmnName = DataGetter.RemoveDiacritics(enc.PokemonName?.ToLower());

    try
    {

        allTemp.Add(getter.GetPokemonData(DataGetter.RemoveDiacritics(enc.PokemonName?.ToLower() ?? "")));
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error getting data for {enc.PokemonName}: {ex.Message}");
    }
}


allTemp = allTemp.OrderByDescending(x => x.Total).ToList();

var num = 10;

var party = new List<Pokemon>();

var alreadyLogged = new List<string>();

var all = new List<Pokemon>();
foreach (var pkmn in allTemp)
{
    all.Add(RateMon(pkmn));
}

all = all.OrderByDescending(x => x.Score).ToList();

var finalEvos = all.Where(x => DataGetter.RemoveDiacritics(x.FinalEvolution) == DataGetter.RemoveDiacritics(x.Name)).DistinctBy(x => x.FinalEvolution).ToList();
party.Add(finalEvos.First(x => x.Name == "empoleon"));
party.Add(NextMon(Role.PhysicalAttacker, party.SelectMany(x => x.Type).ToList()));
party.Add(NextMon(Role.Defender, party.SelectMany(x => x.Type).ToList()));
party.Add(NextMon(Role.SpecialDefender, party.SelectMany(x => x.Type).ToList()));
party.Add(NextMon(Role.SpecialAttacker, party.SelectMany(x => x.Type).ToList()));
party.Add(NextMon(Role.PhysicalAttacker, party.SelectMany(x => x.Type).ToList()));

PrintMons(party);
// PrintMons(party);
Pokemon NextMon(Role role, List<PokemonType> typesInParty)
{
    foreach (var pkmn in finalEvos)
    {
        if (pkmn.GetRole() == role && !pkmn.Type.Any(typesInParty.Contains))
        {
            return pkmn;
        }
    }

    throw new Exception("No mon found");
}


Pokemon RateMon(Pokemon mon)
{
    var score = 0.0;
    var isDefender = mon.Base.Defense + mon.Base.SpDefense > mon.Base.Attack + mon.Base.SpAttack;
    var traceString = "\n";
    if (isDefender)
    {
        //A Pokemon has two stats.  Attack and Special Attack.  
        //I want a formula that would weigh having 60 sp attack and 10 attack as better than 40 attack and 40 special attack.
        double atkVal = (Math.Pow(mon.Base.Attack, 2) + Math.Pow(mon.Base.SpAttack, 2)) / 200.0;
        score += atkVal;
        double defVal = (Math.Pow(mon.Base.Defense, 2) + Math.Pow(mon.Base.SpDefense, 2)) / 100.0;
        score += defVal;
        double hpVal = Math.Pow(mon.Base.HP, 2) / 100;
        if (mon.Base.HP < 80)
        {
            hpVal *= -1;
        }
        score += hpVal;
        double speedVal = Math.Pow(mon.Base.Speed, 2) / 200;
        score += speedVal;
        traceString += $"{mon.Name}  Atk: {atkVal}, Def: {defVal}, Hp: {hpVal}, Speed: {speedVal}, Score: {score}";

    }
    else
    {
        double atkVal = (Math.Pow(mon.Base.Attack, 2) + Math.Pow(mon.Base.SpAttack, 2)) / 100.0;
        score += atkVal;
        double defVal = (Math.Pow(mon.Base.Defense, 2) + Math.Pow(mon.Base.SpDefense, 2)) / 200.0;
        score += defVal;
        
        // Calculate a combined HP/Speed score that rewards having at least one high stat
        // We use exponential scaling to make high values more valuable
        double normalizedHP = Math.Pow(mon.Base.HP / 100.0, 2);  // Normalize to 0-1 range and square
        double normalizedSpeed = Math.Pow(mon.Base.Speed / 100.0, 2);
        
        // Use smooth maximum function to prefer having one high stat over two medium stats
        double combinedValue = Math.Log(Math.Exp(normalizedHP * 2) + Math.Exp(normalizedSpeed * 2)) / 2;
        double survivalScore = combinedValue * 150; // Scale back up to be comparable to other scores
        
        score += survivalScore;
        traceString += $"{mon.Name}  Atk: {atkVal}, Def: {defVal}, Survival: {survivalScore} (HP={normalizedHP:F2}, Spd={normalizedSpeed:F2}), Score: {score}";
    }

 

    if (mon.RolePenalty())
    {

        score /= 3;
        traceString += $" - Role Penalty {score}";
    }
    mon.Score = score;
    mon.TraceString = traceString;

    mon = MonRoleTypeScore(mon);

    return mon;
}

Pokemon MonRoleTypeScore(Pokemon mon)
{
    var traceString = "\nType Analysis:";
    var om = new OffenseMap();

    double offenseScore = 0;

    // First, calculate how many types are super effective against each type
    var typeCoverageCount = new Dictionary<PokemonType, int>();
    foreach (var type in om.Types())
    {
        typeCoverageCount[type] = om.Types().Count(t => om.GetSE(t).Contains(type));
    }

    // For each of the Pokemon's types
    foreach (var monType in mon.Type)
    {
        // Get the type effectiveness for attacks of this type
        var superEffectiveAgainst = om.GetSE(monType);
        var weaknesses = om.GetResists(monType);

        // Calculate weighted score for each super effective matchup
        double typeSEScore = 0;
        var seDetails = new System.Text.StringBuilder();
        foreach (var targetType in superEffectiveAgainst)
        {
            // Types that fewer types are super effective against are more valuable to hit
            double uniquenessMultiplier = 1.0 / typeCoverageCount[targetType];
            double typeScore = 0.5 * uniquenessMultiplier;
            typeSEScore += typeScore;
            seDetails.AppendLine($"    └─ vs {targetType} (1 of {typeCoverageCount[targetType]} types: +{typeScore:F2})");
        }

        double typeWeaknessScore = weaknesses.Count * -0.25;
        
        traceString += $"\n  {monType} moves:";
        if (seDetails.Length > 0)
        {
            traceString += $"\n{seDetails}";
        }
        traceString += $"\n  Total: +{typeSEScore:F2} for offense, {typeWeaknessScore:F2} for weaknesses";
        
        // Add points for super effective moves (good for attackers)
        offenseScore += typeSEScore;
        // Subtract points for resistances against this type (bad for attackers)
        offenseScore += typeWeaknessScore;
    }

    traceString += $"\nOffensive Score: {offenseScore:F2}";

    // Calculate defensive score by checking how each type in the game affects this Pokemon
    traceString += "\n\nDefensive Analysis:";
    double defenseScore = 0;
    var defenseDetails = new System.Text.StringBuilder();
    
    // Group weaknesses by how common they are
    var weaknessGroups = new Dictionary<PokemonType, List<PokemonType>>();
    foreach (var type in om.Types())
    {
        weaknessGroups[type] = om.Types()
            .Where(t => om.dict[t][type] > 1)
            .ToList();
    }
    
    foreach (var attackingType in om.Types())
    {
        // Calculate the combined damage multiplier against this Pokemon's type combination
        double multiplier = 1.0;
        foreach (var defenseType in mon.Type)
        {
            // Get the damage multiplier from the offense map
            decimal typeMultiplier = 1.0M;
            try
            {
                typeMultiplier = om.dict[attackingType][defenseType];
            }
            catch (Exception)
            {
                typeMultiplier = 1.0M;
            }
            multiplier *= (double)typeMultiplier;
        }

        // Base score modified by how common this type of attack is
        double commonness = weaknessGroups[attackingType].Count / (double)om.Types().Count;
        double typeScore = 0;
        
        // Add to score based on defensive capabilities
        if (multiplier == 0) { // Immune
            typeScore = 1.0;
            defenseDetails.AppendLine($"  Immune to {attackingType} (+{typeScore:F2})");
        }
        else if (multiplier < 1) { // Resistant
            // Resisting a common attacking type is more valuable
            typeScore = 0.5 * (1 + commonness);
            defenseDetails.AppendLine($"  Resistant to {attackingType} ({multiplier:F2}x) - {weaknessGroups[attackingType].Count} types can hit it (+{typeScore:F2})");
        }
        else if (multiplier > 1) { // Weak
            // Being weak to a rare attacking type is less punishing
            typeScore = -0.5 * (1 + commonness);
            defenseDetails.AppendLine($"  Weak to {attackingType} ({multiplier:F2}x) - {weaknessGroups[attackingType].Count} types can hit it ({typeScore:F2})");
            if (multiplier >= 4) { // Very weak (4x weakness)
                typeScore -= 1.0 * (1 + commonness);
                defenseDetails.AppendLine($"  Very weak to {attackingType} (4x) - {weaknessGroups[attackingType].Count} types can hit it ({-1.0 * (1 + commonness):F2})");
            }
        }
        defenseScore += typeScore;
    }

    traceString += $"\nDefensive Score: {defenseScore:F2}";
    traceString += $"\n{defenseDetails}";

    if (mon.GetRole() == Role.PhysicalAttacker || mon.GetRole() == Role.SpecialAttacker)
    {
        mon.Score *= offenseScore;
    }
    else
    {
        mon.Score *= defenseScore;
    }
    
    mon.TraceString += traceString;
    return mon;
        }


// float assessStat(int value)
// {
//      case >= lo and < midlo:
//                 score += .1;
//                 break;
//             case >= midlo and < mid:
//                 score += .3;
//                 break;
//             case >= mid and < midhigh:
//                 score += .7;
//                 break;
//             case >= midhigh and < high:
//                 score += 1.5;
void PrintMons(List<Pokemon> mons)
{

    foreach (var p in mons)
    {
        Console.WriteLine($"Name: {p.Name}");
        //Console.WriteLine($"{p.Score}.: {p.FinalEvolution} - {string.Join("/", p.Type)}");
        var monsInEvoLine = all.Where(x => x.FinalEvolution == p.FinalEvolution).ToList();
        Console.WriteLine($"Locations:");
        foreach (var mon in monsInEvoLine.DistinctBy(x => x.Name))
        {
            if (mon.Name != null)
            {
                Console.WriteLine($"  {mon.Name} - {string.Join(",", encounters.Where(x => x.PokemonName != null && DataGetter.RemoveDiacritics(x.PokemonName.ToLower()) == DataGetter.RemoveDiacritics(mon.Name)).Select(x => x.LocationName).Distinct())}");
            }
        }
        //Console.WriteLine($"Abilities: {string.Join(", ", p.Abilities)}");
        Console.WriteLine($"Role: {p.GetRole()}");
        Console.WriteLine($"Type: {string.Join("/", p.Type)}");
        Console.WriteLine($"Score: {p.Score}\nHp: {p.Base.HP}\nDef: {p.Base.Defense}\nSpDef: {p.Base.SpDefense}\nAtk: {p.Base.Attack}\nSpAtk: {p.Base.SpAttack}\nSpeed: {p.Base.Speed}\n\nTotal: {p.Total}");
Console.WriteLine(p.TraceString);
        Console.WriteLine();
    }
    Console.WriteLine();
}
List<Pokemon> GetMonsBySelector(int num, Func<Pokemon, int> selector)
{
    return all.OrderByDescending(selector).Take(num).ToList();
}

// var top25 = all.Take(25);
// //var top25 = all.Where(x => x.Type.Contains("Fighting"));
// foreach (var p in top25)
// {
//     Console.WriteLine($"{p.Name} - {p.Total} - {string.Join("/", p.Type)} - {p.FinalEvolution}");
// }
// var encountersForPkm = encounters.Where(x => top25.Select(y => y.Name).Contains(DataGetter.RemoveDiacritics(x.PokemonName)));

// foreach (var enc in encountersForPkm.OrderBy(x => x.LocationName))
// {
//     Console.WriteLine($"{enc.LocationName} - {enc.EncounterType} - {enc.PokemonName} - {enc.MaxLevel}");
// }




// Console.ReadLine();

// var types = new List<string>
// { 
//     "Fighting",
// "Ice",
// "Ground",
// "Flying",
// "Ghost",
// "Electric",
// "Steel",
// "Water",
// "Fire",
// "Grass",
// "Rock",
// "Psychic",

// };


// var typeDict = new Dictionary<string, int>();

// foreach (var typ in types)
// {
//     foreach (var otherType in types.Where(t => t != typ))
//     {
//         var key = typ + "-" + otherType;

//         typeDict.Add(key, countPokemonByTypes(typ, otherType));
//     }
// }



// foreach (var kvp in typeDict.OrderByDescending(x=>x.Value))
// {
//     if (kvp.Value == 0)
//     {
//         continue;
//     }
//     Console.WriteLine($"{kvp.Key} - {kvp.Value}");
// }

// int countPokemonByTypes(string t1, string t2)
// {
//     return dex.Count(pkmn=>pkmn.Type.Contains(t1) && pkmn.Type.Contains(t2));
// }

public class Pokemon
{
    public double Score { get; set; }
    public List<PokemonType> Type { get; set; } = new List<PokemonType>();
    public required Stats Base { get; set; }
    public required string Name { get; set; }
    public required string FinalEvolution { get; set; }
    public List<string> Abilities { get; set; } = new List<string>();
    public string TraceString { get; set; }
    public int Total => Base.HP + Base.Attack + Base.Defense + Base.SpAttack + Base.SpDefense + Base.Speed;
    public int AdjustedTotal()
    {
        var total = Base.HP + Base.Defense + Base.SpDefense + Base.Speed;
        if (Base.Attack > Base.SpAttack)
        {
            total += Base.Attack;
        }
        else
        {
            total += Base.SpAttack;
        }
        return total;
    }



    public PokeAssessor.Role GetRole()
    {
        int defensiveTotal = Base.Defense + Base.SpDefense;
        int offensiveTotal = Base.Attack + Base.SpAttack;

        // Check if Pokemon is more defensive than offensive
        if (defensiveTotal > offensiveTotal)
        {
            // Check if the defensive advantage is greater than the specialization difference
            int defensiveAdvantage = defensiveTotal - offensiveTotal;
            int higherDefense = Math.Max(Base.Defense, Base.SpDefense);
            int higherOffense = Math.Max(Base.Attack, Base.SpAttack);
            
            if (defensiveAdvantage > (higherOffense - higherDefense))
            {
                // Pokemon is a defender - check if special or physical
                return Base.SpDefense > Base.Defense ? 
                    PokeAssessor.Role.SpecialDefender : 
                    PokeAssessor.Role.Defender;
            }
        }

        // If we get here, Pokemon is an attacker
        return Base.Attack > Base.SpAttack ? 
            PokeAssessor.Role.PhysicalAttacker : 
            PokeAssessor.Role.SpecialAttacker;
    }
    public bool RolePenalty()
    {
        var isAttacker = GetRole() == PokeAssessor.Role.PhysicalAttacker || GetRole() == PokeAssessor.Role.SpecialAttacker;
        if (isAttacker)
        {
            return Type.Count == 1;
        }
        if (Type.Contains(PokemonType.Ice) || Type.Contains(PokemonType.Rock))
        {
            return true;

        }

        return false;
    }


}


public class Stats
{
    private Dictionary<PokeAssessor.StatType, int> _stats = new();

    [Newtonsoft.Json.JsonProperty("HP")]
    public int HP
    {
        get => GetStat(PokeAssessor.StatType.HP);
        set => SetStat(PokeAssessor.StatType.HP, value);
    }

    [Newtonsoft.Json.JsonProperty("Attack")]
    public int Attack
    {
        get => GetStat(PokeAssessor.StatType.Attack);
        set => SetStat(PokeAssessor.StatType.Attack, value);
    }

    [Newtonsoft.Json.JsonProperty("Defense")]
    public int Defense
    {
        get => GetStat(PokeAssessor.StatType.Defense);
        set => SetStat(PokeAssessor.StatType.Defense, value);
    }

    [Newtonsoft.Json.JsonProperty("Sp. Attack")]
    public int SpAttack
    {
        get => GetStat(PokeAssessor.StatType.SpAttack);
        set => SetStat(PokeAssessor.StatType.SpAttack, value);
    }

    [Newtonsoft.Json.JsonProperty("Sp. Defense")]
    public int SpDefense
    {
        get => GetStat(PokeAssessor.StatType.SpDefense);
        set => SetStat(PokeAssessor.StatType.SpDefense, value);
    }

    [Newtonsoft.Json.JsonProperty("Speed")]
    public int Speed
    {
        get => GetStat(PokeAssessor.StatType.Speed);
        set => SetStat(PokeAssessor.StatType.Speed, value);
    }

    private int GetStat(PokeAssessor.StatType stat)
    {
        return _stats.TryGetValue(stat, out var value) ? value : 0;
    }

    private void SetStat(PokeAssessor.StatType stat, int value)
    {
        _stats[stat] = value;
    }
}


// var om = new OffenseMap();

// foreach (var typ in om.Types())
// {
//     Console.WriteLine($"{typ} is super effective against {StringList(om.GetSE(typ))} and resists {StringList(om.GetResists(typ))}");
// }

// string StringList(List<string> strs)
// {
//     var str = "";
//     foreach (var s in strs)
//     {
//         str += s + ", ";
//     }
//     return str;
// }

// var strongs = new List<string>();
// var strongsSet2 = new List<string>();
// var resists = new List<string>();
// var seenTypes = new List<string>();
// for (var i = 0; i < 12; i++)
// {
//     var newTyp = TypeMatchupWithMostNewUniqueSE(strongs, new List<string>());
//     if (newTyp == "")
//     {
//         //Console.WriteLine($"strongs {StringList(strongs)} resists {StringList(resists)}");
//         newTyp = TypeMatchupWithMostNewUniqueResist(resists);
//         if (newTyp == "")
//         {
//             newTyp = TypeMatchupWithMostNewUniqueSE(strongsSet2, seenTypes);
//             strongsSet2.Add(newTyp);
//             seenTypes.Add(newTyp);

//             Console.WriteLine(newTyp);
//             continue;
//         }
//     }

//     strongs.AddRange(om.GetSE(newTyp));
//     resists.AddRange(om.GetResists(newTyp));
//      seenTypes.Add(newTyp);
//     Console.WriteLine(newTyp);

// }

// string TypeMatchupWithMostNewUniqueSE(List<string> existingSE, List<string> typeFilter)
// {
//     var bestMatch = "";
//     var bestMatchCount = 0;
//     foreach (var typ in om.Types().Where(x => !typeFilter.Contains(x)))
//     {
//         var newStrongs = om.GetSE(typ)
//         .Where(x => !existingSE.Contains(x)).Count();

//         if (newStrongs > bestMatchCount)
//         {
//             bestMatch = typ;
//             bestMatchCount = newStrongs;
//         }
//     }
//     return bestMatch;
// }


// string TypeMatchupWithMostNewUniqueResist(List<string> existingResist)
// {
//     var bestMatch = "";
//     var bestMatchCount = 0;
//     foreach (var typ in om.Types())
//     {
//         var newStrongs = om.GetResists(typ)
//         .Where(x => !existingResist.Contains(x)).Count();

//         if (newStrongs > bestMatchCount)
//         {
//             bestMatch = typ;
//             bestMatchCount = newStrongs;
//         }
//     }
//     return bestMatch;
// }

public class OffenseMap
{
    public Dictionary<PokemonType, Dictionary<PokemonType, decimal>> dict;

    public OffenseMap()
    {
        // Load the string dictionary from JSON first
        var stringDict = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, decimal>>>(File.ReadAllText("C:\\Users\\aaron\\code\\pokeassessor\\offense.json"))
            ?? throw new InvalidOperationException("Failed to load offense.json");
        
        // Convert the string dictionary to PokemonType dictionary
        dict = new Dictionary<PokemonType, Dictionary<PokemonType, decimal>>();
        
        // Get all possible Pokemon types from the enum
        var allTypes = Enum.GetValues<PokemonType>();
        
        // Initialize the dictionary with all possible type combinations
        foreach (var attackType in allTypes)
        {
            dict[attackType] = new Dictionary<PokemonType, decimal>();
            foreach (var defenseType in allTypes)
            {
                dict[attackType][defenseType] = 1.0M; // Default effectiveness
            }
        }
        
        // Now overlay the values from the JSON
        foreach (var kvp in stringDict)
        {
            var attackType = Enum.Parse<PokemonType>(kvp.Key, true);
            foreach (var innerKvp in kvp.Value)
            {
                var defenseType = Enum.Parse<PokemonType>(innerKvp.Key, true);
                dict[attackType][defenseType] = innerKvp.Value;
            }
        }        //for every missing type matchup in the map, populate it with 1.0
    }

    public List<PokemonType> Types()
    {
        return dict.Select(x => x.Key).ToList();
    }

    public List<PokemonType> GetResists(PokemonType typ)
    {
        var resists = new List<PokemonType>();

        foreach (var kvp in dict)
        {
            if (kvp.Value.ContainsKey(typ) && kvp.Value[typ] < 1)
            {
                resists.Add(kvp.Key);
            }
        }

        return resists;
    }

    public List<PokemonType> GetSE(PokemonType typ)
    {

        
        return dict[typ].Where(x => x.Value > 1).Select(x => x.Key).ToList();
    }
}