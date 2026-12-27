# Bnu54Memorial-1224

[下载最新 Unity 完整工程](https://github.com/Rebirth000/Bnu54Memorial-1224/releases/latest)

## 下载和解压

1. 打开上方链接，展开页面底部的 **Assets**。
2. 下载同一版本的 **7 个分卷**，从 `.zip.001` 到 `.zip.007`，按原文件名放在同一个文件夹里。GitHub 自动生成的 **Source code** 压缩包无需下载。
3. 用 **7-Zip** 或 **Bandizip** 打开 `.zip.001`，一次性解压到较短的路径，例如 `D:\Unity\Projects`。只需打开第一卷，解压工具会自动读取其余分卷。

如果提示缺少分卷，请检查编号是否连续，文件名是否被浏览器加上了 `(1)` 等后缀。可下载同页的 `SHA256SUMS.txt` 核对各分卷的 SHA-256 校验值。

## 打开工程

1. 安装 Git 和 Unity Hub，并通过 Unity Hub 安装 **Unity 6000.3.11f1**。
2. 在 Unity Hub 的项目列表中选择从磁盘添加项目，选中解压后同时包含 `Assets`、`LocalPackages`、`Packages` 和 `ProjectSettings` 的目录。
3. 首次打开请保持联网，等待 Unity 下载依赖并导入资源，然后打开 `Assets/Scenes/Main.unity`。

## 使用语音导游

工程不附带 API 密钥。需要语音对话时，在未运行的主场景中选中 `GuideAI`，在 **Guide Api Configuration** 组件中点击「创建导游密钥配置」，然后填写自己的配置。

- **语音识别**　填写百炼地域和工作空间 ID。识别密钥留空时复用语音合成密钥。
- **AI 回答**　选择 DeepSeek 官方或阿里云百炼，填写对应服务的 API Key。
- **语音合成**　填写自己的百炼 API Key，并允许应用使用麦克风。

密钥保存在本机的 `Assets/Resources/GuideAI/GuideApiCredentials.asset`，已设为 Git 忽略。请勿公开此文件或包含密钥的构建包。
