using System.Collections.Generic;
using HKMP.Game.Server;
using HKMP.Game.Settings;
using HKMP.UI.Component;
using HKMP.UI.Resources;
using UnityEngine;

namespace HKMP.UI {
    public class ServerSettingsUI {
        private readonly Game.Settings.GameSettings _gameSettings;
        private readonly ModSettings _modSettings;
        private readonly ServerManager _serverManager;
        
        private readonly GameObject _settingsUiObject;
        private readonly GameObject _connectUiObject;

        private SettingsEntry[] _settingsEntries;

        private int _currentPage = 1;

        public ServerSettingsUI(
            Game.Settings.GameSettings gameSettings, 
            ModSettings modSettings, 
            ServerManager serverManager, 
            GameObject settingsUiObject, 
            GameObject connectUiObject
        ) {
            _gameSettings = gameSettings;
            _modSettings = modSettings;
            _serverManager = serverManager;
            _settingsUiObject = settingsUiObject;
            _connectUiObject = connectUiObject;
            
            CreateSettings();
            CreateSettingsUI();
        }

        private void CreateSettingsUI() {
            _settingsUiObject.SetActive(false);

            const float pageYLimit = 250;
            
            var x = Screen.width - 210.0f;
            var y = pageYLimit;

            const int boolMargin = 75;
            const int doubleBoolMargin = 100;
            const int intMargin = 100;
            const int doubleIntMargin = 125;

            var settingsUIEntries = new List<SettingsUIEntry>();
            var pages = new Dictionary<int, GameObject>();

            var currentPage = 0;
            GameObject currentPageObject = null;

            foreach (var settingsEntry in _settingsEntries) {
                if (y <= pageYLimit) {
                    currentPage++;
                    currentPageObject = new GameObject($"Settings Page {currentPage}");
                    currentPageObject.SetActive(currentPage == 1);
                    currentPageObject.transform.SetParent(_settingsUiObject.transform);
                    
                    pages.Add(currentPage, currentPageObject);

                    y = Screen.height - 75.0f;
                }
                
                var nameChars = settingsEntry.Name.ToCharArray();
                var font = FontManager.UIFontRegular;

                var nameWidth = 0;
                foreach (var nameChar in nameChars) {
                    font.GetCharacterInfo(nameChar, out var characterInfo, 18);
                    nameWidth += characterInfo.advance;
                }

                var doubleLine = nameWidth >= SettingsUIEntry.TextWidth;

                settingsUIEntries.Add(new SettingsUIEntry(
                    currentPageObject,
                    new Vector2(x, y),
                    settingsEntry.Name,
                    settingsEntry.Type,
                    settingsEntry.DefaultValue,
                    settingsEntry.InitialValue,
                    settingsEntry.ApplySetting,
                    doubleLine
                ));

                if (doubleLine) {
                    y -= settingsEntry.Type == typeof(bool) ? doubleBoolMargin : doubleIntMargin;
                } else {
                    y -= settingsEntry.Type == typeof(bool) ? boolMargin : intMargin;
                }
            }

            y = pageYLimit - 80;

            var nextPageButton = new ButtonComponent(
                _settingsUiObject,
                new Vector2(x, y),
                "下一页"
            );
            nextPageButton.SetOnPress(() => {
                // Disable old current page
                pages[_currentPage].SetActive(false);
                
                // Increment page if we can
                if (_currentPage < pages.Count) {
                    _currentPage++;
                }

                // Enable new current page
                pages[_currentPage].SetActive(true);
            });

            y -= 40;
            
            var previousPageButton = new ButtonComponent(
                _settingsUiObject,
                new Vector2(x, y),
                "上一页"
            );
            previousPageButton.SetOnPress(() => {
                // Disable old current page
                pages[_currentPage].SetActive(false);
                
                // Decrement page if we can
                if (_currentPage > 1) {
                    _currentPage--;
                }

                // Enable new current page
                pages[_currentPage].SetActive(true);
            });

            y -= 40;

            var saveSettingsButton = new ButtonComponent(
                _settingsUiObject,
                new Vector2(x, y),
                "保存设置"
            );
            saveSettingsButton.SetOnPress(() => {
                // TODO: check if there are actually changes, otherwise this button will
                // bombard clients with packets
                foreach (var settingsUIEntry in settingsUIEntries) {
                    settingsUIEntry.ApplySetting();
                }

                _modSettings.GameSettings = _gameSettings;

                _serverManager.OnUpdateGameSettings();
            });

            y -= 40;

            new ButtonComponent(
                _settingsUiObject,
                new Vector2(x, y),
                "返回"
            ).SetOnPress(() => {
                _settingsUiObject.SetActive(false);
                _connectUiObject.SetActive(true);
            });
        }

