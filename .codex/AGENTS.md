# Codex 作業指示

## 対象範囲

- このプロジェクトで「Scripts」と言われた場合は `Assets/Project/Scripts` を指す。
- 外部コードや生成物は原則として編集しない。特に `Assets/Plugins`, `Assets/TextMesh Pro`, `Library`, `Packages` はユーザーから明示された場合だけ触る。
- Unity の `.meta` ファイルは、ファイルの追加・移動・削除に伴って必要な場合だけ扱う。

## コメントと命名

- 機能、変数、クラス、リファクタリング案を提案するときは、必要なら同時に適切なコメントも提案する。
- コメントは「何をしているか」より「なぜその設計なのか」「ゲーム仕様上どういう意味か」を優先する。
- 自明な処理に説明コメントを増やしすぎない。
- 変数名は `log`, `data`, `type`, `flag`, `number` のような汎用名を避け、イベントやゲーム仕様が分かる名前にする。
  - 例: `log` -> `drawEvent`, `selectEvent`, `damageEvent`, `lockOnRequest`
  - 例: `flag` -> `isSelected`, `isActive`
  - 例: `number` -> `count`, `cardCount`, `slotCount`

## 名前空間と配置

- ゲーム内で使うコードのルート名前空間は `AetherAlmachina` を維持する。
- `Runtime` / `Editor` はフォルダや asmdef の役割名として使ってよいが、名前空間はプロジェクト名から始める。
- Editor 拡張専用コードはゲーム実行時コードから分離する。
- SPELs-DIecast の名前空間は `DIecast.Scopes`、`DIecast.Prefabs`、`DIecast.Events`、`DIecast.Lifetimes` に分ける。Editor 拡張・テストには `DIecast.Editor` を使う。利用者のコードが型名を書く型は `DIecast.<柱>` に、書かない内部の型は機能ごとの下位名前空間（深さ3〜4）に置く。各機能の所属と規則は `Docs/SPELs-DIecast.md` を参照する。

## SPELs-DIecast の前提

- SPELs-DIecast は、専用リポジトリ（stonekiln/SPELs-DIecast、`Packages/com.stonekiln.spels-diecast`）の UPM パッケージで、`Packages/manifest.json` に OpenUPM の版番号（`1.3.0`）を指定している。実行時は `Runtime`、Editor 拡張は `Editor`。ここには置かれず、読み取り専用の `Library/PackageCache` に展開される。DI + イベント駆動フレームワークである。
- SPELs-DIecast は VContainer の DI スコープと R3 のイベントを併用する。
- SPELs-DIecast 自体のテストは専用リポジトリ（stonekiln/SPELs-DIecast の `Assets/Tests`）にある。ここ（`Assets/Project/Tests`）には、ゲームの型に依存するテストだけを置く。
- Mold を置くフォルダは `ProjectSettings/SPELs-DIecast.json` の `prefabRoot` で決まる（このプロジェクトは `Assets/Project/DIecastMolds`）。生成物のカタログは `Assets/SPELs-DIecast/Generated`（1.2.0 からは `generatedRoot` で変えられる。このプロジェクトは既定のまま）で、コミットする。
- `Assets/Project/DIecastMolds` の下には、Mold として扱う Prefab（`MoldMetadata` が付くもの）だけを置く。Mold の Prefab の中に入れ子で入れる Prefab（PlayerUI など）や、スコープを持たない普通の Prefab は `Assets/Project/Prefabs` など Mold のフォルダの外に置く。Mold の中に Mold を入れ子にすると、事前生成（SPELs 0.6.0）と置いた Mold の検査（0.3.1）が止まる。ビルドには、シーンや Mold から参照される Prefab だけが入るので、Resources へ入れる必要はない。
- 入力の貸出は Stage の寿命に合わせる（フォルノの方針）。シーンのルートの子は Stage の Mold にし、入力専用の親 Mold は置かない。Stage の Mold の子に `InputSystemHost` と `InputMapRequester` を置き、`StageLifetime` で登録する。ゲーム側の部品は Action を購読してゲームのイベントに変換するだけにし、Map の貸出などの SPELs の機能を持ち込まない。
- 機能単位のイベントは `EventPort<TEvent>` を Singleton 登録し、必要なスクリプトへ DI で注入する。
- 全てのイベントメッセージは `DIecast.Events.EventObject` を継承する record として定義する。
- Request/Response 型のイベント連結には `EventExchanger<TReq, TRes>` と `Switch` 拡張を使う。

