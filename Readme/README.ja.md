# Adaptable Dialog Analyzer 可適応型対話アナライザー

このプログラムは、[SekaiTools](https://github.com/BLACKujira/SekaiTools) の会話統計ロジックを切り出して汎用化したものです。Unity エディター上で使用する必要があり、必要な Unity バージョンは `2022.3.62f3c1` です。

![MentionCountEditor](Image/MentionCountEditor.png)

**本プログラムはローカライズに対応していません。**

## 使用方法

1. `Assets/Scenes/CharacterEditor.unity` シーンを開きます。
2. 必要なキャラクター定義とニックネーム定義を、シーン内の `SceneBase` にある `Global Config` コンポーネントに設定します。
3. `Assets/Windows` から必要な機能を選び、シーンにドラッグします。
4. ウィンドウに必要なアダプターコンポーネントを追加し、ウィンドウ内のコンポーネント参照を設定します。
5. `Play` ボタンをクリックしてプログラムを実行します。

基本の流れ：まず会話を集計して言及マトリクスを生成し、次にチャプターセレクターや会話マーキングウィンドウで手動修正します。最後にエディターやバッチ処理ウィンドウで保存・検査・エクスポートを行います。ワークフローの中で紹介動画を生成することもできます。

このプログラムは機能が細かく分かれすぎているため、各ウィンドウの使い方を詳しく説明できません。[Unity MCP](https://github.com/CoplayDev/unity-mcp) をインストールし、AI エージェントと組み合わせて使うことをおすすめします。

## 機能一覧

以下では、シーンに直接ドラッグし、設定後にそのまま実行できる入口ウィンドウのみを掲載しています。チャプター選択、会話マーキング、複数キャラクター選択、整数入力などのウィンドウは、これらの入口ウィンドウから必要に応じて開かれるため、個別には掲載していません。以下の名前では `.prefab` 拡張子を省略しており、`ObsoleteB` は含みません。

### 集計・取り込み

- `CharacterMentionCounter` — 読み込んだチャプターをキャラクターのニックネーム定義に基づいて走査し、キャラクター間の言及を集計します。進捗をリアルタイムで表示し、チャプターごとに `.mcm` データとして保存します。
- `ObjectMentionCounter` — `ObjectNameDefinition` を使ってチャプターを走査し、発話者ごとに指定オブジェクトへの言及を集計します（1行につき各ルール1回）。`.omcm` として保存します。
- `ObjectMentionCounterMuti` — 上記と同様ですが、同じ行内の複数一致とその位置を保持し、`.omcmm` として保存します。出現回数別の集計に使います。

### 結果の確認と手動修正

- `MentionCountEditor` — キャラクター言及のメイン画面です。発話者ごとに言及総数を確認し、チャプター選択、会話マーキング、多義ニックネーム、差分チェックなどの子ウィンドウを開けます。変更の保存、一致した台詞のエクスポート、ニックネーム定義のエクスポートも行えます。
- `ObjectMentionCountEditor` — オブジェクト言及のメイン画面です。発話者を選んでオブジェクト言及回数を確認し、単一キャラクター、複数キャラクター、曖昧さの処理などの子ウィンドウを開けます。変更も保存できます。
- `DialogueViewer` — 読み取り専用のチャプタービューアーです。チャプターの台詞を会話バブルで順番に表示し、原文の確認に適しています。

### バッチ処理とツール

- `GenerateMentionedCountDiff` — 新旧2つのキャラクター言及データを比較し、回数の変化、追加・削除された一致、ヒットしたルールを `diff.json` に出力します。
- `GenerateMentionedCountSample` — 「発話者 → 言及されたキャラクター」ごとに台詞を均等にサンプリングし、各組み合わせで最大 `samplePerSpeaker` 件を取り、キャラクターごとに JSON として保存します。
- `GenerateOMCResult` — オブジェクト言及の集計結果（キャラクター、言及回数、台詞数）を JSON としてエクスポートします。
- `GenerateOMCMResult` — 複数回のオブジェクト言及の集計結果を JSON としてエクスポートします。
- `MentionedDensityCounter` — 「台詞の長さに対する言及キャラクター数」の比率が高い台詞を集計し、絞り込んだ上位の結果を JSON として保存します。
- `PasteMarkedUnidentifiedMentions` — あるデータで曖昧さを解消したマーキングを、同じチャプターを持つ別のデータにコピーし、コピー先のデータを保存します。
- `ProjectSekai_CoAppearedCounter` — Project Sekai のストーリーを対象に、同じシーンに登場するキャラクターの全ペアを集計し、チャプターごとに JSON を出力します。
- `ProjectSekai_MeetCounter` — Project Sekai のストーリーを対象に、連続する会話のキャラクターの組み合わせを集計します。場面転換でリセットし、チャプターごとに JSON を出力します。
- `ConventToSekaiToolsNCM` — `.mcm` マトリクスを、[SekaiTools](https://github.com/BLACKujira/SekaiTools) が読み込める `.ncm` マトリクスに変換します。
- `UpdateMCMChapterInfo` — 現在のチャプターデータでキャラクター言及マトリクス内のチャプター情報を更新し、変更があるファイルを保存します。
- `MentionedCountMatrixMerger` — すべてのチャプターのキャラクター言及マトリクスを1つのグローバルな集計表に統合し（各組み合わせの総数で上書き）、JSON として保存します。
- `SpineAtlasPreviewCapturer` — 同じ骨格を共有し、異なるアトラスを使う Spine モデルのアトラスを切り替えて指定アニメーションを再生し、プレビューを画像としてフォルダーに保存します。

### Pixiv データツール

- `Pixiv_EscapedTagDetector` — タグディレクトリ配下の illust、manga、novel レスポンスを走査し、作品のタグにディレクトリ名の対象タグがすべて含まれているかを確認します。エスケープされたタグを含む可能性がある作品を通知します。
- `Pixiv_SearchResponseMerger` — 検索レスポンスのセットをまとめて順番に並べ、ProtoBuf ファイルとしてシリアライズします。
- `Pixiv_SearchResponseIntegrityCheck` — 各タグディレクトリのページ分割レスポンスを検査し、空レスポンス、エラー、`lastPage` の変化、`total` の減少、最大ページ番号とファイル名の不一致などを記録します。ログの保存も可能です。
- `Pixiv_SearchResponseIntegrityCheck 1` — 整合性チェック用の補助プレハブです。実際には `Pixiv_SearchResponseOutput` がアタッチされており、統合後の作品と小説を1件ずつ Console に出力します。
- `Pixiv_SearchResponseComparator` — 2つの検索レスポンスを比較し、双方に不足している作品 ID と対応する日付範囲を出力します。
