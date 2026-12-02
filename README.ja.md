# ActiveFocus

[English](README.md) | 日本語

ActiveFocus は、現在どのウィンドウにキーボード入力が送られるかを見分けやすくする Windows 11 向けの常駐ユーティリティです。アクティブなウィンドウやモニターを、クリック操作を妨げないオーバーレイで強調します。自己完結型の配布ビルドは、管理者権限や .NET ランタイムの別途インストールなしで動作します。

![ActiveFocus がアクティブなエクスプローラーの上辺を青いグローで強調している表示例](docs/images/active-window-glow.png)

## 使い方

1. GitHub のリポジトリで **Releases** を開き、最新のリリースを選びます。
2. **Assets** から `ActiveFocus-win-x64.zip` をダウンロードします。ダウンロードした ZIP を検証する場合は、`ActiveFocus-win-x64.zip.sha256` もダウンロードします。
3. ZIP を展開し、`ActiveFocus.exe` を起動します。タスクバーの通知領域にあるアイコンを右クリックすると、設定を開いたり、強調表示を一時停止したり、アプリを終了したりできます。

アクティブなウィンドウの移動やサイズ変更中は強調表示が消え、操作が終わると再表示されます。

## ソースからビルド・実行する（Windows）

.NET 10 SDK をインストールし、リポジトリのルートで次のコマンドを実行します。

```powershell
dotnet run --project src/ActiveFocus/ActiveFocus.csproj
```

## 配布用ビルド

```powershell
dotnet publish src/ActiveFocus/ActiveFocus.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false -o out/publish
```

出力先の `ActiveFocus.exe` と `LICENSE` を ZIP にまとめて配布します。起動時に .NET がネイティブランタイムの一部を展開する場合があります。この WinForms アプリの発行時は、トリミングを有効にしないでください。

## 設定

通知領域のアイコンを右クリックし、**Settings…** を選びます。

- **Apply** は変更を保存・反映し、設定画面を開いたままにします。
- **Save** は変更を保存・反映し、設定画面を閉じます。
- **Cancel** は最後に適用してからの編集を破棄します。

初回起動時に `%LOCALAPPDATA%\ActiveFocus\settings.json` が作成されます。手動で変更する場合は、エクスプローラーで `%LOCALAPPDATA%\ActiveFocus` を開き、`settings.json` を編集して ActiveFocus を再起動します。`dotnet run` でも同じ設定ファイルを使います。

| 画面の項目 | JSON キー | 既定値 | 説明 |
| --- | --- | --- | --- |
| **Highlight** | `Mode` | アクティブウィンドウ | Active window（`Window`）は入力先のウィンドウを、Active monitor（`Monitor`）はそのウィンドウがあるモニターを強調します。 |
| **Style** | `Style` | 上部グロー | Top glow（`Glow`）は上辺にグローを表示します。Full border（`Border`）は四辺を単色の枠で囲みます。 |
| **Color** | `Color` | `#397BFF` | 強調表示の色です。設定画面のカラーピッカーで選ぶか、JSON に `#RRGGBB` 形式で指定します。 |
| **Thickness (px)** | `Thickness` | 20 px | グローの帯の高さ、または枠線の太さです。1〜60 px。 |
| **Glow opacity (%)** | `Opacity` | 70% | グローの最も濃い部分の不透明度です。1〜100%。Top glow に適用されます。 |
| **Polling interval (ms)** | `Interval` | 100 ms | 表示が安定している間に、フォーカスやウィンドウの位置などの変化を確認する間隔です。50〜1,000 ms。値が小さいほど頻繁に確認します。 |
| **Glow corner radius (−1 for auto)** | `CornerRadius` | `-1`（自動） | グローをウィンドウ上部の角に合わせます。`-1` は自動、`0` は角丸なし、`1`〜`40` は拡大率 100% を基準にした手動指定です。Top glow と Active window の組み合わせで適用されます。 |
| **Focus delay (ms)** | `FocusDelay` | 0 ms | 新しい対象を検出してから強調表示を始めるまでの待ち時間です。0〜2,000 ms。`0` は検出後すぐに表示を開始します。 |
| **Glow fade-in (ms)** | `FadeIn` | 200 ms | グローが設定した不透明度に達するまでの時間です。0〜2,000 ms。`0` はフェードインなしです。Top glow に適用されます。 |
| **Log focus changes** | `TraceFocus` | オフ | プロセス名、ウィンドウハンドル（HWND）、ウィンドウクラスをローカルログに記録します。ウィンドウタイトルは記録の対象外です。 |

エラーと任意のフォーカスログは `%LOCALAPPDATA%\ActiveFocus\activefocus.log` に書き込まれます。ログは約 2 MB でローテーションします。

## GitHub Actions

`main` ブランチへのプッシュ、プルリクエスト、手動実行で、Windows 上でのビルドが行われます。成果物は GitHub の **Actions** タブからダウンロードできます。

`v0.1.0` のようなタグをプッシュすると、リポジトリのポリシーがリリースジョブに書き込みを許可している場合、ZIP と SHA-256 チェックサムを含む GitHub Release が作成されます。初期の配布バイナリは未署名です。

### リリースタグを作成する

[ActiveFocus.csproj](src/ActiveFocus/ActiveFocus.csproj) の `<Version>` を `major.minor.patch` 形式で更新し、リリースに含める変更をコミットします。リポジトリのルートで次のコマンドを実行します。

```powershell
$tag = powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File .\scripts\New-ReleaseTag.ps1
```

スクリプトはコミット済みのバージョンを読み取り、現在のコミットに注釈付きタグ（例 `v0.1.0`）を作ります。公開するときは `main` をプッシュしてから、`git push origin $tag` でタグをプッシュします。

## 制限事項

ActiveFocus は試験段階です。拡大率が異なる複数のディスプレイや、スタートメニュー・通知などの Windows シェルとの組み合わせには、追加の動作確認が必要です。Windows 起動時の自動起動を設定するインストーラーは付属していません。

## ライセンス

ActiveFocus は [MIT ライセンス](LICENSE)で公開されています。