        private void CreateSettings() {
            _settingsEntries = new[] {
                new SettingsEntry(
                    "启用 PvP",
                    typeof(bool),
                    false,
                    _gameSettings.IsPvpEnabled, 
                    o => _gameSettings.IsPvpEnabled = (bool) o
                ),
                new SettingsEntry(
                    "启用接触伤害",
                    typeof(bool), 
                    true,
                    _gameSettings.IsBodyDamageEnabled, 
                    o => _gameSettings.IsBodyDamageEnabled = (bool) o
                ),
                new SettingsEntry(
                    "始终显示地图位置",
                    typeof(bool), 
                    false,
                    _gameSettings.AlwaysShowMapIcons, 
                    o => _gameSettings.AlwaysShowMapIcons = (bool) o
                ),
                new SettingsEntry(
                    "仅装备任性的指南针时共享位置",
                    typeof(bool), 
                    true,
                    _gameSettings.OnlyBroadcastMapIconWithWaywardCompass, 
                    o => _gameSettings.OnlyBroadcastMapIconWithWaywardCompass = (bool) o
                ),
                new SettingsEntry(
                    "显示玩家头顶名称",
                    typeof(bool),
                    true,
                    _gameSettings.DisplayNames,
                    o => _gameSettings.DisplayNames = (bool) o
                ),
                new SettingsEntry(
                    "启用队伍",
                    typeof(bool),
                    false,
                    _gameSettings.TeamsEnabled,
                    o => _gameSettings.TeamsEnabled = (bool) o
                ),
                new SettingsEntry(
                    "允许玩家皮肤",
                    typeof(bool),
                    true,
                    _gameSettings.AllowSkins,
                    o => _gameSettings.AllowSkins = (bool) o
                ),
                new SettingsEntry(
                    "骨钉伤害",
                    typeof(byte),
                    1,
                    _gameSettings.NailDamage,
                    o => _gameSettings.NailDamage = (byte) o
                ),
                new SettingsEntry(
                    "飞虫挽歌剑气伤害",
                    typeof(byte),
                    1,
                    _gameSettings.GrubberflyElegyDamage,
                    o => _gameSettings.GrubberflyElegyDamage = (byte) o
                ),
                new SettingsEntry(
                    "复仇之魂伤害",
                    typeof(byte),
                    1,
                    _gameSettings.VengefulSpiritDamage,
                    o => _gameSettings.VengefulSpiritDamage = (byte) o
                ),
                new SettingsEntry(
                    "暗影之魂伤害",
                    typeof(byte),
                    2,
                    _gameSettings.ShadeSoulDamage,
                    o => _gameSettings.ShadeSoulDamage = (byte) o
                ),
                new SettingsEntry(
                    "荒芜俯冲伤害",
                    typeof(byte),
                    1,
                    _gameSettings.DesolateDiveDamage,
                    o => _gameSettings.DesolateDiveDamage = (byte) o
                ),
                new SettingsEntry(
                    "黑暗降临伤害",
                    typeof(byte),
                    2,
                    _gameSettings.DescendingDarkDamage,
                    o => _gameSettings.DescendingDarkDamage = (byte) o
                ),
                new SettingsEntry(
                    "嚎叫幽灵伤害",
                    typeof(byte),
                    1,
                    _gameSettings.HowlingWraithDamage,
                    o => _gameSettings.HowlingWraithDamage = (byte) o
                ),
                new SettingsEntry(
                    "深渊尖啸伤害",
                    typeof(byte),
                    2,
                    _gameSettings.AbyssShriekDamage,
                    o => _gameSettings.AbyssShriekDamage = (byte) o
                ),
                new SettingsEntry(
                    "蓄力斩伤害",
                    typeof(byte),
                    2,
                    _gameSettings.GreatSlashDamage,
                    o => _gameSettings.GreatSlashDamage = (byte) o
                ),
                new SettingsEntry(
                    "冲刺斩伤害",
                    typeof(byte),
                    2,
                    _gameSettings.DashSlashDamage,
                    o => _gameSettings.DashSlashDamage = (byte) o
                ),
                new SettingsEntry(
                    "旋风斩伤害",
                    typeof(byte),
                    1,
                    _gameSettings.CycloneSlashDamage,
                    o => _gameSettings.CycloneSlashDamage = (byte) o
                ),
                new SettingsEntry(
                    "蘑菇孢子云伤害",
                    typeof(byte),
                    1,
                    _gameSettings.SporeShroomDamage,
                    o => _gameSettings.SporeShroomDamage = (byte) o
                ),
                new SettingsEntry(
                    "粪孢子云伤害",
                    typeof(byte),
                    1,
                    _gameSettings.SporeDungShroomDamage,
                    o => _gameSettings.SporeDungShroomDamage = (byte) o
                ),
                new SettingsEntry(
                    "荆棘之痛伤害",
                    typeof(byte),
                    1,
                    _gameSettings.ThornOfAgonyDamage,
                    o => _gameSettings.ThornOfAgonyDamage = (byte) o
                ),
            };
        }
    }
}
