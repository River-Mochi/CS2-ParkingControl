// <copyright file="LocaleZH_HANT.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// Purpose: Traditional Chinese text for Parking Control's Options UI.

namespace ParkingControl
{
    using System.Collections.Generic;
    using Colossal;

    /// <summary>
    /// Traditional Chinese localization entries for <see cref="PCSettings"/>.
    /// </summary>
    public sealed class LocaleZH_HANT : IDictionarySource
    {
        private readonly PCSettings m_Settings;

        /// <summary>
        /// Initializes a new instance of the <see cref="LocaleZH_HANT"/> class.
        /// </summary>
        /// <param name="settings">Options settings whose localization IDs are used.</param>
        public LocaleZH_HANT(PCSettings settings)
        {
            m_Settings = settings;
        }

        /// <inheritdoc/>
        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                // Options tabs and groups.
                { m_Settings.GetSettingsLocaleID(), Mod.ModName },
                { m_Settings.GetOptionTabLocaleID(PCSettings.kActionsTab), "操作" },
                { m_Settings.GetOptionTabLocaleID(PCSettings.kAboutTab), "關於" },
                { m_Settings.GetOptionGroupLocaleID(PCSettings.kStreetParkingGroup), "路邊停車" },
                { m_Settings.GetOptionGroupLocaleID(PCSettings.kRoadSizeGroup), "依道路規模套用至全城" },
                { m_Settings.GetOptionGroupLocaleID(PCSettings.kStatusGroup), "私人車輛狀態" },
                { m_Settings.GetOptionGroupLocaleID(PCSettings.kAboutInfoGroup), "模組資訊" },
                { m_Settings.GetOptionGroupLocaleID(PCSettings.kAboutLinksGroup), "連結" },
                { m_Settings.GetOptionGroupLocaleID(PCSettings.kAboutDebugGroup), "診斷" },

