using Dalamud.Game.Chat;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game.Fate;
using FFXIVClientStructs.FFXIV.Client.UI.Misc;
using Lumina.Excel;
using Lumina.Excel.Sheets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.RegularExpressions;

namespace Rerelay
{
    internal readonly record struct HuntRelay
    {
        public enum RelayType { S, Train, Fate }
        public readonly RelayType type { get; init; }
        public readonly string dc { get; init; }
        public readonly string world { get; init; }
        public readonly MapLinkPayload flag { get; init; }
        public readonly SeString original { get; init; }
        public readonly string when { get; init; }
    }

    internal class RelayHistory
    {
        // Makes a regex for the given lowercase string.
        // Matches any combination of fancy boxed letters, capital, or lowercase letters.
        private static Regex FancyRegex(string str)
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
        private static Regex HuntTrainRegex = FancyRegex("train");
        private static Regex FateRegex = FancyRegex("fate");

        private static Dictionary<string, List<Regex>> WorldRegexes = new Dictionary<string, List<Regex>> {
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

        public IReadOnlyCollection<string> WorldNames
        {
            get
            {
                return WorldRegexes.Keys;
            }
        }

        private static (string, List<Regex>) RegexesFor(string world)
        {
            return (world, WorldRegexes.GetValueOrDefault(world)!);
        }

        private static readonly Dictionary<string, List<(string, List<Regex>)>> NAWorldRegexes = new Dictionary<string, List<(string, List<Regex>)>>{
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
        private static Dictionary<string, List<(string, List<Regex>)>> EUWorldRegexes = new Dictionary<string, List<(string, List<Regex>)>>{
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
        private static Dictionary<string, List<(string, List<Regex>)>> JPWorldRegexes = new Dictionary<string, List<(string, List<Regex>)>>{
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
        private static Dictionary<string, List<(string, List<Regex>)>> OEWorldRegexes = new Dictionary<string, List<(string, List<Regex>)>>{
            {"Materia", new List<(string, List<Regex>)>{
                RegexesFor("Bismarck"),
                RegexesFor("Ravana"),
                RegexesFor("Sephirot"),
                RegexesFor("Sophia"),
                RegexesFor("Zurvan"),
             } },
        };

        public IReadOnlyCollection<HuntRelay> messageHistory { get { return messageHistory_; } }
        private Dictionary<string, List<(string, List<Regex>)>> currentRegion = NAWorldRegexes;
        public void OnLogin()
        {
            var regionId = Plugin.PlayerState.CurrentWorld.Value.DataCenter.Value.Region.RowId;
            switch (regionId)
            {
                case 1: currentRegion = JPWorldRegexes; break;
                case 2: currentRegion = NAWorldRegexes; break;
                case 3: currentRegion = EUWorldRegexes; break;
                case 4: currentRegion = OEWorldRegexes; break;
                default:
                    Plugin.Log.Warning($"Unknown region id {regionId}"); return;

            }
            Plugin.Log.Information($"Setting region to {regionId}");
        }

        private static List<TextPayload> TextPayloadsWithoutMapText(List<Payload> payloads)
        {
            bool inLink = false;
            List<TextPayload> filtered = new List<TextPayload>();
            foreach (Payload p in payloads)
            {
                if (p is TextPayload && !inLink)
                {
                    filtered.Add((TextPayload)p);
                }
                else if (p is MapLinkPayload)
                {
                    inLink = true;
                }
                else if (p.Equals(RawPayload.LinkTerminator))
                {
                    inLink = false;
                }

            }
            return filtered;
        }
        public void HandleMessage(IHandleableChatMessage message)
        {
            SeString messageString = message.Message;

            Payload? p = messageString.Payloads.Find((Payload p) => p is MapLinkPayload);
            if (p is null)
            {
                return;
            }

            var messageText =
                TextPayloadsWithoutMapText(messageString.Payloads)
                .Aggregate("", (t, p) => { if (p is not null) { t += p.Text; } return t; });
            // Ignore '... was just killed.' messages from Sonar.
            Plugin.Log.Information(messageText);
            bool isTrain = HuntTrainRegex.IsMatch(messageText);
            bool isFate = FateRegex.IsMatch(messageText);
            string? dc = null;
            string? world = null;
            foreach (var kvp in currentRegion)
            {
                foreach (var tp in kvp.Value)
                {
                    if (tp.Item2.Any(r => r.IsMatch(messageText)))
                    {
                        world = tp.Item1;
                        dc = kvp.Key;
                    }
                }
            }

            if (dc != null && world != null)
            {
                messageHistory_.AddFirst(new HuntRelay
                {
                    type = isTrain ? HuntRelay.RelayType.Train : isFate ? HuntRelay.RelayType.Fate : HuntRelay.RelayType.S,
                    dc = dc,
                    world = world,
                    flag = (MapLinkPayload)p,
                    original = message.Message,
                    when = DateTime.Now.ToShortTimeString(),
                });
            }
        }

        public void Clear()
        {
            messageHistory_.Clear();
        }
        private LinkedList<HuntRelay> messageHistory_ { get; } = new LinkedList<HuntRelay>();
    }
}
