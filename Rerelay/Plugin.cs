using Dalamud.Game.Command;
using Dalamud.IoC;
using Dalamud.Plugin;
using System.IO;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;
using Rerelay.Windows;
using Dalamud.Game.Chat;
using Dalamud.Game.Text.SeStringHandling;
using System.Numerics;
using System.Collections.Generic;
using System.Linq;

namespace Rerelay;

public sealed class Plugin : IDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ITextureProvider TextureProvider { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IClientState ClientState { get; private set; } = null!;
    [PluginService] internal static IChatGui ChatGui { get; private set; } = null!;
    [PluginService] internal static IPlayerState PlayerState { get; private set; } = null!;
    [PluginService] internal static IDataManager DataManager { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;
    [PluginService] internal static IGameGui GameGui { get; private set; } = null!;

    private const string CommandName = "/rere";

    public Configuration Configuration { get; init; }

    public readonly WindowSystem WindowSystem = new("Rerelay");
    private MainWindow MainWindow { get; init; }
    internal RelayHistory relayHistory { get; init; }

    public Plugin()
    {
        Configuration = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

        MainWindow = new MainWindow(this);
        relayHistory = new RelayHistory(Configuration);

        WindowSystem.AddWindow(MainWindow);

        CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Open Re-Relay."
        });

        ClientState.Login += OnLogin;
        ChatGui.ChatMessage += OnChatMessage;

        // Tell the UI system that we want our windows to be drawn through the window system
        PluginInterface.UiBuilder.Draw += WindowSystem.Draw;

        // Adds another button doing the same but for the main ui of the plugin
        PluginInterface.UiBuilder.OpenMainUi += ToggleMainUi;

        // This adds a button to the plugin installer entry of this plugin which allows
        // toggling the display status of the configuration ui
        // Silence the validation alert about needing a settings button/window.
        PluginInterface.UiBuilder.OpenConfigUi += ToggleMainUi;
    }

    private void OnLogin()
    {
        var regionId = PlayerState.CurrentWorld.Value.DataCenter.Value.Region.RowId;
        switch (regionId)
        {
            case 1:
                {
                    relayHistory.SetCurrentRegion(Constants.JPWorldRegexes);
                    MainWindow.SetCurrentRegion(Constants.JPWorldRegexes);
                    break;
                }
            case 2:
                {
                    relayHistory.SetCurrentRegion(Constants.NAWorldRegexes);
                    MainWindow.SetCurrentRegion(Constants.NAWorldRegexes);
                    break;
                }
            case 3:
                {
                    relayHistory.SetCurrentRegion(Constants.EUWorldRegexes);
                    MainWindow.SetCurrentRegion(Constants.EUWorldRegexes);
                    break;
                }
            case 4:
                {
                    relayHistory.SetCurrentRegion(Constants.OEWorldRegexes);
                    MainWindow.SetCurrentRegion(Constants.OEWorldRegexes);
                    break;
                }
            default:
                Log.Warning($"Unknown region id {regionId}"); return;

        }
        Log.Information($"Setting region to {regionId}");
    }

    private void OnChatMessage(IHandleableChatMessage message)
    {
        relayHistory.ParseMessageForRelay(message.Message);
    }

    public void Dispose()
    {
        PluginInterface.UiBuilder.Draw -= WindowSystem.Draw;
        PluginInterface.UiBuilder.OpenMainUi -= ToggleMainUi;
        PluginInterface.UiBuilder.OpenConfigUi -= ToggleMainUi;

        ClientState.Login -= OnLogin;
        ChatGui.ChatMessage -= OnChatMessage;

        CommandManager.RemoveHandler(CommandName);

        WindowSystem.RemoveAllWindows();

        MainWindow.Dispose();
    }

    private void OnCommand(string command, string args)
    {
        ToggleMainUi();
    }

    public void ToggleMainUi() => MainWindow.Toggle();
}
