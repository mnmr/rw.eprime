---
title: Prison Expanded
icon: verdict-yellow.png
---
<!-- l10n:verdict -->
| **结论** | ![部分兼容](verdict-yellow.png|16) 部分兼容 |
| **依据** | 源码分析 |
| **检查日期** | 2026-11-23 |
| **版本** | WorkRoles 1.9.1、Prison Expanded 1.3.4、[Workshop 3827258534](https://steamcommunity.com/sharedfiles/filedetails/?id=3827258534) |

<!-- l10n:summary -->
两个模组可以并行运行。殖民者保留其角色，囚犯则继续通过 Prison Expanded 的“Prison”标签页工作。

<!-- l10n:prisoners -->
囚犯无法担任角色。Prison Expanded 通过自己的系统为囚犯安排工作，该系统不使用角色生成的工作优先级。请在“Prison”标签页中设置囚犯工作，可按安保等级或按囚犯分别设置。

<!-- l10n:why -->
角色安排的是具体的单项工作。Prison Expanded 则按工作类型为囚犯设置 1 到 4 的优先级，每个工作类型中只允许其中部分工作，并将囚犯限制在其安保等级允许进入的监狱区域内。角色无法设置这些限制，因此 WorkRoles 将囚犯的工作交由 Prison Expanded 处理。

<!-- l10n:colonists -->
对于殖民者，Prison Expanded 的采石工作属于采矿工作，其狱警工作属于狱警工作。它们会像其他
[其他模组的工作](topic:modded-jobs)一样加入你的角色。

<!-- l10n:staff -->
当 Prison Expanded 自动检测监狱人员时，角色包含狱警工作的殖民者会被视为狱警，角色包含医疗工作的殖民者会被视为医护人员。

<!-- l10n:mechs -->
开启机器人与机械体支持后，处于 Prison Expanded“prison guard”工作模式的机械体会被视为正在工作，因此工作机械体会继续执行其角色所安排的工作。

