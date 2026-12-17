# Let's go!Bubbuw（スクリプト）

Unityで制作したゲーム「Let's go!Bubbuw」のC#スクリプトです。

- Unity 6000.0.60f1

このリポジトリには **スクリプトだけ** が入っています。3Dモデル・音などの素材や、シーン・プレハブは入っていないため、このままでは動かせません。

## ゲーム内容

敵の犬から、一定時間逃げ切るゲームです。

- 逃げている間、ゲージが減っていきます。
- ステージ上のアイテムを取ると、ゲージが回復します。
- 時間が経つと障害物が降ってきて、逃げにくくなります。
- ゲージが0になるか、犬に捕まるとゲームオーバーです。

## スクリプト

| ファイル | 役割 |
| --- | --- |
| PlayerControll.cs | プレイヤーの前後移動・旋回と、敵との衝突判定 |
| CameraSetting.cs | Spaceキーを押している間、バックミラー用カメラに切り替え（Cinemachine） |
| GameManager.cs | 一定間隔で敵をランダムな位置に生成 |
| EnemyController.cs | プレイヤーへ直進する敵（Rigidbody） |
| NavEnemyController.cs | NavMeshでプレイヤーを追う敵 |
| RotSystem.cs | 時間で減るゲージと、色の変化（DOTween） |
| Item.cs | アイテム取得でゲージを回復 |
| Timer.cs | 制限時間のカウントダウンとシーン遷移 |
| GameOverTrigger.cs | 範囲に触れたらゲームオーバー |
| SceneLoader.cs | ボタンの効果音を鳴らしてからシーン遷移 |

## 使っているもの

- DOTween
- Cinemachine
- AI Navigation（NavMesh）

## 利用について

© 2026 Sawae-M. All rights reserved.
選考・閲覧を目的に公開しています。コードの複製・改変・再配布・商用利用を禁止します。
