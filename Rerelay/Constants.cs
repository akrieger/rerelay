using Dalamud.Game.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;

namespace Rerelay
{
    internal class Constants
    {
        internal static readonly Vector2 ImGuiFullWidth = new Vector2(-1.0f, 0.0f);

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

        internal static readonly Dictionary<string, Regex> DefaultWorldRegexes = new Dictionary<string, Regex> {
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

        internal static List<string> chats = new List<string>
        {   
            "/fc",
            "/party",
            "/novice",
            "/cwl1",
            "/cwl2",
            "/cwl3",
            "/cwl4",
            "/cwl5",
            "/cwl6",
            "/cwl7",
            "/cwl8",
            "/l1",
            "/l2",
            "/l3",
            "/l4",
            "/l5",
            "/l6",
            "/l7",
            "/l8",
        };
    }
}
