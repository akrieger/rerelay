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

    public override void Draw()
    {
        bool shouldSave = false;
        if (!ImGui.BeginTabBar("##configtabs"))
        {
            return;
        }

        if (ImGui.BeginTabItem("Formatting"))
        {
            ImGui.Text("Customize the default message format for re-relaying hunts.");
            ImGui.Text("The tokens {type}, {dc}, {world}, and {flag} in the message will be replaced with the appropriate values.");
            ImGui.Spacing();
            ImGui.Text("Default message format");
            ImGui.SameLine();
            ImGui.SetNextItemWidth(-1.0f);
            shouldSave |= ImGui.InputText("##defaultmessagefmt", ref configuration.DefaultMessageFormat);
            if (ImGui.CollapsingHeader("Advanced"))
            {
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
            }
            ImGui.EndTabItem();
        }

        if (ImGui.BeginTabItem("Sending"))
        {
            ImGui.EndTabItem();
        }

        if (ImGui.BeginTabItem("Parsing"))
        {
            var boxedLetter = (char c) => (char)(SeIconChar.BoxedLetterA + (c - 'a'));

            ImGui.Text("Custom patterns for parsing hunt type, separated by commas.");
            ImGui.Text("Patterns are case insensitive and match FFXIV boxed letters as well.");
            ImGui.Text($"Default patterns match any variation of lowercase, Uppercase, or {boxedLetter('b')}oxed text of the full string.");
            ImGui.Text($"For example, to match {boxedLetter('b')}oA{boxedLetter('t')} for a hunt train, enter \"boat\" without quotes next to Fate.");
            ImGui.Spacing();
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
                input = String.Join(", ", configuration.CustomTypeStringRegexes.GetValueOrDefault("Train", []));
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
                input = String.Join(", ", configuration.CustomTypeStringRegexes.GetValueOrDefault("Fate", ["boat"]));
                if (ImGui.InputText("##fatestringregexes", ref input))
                {
                    shouldSave = true;
                    configuration.CustomTypeStringRegexes["Fate"] = input.Split(",").Select(s => s.Trim()).Where(s => !s.IsNullOrEmpty()).ToList();
                }
            }

            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();

            ImGui.EndTabItem();
        }

            ImGui.EndTabBar();

        if (shouldSave)
        {
            configuration.Save();
        }
    }
}
