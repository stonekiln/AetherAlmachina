# SPELs-DIecastのプーリング

## 対象と登録

Unity 6000.3のUnityEngine.Pool.ObjectPool<T>を使用する。カードとActPointerをプール対象にしている。Stage、Player、Enemyなど`Factory<TDelegate>`による生成は、毎回作って使用終了で破棄する。プールするかどうかは、フィールドの型（`Factory<TDelegate>`か`PooledFactory<TDelegate>`）で決まる。どのMoldもプールできる。Mold属性、事前生成カタログ、明示Buildとの関係はMoldFactories.mdを参照する。

```csharp
[Mold("SkillCard/CardBase")]
PooledFactory<Func<SkillData, CardBase>> cardFactory;

// ILifetimeSpawner.SpawnConfigure内
builder.Register().Inject(out cardFactory, maxRetained: 64);

// 使用時
CardBase card = cardFactory.Spawn(skillData);
```

`PooledFactory`は`SpawnConfigure`で`Register().Inject(out factory, maxRetained: n)`として取得する（既定は64）。スポナーのGameObjectにLifetimePoolコンポーネントを自動付与し、親スコープが管理する。シーンへの手動配置は不要。ActiveCountとInactiveCountは保持中の実個体の数を返す。

プールはファクトリーのInjectによる束縛ごとに独立する。プレイヤー間、Friendly/HostileのActPointer間、異なる引数の束縛間で個体や親DIコンテナを混ぜない。

- 待機個体があれば再使用する。
- 空ならPrefabから新しい個体とDIコンテナを作成する。
- maxRetainedは待機個体の保管上限。貸出総数の上限ではない。超過した返却分は破棄する。
- 取得結果は引数の注入からSubscribedと表示の有効化まで完了した個体。開始中に終了した場合は成功した個体として返さない。
- 所有元が使用中でなくなった後の取得は失敗する。破棄された親のファクトリーを使い続けない。

## 再使用と引数

コンポーネント一覧はEditorで保存する。実行時の初回だけPrefab複製、保存済み一覧の復元、Spawnerの設定、コンテナ構築を行う。スコープ管理用GameObjectは返却時に無効化しない。表示用オブジェクトのルートだけを必要時に有効化/無効化する。

各使用では引数を設定し、新しいUsageLifetimeと期間専用のLifecycleEventHubを作り、Injection → Injected → UpdateView → UpdatedView → Subscribe → Subscribed → 表示を実行する。

ファクトリー引数はDI内のLifetimeArgumentsが保持する。引数のアクセサーはTransient登録し、同じ固定コンテナから現在値を解決する。固定サービスやMonoBehaviourのSingletonは作り直さない。nullや値型のdefaultも扱う。同じ型を複数の引数として渡すことはできない。

可変引数は毎回Injectionで取得する。固定Singletonのコンストラクターへ可変引数を渡して保持する構成では、そのSingleton内部の参照は再注入されない。引数インスタンス自身の内部状態も自動で巻き戻さない。呼び出し元から今回の使用に対応するデータを渡す。

## 返却

`EndRequest`は「使用を終える」要求で、返却か破棄かは生成側の宣言で決まる。`PooledFactory`で生成した個体は返却され、`Factory`で生成した個体と、シーンに置いたMoldは破棄される。個体は自分がどちらで生成されたかを知らなくてよい。`DestroyRequest`は、プールへ返さず必ず破棄する。

```csharp
lifecycle.End.OnNext(new EndRequest());
```

子スコープの使用終了 → UsageLifetimeのDispose → Release → 非表示 → 引数のdefault化 → Injectionによるフィールド更新 → プールへの返却を行う。返却時はInjectedを通知しないため、初期化や使用開始の購読は再実行しない。例外があれば残りの後始末を試みて、その個体は再使用せず破棄する。

