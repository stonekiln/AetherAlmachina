# SPELs-DIecast

SPEL は `Scopes`、`Prefabs`、`Events`、`Lifetimes` の頭文字です。末尾の `s` を加えて「スペルズ」と読みます。DIecast は依存性注入（DI）と、金型で形を作るダイキャスト（die-cast）に由来します。

## 名前空間の深さの規則

利用者のコードが型名を書く型は `DIecast.<柱>`（深さ2）に置き、`using` を短く保つ。型名を書かず、プロパティの戻り値や内部処理として触れるだけの型は、機能ごとの下位名前空間（深さ3、さらにその部品は深さ4）に置く。

- 型名を書く型: 基底クラス、実装するインターフェイス、属性、コールバックの引数、注入・購読・発行する型、拡張メソッドを定義する型（`using` が無いと呼べない）、`Factory` のようにフィールドの型として書く型。
- 型を足すときは、利用者が名前を書くかで置き場所を決める。浅い名前空間は増やさない。
- `Factory<TDelegate>`・`PooledFactory<TDelegate>` は保存済みの Prefab・カタログに、アセンブリ名（`DIecast.Runtime`）を含む完全名（`DIecast.Prefabs.Factory`1[[System.Func`2[...]]], DIecast.Runtime`）が残るため、名前空間もアセンブリも動かさない。0.5.0 で型名が変わったので、事前生成（Rebuild open scenes、Play 直前・ビルド直前にも自動）のやり直しが必要。`MoldMetadata`・`PrefabCatalog`・`MoldSceneBootstrap` は Script の GUID で参照されるので、名前空間を変えても保存データは壊れない（`m_EditorClassIdentifier` は表示用）。

## 名前空間の一覧

| 名前空間 | 役割 | 型 |
|---|---|---|
| `DIecast.Scopes` | 個体ごとの DI スコープの構築、依存の注入、所有関係 | `LifetimeObject`、`IInjectable`、`InjectableResolver`、`ContainerInstaller`、`ComponentRegister`、`IOwnershipTracker`（`LifetimeOwnership` は非推奨） |
| `DIecast.Scopes.Roots` | シーンの根になるスコープ（Bootstrap が作る） | `RootLifetimeScope` |
| `DIecast.Prefabs` | Factory による生成、Mold の指定 | `MoldAttribute`、`Factory<TDelegate>`、`PooledFactory<TDelegate>`、`IMoldFactory`、`ILifetimeSpawner`、`SpawnerBuilder`、`MoldObjects` |
| `DIecast.Prefabs.Molds` | Prefab に焼き付ける生成情報とシーンの起動処理 | `MoldMetadata`、`FactoryBinding`、`MoldSceneBootstrap` |
| `DIecast.Prefabs.Catalogs` | シーンから到達できる Mold の一覧と、そのパス | `PrefabCatalog`、`MoldPath` |
| `DIecast.Prefabs.Catalogs.Entries` | カタログの 1 行分のデータ | `MoldEntry`、`MoldDependency` |
| `DIecast.Prefabs.Spawning` | スポナーへ生成情報を注入する内部処理 | `SpawnerInjector` |
| `DIecast.Events` | 型付きのイベント通信、要求と応答、DI 登録 | `EventObject`、`RequestEvent`、`ResponseEvent`、`EventPort`、`EventExchanger`、`EventExchangerObservable`、`EventHubAttribute`、`BuilderExtensions`、`EventBusExtensions` |
| `DIecast.Events.Registration` | EventHub の検査と登録計画 | `EventHubMetadata`、`EventHubRegistrationPlan` |
| `DIecast.Lifetimes` | 使用期間の購読と、使用開始・終了の要求 | `UsageLifetime`、`UsageLifetimeExtensions`、`ViewContext`、`SubscriptionContext`、`IViewUpdatable`、`IUsageSubscriber`、`IReleasable`、`ISubscriberComponent`、`IViewUpdater`、`ISubscribingViewUpdater`、`LifecycleEventHub`、`EndRequest`、`DestroyRequest`、`SpawnRequest` |
| `DIecast.Lifetimes.Lifecycle` | 使用開始・終了を進める内部処理 | `LifecycleRunner`、`LifecycleState`、`LifecycleParticipants` |
| `DIecast.Lifetimes.Lifecycle.Phases` | 段階ごとの完了通知 | `LifecycleCompletion`、`CompletionPhase` |
| `DIecast.Lifetimes.Pooling` | 返却と再利用 | `LifetimePool`、`LifetimeArguments` |
| `DIecast.Lifetimes.Pooling.Storage` | プールの貸出・待機の保管 | `LifetimePoolStorage` |
| `DIecast.Editor` | Mold の焼き付け、ビルド・再生前の検証、プロジェクト設定 | `MoldBaker`、`MoldSettings`、`MoldBuildGuard`、`MoldPlayGuard` |
| `DIecast.Editor.Processing` | アセット・シーン・ビルドへの処理 | `MoldAssetPostprocessor`、`LifetimeSceneProcessor`、`EventHubLinkerProcessor` |
| `DIecast.Editor.Inspectors` | Inspector、ウィンドウ、Project Settings の画面 | `MoldMetadataInspector`、`PrefabCatalogInspector`、`MoldCatalogWindow`、`MoldSettingsProvider` |

Editor のテストは `DIecast.Editor` に置く。パッケージには含めず、SPELs-DIecast 自体のテストは専用リポジトリ（stonekiln/SPELs-DIecast の `Assets/Tests`）にある。このプロジェクトには、ゲームの型に依存するテスト（`PoolingComponentUnityTests`、`ResourceUsageTests`、`GameEventHubTests`）だけが残る。

`LifetimeObject` は DI スコープを作る基底型です。`UsageLifetime` は生成された個体の1回分の使用期間を表し、プールから同じ個体を取り出すたびに区切り直します。

**Mold** は「パラメータ注入前の抽象化プレハブ」です。Prefab に生成情報を焼き付けておき、Factory が引数を渡して個体を構成します。名前空間では `Prefabs` から探せ、API では `Mold` がこの用途を示します。[Mold と Factory](MoldFactories.md)

[使用開始・終了](Lifecycle.md) · [プーリング](Pooling.md)
