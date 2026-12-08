using Dalamud.Game.Chat;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using Dalamud.Plugin.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Rerelay
{
    internal class RelayHistory
    {
        public IReadOnlyCollection<SeString> messageHistory { get { return messageHistory_; } }
        public void HandleMessage(IHandleableChatMessage message)
        {
            SeString messageString = message.Message;

            // Skip any messages without flags.
            bool hasMapLink = messageString.Payloads.Any((Payload p) => p is MapLinkPayload);
            if (!hasMapLink)
            {
                return;
            }

            messageHistory_.AddFirst(message.Message);
        }

        public void Clear()
        {
            messageHistory_.Clear();
        }
        private LinkedList<SeString> messageHistory_ { get; } = new LinkedList<SeString>();
    }
}
