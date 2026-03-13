# UsageBar

[English](README.md)

UsageBar 是一个面向 Windows 11 的系统托盘应用，用来统一查看多种 AI 编码/助手服务的额度使用情况和重置时间。

当前已接入：

- `Codex`
- `Claude (GLM / Zhipu)`
- `Gemini`

它提供一个常驻托盘的轻量面板，优先展示关键额度窗口，并在 provider 不可用时给出非阻塞诊断信息，而不是直接让应用启动失败。

## 截图

建议将截图统一放在：

```text
docs/images/
```

当前已接入的截图：

### 主面板

![UsageBar 主面板](docs/images/main-panel.png)

建议补充的文件名：

- `docs/images/provider-detail.png`
- `docs/images/diagnostics.png`

建议补充的展示内容：

- 单个 provider 的详情页
- 某个 provider 不可用时的 Diagnostics 窗口

## 功能特性

- 托盘常驻，点击图标即可展开或收起主面板
- 统一展示不同 provider 的 usage 百分比与 reset time
- 支持按 provider 查看更细粒度的额度窗口
- 启动时先显示缓存数据，再后台刷新
- provider 诊断与主应用解耦，单个 provider 异常不会拖垮整个 UI
- 支持配置刷新周期、provider 启用状态与显示顺序
- `Codex` 使用本地会话数据读取
- `Gemini` 与 `Claude (GLM / Zhipu)` 通过 Node adapter 接入

## 技术栈

- `.NET 9`
- `WinUI 3`
- `Windows App SDK`
- `Node.js` adapters
- `MSTest`

## 系统要求

- Windows 11
- .NET SDK `9.0.100`
- Node.js `24.x`
- npm `11.x`

## 快速开始

```powershell
./scripts/bootstrap.ps1
./scripts/build.ps1
./scripts/run.ps1
```

也可以直接运行应用项目：

```powershell
dotnet run --project .\src\UsageBar.App\UsageBar.App.csproj -p:Platform=x64
```

## Provider 前置条件

### Codex

无需额外配置。UsageBar 会读取本机目录下的 Codex 会话数据：

```text
%USERPROFILE%\.codex\sessions
```

如果该目录不存在，应用会把 `Codex` 标记为不可用，并在诊断页显示修复提示。

### Gemini

Gemini 适配器依赖本机已安装并可正常使用的 `@google/gemini-cli`。它会从以下位置加载 Gemini CLI 的内部模块：

```text
%APPDATA%\npm\node_modules\@google\gemini-cli\...
```

因此你需要先保证：

- 已安装 Gemini CLI
- 已在本机完成 Gemini / Google 账号登录
- 当前环境中可以使用 `node`

### Claude (GLM / Zhipu)

适配器会读取：

```text
%USERPROFILE%\.claude\settings.json
```

并要求其中包含以下环境变量：

- `ANTHROPIC_BASE_URL`
- `ANTHROPIC_AUTH_TOKEN`

如果文件缺失或字段不完整，应用会将该 provider 标记为 unavailable，并在 Diagnostics 页面中显示原因。

## 配置说明

应用配置保存在：

```text
%LOCALAPPDATA%\UsageBar\settings.json
```

默认配置包括：

- 刷新间隔：`300` 秒
- 主题：`System`
- 当全部 provider 不可用时自动弹出诊断窗口
- 默认 provider 顺序：`codex` -> `claude-zhipu` -> `gemini`

应用还会在本地缓存最近一次成功获取的 snapshot，用于启动时快速回显。

## 开发命令

安装依赖：

```powershell
./scripts/bootstrap.ps1
```

构建：

```powershell
./scripts/build.ps1
```

运行测试：

```powershell
./scripts/test.ps1
```

发布 x64：

```powershell
./scripts/package.ps1
```

## 项目结构

```text
src/
  UsageBar.App                WinUI 3 托盘应用与界面
  UsageBar.Core               领域模型、格式化与 provider 抽象
  UsageBar.Infrastructure     设置、缓存、进程执行、启动诊断
  UsageBar.Providers.Codex    Codex 本地数据读取
  UsageBar.Providers.Adapters Gemini / Claude provider 封装

adapters/
  packages/common             Node adapter 公共契约与工具
  packages/gemini             Gemini quota adapter
  packages/claude-zhipu       Claude (GLM / Zhipu) quota adapter

tests/
  *.Tests                     核心逻辑与 adapter 测试
```

## 架构概览

UsageBar 的核心思路是把不同来源的额度信息统一映射为同一个 `UsageSnapshot` 模型：

- App 启动时先加载本地 settings 与缓存
- 主窗口立即可用
- provider diagnostics 在后台运行
- 已启用的 providers 并发刷新
- UI 统一渲染标准化后的 `UsageSnapshot` 与 `UsageWindow`

这使得每个 provider 可以独立演进，而不会让 UI 和外部依赖紧耦合。

## 适配器协议

每个 Node adapter 都需要向标准输出打印单个 JSON 文档，并与应用统一的 snapshot 结构兼容。标准字段包括：

- `provider`
- `identity`
- `source`
- `fetchedAt`
- `windows`
- `error`
- `diagnostics`

更具体的结构说明见 [docs/provider-contract.md](docs/provider-contract.md)。

## 相关文档

- [docs/architecture.md](docs/architecture.md)
- [docs/provider-contract.md](docs/provider-contract.md)
- [docs/startup-diagnostics.md](docs/startup-diagnostics.md)
- [docs/ui-replication-notes.md](docs/ui-replication-notes.md)

## FAQ

### UsageBar 支持 macOS 或 Linux 吗？

不支持。当前应用基于 WinUI 3，仅面向 Windows 11。

### 为什么某个 provider 会显示 unavailable？

常见原因包括本地登录态缺失、配置文件缺失、adapter 构建产物不存在，或者本地依赖不可用，例如 `node` 或 Gemini CLI 不可用。

### 这个应用需要云端服务或后端吗？

不需要。当前实现是本地优先的，直接读取本地 session、本地配置，或通过本地 adapter 调用 provider 能力。

### 设置文件保存在哪里？

设置保存在 `%LOCALAPPDATA%\UsageBar\settings.json`。

## Contributing

欢迎贡献，尤其是以下方向：

- 新 provider 集成
- adapter 稳定性和诊断能力增强
- UI 打磨与可访问性改进
- 打包与分发流程改进
- provider 边界情况测试

推荐本地工作流：

1. 运行 `./scripts/bootstrap.ps1`
2. 运行 `./scripts/build.ps1`
3. 运行 `./scripts/test.ps1`
4. 确保 adapter 输出继续兼容 `docs/provider-contract.md`

新增 provider 时，建议优先复用 `adapters/packages` 下现有结构，并输出统一的 `UsageSnapshot` 数据形态。

## 当前状态

这个仓库目前更像一个面向本地高频用户的工具，而不是已经完整打磨好的终端产品。它已经具备可运行的构建、测试和多 provider 集成路径，但仍然假设使用者已经在本机准备好了对应 provider 的登录态或环境配置。

如果你准备新增 provider，建议从 `adapters/packages` 下的现有实现开始，对照统一的 `UsageSnapshot` 输出结构扩展。

## License

本项目采用 MIT License。

详情见 [LICENSE](LICENSE)。
