# ZLL Skip Intro

简体中文 | [English](README.md)

ZLL Skip Intro 是一款面向 Jellyfin 10.11 的手动片头、片尾标记插件。管理员只需为整部
电视剧、某一季或某一集配置一次时间，插件便会将规则发布为 Jellyfin 原生媒体片段，并让
所有用户共享。

插件不会扫描音频，不会运行 FFmpeg，不会生成媒体指纹，也不会修改媒体文件。

## 功能

- 由管理员统一管理、全体用户共享的片头片尾规则
- 支持整部电视剧、某一季和单集三个规则范围
- 支持搜索电视剧，方便在大型媒体库中快速定位
- 片头与片尾可分别继承或覆盖
- 可为特别篇、无片头或无片尾的单集明确禁用对应片段
- 片尾开始时间可按视频开头计算，也可按距离视频结束的时间计算
- 保存后立即刷新受影响单集的 Jellyfin 原生媒体片段
- 不需要定时分析，也不执行后台媒体计算

规则优先级：

```text
单集 > 季 > 整部电视剧
```

片头和片尾规则相互独立。例如，某一季可以继承整剧的片头规则，同时覆盖片尾规则；某一
单集也可以只禁用片头或片尾。

## 环境要求

- Jellyfin Server 10.11.x
- 支持 Jellyfin 原生片头、片尾媒体片段的客户端
- 从源码构建时需要 .NET 9 SDK

是否显示跳过按钮、是否自动跳过等播放行为，取决于具体 Jellyfin 客户端及其设置。

## 安装

### 从源码构建

```powershell
dotnet build .\Jellyfin.Plugin.ZllSkipIntro.slnx -c Release
```

构建后的插件文件位于：

```text
Jellyfin.Plugin.ZllSkipIntro\bin\Release\net9.0\Jellyfin.Plugin.ZllSkipIntro.dll
```

停止 Jellyfin，在服务器插件目录中创建 `ZLL Skip Intro` 文件夹，将 DLL 复制进去，然后
重新启动 Jellyfin。

在默认 Windows 安装环境中，也可以使用项目自带的安装脚本完成构建和复制：

```powershell
.\scripts\install-local.ps1
```

默认安装目录为：

```text
C:\ProgramData\Jellyfin\Server\plugins\ZLL Skip Intro
```

如果 Jellyfin 数据目录不同，可以显式指定：

```powershell
.\scripts\install-local.ps1 -JellyfinDataDirectory 'D:\Jellyfin'
```

## 配置

1. 使用管理员账号登录 Jellyfin。
2. 打开“控制台 > 插件 > ZLL Skip Intro”。
3. 选择规则应用范围：整部电视剧、某一季或单集。
4. 搜索并选择电视剧。
5. 使用 `HH:MM:SS` 格式配置片头和/或片尾时间。
6. 保存规则，插件会立即刷新受影响的全部单集。

片尾开始时间支持两种解释方式：

- 从视频开头计算的绝对时间；
- 从每一集视频结尾向前计算的时长。

当每集总时长不同、但片尾长度基本一致时，第二种方式更方便。

## 开发

构建并运行测试：

```powershell
dotnet build .\Jellyfin.Plugin.ZllSkipIntro.slnx -c Release
$env:DOTNET_ROLL_FORWARD = 'Major'
dotnet test .\Jellyfin.Plugin.ZllSkipIntro.slnx -c Release --no-build
```

项目将编译器警告视为错误。

## 说明

- 配置作用于整个服务器，不支持按用户单独配置。
- 插件不会修改现有媒体文件。
- 保存或删除规则时，会重新生成受影响单集的原生媒体片段。
- 当前版本面向 Jellyfin 10.11，并引用 Jellyfin 10.11.11 软件包。
