# HKMP Legacy 1.4

[English](README.md) | **简体中文**

这是 [HKMP](https://github.com/Extremelyd1/HKMP) 的非官方旧版分支，面向 **空洞骑士 1.4.3.2（32 位 GOG 版本）**。它保留了早期 HKMP 的完整联机核心，包括 PvP、队伍和战斗同步，并改为引用社区 Modding API `1.4.3.2-60` 重新编译。

> 本项目与 Team Cherry、GOG 或当前 HKMP 维护者没有关联，也未获其背书。仓库不包含任何《空洞骑士》游戏文件。

## 当前状态

| 项目 | 结果 |
| --- | --- |
| 使用 Modding API `1.4.3.2-60` 编译 | 通过，0 警告、0 错误 |
| 在 GOG 1.4.3.2 32 位版本加载 | 通过 |
| 两个隔离客户端完成主机／客人握手 | Windows 11 上通过 |
| 双方进入 `Ruins2_08` 并生成对方角色 | 通过 |
| 服务端 `IsPvpEnabled` 设置同步到两个客户端 | 通过 |
| 长时间跑图、切场景、Boss 战和 PvP 实战压力测试 | 尚未完成 |

这是一个实验性的兼容移植。继承自 HKMP 0.5.0 的代码已经包含近战、法术弹道与特效同步、PvP 伤害值、接触伤害和队伍逻辑。PvP 默认关闭，需要房主在服务器设置中开启。

## 运行要求

- 合法取得的 **空洞骑士 1.4.3.2 32 位 GOG 版本**。
- [Hollow Knight Modding API `1.4.3.2-60`](https://github.com/hk-modding/api/releases/tag/1.4.3.2-60) 的 Windows 发布包。
- 从源码编译需要 .NET 8 SDK。
- 跨公网联机需要 Tailscale、ZeroTier 等可信虚拟局域网，或者在路由器上同时转发所选端口的 **TCP 和 UDP**。

Steam 的 `1.4.3.2` 测试分支未经验证；其他 1.4.x 构建和所有 1.5.x 版本均不受支持。

## 安装

先备份游戏目录和存档目录：

```text
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight
```

测试时请使用单独复制出来的游戏目录。

1. 解压 Modding API `1.4.3.2-60` 的 Windows 发布包。
2. 把其中的 `hollow_knight_Data` 合并到游戏目录。这一步会使用 API 修补后的程序集替换 `hollow_knight_Data\Managed\Assembly-CSharp.dll`，请保留原 DLL 的备份。
3. 把发布包中的 `HKMP.dll` 放到：

   ```text
   <游戏目录>\hollow_knight_Data\Managed\Mods\HKMP.dll
   ```

4. 启动 `hollow_knight.exe`。`ModLog.txt` 中应出现 `HKMP - MOD`、`Initializing` 和 `Scene changed ... Menu_Title`。

如果 32 位游戏在 `GameManager.SetHeapSize` 处出现 `OutOfMemoryException` 后退出，请在快捷方式或启动命令中加入游戏自带的 `-noheap` 参数：

```powershell
.\hollow_knight.exe -noheap
```

## 联机方法

1. 进入一个存档并暂停游戏。
2. 在暂停菜单右侧打开 HKMP 面板。
3. 在 **Host** 下输入端口，例如 `22000`，点击 **Start**。
4. HKMP 0.5.0 的 **Start 只启动服务器**。房主还必须在 **Join** 中使用地址 `127.0.0.1`、相同端口和用户名点击 **Connect**，这样自己才会作为可见玩家加入。
5. 其他玩家在 **Join** 中填写房主可达的 IP 和端口、用户名，再点击 **Connect**。

同一个端口需要同时能够通过 **TCP 和 UDP** 访问：

- 同一局域网：填写房主的局域网 IP。
- 不同 Wi-Fi／互联网：推荐两台电脑都安装 Tailscale 或 ZeroTier，然后填写房主的虚拟局域网 IP。这样不用配置端口映射，也不会把旧协议直接暴露到公网。
- 使用端口映射：在路由器上同时转发 TCP 和 UDP 到房主电脑，其他玩家填写房主公网 IP。

若要 PvP，房主打开 **Settings**，启用 **PvP**，可选启用 **body damage**，调整法术、骨钉等伤害数值并保存；必要时重新点击 **Start**。合作打 Boss 时保持 PvP 关闭即可使用同一套联机功能。

## 安全提示

继承自 HKMP 0.5.0 的协议使用未加密的 TCP 和 UDP，没有账号认证、重放保护或面向公网的服务器防护。请只在可信局域网或私人 VPN 中与朋友使用，不要把端口直接暴露在公网。详见 [SECURITY.md](SECURITY.md)。

## 编译

先把 Modding API 安装到用于编译的独立游戏副本，再执行：

```powershell
./scripts/build.ps1 `
  -ManagedDir "D:\Hollow Knight Legacy\hollow_knight_Data\Managed" `
  -ModsDirectory "D:\Hollow Knight Legacy\hollow_knight_Data\Managed\Mods"
```

等价的直接命令：

```powershell
dotnet build .\HKMP\HKMP.csproj -c Release `
  -p:HollowKnightManagedDir="D:\Hollow Knight Legacy\hollow_knight_Data\Managed" `
  -p:ModsDirectory="D:\Hollow Knight Legacy\hollow_knight_Data\Managed\Mods"
```

仓库不会提交受版权保护的游戏或 API 程序集。`HollowKnightManagedDir` 必须指向一个已经安装 API `1.4.3.2-60` 修补版 `Assembly-CSharp.dll` 的游戏副本。

## 自动冒烟测试变量

下列变量仅用于可重复的双实例测试，不设置时完全无效：

| 环境变量 | 作用 |
| --- | --- |
| `HKMP_LEGACY_AUTOLOAD_SLOT=1` | 标题画面出现后载入存档 1 |
| `HKMP_LEGACY_AUTOHOST_PORT=22000` | 启动内置服务器 |
| `HKMP_LEGACY_AUTOJOIN=127.0.0.1\|22000\|Host` | 进入游戏场景后自动加入 |
| `HKMP_LEGACY_AUTOPVP=1` | 在测试服务器设置中启用 PvP |

若要在同一 Windows 桌面启动两个客户端，测试副本必须使用不同的 ModLog 文件。原版 Modding API 在同一 Windows 用户下固定写入同一个独占的 `ModLog.txt`，不作隔离就无法双开。实际验证记录见 [docs/TESTING.md](docs/TESTING.md)。

## 发布到 GitHub

本地目录已经初始化 `main` 分支，源码也已暂存。设置只对当前仓库生效的 Git 身份并提交，然后把自己的 GitHub 仓库添加为 `origin`：

```powershell
git config --local user.name "你的名字"
git config --local user.email "你的 GitHub noreply 邮箱"
git commit -m "Initial HKMP Legacy 1.4 port"
git remote add origin https://github.com/你的用户名/HKMP-Legacy-1.4.git
git push -u origin main
```

`user.name` 和 `user.email` 是提交记录中的作者信息，不是 GitHub 登录密码。可在 **GitHub → Settings → Emails** 找到并启用 `数字+用户名@users.noreply.github.com` 形式的隐私邮箱。如果下载的目录没有 `.git`，先执行 `git init -b main` 和 `git add .`，再执行上面的提交与推送命令。

不要把《空洞骑士》游戏目录、Modding API 程序集、存档或安装器加入仓库。当前仓库适合先发布为 **Pre-release／预发布版**，经过更多玩家实测后再考虑稳定标签。

## 来源与许可证

本项目基于 HKMP 标签 [`v0.5.0`](https://github.com/Extremelyd1/HKMP/tree/v0.5.0)，该标签的许可证是 **GNU GPL v3.0**；本分支继续使用 GPL-3.0。另见 [LICENSE](LICENSE)、[NOTICE.md](NOTICE.md) 和 [CHANGELOG.md](CHANGELOG.md)。

