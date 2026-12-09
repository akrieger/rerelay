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
        public readonly String dc { get; init; }
        public readonly String world { get; init; }
        public readonly MapLinkPayload flag { get; init; }
        public readonly SeString original { get; init; }
    }

    internal class RelayHistory
    {
        private static Regex HuntTrainRegex = new Regex(@"[Tt][Rr][Aa][Ii][Nn]");

        private static Dictionary<String, List<(String, Regex)>> NAWorldRegexes = new Dictionary<String, List<(String, Regex)>>{
            {"Aether", new List<(String, Regex)>{
                ("Adamantoise", new Regex(@"(?i)ada")),
                ("Cactuar", new Regex(@"(?i)cac")),
                ("Faerie", new Regex(@"(?i)fae")),
                ("Gilgamesh", new Regex(@"(?i)gil")),
                ("Jenova", new Regex(@"(?i)jen")),
                ("Midgardsormr", new Regex(@"(?i)mid")),
                ("Sargatanas", new Regex(@"(?i)sar")),
                ("Siren", new Regex(@"(?i)sir")),
            } },
            {"Crystal", new List<(String, Regex)>{
                ("Balmung", new Regex(@"(?i)bal")),
                ("Brynhildr", new Regex(@"(?i)bry")),
                ("Coeurl", new Regex(@"(?i)coe")),
                ("Diabolos", new Regex(@"(?i)dia")),
                ("Goblin", new Regex(@"(?i)gob")),
                ("Malboro", new Regex(@"(?i)mal")),
                ("Mateus", new Regex(@"(?i)mat")),
                ("Zalera", new Regex(@"(?i)zal")),
             } },
            {"Primal", new List<(String, Regex)>{
                ("Behemoth", new Regex(@"(?i)beh")),
                ("Excalibur", new Regex(@"(?i)exc")),
                ("Exodus", new Regex(@"(?i)exo")),
                ("Famfrit", new Regex(@"(?i)fam")),
                ("Hyperion", new Regex(@"(?i)hyp")),
                ("Lamia", new Regex(@"(?i)lam")),
                ("Leviathan", new Regex(@"(?i)lev")),
                ("Ultros", new Regex(@"(?i)ult")),
             } },
            // {(char)SeIconChar.BoxedLetterC}
            {"Dynamis", new List<(String, Regex)>{
                ("Cuchulainn", new Regex(@"(?i)cuc")),
                ("Golem", new Regex(@"(?i)gol")),
                ("Halicarnassus", new Regex(@"(?i)hal")),
                ("Kraken", new Regex(@"(?i)kra")),
                ("Maduin", new Regex(@"(?i)mad")),
                ("Marilith", new Regex(@"(?i)mar")),
                ("Rafflesia", new Regex(@"(?i)raf")),
                ("Seraph", new Regex(@"(?i)ser")),
             } },
        };
        private static Dictionary<String, List<(String, Regex)>> EUWorldRegexes = new Dictionary<String, List<(String, Regex)>>{
            {"Chaos", new List<(String, Regex)>{
                ("Cerberus", new Regex(@"(?i)cer")),
                ("Louisoix", new Regex(@"(?i)lou")),
                ("Moogle", new Regex(@"(?i)moo")),
                ("Omega", new Regex(@"(?i)ome")),
                ("Phantom", new Regex(@"(?i)pha")),
                ("Ragnarok", new Regex(@"(?i)rag")),
                ("Sagittarius", new Regex(@"(?i)sag")),
                ("Spriggan", new Regex(@"(?i)spr")),
             } },
            {"Light", new List<(String, Regex)>{
                ("Alpha", new Regex(@"(?i)alp")),
                ("Lich", new Regex(@"(?i)lic")),
                ("Odin", new Regex(@"(?i)odi")),
                ("Phoenix", new Regex(@"(?i)pho")),
                ("Raiden", new Regex(@"(?i)rai")),
                ("Shiva", new Regex(@"(?i)shi")),
                ("Twintania", new Regex(@"(?i)twi")),
                ("Zodiark", new Regex(@"(?i)zod")),
             } },
        };
        private static Dictionary<String, List<(String, Regex)>> JPWorldRegexes = new Dictionary<String, List<(String, Regex)>>{
            {"Elemental", new List<(String, Regex)>{
                ("Aegis", new Regex(@"(?i)aeg")),
                ("Atomos", new Regex(@"(?i)ato")),
                ("Carbuncle", new Regex(@"(?i)car")),
                ("Garuda", new Regex(@"(?i)gar")),
                ("Gungnir", new Regex(@"(?i)gun")),
                ("Kujata", new Regex(@"(?i)kuj")),
                ("Tonberry", new Regex(@"(?i)ton")),
                ("Typhon", new Regex(@"(?i)typ")),
             } },
            {"Gaia", new List<(String, Regex)>{
                ("Alexander", new Regex(@"(?i)ale")),
                ("Bahamut", new Regex(@"(?i)bah")),
                ("Durandal", new Regex(@"(?i)dur")),
                ("Fenrir", new Regex(@"(?i)fen")),
                ("Ifrit", new Regex(@"(?i)ifr")),
                ("Ridill", new Regex(@"(?i)rid")),
                ("Tiamat", new Regex(@"(?i)tia")),
                ("Ultima", new Regex(@"(?i)ult")),
             } },
            {"Mana", new List<(String, Regex)>{
                ("Anima", new Regex(@"(?i)ani")),
                ("Asura", new Regex(@"(?i)asu")),
                ("Chocobo", new Regex(@"(?i)cho")),
                ("Hades", new Regex(@"(?i)had")),
                ("Ixion", new Regex(@"(?i)ix")),
                ("Masamune", new Regex(@"(?i)mas")),
                ("Pandaemonium", new Regex(@"(?i)pan")),
                ("Titan", new Regex(@"(?i)tit")),
             } },
            {"Meteor", new List<(String, Regex)>{
                ("Belias", new Regex(@"(?i)bel")),
                ("Mandragora", new Regex(@"(?i)man")),
                ("Ramuh", new Regex(@"(?i)ram")),
                ("Shinryu", new Regex(@"(?i)shi")),
                ("Unicorn", new Regex(@"(?i)uni")),
                ("Valefor", new Regex(@"(?i)val")),
                ("Yojimbo", new Regex(@"(?i)yoj")),
                ("Zeromus", new Regex(@"(?i)zer")),
             } },
        };
        private static Dictionary<String, List<(String, Regex)>> OEWorldRegexes = new Dictionary<String, List<(String, Regex)>>{
            {"Materia", new List<(String, Regex)>{
                ("Bismarck", new Regex(@"(?i)bis")),
                ("Ravana", new Regex(@"(?i)rav")),
                ("Sephirot", new Regex(@"(?i)sep")),
                ("Sophia", new Regex(@"(?i)sop")),
                ("Zurvan", new Regex(@"(?i)zur")),
             } },
        };

        public IReadOnlyCollection<HuntRelay> messageHistory { get { return messageHistory_; } }
        private Dictionary<String, List<(String, Regex)>> currentRegion = NAWorldRegexes;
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
                } else if (p is MapLinkPayload)
                {
                    inLink = true;
                } else if (p.Equals(RawPayload.LinkTerminator))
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
            Plugin.Log.Information(messageText);
            bool isTrain = HuntTrainRegex.IsMatch(messageText);
            String? dc = null;
            String? world = null;
            foreach (var kvp in currentRegion)
            {
                foreach (var tp in kvp.Value)
                {
                    if (tp.Item2.IsMatch(messageText))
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