                // Street-parking controls.
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.Scope)), "禁止路邊停車" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.Scope)),
                    "選擇：\n" +
                    "推薦：<1. 按行政區> - 在遊戲中顯示行政區政策 **[路邊停車禁令]**。\n" +
                    "<2. 僅手動> - 全城/行政區禁停全部關閉。無論選哪個模式，手動 [禁止停車] 道路按鈕仍可使用。\n" +
                    "<3. 全城> - 禁止全城道路停車。帶劃線斜列或垂直停車位的道路除外。\n" +
                    "- 符合條件的車道會被停用，以阻止新的路邊停車。\n" +
                    "- 禁停後，已停放車輛會逐步移走；禁停範圍越大，所需時間越長。\n" +
                    "- 收費停車場和一般建築停車位仍可使用。\n" +
                    "**有些道路本來就不允許路邊停車，例如高速公路、小型雙向巷道和三車道非對稱道路。**"
                },
                { m_Settings.GetEnumValueLocaleID(PCSettings.ParkingScope.ByDistrict), "1. 按行政區" },
                { m_Settings.GetEnumValueLocaleID(PCSettings.ParkingScope.Off), "2. 僅手動" },
                { m_Settings.GetEnumValueLocaleID(PCSettings.ParkingScope.WholeCity), "3. 全城" },
                // Citywide road-size bans.
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.BanFourLaneRoads)), "禁止四車道道路停車" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.BanFourLaneRoads)),
                    "禁止全城大多數<四車道道路>的路邊停車。\n" +
                    "- 例外：帶劃線停車位的道路，例如斜列式或垂直式停車道路，不受影響。\n" +
                    "- 也適用於 Road Builder (RB) 的自訂道路，只要有 4 條行車道。\n" +
                    "- 會與上方下拉選項及手動<禁止停車>道路疊加，不會取消其他禁令。\n" +
                    "**本來就沒有路邊停車的道路（例如高速公路）不受影響。**"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.BanSixLaneRoads)), "禁止六車道道路停車" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.BanSixLaneRoads)),
                    "禁止全城大多數<六車道道路>的路邊停車。\n" +
                    "- 例外：帶劃線停車位的道路，例如斜列式或垂直式停車道路，不受影響。\n" +
                    "- 也適用於 Road Builder (RB) 的自訂道路，只要有 6 條行車道。\n" +
                    "- 會與上方下拉選項及手動<禁止停車>道路疊加，不會取消其他禁令。\n" +
                    "**本來就沒有路邊停車的道路（例如高速公路）不受影響。**"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.ShowInstructions)), "顯示說明" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.ShowInstructions)),
                    "顯示<按行政區>模式的使用方法。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.ShowStatus)), "顯示狀態" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.ShowStatus)),
                    "<在下方顯示目前停車統計。>\n" +
                    "僅在開啟「選項」選單時收集狀態；\n" +
                    "正常遊玩期間不會在背景掃描。"
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.DistrictInstructions)),
                    "<行政區模式>\n" +
                    "1. 在上方選擇<按行政區>。\n" +
                    "2. 建立/選擇一個行政區。\n" +
                    "3. 開啟<政策>並啟用**路邊停車禁令 [✓]**。\n" +
                    "4. 禁停和停車費可以同時啟用。仍停在那裡或禁停後仍能停車的車輛都會被收費。\n" +
                    "禁停行政區之外的道路仍保留一般路邊停車。"
                },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.DistrictInstructions)), string.Empty },

                // In-city Roads Services tool.
                { $"Assets.NAME[{ManualNoParkingToolSystem.kToolId}]", "禁止停車" },
                { $"Assets.DESCRIPTION[{ManualNoParkingToolSystem.kToolId}]", "手動新增或取消路邊停車禁令。\n\n滑鼠右鍵僅取消手動禁令，地區和全市停車禁令仍然有效。\n\n拖曳滑鼠可同時修改多個路側。" },

                // In-city district policy.
                { $"Policy.TITLE[{ParkingPolicySystem.kPrefabName}]", "路邊停車禁令" },
                { $"Policy.DESCRIPTION[{ParkingPolicySystem.kPrefabName}]",
                    "禁止汽車和摩托車在此行政區路邊停車。\n" +
                    "- 已停放車輛會逐步移走；禁停範圍越大，所需時間越長。"
                },

                // Native mouse action hints for the No Parking road tool.
                { $"Common.ACTION[{ManualNoParkingTooltipSystem.kUpgradeHintId}]", "新增" },
                { $"Common.ACTION[{ManualNoParkingTooltipSystem.kDowngradeHintId}]", "移除" },

                // Live Options status rows, in display order.
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.EnforcementStatus)), "路邊停車" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.EnforcementStatus)),
                    "僅顯示所選<全城>或<按行政區>禁停範圍。手動禁停道路分開顯示。\n" +
                    "全城四車道與六車道道路的禁令也會計入此處。\n" +
                    "<僅手動> = 全城/行政區禁停已關閉；手動<禁止停車>道路仍生效。\n" +
                    "<已停放> = 仍停在所選範圍道路上的車輛。\n" +
                    "<已停用> = 已停用的路緣車道區段 / 目標區段。\n" +
                    "<行政區> = 啟用禁停的行政區 / 行政區總數。\n" +
                    "<檢查> = 部分目標區段尚未與所選禁停狀態一致。\n" +
                    "<---------------------->\n" +
                    "**如果更改或重建道路後出現[檢查]，讓城市運行一會兒，再重新開啟 選項 > 狀態。如果仍存在，請使用 關於 > 診斷 > 寫入報告。**"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.ManualStatus)), "手動禁止停車" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.ManualStatus)),
                    "僅顯示用手動<禁止停車>工具設定的道路。\n" +
                    "<已停放> = 仍停在這些手動禁停道路上的車輛。\n" +
                    "<已停用> = 已停用的路緣車道區段 / 手動目標區段。\n" +
                    "手動禁停可能與全城或行政區禁停重疊，請勿將此列加入<路邊停車>總數。\n" +
                    "**如果城市運行一會兒後仍出現[檢查]，請使用 關於 > 診斷 > 寫入報告，並在求助時提交該報告。**"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.ShareStatus)), "停車使用" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.ShareStatus)),
                    "顯示<全城>停車使用情況，不隨「全城 / 按行政區」禁停範圍變化。\n" +
                    "<公共> = 公共停車設施已占用 / 總車位。\n" +
                    "使用與 CS2 道路停車資訊面板相同的停車設施資料。\n" +
                    "<道路> = 停在道路上的車輛。全城禁停會保留劃線停車位，因此這些車輛仍會計入這裡。\n" +
                    "<建築> = 停在建築或車庫內的汽車。\n" +
                    "<總計> = 城內已知停放車輛總數（公共 + 道路 + 建築）。\n" +
                    "**外部連接和未知暫存車輛不計入總數。**"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.SupplyStatus)), "停車評級" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.SupplyStatus)),
                    "顯示<全城停車場>的擁擠程度。\n" +
                    "<已停> = 已用車位 / 總車位，與遊戲自帶的停車資訊視圖數字一致。\n" +
                    "百分比為其中仍空置的比例。\n" +
                    "<POOR> = 空餘低於 15%。\n" +
                    "<OK> = 空餘 15% 至低於 30%。\n" +
                    "<GOOD> = 空餘 30% 或以上。\n" +
                    "**這些是停在停車場的車輛，不包含路邊停車。**"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.VehicleStatus)), "車輛位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.VehicleStatus)),
                    "此列顯示全城資料，不只包含禁停行政區。\n" +
                    "<道路> = 停在公共道路上。\n" +
                    "<可見> = 可在露天停車場或建築室外停車位中看到並點選的車輛。\n" +
                    "<室內> = 位於建築或車庫內。\n" +
                    "<OC> = 城市邊界的外部連接車輛儲存；部分進入城市的家庭車輛從那裡開始（暫存區）。\n" +
                    "未分配停車車道的車輛不會顯示在這裡，只會出現在日誌報告中（關於分頁）。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.UpdatedStatus)), "已更新" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.UpdatedStatus)), "這些全城狀態值上次重新整理的時間。" },

                // About tab.
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.NameText)), "模組名稱" },
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.VersionText)), "版本" },
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.OpenParadox)), "Paradox Mods 連結" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.OpenParadox)), "開啟作者的 Paradox Mods 頁面。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.ReportToLog)), "寫入報告" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.ReportToLog)),
                    "將路邊停車和相關詳細資訊寫入 \n" +
                    "<Logs/ParkingControl.log>。\n" +
                    "如需進一步查看，可稍後在同一已載入城市中再寫入第 2 份報告。\n" +
                    "- 比較不同類別中最多 20 個範例 Entity ID。\n" +
                    "- 顯示每個範例是仍停留、開始行駛、停到別處還是消失。\n" +
                    "- 需要 Scene Explorer 才能在城市中追蹤 Entity ID。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.OpenLog)), "開啟日誌" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.OpenLog)), "開啟 <Logs/ParkingControl.log>；如果檔案尚不存在，則開啟 Logs 資料夾。" },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.VerboseLog)), "詳細日誌" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.VerboseLog)),
                    "自動 DEBUG 詳細資訊。\n" +
                    "不適合正常遊玩；不除錯時請關閉。\n" +
                    "關閉時仍可使用「寫入報告」。"
                },

                // Dynamic values used by the live status rows.
                { ParkingStatusLocale.kLoadCity, "尚未載入城市。" },
                { ParkingStatusLocale.kCollecting, "正在收集停車狀態..." },
                { ParkingStatusLocale.kUnavailable, "停車狀態無法使用。" },
                { ParkingStatusLocale.kCollectionFailed, "無法收集停車狀態；請查看 ParkingControl.log。" },
                { ParkingStatusLocale.kCompactEnforcementFormat, "{0} 已停放 | {1}/{2} 已停用{3}" },
                { ParkingStatusLocale.kManualEnforcementFormat, "{0} 已停放 | {1}/{2} 車道已停用{3}" },
                { ParkingStatusLocale.kDistrictEnforcementFormat, "{0} 已停放 | {1}/{2} 已停用 | {3}/{4} 行政區{5}" },
                { ParkingStatusLocale.kVehicleFormat, "{0} 道路 | {1} 可見 | {2} 室內 | {3} OC" },
                { ParkingStatusLocale.kSupplyFormat, "{0} = {1} | 已停 {2}/{3}" },
                { ParkingStatusLocale.kShareFormat, "{0} 公共 | {2} 道路 | {1} 建築 | {3} 總計" },
                { ParkingStatusLocale.kStatusOk, "正常" },
                { ParkingStatusLocale.kStatusOff, "僅手動 = 全城/行政區禁停關閉 | 手動道路仍生效" },
                { ParkingStatusLocale.kManualNone, "未設定" },
                { ParkingStatusLocale.kStatusCheck, "檢查" },
                { ParkingStatusLocale.kRatingPoor, "差" },
                { ParkingStatusLocale.kRatingGood, "良好" },
                { ParkingStatusLocale.kRatingNA, "N/A" },
            };
        }

        /// <inheritdoc/>
        public void Unload()
        {
        }
    }
}
