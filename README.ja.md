# ActiveFocus

[English](README.md) | 日本語

**Windows 11 でアクティブウィンドウが視覚的に分かる**

ActiveFocus は、アクティブウィンドウの上部にハイライトを追加して視認性をあげる、Windows 11 向けの無料・オープンソースのデスクトップユーティリティです。

**[ActiveFocus をダウンロード（Windows 11・x64）](https://github.com/forrep/active-focus/releases/latest)**

![エクスプローラーと VS Code を切り替えると、ActiveFocus の青いグローがアクティブウィンドウの上端に移るデモ](docs/images/active-window-glow.webp)

## アクティブウィンドウを視覚的に判別

Windows 11 は視覚的にアクティブウィンドウを判別する方法が限られます。特にマルチモニター環境でウィンドウを並べると、キーボード入力がどこに届くか見失いがちです。そこで ActiveFocus がアクティブウィンドウの上部をハイライトすることで視覚的に判別可能とします。

## ダウンロードと起動

1. [最新リリース](https://github.com/forrep/active-focus/releases/latest)を開き、**Assets** から **`ActiveFocus-win-x64.zip`** をダウンロードします。
2. エクスプローラーで ZIP を右クリックし、**すべて展開** を選んで、展開先のフォルダーを開きます。
3. **`ActiveFocus.exe`** をダブルクリックします。タスクバーの通知領域にあるアイコンを右クリックすると、**Settings…**（設定）、**Pause**（一時停止）、**Exit**（終了）を選べます。アイコンが見当たらない場合は、通知領域の隠れているインジケーターを開いてください。

アンインストールするには、**Exit** で終了して展開先のフォルダーを削除します。設定やログも消す場合は、`%LOCALAPPDATA%\ActiveFocus` を削除してください。

## 設定

通知領域のアイコンを右クリックし、**Settings…** を選びます。

- **Apply** は変更を保存・反映し、設定画面を開いたままにします。
- **Save** は変更を保存・反映し、設定画面を閉じます。
- **Cancel** は最後に適用してからの編集を破棄します。

初回起動時に `%LOCALAPPDATA%\ActiveFocus\settings.json` が作成されます。手動で変更する場合は、エクスプローラーで `%LOCALAPPDATA%\ActiveFocus` を開き、`settings.json` を編集して ActiveFocus を再起動します。

| 画面の項目 | JSON キー | 既定値 | 説明 |
| --- | --- | --- | --- |
| **Color** | `Color` | `#397BFF` | 強調表示の色です。設定画面のカラーピッカーで選ぶか、JSON に `#RRGGBB` 形式で指定します。 |
| **Thickness (px)** | `Thickness` | 20 px | グローの帯の高さです。1〜60 px。 |
| **Glow opacity (%)** | `Opacity` | 70% | グローの最も濃い部分の不透明度です。1〜100%。 |
| **Polling interval (ms)** | `Interval` | 100 ms | 表示が安定している間に、フォーカスやウィンドウの位置などの変化を確認する間隔です。50〜1,000 ms。値が小さいほど頻繁に確認します。 |
| **Glow corner radius (−1 for auto)** | `CornerRadius` | `-1`（自動） | グローをウィンドウ上部の角に合わせます。`-1` は自動、`0` は角丸なし、`1`〜`40` は拡大率 100% を基準にした手動指定です。 |
| **Focus delay (ms)** | `FocusDelay` | 0 ms | 新しい対象を検出してから強調表示を始めるまでの待ち時間です。0〜2,000 ms。`0` は検出後すぐに表示を開始します。 |
| **Glow fade-in (ms)** | `FadeIn` | 200 ms | グローが設定した不透明度に達するまでの時間です。0〜2,000 ms。`0` はフェードインなしです。 |
| **Process names** | `ExcludedProcesses` | 空 | 履歴の Process 列に表示されるプロセス名を `.exe` なしで指定します。 |
| **Window classes** | `ExcludedClasses` | 空 | 履歴の Window class 列に表示されるウィンドウクラス名を指定します。 |
| **Log focus changes** | `TraceFocus` | オフ | プロセス名、ウィンドウハンドル（HWND）、ウィンドウクラスをローカルログに記録します。ウィンドウタイトルは記録の対象外です。 |

**Exclusions** では名前を 1 行に 1 件入力します。大文字・小文字を区別せず、どちらかの一覧に完全一致するとグローを隠します。

### トラブルシューティング

**Exclusions** の **Foreground history…** を開くと、最近アクティブになったウィンドウの履歴を確認できます。**Process** または **Window class** のセルを選び、**Add to exclusions** を押すと、対応する除外欄に追加されます。設定画面で **Apply** または **Save** を押すと反映されます。

**Log focus changes** をオンにすると `%LOCALAPPDATA%\ActiveFocus\activefocus.log` に書き込まれます。

## 動作環境・プライバシー・注意事項

- **Windows 11（x64）**。配布 ZIP に .NET ランタイムが含まれており、インストーラーや管理者権限は不要です。ActiveFocus は手動で起動します。
- **オフラインで利用可能**。ダウンロード後の利用にインターネット接続は不要です。アプリからテレメトリーや個人情報を送信することはなく、設定、起動中の履歴、任意のフォーカスログは端末内で扱います。
- **実行ファイルは未署名**。リリース工程ではコード署名を行っていないため、[Microsoft Defender SmartScreen の警告](https://learn.microsoft.com/windows/apps/package-and-deploy/smartscreen-reputation)が表示される場合があります。ZIP の整合性を確認するには、同じリリースの `ActiveFocus-win-x64.zip.sha256` と、PowerShell での `Get-FileHash .\ActiveFocus-win-x64.zip -Algorithm SHA256` の結果を照合してください。
- **試験段階**。拡大率の異なるディスプレイの組み合わせや、スタートメニュー・通知などの Windows シェルとの組み合わせには、追加の動作確認が必要です。

## ソースからのビルドとテスト

Windows に .NET 10 SDK をインストールし、リポジトリのルートで次のコマンドを実行します。

```powershell
dotnet run --project src/ActiveFocus/ActiveFocus.csproj
dotnet test ActiveFocus.slnx --configuration Release
```

### 配布用ビルド

```powershell
dotnet publish src/ActiveFocus/ActiveFocus.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false -o out/publish
```

出力先の `ActiveFocus.exe` と `LICENSE` を ZIP にまとめて配布します。起動時に .NET がネイティブランタイムの一部を展開する場合があります。この WinForms アプリの発行時は、トリミングを無効のままにしてください。

## GitHub Actions

`main` ブランチへのプッシュ、プルリクエスト、手動実行では、Windows 上で自動テストを実行してから配布用ビルドを作成します。成果物は GitHub の **Actions** タブからダウンロードできます。

`v*` 形式のタグをプッシュすると、ビルドに成功し、リリースジョブにリポジトリへの書き込み権限がある場合に、ZIP と SHA-256 チェックサムを含む GitHub Release が作成されます。

### リリースタグを作成する

[ActiveFocus.csproj](src/ActiveFocus/ActiveFocus.csproj) の `<Version>` を `major.minor.patch` 形式で更新し、リリースに含める変更を `main` にマージします。リリース対象のコミットをチェックアウトし、リポジトリのルートで次のコマンドを実行します。

```powershell
$tag = powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File .\scripts\New-ReleaseTag.ps1
```

スクリプトはコミット済みのバージョンを読み取り、現在のコミットに注釈付きタグを作ります。公開するときは `git push origin $tag` でタグをプッシュします。

## フィードバックとライセンス

不具合や改善案は [GitHub Issues](https://github.com/forrep/active-focus/issues) へお寄せください。表示に関する不具合では、Windows のバージョン、モニターの配置、拡大率を添えてください。

ActiveFocus は [MIT ライセンス](LICENSE)で公開されています。
