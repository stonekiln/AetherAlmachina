# SPELs-DIecast

SPEL は `Scopes`、`Prefabs`、`Events`、`Lifetimes` の頭文字です。末尾の `s` を加えて「スペルズ」と読みます。DIecast は依存性注入（DI）と、金型で形を作るダイキャスト（die-cast）に由来します。

| 名前空間 | 役割 | 型と機能 |
|---|---|---|
| `DIecast.Scopes` | 個体ごとの DI スコープの構築、依存の注入、所有関係 | `LifetimeObject`、`RootLifetimeScope`、`LifetimeOwnership`、`IInjectable`、`InjectableResolver`、`ContainerInstaller`、`ComponentRegister` |
| `DIecast.Prefabs` | Prefab の事前処理、カタログ、Factory による生成 | `MoldAttribute`、`MoldMetadata`、`MoldSceneBootstrap`、`MoldObjects`、`MoldPath`、`PrefabCatalog`、`MoldEntry`、`MoldDependency`、`FactoryBinding`、`Factory`、`ActionFactory`、`IMoldFactory`、`ILifetimeSpawner`、`SpawnerBuilder`、`SpawnerInjector` |
| `DIecast.Events` | 型付きのイベント通信、要求と応答、DI 登録 | `EventObject`、`RequestEvent`、`ResponseEvent`、`EventPort`、`EventExchanger`、`EventExchangerObservable`、`EventHubAttribute`、`EventHubMetadata`、`BuilderExtensions` 、`EventBusExtensions`、`EventHubRegistrationPlan` |
| `DIecast.Lifetimes` | 使用開始・終了、購読の解除、返却と再利用 | `UsageLifetime`、`UsageLifetimeExtensions`、`LifecycleRunner`、`LifecycleParticipants`、`LifecycleCompletion`、`ViewContext`、`SubscriptionContext`、`LifecycleEventHub` とその要求イベント、ライフサイクル用インターフェイス、`LifetimeArguments`、`LifetimePool`、`LifetimePoolStorage` |
| `DIecast.Editor` | Mold の焼き付け、Editor メニュー、ビルド処理、検証 | `MoldBaker`、`MoldBuildGuard`、`MoldCatalogWindow`、`LifetimeSceneProcessor`、`EventHubLinkerProcessor`、Editor テスト |

`LifetimeObject` は DI スコープを作る基底型です。`UsageLifetime` は生成された個体の1回分の使用期間を表し、プールから同じ個体を取り出すたびに区切り直します。

**Mold** は「パラメータ注入前の抽象化プレハブ」です。Prefab に生成情報を焼き付けておき、Factory が引数を渡して個体を構成します。名前空間では `Prefabs` から探せ、API では `Mold` がこの用途を示します。[Mold と Factory](MoldFactories.md)

[使用開始・終了](Lifecycle.md) · [プーリング](Pooling.md)
