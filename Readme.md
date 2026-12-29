# XColumn

![XColumn Screenshot](http://masherhouse.com/wp-content/uploads/2025/11/TweetDesk_image.jpg)

TweetDeck（旧）風のシンプルなマルチカラム型クライアントです。X (Twitter) のAPIを使用せず、`WebView2` (Edgeレンダリングエンジン) を利用して複数のタイムラインを効率的に表示します。

## ✨ 主な機能

* **マルチカラム表示**: ホーム、通知、検索、リスト、ユーザーなどをカラムとして自由に追加・並べ替え可能。
* **プロファイル機能**: 複数のアカウントや用途（趣味用、仕事用など）ごとに、Cookieや設定が完全に分離された環境を切り替えられます。
* **多言語対応**: 日本語と英語の表示切り替えに対応しています。
* **Chrome拡張機能のサポート**: 広告ブロック（uBlock Origin等）やスタイル変更（Old Twitter Layout等）などの拡張機能をロードして使用できます。PC内のChromeから直接インポートすることも可能です。
* **NGワード機能**: 指定したキーワードを含むポストを非表示にできます。設定画面からの登録のほか、テキスト選択時の右クリックメニューからも追加可能です。
* **フォーカスモード**: ツイートや設定をクリックすると一時的に単一ビューに切り替わり、詳細確認や長文作成に集中できます。
* **柔軟なレイアウト**:
    * **等分割モード**: ウィンドウ幅に合わせて全カラムを自動リサイズ。
    * **固定幅モード**: 横スクロールで多数のカラムを表示。幅の微調整も可能。
* **カスタマイズ性**:
    * **テーマ切り替え**: ライト・ダーク・システム準拠の3パターンから外観を選択可能。
    * **カスタムCSS**: 全カラムに適用されるCSSを記述し、フォントや配色の微調整が可能。
    * **表示オプション**: 左側メニューの非表示、リストヘッダーの簡略化、右サイドバー（トレンド等）の非表示など、画面を広く使う設定が充実。
    * **RT非表示**: カラムごとにリポスト（RT）や「〇〇さんがいいねしました」等の表示を隠すことができます。

## 🛠️ その他の便利機能
* **休止モード（💤）＆ API制限の自動制御**: カラム上部の💤ボタンで、重いページを一時的に軽量な待機画面へ置き換えてメモリを解放できます。さらに X のAPI制限（HTTP 429）対策として、各カラムのAPI残数を監視し、残数が少なくなると自動更新を一時停止して取得済みのタイムライン表示を保持し、制限が解除される時刻になると自動で更新を再開します。残数の状態はカラム上部のアイコン（残僅少＝⚠／停止中＝🚫）で確認できます。（この自動制御は設定でOFFにできます）
* **オフタイマー (自動終了)**: アプリがバックグラウンド（非アクティブ）の状態が指定時間続くと、自動でアプリを終了させることができます。
* **カラム設定の集約**: カラムごとの設定（RT非表示、自動更新など）を歯車メニュー内に格納し、カラム幅を狭くしてもレイアウトが崩れない省スペース設計を採用しています。
* **キーボードショートカット**: 矢印キーでのカラム移動、Ctrl + 数字キーでのジャンプ、PageUp/Downでのスクロール操作に対応。矢印キーでのカラム移動は設定でOFFにできます。
* **アクティブ時タイマー停止**: アプリを操作している間は自動更新タイマーを止め、TLが勝手に流れるのを防ぎます。
* **アプリ内音量一括管理**: カラム内の動画や音声のボリュームを、ツールバーのスライダーで一括調整できます。
* **ウィンドウ・スナップ**: ウィンドウを移動する際、他のXColumnウィンドウや画面端にピタッと吸着します。
* **サーバー状態監視**: Xのサーバーダウンや制限を検知し、ステータスアイコンで通知します。
* **外部リンクの開き方を選択**: ツイート内の外部サイトへのリンクを、既定のブラウザ／PiPウィンドウ／アプリ内のフォーカスモードのいずれで開くか選べます。リンクカード（サムネイル付きのリンク）のサムネイルをクリックした場合も、同じ設定に従ってリンク先が開きます。
* **自動更新タイミングの分散**: 複数カラムの自動更新が同時に集中してX のAPI制限（429）に陥らないよう、更新間隔を少しずつ分散させます（設定でON/OFF可）。
* **サイトを追加（試験的）**: X/Twitter以外の任意のWebページをカラムとして登録できます（設定の「試験的」タブでON）。
* **アプリ内自己更新**: GitHub Releases から最新版を取得し、ダウンロード→検証→再起動までアプリ内で実行できます（「ヘルプ」→「アップデート確認」で手動確認も可能）。
* **API残数の表示（任意）**: カラムヘッダーの自動更新アイコンの左に、現在のAPI残数を表示できます（設定→表示でON/OFF）。
* **429到達推定**: 「ツール」→「429到達推定」で、現在のカラム構成から無操作時にAPI制限(429)へ達するまでの目安を推定します（一般アカウント基準の概算）。
* **ポップアップブロッカーの無効化（試験的）**: 「twitter画像原寸ボタン」など、1クリックで複数の画像を新しいタブで開くタイプの拡張機能に対応します（設定の「試験的」タブでON・要再起動）。
* **Grokカラム**: 「ファイル」→「新規カラムを追加」から Grok を専用カラムとして追加できます。
* **リストURLの取得**: リスト上の右クリックメニューから「リストのURLをコピー」「このリストを新規カラムで開く」が行えます。また、リスト一覧から個別のリストを開いた場合は、そのリストが履歴の起点になり、ESCや「戻る」で一覧まで戻ってしまうことがなくなります。
* **不具合の報告**: 「ヘルプ」→「不具合を報告...」から、問題の内容とご利用環境（バージョン・OS・WebView2など）を開発者へ直接送信できます。送信される情報は送信前に確認でき、連続送信は自動で制限されます。

## 🖥️ 動作要件
* Windows 10 / 11
* [.NET 8.0 デスクトップ ランタイム](https://dotnet.microsoft.com/ja-jp/download/dotnet/8.0)
* [Microsoft Edge WebView2 ランタイム](https://developer.microsoft.com/ja-jp/microsoft-edge/webview2/)
    * （通常、最新のWindowsにはプリインストールされています）

## 🚀 使い方

### ダウンロード
* [v1.56.0(2026.12.29)](https://github.com/mashersan/XColumn/releases)
### 基本操作
1.  `XColumn.exe` を実行します。
2.  **プロファイル**: 必要に応じて「新規」ボタンでプロファイルを作成します（デフォルトでも使用可能です）。
3.  **カラム追加**: メニューバーの **「ファイル」→「新規カラムを追加」** から必要なカラムを追加します。
4.  **並べ替え**: カラム上部のハンドル（URLが表示されているバー）をドラッグ＆ドロップして、カラムの順序を入れ替えます。
5.  **設定メニュー**: 各カラムの歯車ボタン（⚙️）から、カラムごとの幅調整、自動更新間隔、ズーム倍率、RT/Rep非表示の設定を行えます。
6.  **言語設定**: メニューの **「ツール」→「設定」** から言語（Language）を変更できます（再起動後に適用されます）。

### 起動オプション（コマンドライン引数）
ショートカットの「リンク先」の末尾に引数を追加したり、ターミナルから実行することで、動作を変更できます。
* **`--profile "プロファイル名"`**: 指定したプロファイルで起動します。
    * 例: `XColumn.exe --profile "趣味用"`
* **`--enable-devtools`**: WebView2の開発者ツール (F12キー) を有効にします。
* **`--disable-gpu`**: GPUハードウェアアクセラレーションを無効にします（描画トラブル回避用）。

### カラム内のテーマ（背景色）を変更する方法
カラム内の表示（白・ダーク・漆黒など）は、X (Twitter) 公式の設定から変更することでアプリに反映されます。
1. ホーム画面などの左メニューから **「設定とプライバシー」** を選択します。
2. **「アクセシビリティ、表示、言語」** → **「表示」** を選択します。
3. **「背景」** セクションからお好みのテーマを選択してください。

### 拡張機能（広告ブロック等）の導入方法
Chromeウェブストアの拡張機能をXColumnで使用するには、以下のいずれかの方法で追加します。

**方法A：Chromeからインポート（推奨）**
1.  普段お使いのChromeブラウザで、目的の拡張機能をインストールしておきます。
2.  XColumnのメニュー **「ツール」→「拡張機能の管理...」** を開きます。
3.  **「Chromeからインポート...」** をクリックします。
4.  検出された拡張機能一覧から使用したいものにチェックを入れ、「インポート」を押します。
5.  アプリを再起動すると有効になります。

**方法B：フォルダから手動追加**
1.  拡張機能のフォルダ（`manifest.json`が含まれるフォルダ）を用意します。
2.  **「ツール」→「拡張機能の管理...」** → **「フォルダから追加...」** で選択します。

## 🛠️ ビルド方法 (開発者向け)

1.  このリポジトリをクローンします。
2.  Visual Studio 2022 で `XColumn.sln` を開きます。
3.  .NET 8.0 SDK がインストールされていることを確認します。
4.  NuGet パッケージ マネージャーからパッケージを復元します（WebView2, GongSolutions.WPF.DragDrop等）。
5.  ビルドして実行します。

## 更新履歴
### v1.56.0 (2026/12/29)
- ⚙ 設定追加: 設定→動作に「左右の矢印キーでカラムを移動する」を追加しました（既定ON）。OFFにすると、左右の矢印キーはページ内の操作（文字入力中のカーソル移動など）にのみ使われます。PageUp/PageDownやCtrl + 数字キーでの操作は引き続き使えます。
- 🐛 バグ修正: チャットでメッセージを入力中に左右の矢印キーを押すと、文字入力のカーソルが動かずにカラムが移動してしまう問題を修正しました（チャット画面が埋め込み表示に変わり、入力中であることを判定できていなかったことが原因です）。

### v1.55.4 (2026/12/28)
- 🐛 バグ修正: 新しいWeb版になったアカウントで、NGワードを含むポストが非表示にならない問題を修正しました。引用元のポストの本文もNGワードの判定対象になります。
- 🐛 バグ修正: NGワードを追加・削除したときの反映処理を見直しました。NGワードから削除した語を含むポストは表示に戻るようになり、NGワードを何度も追加した際に処理が重くなっていく問題も解消しています。

### v1.55.3 (2026/12/20)
- 🐛 バグ修正: 新しいWeb版になったアカウントで、自分で作成したリストでは「リストヘッダーの簡略化」が効かない問題を修正しました（フォローしているリストは v1.55.2 で修正済みです）。
- 🚀 機能改善: 不具合の報告に添付される「画面構造の診断情報」に、リストページの画面構成（タグや属性の並びのみ。本文・表示名などは含みません）を記録するようにしました。

### v1.55.2 (2026/12/20)
- 🐛 バグ修正: X側で新しいWeb版の画面構成が再度変更されたため、「リストヘッダーの簡略化」が再び効かなくなっていた問題を修正しました。
- 🐛 バグ修正: 新しいWeb版になったアカウントで「左側メニューの非表示」をONにしても、カラム上部の「アカウントアイコン／Xロゴ／購入する」の帯が表示されたままになる問題を修正しました（その下の「おすすめ／フォロー中」のタブは表示されます）。
- 🐛 バグ修正: 新しいWeb版になったアカウントで動画のPiPボタンを押すと、Windowsの「アプリを取得してこの 'about' リンクを開く」ダイアログが表示される問題を修正しました。なお、新しいWeb版の動画のPiPボタンはXColumnでは使用できません。
- 🐛 バグ修正: カスタムCSSを設定していると、「リストヘッダーの簡略化」や「左側メニューの非表示」などの表示オプションが効かなくなる場合がある問題を修正しました。カスタムCSSはXColumnの表示オプションとは別に適用されるようになり、記述に誤りがあっても他の設定に影響しません。また、特定の記号（${）を含むカスタムCSSが適用されない問題も修正しました。
- 🚀 機能改善: 不具合の報告に添付される「画面構造の診断情報」に、XColumnのCSSが正しく適用されているかどうかを記録するようにしました。

### v1.55.1 (2026/12/18)
- 🐛 バグ修正: 新しいWeb版になったアカウントで、設定のフォントサイズを指定していると、ポスト入力欄のカーソルが入力した文字とずれた位置に表示される問題を修正しました（見えている文字とカーソルで文字サイズ・行間が揃っていなかったことが原因です）。
- 🐛 バグ修正: 新しいWeb版になったアカウントで、「リスト(一覧)」から開いたリストや別プロファイルのリストカラムなど、ページ内の移動で表示したリストで「リストヘッダーの簡略化」が効かない場合がある問題を修正しました。
- 🚀 機能改善: 不具合の報告に添付される「画面構造の診断情報」を、新しいWeb版の画面構成に対応させました。従来版と新しいWeb版のどちらで表示されているかも記録されるようになり、原因の特定がしやすくなります。

### v1.55.0 (2026/12/17)
- ✨ 機能追加: 「ヘルプ」→「不具合を報告...」を追加しました。問題の内容（必須）・再現手順・連絡先（任意）を記入して、開発者へ直接送信できます。XColumnのバージョン・OS・WebView2・ディスプレイ構成などの環境情報は自動で添付され、送信前に内容を確認できます。いたずらや誤操作による連続送信を防ぐため、送信は10分間隔・24時間あたり3回までに制限され、同じ内容は再送信できません。
- ✨ 機能追加: 不具合の報告に「画面構造の診断情報」を自動で添付するようにしました（既定ON・送信前にOFF可）。X側の仕様変更で機能が効かなくなった原因を特定するためのもので、URLのユーザー名は伏せ字にし、ポストの本文や表示名は収集しません。設定情報（カラム構成など）の添付は任意です（既定OFF）。
- 🐛 バグ修正: X が段階的に切り替えを進めている新しいWeb版になったアカウントで、「左側メニューの非表示」「リストヘッダーの簡略化」「右サイドバーの非表示」が機能しない問題を修正しました。従来版・新しいWeb版のどちらでも動作します。
- 🐛 バグ修正: 新しいWeb版になったアカウントで、「新規カラムを追加」→「リスト(一覧)」を選んでもリスト一覧が表示されない問題を修正しました。
- ⚠ 既知の問題: 新しいWeb版になったアカウントでは、NGワード、RT・リプライの非表示、画像サイズの変更、絶対時刻表示など、ポスト単位で動作する一部の機能が正しく動作しない場合があります。順次対応予定です。お気づきの点は「不具合を報告...」からお知らせください。

### v1.54.2 (2026/09/19)
- 🐛 バグ修正: 特に操作していないのに、ステータス表示が「不安定（API制限中）」になる問題を修正しました。サーバー状態の確認はログインしていない状態でAPIサーバーへ接続しているため、このとき返る429はご利用中のアカウントのAPI残数とは無関係でした。今後は、実際にカラムがAPI制限で停止・休止している場合のみ「API制限中」と表示します。
- 🐛 バグ修正: 通知件数の取得など、タイムラインの取得とは関係のない補助的な通信でAPI制限(429)が返ったときにも、カラムが自動休止してしまう場合があった問題を修正しました。自動休止の判定は、各カラムの主タイムライン（ホーム・リスト・検索など）の通信のみを対象とします。

### v1.54.1 (2026/09/05)
- 🚀 機能改善: リンク付きポストのサムネイル（リンクカード）をクリックしたとき、画像が拡大表示されるだけでリンク先を開けなかった動作を改善しました。サムネイルをクリックするとリンク先のページが開きます。開き先は設定の「外部リンクの開き方」（既定のブラウザ／PiPウィンドウ／フォーカスモード）に従います。YouTube等の動画カードは従来どおりPiPまたはフォーカスモードで再生されます。

### v1.54.0 (2026/08/15)
- ✨ 機能追加: 「ファイル」→「新規カラムを追加」に **Grok** を追加しました。Grokを専用のカラムとして常時表示しておけます。
- ✨ 機能追加: リスト上の右クリックメニューに「リストのURLをコピー」「このリストを新規カラムで開く」を追加しました。X公式サイト上でリストのURLを探す手間なく、直リンクでカラムを作成できます。
- 🚀 機能改善: リスト一覧から個別のリストを開いたとき、そのリストを履歴の起点にするようにしました。ESCや「戻る」操作でリスト一覧まで戻ってしまうことがなくなります。
- 🐛 バグ修正: ポストを開いた後にESCや「戻る」でタイムラインへ復帰すると、既読位置の復元に失敗して過去方向へ大きく飛んでしまう不具合を修正しました。復元の基準をピクセル位置から「画面上端に表示していたポスト」に変更し、画像の遅延読み込みや新着ポストの差し込みで高さが変わっても位置がずれないようにしています。あわせて、復元中に生じたズレが保存されて回を重ねるごとに悪化する問題も解消しています。
- 🐛 バグ修正: 「動画の自動再生を強制的に停止する」がONのとき、一度再生した動画をリピート再生できない・シークバーを戻しても再生が再開されない不具合を修正しました。ユーザー操作で再生した動画については以後の再生要求を許可するようにしています（スクロールによる自動再生は従来どおりブロックされます）。

### v1.53.2 (2026/08/08)
- 🐛 バグ修正: タイムラインを読んでいる最中に突然ページ全体が再読み込みされ、読んでいた位置が先頭に戻ってしまう不具合を修正しました。API制限(429)の休止画面を表示しない設定（既定）では、自動復帰時にページを再読み込みせず表示位置を保持します。あわせて、自動更新による再読み込みは、カラムにマウスカーソルが乗っているとき・入力中のとき・「未読位置を保持する」がONでスクロール中のときには行わず、30秒後に再試行するようになりました（手動更新ボタンは従来どおり即座に実行されます）。
- 🐛 バグ修正: 引用リポストに含まれる引用元ポストの画像・動画をクリックすると「このページは存在しません」と表示される不具合を修正しました（引用元ではなく、引用した側のポストのURLが使われていたことが原因です）。

### v1.53.1 (2026/07/15)
- 🐛 バグ修正: 「自動更新時にページをリロードしない (推奨)」がONでも、API制限保護の先回り停止からの復帰時に強制的にページ全体がリロードされてしまう不具合を修正しました（環境によっては約10分ごとにフルリロードが発生していました）。先回り停止からの復帰はソフトリフレッシュ（更新ボタンの自動クリック）を使用し、停止中に実際の429エラーが発生していた場合のみフルリロードします。
- 🐛 バグ修正: マルチディスプレイ環境でディスプレイを縦置き（回転）にすると、起動時にウィンドウが前回の位置へ復元されず、別のディスプレイで起動してしまう不具合を修正しました（DPIスケーリング使用時の画面外判定の誤りが原因です）。最大化状態も正しいディスプレイ上で復元されるようになります。

### v1.53.0 (2026/07/06)
- ✨ 機能追加: 設定→試験的に「ポップアップブロッカーを無効化する」を追加しました（要再起動・既定OFF）。ONにすると、「twitter画像原寸ボタン」など1クリックで複数の画像を新しいタブで開くタイプの拡張機能が、Chromeと同様にすべての画像を開けるようになります（ポップアップの制御はXColumn側で引き続き行われます）。
- 🐛 バグ修正: 設定変更後の再起動確認で「はい」を選択してもアプリが再起動されない不具合を修正しました（言語変更時の再起動も同様に修正されます）。
- 🐛 バグ修正: 再起動時にWebView2の初期化エラー（0x8007139F）や内部エラーが発生することがある問題を修正しました。新しいインスタンスは旧プロセスの終了を待ってから起動します。
- 🚀 機能改善: 設定画面からの再起動時に、現在使用中のプロファイルが維持されるようになりました。

### v1.52.1 (2026/07/03)
- 🐛 バグ修正: 自動更新の間隔を1時間（3600秒）以上に設定した際、カラムヘッダーのカウントダウン表示に時間の桁が反映されず、正しい残り時間が表示されない不具合を修正しました（1時間以上の残り時間は「時:分:秒」形式で表示します）。

### v1.52.0 (2026/06/28)
- 🚀 機能改善: 設定ウィンドウの変更を、OKを押さなくても項目を変更した時点で即座に反映するようにしました。これに伴い「キャンセル」ボタンを廃止しています（言語や動画自動再生の無効化など、再起動が必要な設定はウィンドウを閉じる際に再起動を確認します）。
- 🚀 機能改善: フォーカスモードの挙動を変更しました。一度フォーカスモードに入ると、プロフィールやハッシュタグ、ユーザーIDなどをクリックして画面が移動しても解除されず、左上の「カラム一覧に戻る」ボタン（またはESCキー）を押すまでフォーカスモードを維持します。意図せずカラム一覧へ戻ってしまう挙動を解消しました。
- 🔧 内部変更: 設定の適用処理を一元化し、設定項目を追加する際の保守性を向上させました（動作・機能に変更はありません）。

### v1.51.0 (2026/06/27)
- 🐛 バグ修正: 特定の状況で全カラムが延々とリロードを繰り返す「無限リロード」不具合を修正しました。API制限のリセット時刻（x-rate-limit-reset）が過去や直近を指す応答を受け取った際に、復帰→即再制限→再復帰…を高速で繰り返すのが原因でした。復帰待ちに最低クールダウン（60秒）と、連続再発時の指数バックオフ（最大15分）を導入して確実に収束させます。これにより、ポスト詳細からカラム一覧へ戻った直後や、休止からの復帰後に発生していた無限リロードを解消します。
- 🚀 機能改善: 「API制限を無視（自動休止しない）」設定を、429検知だけでなくAPI残数監視による先回り停止にも適用するようにしました（保護を完全に無効化）。設定をONにすると、レート制限で休止・停止中だったカラムも即座に復帰します。API残数の表示は引き続き有効です。

### v1.50.2 (2026/06/22)
- 🐛 バグ修正: API制限(429)時の休止画面が、設定で非表示にしていても表示されてしまう不具合を修正しました（既定の「非表示」が正しく機能します。保護による自動休止・自動復帰の動作は従来どおりです）。
- 🐛 バグ修正: カラムヘッダーの「戻る」ボタンが効かず、どのカラムでも履歴を戻れない不具合を修正しました。

### v1.50.1 (2026/06/21)
- 🚀 機能改善: API制限(429)時の休止画面を既定で非表示にしました（設定→動作で表示に切替可）。表示を保ったまま自動で休止・復帰します。
- 🐛 バグ修正: API制限からの自動復帰が行われない場合がある不具合を修正しました。
- 🐛 バグ修正: API残数表示が再起動時・新規カラム追加時に表示されない不具合を修正しました。
- 🐛 バグ修正: 自己更新後に旧実行ファイル(.old)が残っていても次回更新が失敗しないよう改善しました。
- 🎨 UI改善: 設定「動作」のAPI関連項目を「API / レート制限」セクションに整理しました。
- 🎨 UI改善: カラムヘッダーの「メモリ解放(🧹)」ボタンを廃止しました（↻・💤で代替）。

### v1.50.0 (2026/06/21)
- ✨ 機能追加: アプリ内自己更新機能を追加。GitHub Releases から最新版を取得し、ダウンロード→検証→再起動までをアプリ内で完結できます。更新通知ダイアログに「今すぐ更新」を追加しました。
- ✨ 機能追加: メニュー「ヘルプ」→「アップデート確認」を追加。任意のタイミングで最新版を手動確認できます。
- ✨ 機能追加: メニュー「ツール」→「429到達推定」を追加。現在のカラム構成から、無操作時にAPI制限(HTTP 429)へ達するまでの目安時間を推定します（一般アカウント基準の概算）。
- 🎨 UI改善: カラムヘッダーの自動更新アイコンの左に、現在のAPI残数を表示するオプションを追加（設定→表示でON/OFF。残数が少なくなると橙→赤で警告）。

### 過去の更新内容は添付のtxtファイルをご参照ください。

### v1.0.0 (2025/11/09)
  - 初期リリース (TweetDeskとして)

---

## ⚠️ 免責事項 (重要)
本アプリケーションは個人が開発した非公式クライアントです。X (Twitter) のAPIを使用せず、Webサイトをブラウザコンポーネントで表示・制御しています。

* **機能の保証について**: Xの仕様変更により、予告なく機能しなくなる可能性があります。
* **責任の所在**: 本ソフトウェアの使用によって生じたあらゆる損害（アカウントの制限・凍結、データの消失、PCの不具合など）について、開発者は一切の責任を負いません。
* **自己責任**: 本アプリケーションのダウンロード、インストール、および使用は、**全てユーザー自身の責任において行ってください。**

## 📄 ライセンス (License)

このプロジェクトは **MIT ライセンス** の下で公開されています。

---
---

# XColumn (English)

A simple multi-column client inspired by (old) TweetDeck. It does not use the X (Twitter) API; instead, it uses `WebView2` (the Edge rendering engine) to efficiently display multiple timelines.

## ✨ Key Features

* **Multi-Column Display**: Freely add and reorder columns such as Home, Notifications, Search, Lists, and Users.
* **Profiles**: Switch between environments with completely separated cookies and settings for each account or purpose (e.g., hobby, work).
* **Multi-Language Support**: Switch the display between Japanese and English.
* **Chrome Extensions Support**: Load extensions such as ad blockers (uBlock Origin, etc.) and style modifiers (Old Twitter Layout, etc.). You can also import them directly from Chrome on your PC.
* **Muted Words**: Hide posts containing specified keywords. Add them from the Settings screen, or from the right-click menu when text is selected.
* **Focus Mode**: Click a tweet or settings to temporarily switch to a single view, so you can concentrate on details or composing long posts.
* **Flexible Layout**:
    * **Uniform-width mode**: Automatically resize all columns to fit the window width.
    * **Fixed-width mode**: Display many columns with horizontal scrolling. Fine width adjustment is also possible.
* **Customizability**:
    * **Theme switching**: Choose the appearance from three patterns: Light, Dark, or System.
    * **Custom CSS**: Write CSS applied to all columns to fine-tune fonts and colors.
    * **Display options**: Plenty of settings to use the screen more spaciously, such as hiding the left menu, simplifying list headers, and hiding the right sidebar (Trends, etc.).
    * **Hide RT**: Hide reposts (RT) and "‚óã liked" notices on a per-column basis.

## 🛠️ Other Useful Features
* **Suspend mode (💤) & automatic rate-limit control**: Use the 💤 button at the top of a column to temporarily replace heavy pages with a lightweight standby screen and free up memory. In addition, to deal with X's API rate limit (HTTP 429), XColumn monitors each column's remaining API quota and pauses auto-refresh when it runs low, keeping the already-loaded timeline visible, then automatically resumes when the limit resets. The status is shown by header icons (low = ⚠ / paused = 🚫). (This automatic control can be turned off in Settings.)
* **Off-Timer (Auto Shutdown)**: Automatically shut down the app after it stays in the background (inactive) for a specified period.
* **Consolidated column settings**: Per-column settings (Hide RT, auto-refresh, etc.) are stored inside the gear menu — a space-saving design that keeps the layout from breaking even when a column is made narrow.
* **Keyboard shortcuts**: Move between columns with the arrow keys, jump with Ctrl + number keys, and scroll with PageUp/PageDown. Moving between columns with the arrow keys can be turned off in Settings.
* **Pause timer while active**: While you are operating the app, the auto-refresh timer is paused to prevent the timeline from scrolling on its own.
* **In-app volume control**: Adjust the volume of videos and audio across all columns at once with the slider in the toolbar.
* **Window Snap**: When moving a window, it snaps neatly to other XColumn windows or to the screen edges.
* **Server status monitoring**: Detects X server outages or restrictions and notifies you with a status icon.
* **Choose how external links open**: Choose whether links to external sites in tweets open in your default browser, a PiP window, or in-app Focus Mode.
* **Staggered auto-refresh**: Spreads out refresh timing so multiple columns don't refresh at the same moment and hit X's API limit (429). Toggleable in Settings.
* **Add site (Experimental)**: Register any web page (not just X/Twitter) as a column (enable it in the "Experimental" tab in Settings).
* **In-App Self-Update**: Fetch the latest release from GitHub Releases and perform download, verification, and restart within the app (manual check via "Help" -> "Check for Updates").
* **Show API Remaining (optional)**: Show the current API remaining quota to the left of the auto-refresh icon in the column header (toggle in Settings -> Display).
* **Rate Limit (429) Estimate**: From "Tools" -> "Rate Limit (429) Estimate", estimate how long until you'd hit the API limit (429) with no interaction, based on your current columns (a rough estimate assuming a non-Premium account).
* **Disable Popup Blocker (Experimental)**: Supports extensions that open multiple images in new tabs with a single click, such as the "twitter image original-size button" (enable in the "Experimental" tab in Settings; restart required).
* **Grok Column**: Add Grok as a dedicated column from "File" -> "Add New Column".
* **Get List URLs**: Right-click on a list to use "Copy list URL" and "Open this list in a new column". Also, when you open an individual list from the list index, that list becomes the starting point of the history, so ESC or "Back" no longer takes you all the way back to the index.
* **Report a Bug**: From "Help" -> "Report a Bug...", send a description of the problem together with your environment (version, OS, WebView2, etc.) directly to the developer. You can review what will be sent beforehand, and repeated submissions are limited automatically.

## 🖥️ System Requirements
* Windows 10 / 11
* [.NET 8.0 Desktop Runtime](https://dotnet.microsoft.com/ja-jp/download/dotnet/8.0)
* [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/ja-jp/microsoft-edge/webview2/)
    * (Typically pre-installed on the latest versions of Windows)

## 🚀 How to Use

### Download
* [v1.56.0(2026.12.29)](https://github.com/mashersan/XColumn/releases)
### Basic Operations
1.  Run `XColumn.exe`.
2.  **Profiles**: Create a new profile with the "New" button if needed (the Default profile is also available).
3.  **Add Columns**: Add the columns you need via **"File" → "Add New Column"** in the menu bar.
4.  **Reorder**: Drag and drop the handle at the top of a column (the bar displaying the URL) to change the column order.
5.  **Settings Menu**: Use the gear button (⚙️) on each column to adjust per-column width, auto-refresh interval, zoom factor, and Hide RT/Rep.
6.  **Language**: Change the language from **"Tools" → "Settings"** (applied after restart).

### Command Line Arguments
You can change the behavior by adding arguments to the end of the shortcut's "Target" field, or by running from a terminal.
* **`--profile "Profile Name"`**: Launch with the specified profile.
    * Example: `XColumn.exe --profile "Hobby"`
* **`--enable-devtools`**: Enable WebView2 Developer Tools (F12).
* **`--disable-gpu`**: Disable GPU hardware acceleration (to avoid rendering issues).

### How to Change the In-Column Theme (Background Color)
The in-column display (Light, Dark, Lights out, etc.) follows the official X (Twitter) settings and is reflected in the app.
1. From the left menu on Home, etc., select **"Settings and privacy"**.
2. Select **"Accessibility, display, and languages"** → **"Display"**.
3. Choose your preferred theme under the **"Background"** section.

### How to Install Extensions (Ad-blockers, etc.)
To use Chrome Web Store extensions in XColumn, add them using one of the following methods.

**Method A: Import from Chrome (Recommended)**
1.  Install the desired extension in your regular Chrome browser.
2.  Open **"Tools" → "Manage Extensions..."** in XColumn.
3.  Click **"Import from Chrome..."**.
4.  Check the extensions you want to use from the detected list and click "Import".
5.  Restart the app to apply.

**Method B: Manual Addition from Folder**
1.  Prepare the extension folder (the folder containing `manifest.json`).
2.  Select **"Tools" → "Manage Extensions..."** → **"Add from Folder..."**.

## 🛠️ Build Instructions (for Developers)

1.  Clone this repository.
2.  Open `XColumn.sln` in Visual Studio 2022.
3.  Make sure the .NET 8.0 SDK is installed.
4.  Restore packages from the NuGet Package Manager (WebView2, GongSolutions.WPF.DragDrop, etc.).
5.  Build and run.

## Update History
### v1.56.0 (2026/12/29)
- ⚙ Added setting: Added "Move between columns with the Left/Right arrow keys" to Settings -> Behavior (ON by default). When OFF, the Left/Right arrow keys are only used within the page (such as moving the cursor while typing). PageUp/PageDown and Ctrl + number keys keep working as before.
- 🐛 Bug fix: Fixed an issue where pressing the Left/Right arrow keys while typing a message in Chat moved to another column instead of moving the text cursor (Chat is now shown as an embedded view, and XColumn could not tell that you were typing).

### v1.55.4 (2026/12/28)
- 🐛 Bug fix: Fixed an issue on accounts using the new X web app where posts containing muted words were not hidden. The text of quoted posts is now checked against muted words as well.
- 🐛 Bug fix: Reworked how changes to muted words are applied. Posts containing a word you removed from your muted words now reappear, and the app no longer gets heavier each time you add a muted word.

### v1.55.3 (2026/12/20)
- 🐛 Bug fix: Fixed an issue on accounts using the new X web app where "Simplify list header" did not work for lists you created yourself (lists you follow were already fixed in v1.55.2).
- 🚀 Improvement: The "page structure diagnostics" attached to bug reports now record the layout of list pages (only the arrangement of tags and attributes; no post text or display names).

### v1.55.2 (2026/12/20)
- 🐛 Bug fix: X changed the layout of its new web app again, which caused "Simplify list header" to stop working once more. This has been fixed.
- 🐛 Bug fix: Fixed an issue on accounts using the new X web app where the strip with the account icon, X logo and "Subscribe" stayed visible at the top of columns even with "Hide left menu" turned ON (the "For you / Following" tabs below it remain visible).
- 🐛 Bug fix: Fixed an issue on accounts using the new X web app where pressing the PiP button on a video showed the Windows dialog "Get an app to open this 'about' link". Note that the new web app's own video PiP button cannot be used in XColumn.
- 🐛 Bug fix: Fixed an issue where setting a custom CSS could stop display options such as "Simplify list header" and "Hide left menu" from working. Custom CSS is now applied separately from XColumn's display options, so a mistake in it no longer affects other settings. Custom CSS containing the characters "${" is now applied correctly as well.
- 🚀 Improvement: The "page structure diagnostics" attached to bug reports now record whether XColumn's CSS is applied correctly.

### v1.55.1 (2026/12/18)
- 🐛 Bug fix: Fixed an issue on accounts using the new X web app where, with a font size set in Settings, the cursor in the post input box was shown out of place relative to the typed text (the visible text and the cursor did not share the same font size and line height).
- 🐛 Bug fix: Fixed an issue on accounts using the new X web app where "Simplify list header" sometimes did not work for lists reached by in-page navigation, such as lists opened from "List(automatic transition)" or list columns from another profile.
- 🚀 Improvement: The "page structure diagnostics" attached to bug reports now support the layout of the new X web app. Reports also record whether the column was showing the previous or the new web app, making causes easier to identify.

### v1.55.0 (2026/12/17)
- ✨ Feature: Added "Help" -> "Report a Bug...". Enter a description of the problem (required), steps to reproduce and contact info (optional), and send it directly to the developer. Environment information such as the XColumn version, OS, WebView2 and display configuration is attached automatically, and you can review it before sending. To prevent spam and accidental repeats, reports are limited to one every 10 minutes and three per 24 hours, and the same content cannot be sent twice.
- ✨ Feature: Bug reports now automatically include "page structure diagnostics" (ON by default; can be turned off before sending). This helps identify why a feature stopped working after a change on X's side. Usernames in URLs are masked, and post text and display names are not collected. Attaching your settings (column layout, etc.) is optional (OFF by default).
- 🐛 Bug fix: Fixed an issue where "Hide left menu", "Simplify list header" and "Hide right sidebar" did not work for accounts that have been moved to the new X web app, which X is rolling out gradually. These options now work on both the previous and the new web app.
- 🐛 Bug fix: Fixed an issue where choosing "Add New Column" -> "List(automatic transition)" did not open the list index for accounts on the new X web app.
- ⚠ Known issue: For accounts on the new X web app, some features that work on individual posts, such as Muted Words, Hide RT/Replies, image size, and absolute time display, may not work correctly. We plan to address these step by step. Please let us know via "Report a Bug...".

### v1.54.2 (2026/09/19)
- 🐛 Bug fix: Fixed an issue where the status indicator showed "Unstable (API limited)" even when you were not doing anything. The server status check connects to the API server without logging in, so a 429 returned there had nothing to do with your account's remaining quota. "API limited" is now shown only when a column is actually paused or suspended by a rate limit.
- 🐛 Bug fix: Fixed an issue where a column could auto-suspend when a rate limit (429) was returned for auxiliary requests unrelated to loading the timeline, such as fetching the notification count. Auto-suspend is now triggered only by each column's main timeline requests (Home, Lists, Search, etc.).

### v1.54.1 (2026/09/05)
- 🚀 Improvement: Clicking the thumbnail of a link card in a post previously only enlarged the image instead of opening the link. Clicking the thumbnail now opens the linked page, following the "How external links open" setting (default browser / PiP window / Focus Mode). Video cards such as YouTube still play in PiP or Focus Mode as before.

### v1.54.0 (2026/08/15)
- ✨ Feature: Added **Grok** to "File" -> "Add New Column", so you can keep Grok open as a dedicated column.
- ✨ Feature: Added "Copy list URL" and "Open this list in a new column" to the right-click menu on lists. You can now create a column from a direct link without hunting for the list URL on the X website.
- 🚀 Improvement: When you open an individual list from the list index, that list now becomes the starting point of the history, so ESC or "Back" no longer takes you all the way back to the list index.
- 🐛 Bug fix: Fixed an issue where returning to the timeline with ESC or "Back" after opening a post failed to restore your reading position and jumped far into the past. Restoration is now anchored to the post that was at the top of the view rather than to a pixel offset, so lazy-loaded images and newly inserted posts no longer shift the position. Drift introduced during restoration is also no longer saved, which previously made the problem worse with each round trip.
- 🐛 Bug fix: Fixed an issue where, with "Force disable video autoplay" turned ON, a video could not be replayed once it had finished, and playback did not resume after dragging the seek bar back. Videos you started yourself are now allowed to play again (autoplay triggered by scrolling is still blocked as before).

### v1.53.2 (2026/08/08)
- 🐛 Bug fix: Fixed an issue where the page could suddenly reload while you were reading a timeline, sending you back to the top. When the rate-limit (429) pause screen is set to be hidden (the default), the column now keeps its scroll position instead of reloading when it auto-resumes. In addition, an auto-refresh reload is no longer performed while the mouse is over the column, while you are typing, or while you are scrolled down with "Keep unread position" enabled; it retries 30 seconds later instead (the manual refresh button still acts immediately).
- 🐛 Bug fix: Fixed an issue where clicking an image or video inside the quoted post of a quote repost showed "This page does not exist" (the URL of the quoting post was used instead of that of the quoted post).

### v1.53.1 (2026/07/15)
- 🐛 Bug fix: Fixed an issue where a full page reload was forced when resuming from the proactive rate-limit pause even with "Soft Refresh (No Reload)" turned ON (in some environments this caused a full reload roughly every 10 minutes). Resuming from a proactive pause now uses soft refresh (auto-clicking the in-page refresh button); a full reload is used only when an actual 429 error occurred while paused.
- 🐛 Bug fix: Fixed an issue on multi-display setups where, after rotating a display to portrait, the window was not restored to its previous position on startup and instead appeared on the other display (caused by incorrect off-screen detection under DPI scaling). The maximized state is now also restored on the correct display.

### v1.53.0 (2026/07/06)
- ✨ New feature: Added "Disable popup blocker" to Settings -> Experimental (restart required, OFF by default). When ON, extensions that open multiple images with a single click (such as the "twitter image original-size button") can open all images in new tabs, just like in Chrome (popups are still controlled by XColumn itself).
- 🐛 Bug fix: Fixed an issue where choosing "Yes" in the restart confirmation after changing settings did not actually restart the app (this also fixes the restart after a language change).
- 🐛 Bug fix: Fixed an issue where a WebView2 initialization error (0x8007139F) or an internal error could occur on restart. The new instance now waits for the previous process to exit before starting up.
- 🚀 Improved: Restarting from the Settings window now keeps the currently active profile.

### v1.52.1 (2026/07/03)
- 🐛 Bug fix: Fixed an issue where, when the auto-refresh interval was set to one hour (3600 seconds) or longer, the countdown in the column header did not include the hours digit and showed an incorrect remaining time (remaining times of one hour or longer are now shown in "h:mm:ss" format).

### v1.52.0 (2026/06/28)
- 🚀 Improved: Settings now apply the moment you change an item, without pressing OK. Accordingly, the "Cancel" button has been removed (settings that require a restart, such as language and force-disabling video autoplay, are confirmed when you close the window).
- 🚀 Improved: Changed Focus Mode behavior. Once you enter Focus Mode, it no longer exits when you click a profile, hashtag, or user ID and the page navigates; it stays in Focus Mode until you press the "Back to Columns" button at the top-left (or the ESC key). This resolves the unintended return to the column list.
- 🔧 Internal: Unified the settings-apply logic to improve maintainability when adding new settings (no change to behavior or features).

### v1.51.0 (2026/06/27)
- 🐛 Bug fix: Fixed an "infinite reload" issue where, under certain conditions, all columns would keep reloading endlessly. It was caused by responses whose rate-limit reset time (x-rate-limit-reset) pointed to the past or the immediate future, making a column resume and immediately get limited again in a tight loop. Resuming now enforces a minimum cooldown (60s) and an exponential backoff (up to 15 minutes) on repeated re-trips, so it reliably settles. This resolves the infinite reload seen right after returning from a post detail to the column list, or after resuming from suspend.
- 🚀 Improved: The "Ignore API rate limit (don't auto-suspend)" setting now also applies to the proactive pause based on remaining-quota monitoring, not just 429 detection (protection is fully disabled). Turning it on immediately resumes any columns that were suspended/paused by a rate limit. The remaining-quota display stays available.

### v1.50.2 (2026/06/22)
- 🐛 Bug fix: Fixed an issue where the rate-limit (429) pause screen could appear even when it was set to be hidden. The default "hidden" setting now works correctly (automatic pause/resume protection is unchanged).
- 🐛 Bug fix: Fixed an issue where the "Back" button in the column header did nothing, so no column could navigate back in history.

### v1.50.1 (2026/06/21)
- 🚀 Improved: The rate-limit (429) pause screen is now hidden by default (switchable in Settings -> Behavior). Columns pause/resume automatically while keeping the timeline visible.
- 🐛 Bug fix: Fixed an issue where a column could fail to auto-resume after a rate limit.
- 🐛 Bug fix: Fixed an issue where the API remaining count did not appear after restart or when adding a new column.
- 🐛 Bug fix: Made self-update more robust when a leftover old executable (.old) remains, so the next update no longer fails.
- 🎨 UI: Grouped API-related options in Settings -> Behavior under a new "API / Rate Limit" section.
- 🎨 UI: Removed the "Clear memory (🧹)" button from the column header (use ↻ or 💤 instead).

### v1.50.0 (2026/06/21)
- ✨ New feature: Added an in-app self-update feature. It fetches the latest release from GitHub Releases and handles download, verification, and restart within the app. An "Update now" choice was added to the update notification dialog.
- ✨ New feature: Added "Help" -> "Check for Updates" to manually check for a newer version anytime.
- ✨ New feature: Added "Tools" -> "Rate Limit (429) Estimate", which estimates how long until you'd hit the API limit (HTTP 429) with no interaction, based on your current columns (a rough estimate assuming a non-Premium account).
- 🎨 UI: Added an option to show the current API remaining quota to the left of the auto-refresh icon in the column header (toggle in Settings -> Display; turns orange then red as it runs low).

### For the full past update history, please refer to the attached .txt file.

### v1.0.0 (2025/11/09)
  - Initial release (as TweetDesk).

---

## ⚠️ Disclaimer (Important)
This application is an unofficial client developed by an individual. It does not use the X (Twitter) API but displays and controls the website using browser components.

* **No Warranty**: Features may stop working without notice due to changes in X's specifications.
* **Liability**: The developer assumes no responsibility for any damages (account restrictions/freezing, data loss, PC malfunctions, etc.) arising from the use of this software.
* **Use at Your Own Risk**: Download, installation, and use of this application are **entirely at the user's own risk.**

## 📄 License

This project is released under the **MIT License**.