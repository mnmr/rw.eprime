---
title: Storage Network
icon: verdict-blue.png
---
<!-- l10n:verdict -->
| **结论** | ![完全兼容](verdict-blue.png|16) 完全兼容(定制支持) |
| **依据** | 源码分析、游戏内自动化测试 |
| **检查日期** | 2026-11-29 |
| **版本** | Readouts 1.5.11,Storage Network [Workshop 3846227962](https://steamcommunity.com/sharedfiles/filedetails/?id=3846227962),文件日期 2026-11-29 |

<!-- l10n:summary -->
存储网络中的物品计为已存放的库存。

<!-- l10n:counts -->
每个计数器都包含网络存储单元中的物品,与你的储存区和货架一并统计。在资源格提示中,这些物品属于已存放数量。

<!-- l10n:uncounted -->
武器、衣物等游戏自带资源栏不统计的物品,放在网络中时同样会被计入。

<!-- l10n:strata -->
搭配 Strata 时,其他层级上的网络与其他存储一样,遵循 Strata 的合并资源设置。

<!-- l10n:limits -->
Readouts 通过 Storage Network 自身的代码读取网络的存储单元。如果 Storage Network 更新后改变了它,Readouts 会记录一条警告,并在其更新之前不把网络中的物品计入计数器。
