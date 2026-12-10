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
        public enum RelayType { S, Train }
        public readonly RelayType type { get; init; }
        public readonly string dc { get; init; }
        public readonly string world { get; init; }
        public readonly MapLinkPayload flag { get; init; }
        public readonly SeString original { get; init; }
        public readonly string when { get; init; }
    }

    internal class RelayHistory
    {
        private static Regex HuntTrainRegex = new Regex(@"[Tt][Rr][Aa][Ii][Nn]");

        // Makes a regex for the given lowercase short world string.
        // Matches any combination of fancy boxed letters, capital, or lowercase letters
        private static List<Regex> FancyRegex(string shortWorld)
        {
            string expandedRegex = "";
            foreach (char c in shortWorld)
            {
                expandedRegex += ($"[{c}{char.ToUpper(c)}{(char)(SeIconChar.BoxedLetterA + (c - 'a'))}]");
            }
            return new List<Regex> { new Regex(expandedRegex) };
        }

        private static Dictionary<string, List<Regex>> WorldRegexes = new Dictionary<string, List<Regex>> {
            // NA
            // Aether
            { "Adamantoise", FancyRegex("ada") },
            { "Cactuar", FancyRegex("cac") },
            { "Faerie", FancyRegex("(fae") },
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
                    type = isTrain ? HuntRelay.RelayType.Train : HuntRelay.RelayType.S,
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
