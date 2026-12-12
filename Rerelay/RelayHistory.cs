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
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.RegularExpressions;
using static Rerelay.HuntRelay;

namespace Rerelay
{
    internal readonly record struct HuntRelay : IEquatable<HuntRelay>
    {
        public enum RelayType { S, Train, Fate }
        public readonly RelayType type { get; init; }
        public readonly string dc { get; init; }
        public readonly string world { get; init; }
        public readonly MapLinkPayload flag { get; init; }
        public readonly SeString original { get; init; }
        public readonly string when { get; init; }
        public static int nextSeqId = 1;
        public readonly int seqId { get; init; }

        public bool Equals(HuntRelay? rhs)
        {
            if (rhs is null)
            {
                return false;
            }
            return seqId == rhs.Value.seqId;
        }

        public override int GetHashCode() {  return seqId.GetHashCode(); }
    }

    internal static class RelayTypeExtensions
    {
        extension(RelayType type)
        {
            internal string ToString()
            {
                switch (type)
                {
                    case RelayType.Train: return "Train";
                    case RelayType.Fate: return "Fate";
                    default: return "S";
                }
            }
        }
    }

    internal class RelayHistory
    {
        private static Regex HuntTrainRegex = Constants.FancyRegex("train");
        private static Regex FateRegex = Constants.FancyRegex("fate");
        internal static Regex KilledRegex = Constants.FancyRegex("killed");

        public IReadOnlyCollection<HuntRelay> messageHistory { get { return messageHistory_; } }

        public Dictionary<string, List<(string, List<Regex>)>> currentRegion { get; private set; }
        public List<string> currentRegionDCs { get; private set; }
        public List<string> currentRegionWorlds { get; private set; }

        private Configuration Configuration { get; init; }

        public RelayHistory(Configuration configuration)
        {
            Configuration = configuration;
            SetCurrentRegion(Constants.NAWorldRegexes);
        }

        [MemberNotNull(nameof(currentRegion))]
        [MemberNotNull(nameof(currentRegionDCs))]
        [MemberNotNull(nameof(currentRegionWorlds))]
        public void SetCurrentRegion(Dictionary<string, List<(string, List<Regex>)>> region)
        {
            currentRegion = region;
            currentRegionDCs = currentRegion.Keys.ToList();
            currentRegionWorlds = currentRegion.Values.SelectMany(kvp => kvp.Select(tp => tp.Item1)).ToList();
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
        public void ParseMessageForRelay(SeString messageString)
        {
            Payload? p = messageString.Payloads.Find((Payload p) => p is MapLinkPayload);
            if (p is null)
            {
                return;
            }

            var messageText =
                TextPayloadsWithoutMapText(messageString.Payloads)
                .Aggregate("", (t, p) => { if (p is not null) { t += p.Text; } return t; });

            // Ignore '... was just killed.' messages from Sonar.
            if (KilledRegex.IsMatch(messageText))
            {
                return;
            }

            Plugin.Log.Information(messageText);
            bool isTrain = HuntTrainRegex.IsMatch(messageText);
            bool isFate = FateRegex.IsMatch(messageText);
            string? datacenter = null;
            string? world = null;
            foreach (var (dc, worldRegexes) in currentRegion)
            {
                foreach (var (w, regexes) in worldRegexes)
                {
                    if (regexes.Any(worldRegex => worldRegex.IsMatch(messageText)))
                    {
                        world = w;
                        datacenter = dc;
                    }
                }
            }

            if (datacenter != null && world != null)
            {
                messageHistory_.AddFirst(new HuntRelay
                {
                    type = isTrain ? HuntRelay.RelayType.Train : isFate ? HuntRelay.RelayType.Fate : HuntRelay.RelayType.S,
                    dc = datacenter,
                    world = world,
                    flag = (MapLinkPayload)p,
                    original = messageString,
                    when = DateTime.Now.ToString("T"),
                    seqId = HuntRelay.nextSeqId++,
                });
            }

            if (Configuration.RelayHistorySize > 0)
            {
                Prune(Configuration.RelayHistorySize);
            }
        }

        public void Prune(uint? toSize = 0)
        {
            if (toSize == 0)
            {

                messageHistory_.Clear();
            }
            else
            {
                while (messageHistory_.Count > toSize)
                {
                    messageHistory_.RemoveLast();
                }
            }
        }
        private LinkedList<HuntRelay> messageHistory_ { get; } = new LinkedList<HuntRelay>();
    }
}
