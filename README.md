# 猫里有猫 · ねこリョーシカ 🐾

[**在线玩 · ブラウザで遊ぶ**](https://shu-yuuya.github.io/Catryoshka/)　|　[**Windows 下载 · ダウンロード**](https://github.com/Shu-Yuuya/Catryoshka/raw/refs/heads/main/windows/NekoGallery.exe)

七只彩绘猫咪，三关俄罗斯套娃。每次开局，猫咪的大小和顺序都会变。上次住在最里面的猫，这次可能是最大的那只。

大きさも並び順も毎回変わる、ねこのマトリョーシカ。3匹、5匹、7匹のステージに挑戦しよう。最後にいちばん外側のふたを閉じたらクリア！

![猫咪套娃游戏画面](assets/game.png)

## 怎么玩 · 遊び方

| 操作 | 中文 | 日本語 |
| --- | --- | --- |
| 点击猫头 | 打开或合上套娃 | 頭をクリックして開閉 |
| 横拖猫头 | 转动猫咪 | 頭を横にドラッグして回転 |
| 拖动底座 → 闭合的猫 | 交换位置 | 閉じたねこと位置を交換 |
| 拖动底座 → 打开的猫 | 放进更大的空套娃 | 大きくて空のねこの中に入れる |
| 点击露出的小猫 | 取出并打开 | 中のねこを取り出して開く |

把所有猫套成一组，再合上最外层的猫。三关分别记录最快用时，纪录和语言偏好保存在当前浏览器中。

右上角的 **鉴赏 / 鑑賞** 可以直接查看全部七只猫。拖动旋转，滚轮缩放，双击复位。鉴赏期间暂停计时。

## 本地运行 · ローカルで遊ぶ

直接用现代浏览器打开 [docs/index.html](docs/index.html) 即可离线玩，无需安装依赖。Windows 版会将内置页面写入本机应用数据目录，优先用 Edge 或 Chrome 打开独立窗口，也可回退至默认浏览器。

ブラウザで `docs/index.html` を開くとオフラインでも遊べます。Windows 版は同じゲームを内蔵したランチャーです。

## 开发与部署

游戏使用原生 JavaScript、Canvas 和程序生成的 3D 网格，彩绘贴图与音效均在本地生成。GitHub Pages 从 `main` 分支的 `/docs` 发布。修改网页后，需另行重建 Windows 文件。

在装有 .NET Framework 4.x 的 Windows 上，从仓库根目录运行以下 PowerShell 命令。

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /win32icon:windows\Neko.ico /out:windows\NekoGallery.exe /r:System.Windows.Forms.dll /resource:docs\index.html,game.html windows\Launcher.cs
```

这是一次和 ChatGPT 一起完成的 Vibe Coding 小实验，从一只可以点开的猫开始，一路做到了七只猫的 3D 鉴赏室。
