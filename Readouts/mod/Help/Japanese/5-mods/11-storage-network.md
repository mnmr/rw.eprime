---
title: Storage Network
icon: verdict-blue.png
---
<!-- l10n:verdict -->
| **判定** | ![完全互換](verdict-blue.png|16) 完全互換(専用対応) |
| **根拠** | ソース解析、ゲーム内自動テスト |
| **確認日** | 2026-11-29 |
| **バージョン** | Readouts 1.5.11、Storage Network [Workshop 3846227962](https://steamcommunity.com/sharedfiles/filedetails/?id=3846227962)、files 2026-11-29 |

<!-- l10n:summary -->
ストレージネットワーク内のアイテムは、保管中の在庫として数えられます。

<!-- l10n:counts -->
すべてのカウンターには、備蓄ゾーンや棚に加えて、ネットワークのストレージユニットに入っているものが含まれます。スロットのツールチップでは、これらのアイテムは保管数に含まれます。

<!-- l10n:uncounted -->
武器や衣服など、ゲーム標準の資源表示が数えないアイテムも、ネットワーク内にあれば数えられます。

<!-- l10n:strata -->
Strata を併用している場合、他のレベルにあるネットワークも、ほかの保管場所と同じく Strata の「資源を統合」設定に従います。

<!-- l10n:limits -->
Readouts はネットワークのストレージユニットを、そのMod自身のコードを通じて読み取ります。Storage Network のアップデートでこれが変わった場合、Readouts は警告を1回ログに記録し、対応するまでネットワークの中身をカウンターに含めません。
