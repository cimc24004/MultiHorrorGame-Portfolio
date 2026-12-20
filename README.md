# MultiHorrorGame

Steamのロビーに最大4人で集まり、巡回する敵を避けながらステージを進むオンラインホラーゲームです。Unity 6.1（6000.1.2f1）とC#で制作しました。

## 敵が巡回し、プレイヤーを見つけるまで

巡回地点が A、B、C の3か所なら、敵は **A → B → C → B → A** と往復します。各地点で立ち止まり、設定した秒数が過ぎると次の地点へ向かいます。巡回先の選択、経路に沿った移動、視界の判定はそれぞれ別のコンポーネントがサーバー側で処理します。

| 処理 | コードで確認できること |
| --- | --- |
| [巡回先の選択](Assets/Scripts/Enemy/EnemyRoutingController.cs#L56-L128) | 終点で巡回方向を反転し、到着後の待機時間を計測します。移動先と歩行速度を `ChaseToTargetSet` に渡します。 |
| [NavMeshによる移動](Assets/Scripts/Enemy/FollowObjectByNav.cs#L67-L123) | `NavMeshAgent` に目的地を設定します。経路計算が終わってから、経路の状態と目的地までの距離で到着を判定します。 |
| [プレイヤーの検知](Assets/Scripts/Enemy/DiscoveryPlayerController.cs#L220-L268) | 各プレイヤーの距離と視野角を確認し、範囲内にいる場合は敵の目からプレイヤーの頭に向けてレイを飛ばし、遮蔽物の有無を調べます。 |

## Steamロビーからゲームに接続するまで

1. [ロビー作成](Assets/Scripts/Steam/SteamLobby.cs#L55-L84)で、ホストのSteam IDをロビー情報に記録し、`StartHost()` を呼びます。
2. [ロビー参加](Assets/Scripts/Steam/SteamLobby.cs#L122-L161)で、参加者がそのIDを読み取り、SteamNetworkingSocketsの接続先に設定して `StartClient()` を呼びます。ホスト自身の入室と二重起動はここで除外します。
3. [接続の承認](Assets/Scripts/Steam/SteamLobby.cs#L167-L193)では、接続済みの人数が4人に達していれば新しい接続を断ります。

## 収録範囲

ゲームの実装を読めるよう、C#スクリプトを抜粋しています。通信にはNetcode for GameObjects 2.4.4とSteamworks.NET、移動にはAI Navigationを使用しています。

外部ライブラリ、アセットとその付属コード、外部エフェクト専用の制御コード、シーン、プレハブ、プロジェクト設定は収録していません。スクリプトにはこれらへの参照が残るため、このリポジトリ単体ではビルドやプレイはできません。