## DI 設定の置き場所

- DI コンテナの設定は `Assets/Project/Scripts/DependencyConfig` に置く。
- DI スコープごとにフォルダを分ける。
  - Stage スコープ: `DependencyConfig/Stage`
  - Entity スコープ: `DependencyConfig/Entity`
  - Card スコープ: `DependencyConfig/Card`
  - ActPointer スコープ: `DependencyConfig/ActPointer`
- イベント定義は各スコープの `Event` フォルダに置く。
- スコープ固有の `LifetimeObject` 派生クラスは、該当スコープのフォルダに置く。

## SPELs-DIecast で機能を追加するときの手順

1. まず、その機能がどの DI スコープに属するかを決める。
2. 新しいイベントが必要なら、該当する `DependencyConfig/<Scope>/Event` に `EventObject` 派生 record を追加する。
3. イベントを使う場合は、該当する Installer で `builder.RegisterEvent<TEvent>()` を追加する。
4. 複数の EventPort をまとめて注入したい場合は、既存の `ActionEventHub`, `ResourceUpdateEventHub`, `DeckDrawEventHub` のような hub record を使う。
5. MonoBehaviour が依存解決を受ける場合は `IInjectable` を実装し、`Injection(InjectableResolver resolver)` 内で `resolver.Inject(out value)` または `resolver.GetComponent<T>()` を使う。
6. Hierarchy 上の Component を登録する場合は、`LifetimeObject.Register(ComponentRegister register)` で `register.ComponentInChild<T>()` を使う。表示上の親変更は `IViewUpdatable.UpdateView(ViewContext)` で行い、元Lifetimeの管理が必要なオブジェクトは注入した `IOwnershipTracker.Track()` に登録する（`LifetimeOwnership` は 1.3.0 で非推奨。既存の `UIChildMark` はまだ旧型を使う）。
7. Prefab を生成してスコープを作る場合は `ILifetimeSpawner.SpawnConfigure(SpawnerBuilder builder)` で `builder.Register()`（Mold の `MoldMetadata` が持つスコープ型で生成）か `builder.Register(prefab)` を使う。プールの有無は Factory フィールドの型で決める（`Factory<TDelegate>` は使用終了で破棄、`PooledFactory<TDelegate>` はプールへ返却。保持数は `Inject(out f, maxRetained: n)`、既定64）。呼び出しはどちらも `Spawn`。スコープ型は Mold の Inspector で設定し、スコープ型のクラスに `[MoldArgument(typeof(T))]` で引数の型を宣言して Factory の引数と一致させる。シーンに置く Mold（Stage など）は、置いたまま Root の子スコープとして起動する。

## Lifetime とイベント購読

- `LifetimeObject` はスコープの作成、DI 登録、Injectable への注入、子オブジェクトの有効化を管理する。
- `Injection`は依存インスタンスの代入だけにする。使用開始はスコープ内の全対象をInjection → Injected → UpdateView → UpdatedView → Subscribe → Subscribed → 表示有効化の順に進める。必要な完了処理は各完了通知の `Subscribe(Action)` で登録する。同期コールバックの例外は開始処理に戻る。必要なインターフェイスだけを実装する。
- 使用ごとの購読は `Subscribe(SubscriptionContext context)` 内で `.AddTo(context.Lifetime)` に登録する。登録済みの購読を解除してから `Release` を実行する。個体全体の寿命が必要な購読は `AddTo(this)` を使える。
- `LifecycleEventHub`はRootと各LifetimeObjectに自動登録される。End要求（旧Release要求）は `PooledFactory` で生成した個体をプールへ返し、それ以外は最終破棄する。Destroy要求は最終破棄、Spawn要求は既存ファクトリーの実行を行う。プールは親スコープとファクトリーごとに分け、空なら新規生成する。詳細は `Docs/Pooling.md` を参照する。
- ActivePoint、BindPoint、EndPoint、resolver.Bindは廃止。詳細と使用例は `Docs/Lifecycle.md` を参照する。

