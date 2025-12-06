# Universal Config Manager (UCM)

![.NET 8](https://img.shields.io/badge/.NET-8.0-purple) ![Angular](https://img.shields.io/badge/Angular-Latest-red) ![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20Linux%20%7C%20macOS-lightgrey) ![License](https://img.shields.io/badge/License-MIT-blue)

**Universal Config Manager (UCM)** 是一个现代化的、跨平台的通用配置管理解决方案。它采用前后端分离架构，既可以作为独立的 **Web 服务** 运行，也可以作为原生 **桌面应用程序** 运行。

旨在为开发者和运维人员提供统一的配置管理界面（环境变量 & JSON），并为其他应用程序提供标准的配置读取 SDK。

## ✨ 核心特性

*   **🌍 真正的跨平台**：完全基于 .NET 8 和 Web 标准，无操作系统特定依赖（如 Windows Registry），可在 Windows、Linux (Docker)、macOS 上流畅运行。
*   **🛠️ 双模管理**：
    *   **环境变量**：支持读取和修改系统/进程级环境变量。
    *   **JSON 配置**：支持标准的 JSON 配置文件读写。
*   **🔄 动态路径热切换**：支持在运行时动态切换 JSON 配置文件的存储路径，无需重启程序。
*   **🖥️ 混合架构**：
    *   **Web 模式**：提供 RESTful API 和 Swagger 文档。
    *   **Desktop 模式**：基于 Photino 的轻量级原生外壳，内存占用极低。
*   **⚡ 自动化构建**：集成的构建脚本，编译 .NET 时自动处理 Angular 前端依赖与打包。

## 🏗️ 架构设计 (Architecture)

本项目采用模块化的分层架构（Clean Architecture）：

| 模块 | 目录 | 说明 |
| :--- | :--- | :--- |
| **Core** | `UCM.Core` | **核心逻辑层**。纯净的 .NET 类库，包含配置读写逻辑，可作为 SDK 独立分发。 |
| **Server** | `UCM.Server` | **API 服务层**。ASP.NET Core Web API，负责依赖注入、Swagger 文档及静态资源托管。 |
| **Client** | `UCM.Client` | **前端 UI 层**。基于 Angular 的现代化单页应用 (SPA)。 |
| **Desktop** | `UCM.Desktop` | **桌面宿主层**。基于 Photino.NET，负责启动 Server 并渲染原生窗口。 |

## 🚀 快速开始 (Quick Start)

### 先决条件
*   [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
*   [Node.js](https://nodejs.org/) (用于构建前端)

### 开发与运行
得益于自动化构建脚本，你不需要手动编译前端，只需一条命令即可启动整个项目。

1.  **克隆仓库**
    ```bash
    git clone https://github.com/your-username/UniversalConfigManager.git
    cd UniversalConfigManager
    ```

2.  **一键运行 (桌面版)**
    ```bash
    cd UCM.Desktop
    dotnet run
    ```
    *首次运行时会自动触发 `npm install` 和 `npm build`，可能需要几十秒，后续运行将秒开。*

3.  **运行 Web 服务版 (可选)**
    如果你想将其部署在 Docker 或服务器上：
    ```bash
    cd UCM.Server
    dotnet run
    ```
    访问 `http://localhost:5289` 即可看到 Swagger 文档和 Web 界面。

## 📖 使用指南

### 1. 界面交互
*   **环境变量 Tab**：查看当前系统的所有环境变量。
*   **JSON 文件 Tab**：
    *   顶部会显示当前正在读写的 JSON 文件绝对路径。
    *   点击 **"修改"** 按钮可以指定任意合法的系统路径（支持绝对路径或相对路径）。
    *   程序会自动记住当前的路径设置（仅限本次运行会话，如需持久化可扩展 Core 逻辑）。

### 2. API 文档
启动程序后，访问 `/swagger` 路径（例如 `http://localhost:55055/swagger`）即可查看完整的 RESTful API 文档。

### 3. 发布生产版本
如果你想生成一个给用户使用的 `.exe` 文件（无控制台黑框）：

1.  修改 `UCM.Desktop.csproj`，确保 OutputType 为 WinExe：
    ```xml
    <OutputType>WinExe</OutputType>
    ```
2.  执行发布命令：
    ```bash
    dotnet publish -c Release -r win-x64 --self-contained
    ```
    *(或者 linux-x64, osx-x64)*

## 🤝 贡献指南

1.  Fork 本项目
2.  创建你的 Feature 分支 (`git checkout -b feature/AmazingFeature`)
3.  提交你的修改 (`git commit -m 'Add some AmazingFeature'`)
4.  推送到分支 (`git push origin feature/AmazingFeature`)
5.  提交 Pull Request

## 📄 许可证

本项目基于 [MIT License](LICENSE) 开源。