using HKMP.Animation;
using HKMP.Game.Client;
using HKMP.Game.Server;
using HKMP.Game.Settings;
using HKMP.Networking;
using HKMP.Networking.Packet;
using HKMP.UI.Resources;
using HKMP.Util;

namespace HKMP.Game {
    using System;
    using System.Globalization;

    /**
     * Instantiates all necessary classes to start multiplayer activities
     */
    public class GameManager {
        public GameManager(ModSettings modSettings) {
            ThreadUtil.Instantiate();
            
            FontManager.LoadFonts();
            TextureManager.LoadTextures();

            var packetManager = new PacketManager();

            var networkManager = new NetworkManager(packetManager);

            var clientGameSettings = new Settings.GameSettings();
            var serverGameSettings = modSettings.GameSettings ?? new Settings.GameSettings();

            var playerManager = new PlayerManager(packetManager, clientGameSettings);

            var animationManager =
                new AnimationManager(networkManager, playerManager, packetManager, clientGameSettings);

            var mapManager = new MapManager(networkManager, clientGameSettings);

            var clientManager = new ClientManager(
                networkManager,
                playerManager,
                animationManager,
                mapManager,
                clientGameSettings,
                packetManager
            );
            
            var serverManager = new ServerManager(networkManager, serverGameSettings, packetManager);

            new UI.UIManager(
                serverManager, 
                clientManager, 
                clientGameSettings,
                serverGameSettings, 
                modSettings,
                networkManager.GetNetClient()
            );

            InitializeAutomation(
                serverManager,
                clientManager,
                serverGameSettings
            );
        }

        /**
         * Optional environment-driven automation intended for repeatable two-instance smoke tests.
         * It is inert unless one of the HKMP_LEGACY_AUTO* variables is explicitly set.
         */
        private static void InitializeAutomation(
            ServerManager serverManager,
            ClientManager clientManager,
            Settings.GameSettings serverGameSettings
        ) {
            var autoLoadSlot = Environment.GetEnvironmentVariable("HKMP_LEGACY_AUTOLOAD_SLOT");
            var autoHostPort = Environment.GetEnvironmentVariable("HKMP_LEGACY_AUTOHOST_PORT");
            var autoJoin = Environment.GetEnvironmentVariable("HKMP_LEGACY_AUTOJOIN");
            var autoPvp = Environment.GetEnvironmentVariable("HKMP_LEGACY_AUTOPVP");

            if (autoLoadSlot == null && autoHostPort == null && autoJoin == null && autoPvp == null) {
                return;
            }

            Logger.Info(
                typeof(GameManager),
                "Legacy smoke test: command line = " + string.Join(" | ", Environment.GetCommandLineArgs())
            );

            if (autoPvp == "1") {
                serverGameSettings.IsPvpEnabled = true;
                serverGameSettings.IsBodyDamageEnabled = true;
            }

            if (int.TryParse(autoHostPort, NumberStyles.Integer, CultureInfo.InvariantCulture,
                    out var hostPort)) {
                serverManager.Start(hostPort);
                Logger.Info(typeof(GameManager), $"Legacy smoke test: auto-hosting on port {hostPort}");
            }

            var loadRequested = int.TryParse(autoLoadSlot, NumberStyles.Integer, CultureInfo.InvariantCulture,
                out var loadSlot);
            var joinRequested = !string.IsNullOrEmpty(autoJoin);
            if (!loadRequested && !joinRequested) {
                return;
            }

            var didLoad = false;
            var didJoin = false;
            var startedAt = DateTime.UtcNow;

            MonoBehaviourUtil.Instance.OnUpdateEvent += () => {
                if (didJoin || global::HeroController.instance == null || !joinRequested) {
                    return;
                }

                // Wait until the save-load transition has actually entered gameplay.
                if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Menu_Title") {
                    return;
                }

                var parts = autoJoin.Split(new[] { '|' }, 3);
                if (parts.Length == 3 && int.TryParse(parts[1], NumberStyles.Integer,
                        CultureInfo.InvariantCulture, out var joinPort)) {
                    didJoin = true;
                    Logger.Info(typeof(GameManager), $"Legacy smoke test: auto-joining {parts[0]}:{joinPort}");
                    clientManager.Connect(parts[0], joinPort, parts[2]);
                }
            };

            MonoBehaviourUtil.Instance.OnUpdateEvent += () => {
                if (didLoad || !loadRequested) {
                    return;
                }

                if ((DateTime.UtcNow - startedAt).TotalSeconds < 2
                    || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Menu_Title") {
                    return;
                }

                didLoad = true;
                Logger.Info(typeof(GameManager), $"Legacy smoke test: auto-loading save slot {loadSlot}");
                global::GameManager.instance.LoadGameFromUI(loadSlot);
            };
        }
    }
}