## C# の波括弧（制御文のネスト）

規則の正本は共有リポジトリ stonekiln/DIVFactorAIWorkSpace の `AGENTS.md`「C# の波括弧（制御文のネスト）」（2026-11-28 にフォルノが決定、記録 claude-0011）。ここには要点だけ写す。食い違ったら正本に合わせる。

- 制御文（`if`・`else if`・`else`・`for`・`foreach`・`while`・`do`・`using`・`lock`・`switch`）の本体に別の制御文が入る（ネストする）場合、**外側は波括弧を必ず付け、本体を改行する。** ネストした制御文の外側の波括弧省略は禁止。
- 内側の制御文は、本体が1文なら波括弧を省略してよい。本体が複数の文、または内側がさらに制御文を含む場合は、その内側も「外側」にあたるので波括弧を付ける。
- ネストでない1段の制御文は、波括弧を付けることを推奨する。省略してよいのは本体が1文のときで、1行に収めるか、本体を次の行に1段字下げする。
- `else if` はネストに数えない。ラムダ式・ローカル関数の本体は別の本体とみなし、外側の制御文のネストに数えない。
- 既存コードは触った範囲で規則に合わせる。範囲外の書式直しだけの変更は、利用者から頼まれない限り混ぜない。

```csharp
// 悪い例: 外側の foreach が波括弧なしで if を含む（禁止）
foreach (string path in imported)
    if (path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
        externalChange |= !WrittenPrefabs.Remove(path);

// 良い例: 外側に波括弧を付け、内側は1文なので省略してよい（413933f の書き方）
foreach (string path in imported)
{
    if (path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
        externalChange |= !WrittenPrefabs.Remove(path);
}

// 良い例: 内側が複数の文なら内側にも波括弧を付ける
foreach (MonoBehaviour component in metadata.Components)
{
    if (component)
    {
        EditorGUILayout.ObjectField(component.GetType().Name, component, typeof(MonoBehaviour), true);
        EditorGUILayout.LabelField("  " + contracts, EditorStyles.wordWrappedLabel);
    }
}
```

## 既存コードを変更・レビューするときの注意

1.  既存の SPELs-DIecast の流れを崩さない。新しい Singleton や static 状態を増やす前に、既存の EventPort + DI で表現できないか確認する。
2.  関数など機能はイベントでラップし、インジェクトによって外部に呼び出すこと。
3.  外部に露出する役割が単一であるように実装すること。
4.  原則クラスのメンバはprivateととし、外部からアクセス可能とする場合はゲッターなど読み取り専用にすること。
5.  原則一つのクラスに対して二つ以上のpublicメソッドを実装してはならない。
6.  但し第5則より第3則を優先し、複数あっても役割が単一である場合はその限りではない。(特にSPELs-DIecast由来のインターフェイスなど初期化や生成に必ず必要なメソッドは第5則に抵触するメソッドとしてカウントしなくて良い)
7.  DependencyConfig を変更したら、そのイベントや Component がどの Runtime クラスで注入されるかまで確認する。
8.  SPELs-DIecast 本体は基盤コードなので、ゲーム機能追加のために安易に変更しない。変更する場合は専用リポジトリ（stonekiln/SPELs-DIecast）で行い、タグを付けて OpenUPM に公開したあと、このプロジェクトの `Packages/manifest.json` の版番号を上げる。Unity で依存関係を解決し、更新された `Packages/packages-lock.json` もコミットする。ここの `Library/PackageCache` 内は直接編集しない（再取得で消える）。影響範囲を広めに確認する。
9.  コメント、変数名、フォルダ構成のリファクタリングは、Unity の serialized reference や inspector 表示に影響する可能性を考慮する。
