# 空洞骑士 1.4 联机版（Hollow Knight 1.4 Multiplayer）

[English](README.md) | **简体中文**

这是一个适用于 **空洞骑士 1.4.3.2 32 位 GOG 版本**的非官方联机与 PvP Mod，由 HKMP Legacy 1.4 移植项目继续维护，让继续使用旧版本的玩家也能体验合作和 PvP。

> 非官方社区项目，与 Team Cherry、GOG 或当前 HKMP 维护者没有关联，也未获其背书。

## 下载

[下载 Hollow Knight 1.4 Multiplayer v0.5.0-legacy.2](https://github.com/hwh02/Hollow-Knight-1.4-Multiplayer/releases/download/v0.5.0-legacy.2/Hollow-Knight-1.4-Multiplayer-v0.5.0-legacy.2.zip)

压缩包内包含 `HKMP.dll`、中英文 README、许可证说明和只读诊断脚本。

## 功能

- 同一房间内的在线玩家显示、移动和动作同步
- PvP，可分别调整骨钉、法术和护符伤害
- PvP 接触伤害和队伍功能
- 玩家皮肤、头顶名称和地图位置共享
- 玩家位置、动作、攻击与战斗特效同步
- 游戏内开服：一名玩家开服务器的同时也可以正常游玩
- 简体中文游戏内界面，使用游戏自带的 CJK 字体
- 更大的 UDP 确认窗口和更宽松的拥塞阈值，改善抖动较大的私人 VPN 连接体验

**当前状态：**实验性预发布版。`v0.5.0-legacy.2` 编译结果为 0 警告、0 错误。最终版本号更新前，同一功能集已通过本地双客户端冒烟测试，验证了房主/朋友连接、同场景生成角色、PvP 设置同步和中文界面字体加载。长时间游玩、实际 PvP 对战、跨网络稳定性和 Boss 同步仍需要更多测试。

**当前 Boss 限制：**HKMP 0.5.0 尚未同步普通敌人和 Boss 的生命值、阶段、受击与伤害，敌人状态仍由各自存档决定。如果你已经击败某个 Boss，目前不能加入或攻击朋友存档里仍然存活的同一个 Boss。通用合作打 Boss 功能还需要继续移植。

## 支持版本

- 空洞骑士 **1.4.3.2**
- **32 位 GOG 版本**
- Hollow Knight Modding API **1.4.3.2-60**

不支持其他 1.4.x 版本、64 位 1.5 系列以及《空洞骑士：丝之歌》。

## 安装

安装前先备份存档目录：

```text
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight
```

1. 下载 [Modding API 1.4.3.2-60](https://github.com/hk-modding/api/releases/tag/1.4.3.2-60) 的 Windows 发布包。
2. 把其中的 `hollow_knight_Data` 文件夹解压并合并到游戏目录，允许其替换 `hollow_knight_Data\Managed\Assembly-CSharp.dll`。
3. 打开上面的 Release 压缩包，把 `HKMP.dll` 复制到：

   ```text
   <游戏目录>\hollow_knight_Data\Managed\Mods\HKMP.dll
   ```

4. 启动游戏并进入一个存档。暂停后，在菜单右侧可以看到多人联机面板。

### 推荐启动参数

旧版 32 位游戏在部分现代系统上可能无法预留 1 GB 堆内存。如果 `output_log.txt` 中出现 `OutOfMemoryException` 后游戏退出，请添加游戏自带的参数：

```text
-noheap
```

例如把快捷方式的目标改为：

```text
"D:\Hollow Knight\GOG Games\Hollow Knight\hollow_knight.exe" -noheap
```

## 和朋友联机

两名玩家都必须安装 Modding API `1.4.3.2-60`，并使用**完全相同版本**的 `HKMP.dll`。

> **版本兼容提醒：**`v0.5.0-legacy.2` 将 UDP 确认头从 32 位扩展到 64 位，因此不能与 `v0.5.0-legacy.1` 或更早版本连接。双方必须同时更新到 `.2`，或者都停留在 `.1`。

### 1. 房主开房

1. 进入存档并暂停游戏。
2. 在 HKMP 面板的 **主机** 区域输入端口，例如 `22000`，点击 **启动服务器**。
3. 在 **加入游戏** 区域再次点击 **连接**，填写：

   - 地址：`127.0.0.1`
   - 端口：刚才的端口，例如 `22000`
   - 用户名：自己的昵称

   **启动服务器只负责开服。**房主必须再连接一次本机地址，自己才会作为玩家出现在房间里。

### 2. 另一台电脑加入

在 HKMP 面板的 **加入游戏** 区域填写房主的 IP、相同端口和用户名，然后点击 **连接**。

两台电脑连在同一个 Wi-Fi 时，可以先填写房主的局域网 IP 做快速测试。

## 不同 Wi-Fi 或异地联机

旧版 HKMP 协议会同时使用**同一端口的 TCP 和 UDP**。两台电脑不在同一局域网时，可以选择：

- **推荐：**两台电脑都安装 Tailscale 或 ZeroTier。房主仍然连接自己的 `127.0.0.1:22000`；朋友连接房主的虚拟局域网 IP 和端口 `22000`。
- **备选：**在房主的路由器上同时转发 TCP 和 UDP `22000` 端口，然后让朋友连接房主的公网 IP。

请只在私人 VPN 或可信局域网中使用。本 Mod 沿用 HKMP 0.5.0 的旧协议，没有加密，也没有账号认证，不要把端口直接暴露到公网。`.2` 的网络调优只是减少抖动链路上的不必要重传，不会增加加密，也不会把它变成可公开开服的传输协议。

## 开启 PvP

PvP 默认关闭。

1. 房主打开 HKMP 面板中的 **设置**。
2. 启用 **启用 PvP**。
3. 可选启用 **启用接触伤害**、队伍功能，并分别调整骨钉、法术、骨钉技和护符的伤害。
4. 保存设置；如果当前房间没有立即生效，可以重新点击 **启动服务器**。

正常合作打 Boss 时保持 PvP 关闭即可。

## 常见问题

**先运行只读诊断脚本**

启动打好补丁的游戏，进入存档并暂停，然后在源码目录运行：

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\diagnose.ps1
```

如果使用解压后的 Release 压缩包，`diagnose.ps1` 就在压缩包根目录：

```powershell
powershell -ExecutionPolicy Bypass -File .\diagnose.ps1
```

脚本会自动识别正在运行的游戏，检查 EXE、Modding API 修补版 `Assembly-CSharp.dll`、`Mods\HKMP.dll`、Mod 是否启用、右 Alt 绑定以及当前 `ModLog.txt`，不会修改任何文件。若要检查未运行的游戏，可传入 `-GameDir "D:\游戏目录"`。

**游戏里看不到 HKMP**

- 确认 `HKMP.dll` 直接放在 `hollow_knight_Data\Managed\Mods` 中。
- 确认游戏的 `Assembly-CSharp.dll` 已由 Modding API `1.4.3.2-60` 替换。
- 打开 `%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\ModLog.txt`，确认其中出现 `HKMP - MOD` 和 `Initializing`。

**游戏启动时直接关闭**

- 在 `output_log.txt` 中查找 `OutOfMemoryException`，然后使用 `-noheap` 参数启动。
**连接失败**

- 房主必须先点击 **启动服务器**，并确保同一端口同时开放 TCP 和 UDP。
- 房主要再点击一次 **连接**，地址填 `127.0.0.1`，否则房间里只有服务器，没有房主角色。
- 使用 Tailscale 或 ZeroTier 时，确认两台电脑已经加入同一个虚拟网络；朋友要填写房主的虚拟 IP，不能填写 `127.0.0.1`。
- 在 Windows 防火墙中允许 `hollow_knight.exe` 通过专用网络。

**只看得到自己**

- 通常是房主只点了 **启动服务器**，还没有连接自己的服务器；按上面的步骤用本机地址再连接一次。
- 双方需要处于同一个游戏场景，才能看到对方的角色。

## 致谢与许可证

本项目基于 HKMP `v0.5.0`，是非官方社区分支，继续使用 GPL-3.0 许可证。详见 [LICENSE](LICENSE) 和 [NOTICE.md](NOTICE.md)。

编译和参与开发的说明位于 [CONTRIBUTING.md](CONTRIBUTING.md)。

