using Dalamud.Bindings.ImGui;
using Dalamud.Game.Text;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Dalamud.Utility;
using FFXIVClientStructs.FFXIV.Client.UI;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Numerics;
using System.Text;

namespace Rerelay.Windows;

internal class ConfigWindow : Window, IDisposable
{
    private readonly Configuration configuration;
    private Region currentRegion;

    internal ConfigWindow(Plugin plugin) : base("Re-Relay config###rereconfig")
    {
        configuration = plugin.Configuration;
        SetCurrentRegion(Regions.NA);
    }

    [MemberNotNull(nameof(currentRegion))]
    internal void SetCurrentRegion(Region r)
    {
        currentRegion = r;
    }

    public void Dispose() { }

    public override void PreDraw() { }

    private static float TypeColumnWidth = 40;
    private static float WorldColumnWidth = 125;
    private static float ChannelColumnWidth = 70;

    private static char BoxedLetter(char c)
    {
        return (char)(SeIconChar.BoxedLetterA + (c - 'a'));
    }

    public override void Draw()
    {
        bool shouldSave = false;
        if (!ImGui.BeginTabBar("##configtabs"))
        {
            return;
        }

        var firstWorld = currentRegion.worldsForDc.FirstOrDefault().Value.FirstOrDefault("");
        var sb = new StringBuilder();
        for (int i = 0; i < Math.Min(3, firstWorld.Count()); i++)
        {
            sb.Append(BoxedLetter(char.ToLower(firstWorld[i])));
        }
        var firstWorldBoxed = sb.ToString();

        if (ImGui.BeginTabItem("Formatting"))
        {
            ImGui.Text("Customize the default message format for re-relaying hunts.");
            ImGui.Text("The tokens {type}, {dc}, {world}, and {flag} in the message will be replaced with the appropriate values.");
            ImGui.Spacing();
            ImGui.Text("Default message format");
            ImGui.SameLine();
            ImGui.SetNextItemWidth(-1.0f);
            shouldSave |= ImGui.InputText("##defaultmessagefmt", ref configuration.DefaultMessageFormat);

            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();

            ImGui.Text("Custom strings for {type} substitution.");
            using (ImRaii.Table("##typestrings", 2, ImGuiTableFlags.SizingFixedFit))
            {
                ImGui.TableSetupColumn("##typeoriginal", initWidthOrWeight: TypeColumnWidth * ImGuiHelpers.GlobalScale);
                ImGui.TableSetupColumn("##typesubstitute", flags: ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.Text("S");
                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(-1.0f);
                shouldSave |= ImGui.InputText("##sstring", ref configuration.CustomSString);
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.Text("Train");
                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(-1.0f);
                shouldSave |= ImGui.InputText("##trainstring", ref configuration.CustomTrainString);
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.Text("Fate");
                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(-1.0f);
                shouldSave |= ImGui.InputText("##fatestring", ref configuration.CustomFateString);
            }

            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();

            ImGui.Text("Custom strings for {dc} and {world} substitution.");
            ImGui.Text($"For example, if you put {firstWorldBoxed} next to {firstWorld}, all relays for {firstWorld} will use {firstWorldBoxed} for {{world}}");
            using (ImRaii.Table("##worldstrings", 2, ImGuiTableFlags.SizingFixedFit))
            {
                ImGui.TableSetupColumn("##dcworldoriginal", initWidthOrWeight: WorldColumnWidth * ImGuiHelpers.GlobalScale);
                ImGui.TableSetupColumn("##dcworldsubstitute", flags: ImGuiTableColumnFlags.WidthStretch);

                int idx = 0;
                foreach (var (dc, worlds) in currentRegion.worldsForDc)
                {
                    ImGui.TableNextRow();
                    ImGui.TableNextColumn();
                    ImGui.PushID(idx++);
                    ImGui.Text(dc);
                    ImGui.TableNextColumn();
                    ImGui.SetNextItemWidth(-1.0f);
                    string input;
                    input = configuration.CustomDCStrings.GetValueOrDefault(dc, "");
                    if (ImGui.InputText("##dcstring", ref input))
                    {
                        shouldSave = true;
                        configuration.CustomDCStrings[dc] = input;
                    }
                    ImGui.PopID();
                    ImGui.Indent();
                    foreach (var world in worlds)
                    {
                        ImGui.PushID(idx++);
                        ImGui.TableNextRow();
                        ImGui.TableNextColumn();
                        ImGui.Text(world);
                        ImGui.TableNextColumn();
                        ImGui.SetNextItemWidth(-1.0f);
                        input = configuration.CustomWorldStrings.GetValueOrDefault(world, "");
                        if (ImGui.InputText("##worldstring", ref input))
                        {
                            shouldSave = true;
                            configuration.CustomWorldStrings[world] = input;
                        }
                        ImGui.PopID();
                    }
                    ImGui.Unindent();
                }
            }
            ImGui.EndTabItem();
        }

        if (ImGui.BeginTabItem("Sending"))
        {
            ImGui.Text("Choose which chat channels to send relays to.");
            ImGui.Text("Optionally also set a custom format for messages to that channel.");
            ImGui.Text("Use any of the same tokens {type} {dc} {world} {flag}.");

            ImGui.Spacing();

            using (ImRaii.Table("##channels", 2, ImGuiTableFlags.SizingFixedFit))
            {
                ImGui.TableSetupColumn("##enabledchannelcolumn", initWidthOrWeight: ChannelColumnWidth * ImGuiHelpers.GlobalScale);
                ImGui.TableSetupColumn("##channelformatcolumn", flags: ImGuiTableColumnFlags.WidthStretch);
                foreach (var channel in Constants.chats)
                {
                    ImGui.PushID(channel);
                    ImGui.TableNextRow();
                    ImGui.TableNextColumn();
                    bool enabled = configuration.EnabledChats.Contains(channel);
                    if (ImGui.Checkbox(channel, ref enabled))
                    {
                        shouldSave = true;
                        if (enabled)
                        {
                            configuration.EnabledChats.Add(channel);
                        }
                        else
                        {
                            configuration.EnabledChats.Remove(channel);
                        }
                    }
                    ImGui.TableNextColumn();
                    ImGui.SetNextItemWidth(-1.0f);
                    string input;
                    input = configuration.CustomChatFormats.GetValueOrDefault(channel, "");
                    if (ImGui.InputText("##channelformat", ref input))
                    {
                        shouldSave = true;
                        if (input.IsNullOrEmpty())
                        {
                            configuration.CustomChatFormats.Remove(channel);
                        }
                        else
                        {
                            configuration.CustomChatFormats[channel] = input;
                            configuration.EnabledChats.Add(channel);
                        }
                    }
                    ImGui.PopID();
                }
            }

            ImGui.EndTabItem();
        }

        if (ImGui.BeginTabItem("Parsing"))
        {

            ImGui.Text("Custom patterns for parsing hunt relay components, separated by commas.");
            ImGui.Text("Patterns are case insensitive and match FFXIV boxed letters as well.");
            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();
            ImGui.Text($"S rank is assumed, unless fate or train are found.");
            ImGui.Text($"For example, to match {BoxedLetter('b')}oA{BoxedLetter('t')} for a hunt train, enter \"boat\" without quotes next to Fate.");
            ImGui.Text("Enter custom patterns for hunt types below.");

            using (ImRaii.Table("##typestrings", 2, ImGuiTableFlags.SizingFixedFit))
            {
                ImGui.TableSetupColumn("##typeoriginal", initWidthOrWeight: TypeColumnWidth * ImGuiHelpers.GlobalScale);
                ImGui.TableSetupColumn("##typesubstitute", flags: ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.Text("S");
                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(-1.0f);
                string input;
                input = String.Join(", ", configuration.CustomTypeStringRegexes.GetValueOrDefault("S", []));
                if (ImGui.InputText("##sstringregexes", ref input))
                {
                    shouldSave = true;
                    configuration.CustomTypeStringRegexes["S"] = input.Split(",").Select(s => s.Trim()).Where(s => !s.IsNullOrEmpty()).ToList();
                }
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.Text("Train");
                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(-1.0f);
                input = String.Join(", ", configuration.CustomTypeStringRegexes.GetValueOrDefault("Train", ["boat"]));
                if (ImGui.InputText("##trainstringregexes", ref input))
                {
                    shouldSave = true;
                    configuration.CustomTypeStringRegexes["Train"] = input.Split(",").Select(s => s.Trim()).Where(s => !s.IsNullOrEmpty()).ToList();
                }
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.Text("Fate");
                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(-1.0f);
                input = String.Join(", ", configuration.CustomTypeStringRegexes.GetValueOrDefault("Fate", []));
                if (ImGui.InputText("##fatestringregexes", ref input))
                {
                    shouldSave = true;
                    configuration.CustomTypeStringRegexes["Fate"] = input.Split(",").Select(s => s.Trim()).Where(s => !s.IsNullOrEmpty()).ToList();
                }
            }

            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();

            ImGui.Text($"Default patterns match any variation of lowercase, Uppercase, or {BoxedLetter('b')}oxed text of the first three letters of each server (except Ixion matches on Ix).");
            ImGui.Text($"For example, {firstWorldBoxed} in a relay will always be identified as {firstWorld}.");
            ImGui.Text("Datacenter is inferred from the matched world.");
            ImGui.Text("Enter custom patterns for worlds below.");
            ImGui.Spacing();
            using (ImRaii.Table("##worldparsestrings", 2, ImGuiTableFlags.SizingFixedFit))
            {
                ImGui.TableSetupColumn("##dcworldmatch", initWidthOrWeight: WorldColumnWidth * ImGuiHelpers.GlobalScale);
                ImGui.TableSetupColumn("##dcworldopts", flags: ImGuiTableColumnFlags.WidthStretch);

                int idx = 0;
                foreach (var (dc, worlds) in currentRegion.worldsForDc)
                {
                    ImGui.TableNextRow();
                    ImGui.TableNextColumn();
                    ImGui.PushID(idx++);
                    ImGui.Text(dc);
                    ImGui.Indent();
                    foreach (var world in worlds)
                    {
                        ImGui.PushID(idx++);
                        ImGui.TableNextRow();
                        ImGui.TableNextColumn();
                        ImGui.Text(world);
                        ImGui.TableNextColumn();
                        ImGui.SetNextItemWidth(-1.0f);
                        string input = String.Join(", ", configuration.CustomWorldRegexes.GetValueOrDefault(world, []));
                        if (ImGui.InputText("##worldmatches", ref input))
                        {
                            shouldSave = true;
                            configuration.CustomWorldRegexes[world] = input.Split(",").Select(s => s.Trim()).Where(s => !s.IsNullOrEmpty()).ToList();
                        }
                        ImGui.PopID();
                    }
                    ImGui.Unindent();
                }
            }

            ImGui.EndTabItem();
        }

        ImGui.EndTabBar();

        if (shouldSave)
        {
            configuration.Save();
        }
    }
}
