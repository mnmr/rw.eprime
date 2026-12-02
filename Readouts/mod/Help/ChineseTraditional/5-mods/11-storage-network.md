---
title: Storage Network
icon: verdict-blue.png
---
<!-- l10n:verdict -->
| **結論** | ![完全相容](verdict-blue.png|16) 完全相容(專門支援) |
| **依據** | 原始碼分析、遊戲內自動化測試 |
| **檢查日期** | 2026-11-29 |
| **版本** | Readouts 1.5.11、Storage Network [Workshop 3846227962](https://steamcommunity.com/sharedfiles/filedetails/?id=3846227962)、檔案 2026-11-29 |

<!-- l10n:summary -->
儲存網路中的物品會計為已儲存的庫存。

<!-- l10n:counts -->
每個計數器都包含網路儲存單元中的物品,與你的儲存區和置物架一併計算。在欄位提示中,這些物品屬於已儲存的數量。

<!-- l10n:uncounted -->
武器、衣物等遊戲本身資源列不計算的物品,放在網路中時同樣會計入。

<!-- l10n:strata -->
搭配 Strata 時,其他層級上的網路與其他儲存空間一樣,依 Strata 的合併資源設定計算。

<!-- l10n:limits -->
Readouts 透過 Storage Network 本身的程式碼讀取網路的儲存單元。若 Storage Network 更新後更動了它,Readouts 會記錄一則警告,並在 Readouts 更新之前不將網路中的物品計入計數器。
