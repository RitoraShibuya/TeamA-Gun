# UnityGun — クラス図・シーケンス図

このZIPには、現時点で合意したUnityGunの設計図をMermaid形式で収録しています。

## ファイル一覧

- `class_diagram.mmd` — 全体クラス図
- `sequence_game_setup.mmd` — ステージ初期化・Spawner生成
- `sequence_player_shoot.mmd` — 銃入力からRaycast・ダメージ処理
- `sequence_spawn_death.mmd` — EnemySpawnerの生成・死亡イベント中継、Boss討伐
- `sequence_ui_lifecycle.mmd` — PlayerUIの生成・破棄
- `sequence_scene_transition.mmd` — MainUIの登録解除とシーン遷移

## 設計上の前提

- `TitleManager`、`Stage1Manager`、`Stage2Manager`、`Stage3Manager`は、すべて`GameManagerBase`を直接継承する。
- 各StageManagerが`EnemySpawner`を生成・管理する。
- `EnemySpawner`がEnemyの生成と死亡検知を担当し、死亡イベントを中継する。
- Stage1/2は通常Enemyの死亡イベントを購読しない。Stage3はSpawner経由でBoss死亡イベントを購読する。
- `GunController`は銃デバイス管理とScreen座標への変換を担当する。
- `Player`がRaycast、Collider Tagの読み取り、HitType判定、ダメージ通知を担当する。
- `HealthInterface.TakeDamage`には基礎ダメージとHitTypeを渡し、受け手側で処理を分岐する。
- `UIManager`と`SoundManager`はSingleton。UIManagerはシーンをまたいで常駐する。
- MainUIはGameManagerが生成してUIManagerに登録。PlayerUIはPlayer生成時にUIManager経由で生成・取得する。
- SoundManagerの再生要求は`SEType`または`BGMType`のEnumを使う。

## Mermaidでの表示

`.mmd`ファイルの内容をMermaid対応エディタ（例：Mermaid Live Editor）やMarkdown環境に貼り付けて表示できます。
