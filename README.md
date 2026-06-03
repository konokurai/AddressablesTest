Unity Addressables の動作検証用プロジェクトです。

Addressables からのアセット読み込み、リモートカタログの追加、読み込んだ画像のローカル保存と再読み込みを確認するためのサンプルを含んでいます。

## 環境

- Unity: `2021.3.7f1`
- Addressables: `1.21.19`
- 主な追加パッケージ
  - `UniTask`
  - `UniRx`
  - `VContainer`
  - `TextMesh Pro`

## 検証できること

- Addressables のキー指定による `Sprite` / `GameObject` 読み込み
- `AsyncOperationHandle` の保持と解放
- リモートカタログの読み込み
- 読み込んだ `Sprite` の PNG 化とローカルファイル保存
- ローカルに保存した画像ファイルからの `Sprite` 復元
- Editor メニューまたは CI からの Addressables ビルド実行

## 主なシーン

### `Assets/Scenes/TestScene.unity`

Build Settings で有効になっている検証シーンです。

`test_image` を Addressables から読み込み、2つの `Image` に表示します。Release ボタンで読み込んだハンドルを解放します。

### `Assets/Scenes/SampleScene.unity`

Build Settings では無効になっています。

ページ切り替え付きの検証シーンで、Sprite の RAM / ROM キャッシュ確認、ローカル保存済み画像の一覧表示、`MoveTest` Prefab の読み込み確認に使います。

## Addressables

登録済みの主な Addressable キーは次の通りです。

- `MikiHoshii`
- `TsubasaIbuki`
- `MoveTest`
- `test_image`
- `Assets/Scenes/SampleScene.unity`

リモートビルド / ロードパスは Addressables の Profile で管理されています。

- `Default`
  - Remote Build Path: `ServerData/[BuildTarget]`
  - Remote Load Path: `http://[PrivateIpAddress]:[HostingServicePort]`
- `Test`
  - Remote Build Path: `ServerData/`
  - Remote Load Path: `http://localhost:8001/`

`AddressableTest` ではリモートカタログ URL がコード内に定義されています。検証環境を変える場合は、`HTTPS` と `ResourceFileName` を確認してください。

## 使い方

1. Unity `2021.3.7f1` でプロジェクトを開く
2. `Window > Asset Management > Addressables > Groups` を開く
3. 必要に応じて Addressables の Profile を選択する
4. `Assets/Scenes/TestScene.unity` または `Assets/Scenes/SampleScene.unity` を開いて Play する

## Addressables のビルド

Editor から実行する場合:

```text
Tools > AddressableBuild
```

CI などから実行する場合は、次のメソッドを呼び出します。

```csharp
CustomAddressablesBuild.BuildAddressables()
```

現在の `CustomAddressablesBuild` は、`AddressableAssetSettings.BuildPlayerContent()` の実行後に `AddressableAssetSettings.CleanPlayerContent()` を呼び出します。生成した AssetBundle やカタログを残したい場合は、`CleanContent()` の呼び出しを調整してください。

## ローカル保存の仕様

読み込んだ `Sprite` は PNG に変換され、次の配下に `.bytes` として保存されます。

```text
{Addressables.RuntimePath}/Asset/
```

`SampleScene` のローカル読み込み画面では、このフォルダ内のファイルを列挙して再読み込みします。