固定サービスの内部状態、任意のゲーム状態、未登録の購読は自動でリセットしない。IReleasableとInjectedのコールバックで扱う。今回対応したカードは選択・ホバー・サイズ・位置・画像をリセットする。ActPointerはTweenを停止し、位置・色・描画順を戻し、次のスキルで再設定する。使用者のEntityが破棄された場合もポインターを返却する。

返却後のMonoBehaviour参照は使用しない。同じ物理個体が別の使用へ貸し出される可能性がある。

## 親がプール対象のときの子

親が返却されるとき、全ての子（貸出中も待機中も）が、親の購読解除と`Release`より先に終了する。子の孫も、子より先に終了する。子の運命は、子を生成したFactoryの宣言で決まる。

| 子の宣言 | 親の返却で | 親の再貸出で |
| --- | --- | --- |
| `PooledFactory` | 子のプールへ戻る。購読解除・`Release`・非表示・引数のdefault化まで終える。破棄しない | 親のコードが`Spawn`を呼ぶと、待機中の個体が新しい引数で再利用される |
| `Factory` | 破棄される。親の子リストからも外れる | 親のコードが`Spawn`を呼ぶと、新しく作られる |

- **再開は手動。** 子を自動で再開する仕組みは無い。親は使用のたびに、必要な子の`Spawn`を呼び直す。
- 子のプールは、親の物理個体に属する。親が返却されても残り、親が再貸出されると同じプールを使う。親が破棄される（`DestroyRequest`、保持上限の超過、失敗）と、貸出中と待機中の子も破棄される。
- 親は、返却で子への参照をクリアする。返却後の子の参照は、別の用途へ貸し出される可能性があるので使わない。
- 親がプール対象かどうかと、子がプール対象かどうかは独立している。頻度が低い子や、再利用のコストが見合わない子は、`Factory`のままでよい。
- 子の`Release`が失敗した場合、親は返却されず破棄される。
- 返却済みの子へ、管理用のHubから`EndRequest`・`Spawn`を送っても無視される。`DestroyRequest`は待機中の個体を破棄し、次の取得で作り直される。終了した期間のHubからの要求は、次の使用へ届かない。
- 子の開始中に親が返却された場合、その子は開始を終えられず、プールへ戻らず破棄される。`Spawn`は例外になる。

検証は`ParentPoolingUnityTests`（SPELs-DIecast側）。

## 古い処理と最終破棄

InjectionされたLifecycleEventHubは期間ごとに異なる。古いHubは完了済みなので、遅れてRelease/Destroy/Spawnを送っても次の使用へ届かない。数値のUsageIdは公開しない。

遅延コールバックには、その時点のUsageLifetimeとHubをローカル変数で保持する。あとからMonoBehaviourのフィールドを読むと、新しい使用の値を参照してしまう。ActPointerのTween完了処理はこの方法で保護する。

Container.Resolve<LifecycleEventHub>()で直接取得するHubは、期間を問わず物理個体を操作する管理用。通常のゲーム処理はInjectableResolver経由で注入する。

DestroyRequestはプールへ返さず破棄する。外部から破棄された待機個体は次の取得時に生成し直す。所有するLifetimeの最終破棄では、貸出中・待機中の両方を終了し、子コンテナを親より先に破棄する。LifetimePool自体が破棄された場合も保持中の全個体を終了する。

## 検証

- PoolingTests: 実際のVContainer/R3/Unity ObjectPoolのC#実装による、引数・固定サービス・取得/返却・保管上限・破棄・失敗・遅延した要求・購読の確認。
- PoolingUnityTests: Unity上のPrefab相当オブジェクト複製、実LifetimeScope、管理MonoBehaviour、親子の破棄。
- PoolingComponentUnityTests: 実カードコンポーネントの状態/購読と、ActPointerのTween/描画順/使用者破棄。

Unity Editorのテストは空のテスト用シーンで実行する。この作業環境にUnity Editorはないため、ネイティブPlay Mode・実ゲームの操作・IL2CPP・Profiler比較は別途確認する。
