using Dalamud.Game.Text;
using System;
using System.Collections.Generic;
using System.Linq;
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

        internal static readonly Dictionary<string, Regex> WorldRegexes = new Dictionary<string, Regex> {
            // NA
            // Aether
            { "Adamantoise", FancyRegex("ada") },
            { "Cactuar", FancyRegex("cac") },
            { "Faerie", FancyRegex("fae") },
            { "Gilgamesh", FancyRegex("gil") },
            { "Jenova", FancyRegex("jen") },
            { "Midgardsormr", FancyRegex("mid") },
            { "Sargatanas", FancyRegex("sar") },
            { "Siren", FancyRegex("sir") },
            // Crystal
            { "Balmung", FancyRegex("bal") },
            { "Brynhildr", FancyRegex("bry") },
            { "Coeurl", FancyRegex("coe") },
            { "Diabolos", FancyRegex("dia") },
            { "Goblin", FancyRegex("gob") },
            { "Malboro", FancyRegex("mal") },
            { "Mateus", FancyRegex("mat") },
            { "Zalera", FancyRegex("zal") },
            // Primal
            { "Behemoth", FancyRegex("beh") },
            { "Excalibur", FancyRegex("exc") },
            { "Exodus", FancyRegex("exo") },
            { "Famfrit", FancyRegex("fam") },
            { "Hyperion", FancyRegex("hyp") },
            { "Lamia", FancyRegex("lam") },
            { "Leviathan", FancyRegex("lev") },
            { "Ultros", FancyRegex("ult") },
            // Dynamis
            { "Cuchulainn", FancyRegex("cuc") },
            { "Golem", FancyRegex("gol") },
            { "Halicarnassus", FancyRegex("hal") },
            { "Kraken", FancyRegex("kra") },
            { "Maduin", FancyRegex("mad") },
            { "Marilith", FancyRegex("mar") },
            { "Rafflesia", FancyRegex("raf") },
            { "Seraph", FancyRegex("ser") },
            // EU
            // Chaos
            { "Cerberus", FancyRegex("cer") },
            { "Louisoix", FancyRegex("lou") },
            { "Moogle", FancyRegex("moo") },
            { "Omega", FancyRegex("ome") },
            { "Phantom", FancyRegex("pha") },
            { "Ragnarok", FancyRegex("rag") },
            { "Sagittarius", FancyRegex("sag") },
            { "Spriggan", FancyRegex("spr") },
            // Light
            { "Alpha", FancyRegex("alp") },
            { "Lich", FancyRegex("lic") },
            { "Odin", FancyRegex("odi") },
            { "Phoenix", FancyRegex("pho") },
            { "Raiden", FancyRegex("rai") },
            { "Shiva", FancyRegex("shi") },
            { "Twintania", FancyRegex("twi") },
            { "Zodiark", FancyRegex("zod") },
            // JP
            // Elemental
            { "Aegis", FancyRegex("aeg") },
            { "Atomos", FancyRegex("ato") },
            { "Carbuncle", FancyRegex("car") },
            { "Garuda", FancyRegex("gar") },
            { "Gungnir", FancyRegex("gun") },
            { "Kujata", FancyRegex("kuj") },
            { "Tonberry", FancyRegex("ton") },
            { "Typhon", FancyRegex("typ") },
            // Gaia
            { "Alexander", FancyRegex("ale") },
            { "Bahamut", FancyRegex("bah") },
            { "Durandal", FancyRegex("dur") },
            { "Fenrir", FancyRegex("fen") },
            { "Ifrit", FancyRegex("ifr") },
            { "Ridill", FancyRegex("rid") },
            { "Tiamat", FancyRegex("tia") },
            { "Ultima", FancyRegex("ult") },
            // Mana
            { "Anima", FancyRegex("ani") },
            { "Asura", FancyRegex("asu") },
            { "Chocobo", FancyRegex("cho") },
            { "Hades", FancyRegex("had") },
            { "Ixion", FancyRegex("ix") }, // Only ix gets the special privilege of having a two character regex.
            { "Masamune", FancyRegex("mas") },
            { "Pandaemonium", FancyRegex("pan") },
            { "Titan", FancyRegex("tit") },
            // Meteor
            { "Belias", FancyRegex("bel") },
            { "Mandragora", FancyRegex("man") },
            { "Ramuh", FancyRegex("ram") },
            { "Shinryu", FancyRegex("shi") },
            { "Unicorn", FancyRegex("uni") },
            { "Valefor", FancyRegex("val") },
            { "Yojimbo", FancyRegex("yoj") },
            { "Zeromus", FancyRegex("zer") },
            // OE
            // Materia
            { "Bismarck", FancyRegex("bis") },
            { "Ravana", FancyRegex("rav") },
            { "Sephirot", FancyRegex("sep") },
            { "Sophia", FancyRegex("sop") },
            { "Zurvan", FancyRegex("zur") },
        };

        private static (string, List<Regex>) RegexesFor(string world)
        {
            return (world, new List<Regex> { WorldRegexes.GetValueOrDefault(world)! });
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
        internal static readonly List<string> WorldNames = WorldRegexes.Keys.ToList();
        internal static readonly List<string> NADCs = NAWorldRegexes.Keys.ToList();
        internal static readonly List<string> EUDCs = EUWorldRegexes.Keys.ToList();
        internal static readonly List<string> JPDCs = JPWorldRegexes.Keys.ToList();
        internal static readonly List<string> OEDCs = OEWorldRegexes.Keys.ToList();
    }
}
