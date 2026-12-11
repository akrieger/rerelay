using Dalamud.Game.Text;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Rerelay
{
    internal class Constants
    {
        // Makes a regex for the given lowercase string.
        // Matches any combination of fancy boxed letters, capital, or lowercase letters.
        internal static Regex FancyRegex(string str)
        {
            string expandedRegex = "";
            foreach (char c in str)
            {
                expandedRegex += ($"[{c}{char.ToUpper(c)}{(char)(SeIconChar.BoxedLetterA + (c - 'a'))}]");
            }
            return new Regex(expandedRegex);
        }

        private static List<Regex> FancyRegexList(string str)
        {
            return new List<Regex> { FancyRegex(str) };
        }
        internal static Regex HuntTrainRegex = FancyRegex("train");
        internal static Regex FateRegex = FancyRegex("fate");

        internal static Dictionary<string, List<Regex>> WorldRegexes = new Dictionary<string, List<Regex>> {
            // NA
            // Aether
            { "Adamantoise", FancyRegexList("ada") },
            { "Cactuar", FancyRegexList("cac") },
            { "Faerie", FancyRegexList("(fae") },
            { "Gilgamesh", FancyRegexList("gil") },
            { "Jenova", FancyRegexList("jen") },
            { "Midgardsormr", FancyRegexList("mid") },
            { "Sargatanas", FancyRegexList("sar") },
            { "Siren", FancyRegexList("sir") },
            // Crystal
            { "Balmung", FancyRegexList("bal") },
            { "Brynhildr", FancyRegexList("bry") },
            { "Coeurl", FancyRegexList("coe") },
            { "Diabolos", FancyRegexList("dia") },
            { "Goblin", FancyRegexList("gob") },
            { "Malboro", FancyRegexList("mal") },
            { "Mateus", FancyRegexList("mat") },
            { "Zalera", FancyRegexList("zal") },
            // Primal
            { "Behemoth", FancyRegexList("beh") },
            { "Excalibur", FancyRegexList("exc") },
            { "Exodus", FancyRegexList("exo") },
            { "Famfrit", FancyRegexList("fam") },
            { "Hyperion", FancyRegexList("hyp") },
            { "Lamia", FancyRegexList("lam") },
            { "Leviathan", FancyRegexList("lev") },
            { "Ultros", FancyRegexList("ult") },
            // Dynamis
            { "Cuchulainn", FancyRegexList("cuc") },
            { "Golem", FancyRegexList("gol") },
            { "Halicarnassus", FancyRegexList("hal") },
            { "Kraken", FancyRegexList("kra") },
            { "Maduin", FancyRegexList("mad") },
            { "Marilith", FancyRegexList("mar") },
            { "Rafflesia", FancyRegexList("raf") },
            { "Seraph", FancyRegexList("ser") },
            // EU
            // Chaos
            { "Cerberus", FancyRegexList("cer") },
            { "Louisoix", FancyRegexList("lou") },
            { "Moogle", FancyRegexList("moo") },
            { "Omega", FancyRegexList("ome") },
            { "Phantom", FancyRegexList("pha") },
            { "Ragnarok", FancyRegexList("rag") },
            { "Sagittarius", FancyRegexList("sag") },
            { "Spriggan", FancyRegexList("spr") },
            // Light
            { "Alpha", FancyRegexList("alp") },
            { "Lich", FancyRegexList("lic") },
            { "Odin", FancyRegexList("odi") },
            { "Phoenix", FancyRegexList("pho") },
            { "Raiden", FancyRegexList("rai") },
            { "Shiva", FancyRegexList("shi") },
            { "Twintania", FancyRegexList("twi") },
            { "Zodiark", FancyRegexList("zod") },
            // JP
            // Elemental
            { "Aegis", FancyRegexList("aeg") },
            { "Atomos", FancyRegexList("ato") },
            { "Carbuncle", FancyRegexList("car") },
            { "Garuda", FancyRegexList("gar") },
            { "Gungnir", FancyRegexList("gun") },
            { "Kujata", FancyRegexList("kuj") },
            { "Tonberry", FancyRegexList("ton") },
            { "Typhon", FancyRegexList("typ") },
            // Gaia
            { "Alexander", FancyRegexList("ale") },
            { "Bahamut", FancyRegexList("bah") },
            { "Durandal", FancyRegexList("dur") },
            { "Fenrir", FancyRegexList("fen") },
            { "Ifrit", FancyRegexList("ifr") },
            { "Ridill", FancyRegexList("rid") },
            { "Tiamat", FancyRegexList("tia") },
            { "Ultima", FancyRegexList("ult") },
            // Mana
            { "Anima", FancyRegexList("ani") },
            { "Asura", FancyRegexList("asu") },
            { "Chocobo", FancyRegexList("cho") },
            { "Hades", FancyRegexList("had") },
            { "Ixion", FancyRegexList("ix") }, // Only ix gets the special privilege of having a two character regex.
            { "Masamune", FancyRegexList("mas") },
            { "Pandaemonium", FancyRegexList("pan") },
            { "Titan", FancyRegexList("tit") },
            // Meteor
            { "Belias", FancyRegexList("bel") },
            { "Mandragora", FancyRegexList("man") },
            { "Ramuh", FancyRegexList("ram") },
            { "Shinryu", FancyRegexList("shi") },
            { "Unicorn", FancyRegexList("uni") },
            { "Valefor", FancyRegexList("val") },
            { "Yojimbo", FancyRegexList("yoj") },
            { "Zeromus", FancyRegexList("zer") },
            // OE
            // Materia
            { "Bismarck", FancyRegexList("bis") },
            { "Ravana", FancyRegexList("rav") },
            { "Sephirot", FancyRegexList("sep") },
            { "Sophia", FancyRegexList("sop") },
            { "Zurvan", FancyRegexList("zur") },
        };
        internal IReadOnlyCollection<string> WorldNames
        {
            get
            {
                return WorldRegexes.Keys;
            }
        }
        private static (string, List<Regex>) RegexesFor(string world)
        {
            return (world, Constants.WorldRegexes.GetValueOrDefault(world)!);
        }

        internal static readonly Dictionary<string, List<(string, List<Regex>)>> NAWorldRegexes = new Dictionary<string, List<(string, List<Regex>)>>{
            {"Aether", new List<(string, List<Regex>)>{
                RegexesFor("Adamantoise"),
                RegexesFor("Cactuar"),
                RegexesFor("Faerie"),
                RegexesFor("Gilgamesh"),
                RegexesFor("Jenova"),
                RegexesFor("Midgardsormr"),
                RegexesFor("Sargatanas"),
                RegexesFor("Siren"),
            } },
            {"Crystal", new List<(string, List<Regex>)>{
                RegexesFor("Balmung"),
                RegexesFor("Brynhildr"),
                RegexesFor("Coeurl"),
                RegexesFor("Diabolos"),
                RegexesFor("Goblin"),
                RegexesFor("Malboro"),
                RegexesFor("Mateus"),
                RegexesFor("Zalera"),
             } },
            {"Primal", new List<(string, List<Regex>)>{
                RegexesFor("Behemoth"),
                RegexesFor("Excalibur"),
                RegexesFor("Exodus"),
                RegexesFor("Famfrit"),
                RegexesFor("Hyperion"),
                RegexesFor("Lamia"),
                RegexesFor("Leviathan"),
                RegexesFor("Ultros"),
             } },
            {"Dynamis", new List<(string, List<Regex>)>{
                RegexesFor("Cuchulainn"),
                RegexesFor("Golem"),
                RegexesFor("Halicarnassus"),
                RegexesFor("Kraken"),
                RegexesFor("Maduin"),
                RegexesFor("Marilith"),
                RegexesFor("Rafflesia"),
                RegexesFor("Seraph"),
             } },
        };
        internal static Dictionary<string, List<(string, List<Regex>)>> EUWorldRegexes = new Dictionary<string, List<(string, List<Regex>)>>{
            {"Chaos", new List<(string, List<Regex>)>{
                RegexesFor("Cerberus"),
                RegexesFor("Louisoix"),
                RegexesFor("Moogle"),
                RegexesFor("Omega"),
                RegexesFor("Phantom"),
                RegexesFor("Ragnarok"),
                RegexesFor("Sagittarius"),
                RegexesFor("Spriggan"),
             } },
            {"Light", new List<(string, List<Regex>)>{
                RegexesFor("Alpha"),
                RegexesFor("Lich"),
                RegexesFor("Odin"),
                RegexesFor("Phoenix"),
                RegexesFor("Raiden"),
                RegexesFor("Shiva"),
                RegexesFor("Twintania"),
                RegexesFor("Zodiark"),
             } },
        };
        internal static Dictionary<string, List<(string, List<Regex>)>> JPWorldRegexes = new Dictionary<string, List<(string, List<Regex>)>>{
            {"Elemental", new List<(string, List<Regex>)>{
                RegexesFor("Aegis"),
                RegexesFor("Atomos"),
                RegexesFor("Carbuncle"),
                RegexesFor("Garuda"),
                RegexesFor("Gungnir"),
                RegexesFor("Kujata"),
                RegexesFor("Tonberry"),
                RegexesFor("Typhon"),
             } },
            {"Gaia", new List<(string, List<Regex>)>{
                RegexesFor("Alexander"),
                RegexesFor("Bahamut"),
                RegexesFor("Durandal"),
                RegexesFor("Fenrir"),
                RegexesFor("Ifrit"),
                RegexesFor("Ridill"),
                RegexesFor("Tiamat"),
                RegexesFor("Ultima"),
             } },
            {"Mana", new List<(string, List<Regex>)>{
                RegexesFor("Anima"),
                RegexesFor("Asura"),
                RegexesFor("Chocobo"),
                RegexesFor("Hades"),
                RegexesFor("Ixion"),
                RegexesFor("Masamune"),
                RegexesFor("Pandaemonium"),
                RegexesFor("Titan"),
             } },
            {"Meteor", new List<(string, List<Regex>)>{
                RegexesFor("Belias"),
                RegexesFor("Mandragora"),
                RegexesFor("Ramuh"),
                RegexesFor("Shinryu"),
                RegexesFor("Unicorn"),
                RegexesFor("Valefor"),
                RegexesFor("Yojimbo"),
                RegexesFor("Zeromus"),
             } },
        };
        internal static Dictionary<string, List<(string, List<Regex>)>> OEWorldRegexes = new Dictionary<string, List<(string, List<Regex>)>>{
            {"Materia", new List<(string, List<Regex>)>{
                RegexesFor("Bismarck"),
                RegexesFor("Ravana"),
                RegexesFor("Sephirot"),
                RegexesFor("Sophia"),
                RegexesFor("Zurvan"),
             } },
        };
    }
}
