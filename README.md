# CodexBatch

CodexBatch は、Codex に繰り返し頼む作業を自動実行する、自分用の Windows バッチです。プロンプトと処理手順は C# のオペレーションに直接書きます。タスクの追加や指示の変更は、ソリューション内のコードを編集して再ビルドするだけです。プロンプト用のファイルや独自のスクリプト書式を管理する手間がありません。

## 実行の流れ

タスク スケジューラなど、外部の仕組みから数分ごとに実行ファイルを引数なしで起動する想定です。CodexBatch 自体は起動された分の処理を終えると終了します。

1. Codex CLI から利用枠を取得します。取得できた各枠について、次のリセットまでの時間に応じた下限を残量が下回っていないか確認します。
2. 利用枠に余裕があれば、登録済みのオペレーションからランダムに1件を選んで実行します。
3. この処理を1回の起動につき最大30回繰り返します。利用枠が基準を下回った場合や、実行できるオペレーションがない場合、処理中にエラーが発生した場合は、その回の実行を打ち切ります。

## オペレーションを追加する

1. [`Operation_Test.cs`](HLTConsole/HLTConsole/Operations/Operation_Test.cs) を参考に、`Operations` フォルダに C# クラスを追加します。プロンプトや、ファイルの確認・条件分岐などの処理をクラスに書きます。
2. [`OperationServer.cs`](HLTConsole/HLTConsole/OperationServer.cs) の `GetOperations()` に、追加したオペレーションの呼び出しを登録します。初期状態では登録が空です。試しに動かす場合は、`Operation_Test` のコメントアウトされた登録を1件有効にします。
3. `Release | x86` で再ビルドします。

[`Test0001.cs`](HLTConsole/HLTConsole/Tests/Test0001.cs) の `Test01()` に、Codex に指示を送る最小限のサンプルがあります。`CodexService.Execute(...)` は単発で指示を送り、`CodexService.Session` を `using` で開くと、複数の指示を同じチャットに送れます。サンプルでは「現在地を聞かれたら東京と答えて」と伝え、続けて「ここは何処ですか？」と尋ねています。

## ビルドと実行

1. Windows に .NET Framework 4.8 と Codex CLI の Windows 版を用意し、Codex CLI の認証を済ませます。CodexBatch は `PATH` とユーザー用の npm フォルダから `codex.exe` を探します。
2. Visual Studio 2022 と .NET Framework 4.8 のターゲティングパックを用意し、[`HLTConsole.sln`](HLTConsole/HLTConsole.sln) を開きます。オペレーションを登録してから、`Release | x86` でビルドします。
3. ログ出力先の `C:\temp\CodexBatch_Log` を作成します。Codex の既定の作業フォルダは `C:\temp` です。オペレーションから指示を送る際は、別の既存フォルダも指定できます。
4. リポジトリのルートから、ビルドした実行ファイルを引数なしで起動します。

   ```powershell
   .\HLTConsole\HLTConsole\bin\Release\HLTConsole.exe
   ```

実行状況、Codex に送ったプロンプト、Codex の応答は、コンソールと `C:\temp\CodexBatch_Log\CodexBatch.log` に出力されます。
