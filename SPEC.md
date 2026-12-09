# エバーグリーンエコシステムズ株式会社（仮称）新製品発表イベント PRサイト 仕様書

## 1. システム概要
新製品発表イベントのPRサイト（フロントエンド）および、問い合わせフォームからの入力データを受け付けてCSVファイルへ保存するバックエンドWeb APIで構成されるWebアプリケーションです。

- **対象企業**: エバーグリーンエコシステムズ株式会社（仮称）
- **実行環境**: .NET 10 (`net10.0`) / ASP.NET Core

---

## 2. ディレクトリ構成

```text
/Users/Michifumi/_開発言語別/HTML/PR/
├── SPEC.md                              # 本仕様書
└── antigravity/
    ├── asp/                             # フロントエンド配信用 ASP.NET Core
    │   ├── EvergreenPrSite.csproj
    │   ├── Program.cs
    │   ├── Properties/launchSettings.json
    │   └── wwwroot/
    │       ├── index.html
    │       └── assets/
    │           ├── css/style.css
    │           └── images/              # 新製品写真配置先
    ├── webapi/                          # バックエンド Minimal API
    │   ├── EvergreenContactApi.csproj
    │   ├── Program.cs
    │   ├── Properties/launchSettings.json
    │   └── Data/contacts.csv            # 問い合わせデータ保存先（初回POST時に自動生成）
    ├── src/
    │   └── Class/                       # 共通クラスライブラリ
    │       ├── Evergreen.Common.csproj
    │       └── ContactValidator.cs
    └── docs/
        └── unit_test_cases.md           # 単体テストケース一覧
```

---

## 3. 起動構成・ポート番号

| プロジェクト | 役割 | 起動URL |
| :--- | :--- | :--- |
| `antigravity/asp` | 静的ファイル（HTML/CSS/画像）配信 | `http://localhost:5000` |
| `antigravity/webapi` | 問い合わせ受付 Minimal API | `http://localhost:5001` |

---

## 4. フロントエンド仕様（`asp/wwwroot/`）

- **デザイン**: プレミアム・ダーク＆テック（ダークネイビー基調＋エメラルドグリーン／シアンのアクセント、グラスモーフィズムカード）
- **レスポンシブ対応**:
  - 画面幅 `900px` 以下で各セクションを縦1列レイアウトに切り替え
  - ヘッダーのナビゲーションは `900px` 以下で三本線ハンバーガーメニュー（`.menu-toggle`）に格納
- **構成セクション**:
  1. **ヒーローセクション**: イベント概要、日時・会場（東京ビッグサイト）、新製品写真エリア（`assets/images/product.jpg` 差し替え用プレースホルダー）
  2. **新製品の3つの特徴**: 3カラムカード（文言差し替え用プレースホルダー）
  3. **イベント会場のご案内**: 東京ビッグサイトのGoogleマップ埋め込みおよびアクセス情報
  4. **お問い合わせフォーム**: 会社名・所属・氏名・連絡先電話番号・連絡先メールアドレスの入力欄、送信ボタン、クリアボタン

---

## 5. バックエンド API 仕様（`webapi/Program.cs`）

- **CORS**: `AllowAnyOrigin` / `AllowAnyHeader` / `AllowAnyMethod` を許可

### 5.1 ヘルスチェック
- **Endpoint**: `GET /health`
- **Response (`200 OK`)**: `{ "status": "ok" }`

### 5.2 お問い合わせ受付
- **Endpoint**: `POST /api/contact`
- **Content-Type**: `application/json`
- **Request Body**:
  ```json
  {
    "company": "〇〇株式会社",
    "department": "環境設備事業部",
    "name": "山田 太郎",
    "phone": "03-0000-0000",
    "email": "taro.yamada@example.com"
  }
  ```
- **Response**:
  - `200 OK`: `{ "message": "お問い合わせを受け付けました。" }`
  - `400 Bad Request`: `{ "message": "<バリデーションエラー内容>" }`
- **CSV出力仕様**:
  - 保存先: `antigravity/webapi/Data/contacts.csv`
  - 文字コード: UTF-8（BOM付き）
  - ヘッダー行: `受信日時,会社名,所属,氏名,連絡先電話番号,連絡先メールアドレス`
  - 排他制御: `SemaphoreSlim` により同時書き込みを直列化
  - エスケープ: 改行を半角スペースに置換し、カンマ・ダブルクォートを含む値はダブルクォートで囲む

---

## 6. 入力バリデーション仕様（`Evergreen.Common.ContactValidator`）

フロントエンド（HTML属性）およびバックエンド（`ContactValidator.Validate`）で共通の仕様を適用しています。

| 項目名 | 必須/任意 | 想定桁長 | 想定文字種・形式 |
| :--- | :---: | :--- | :--- |
| 会社名 (`company`) | 必須 | 1 〜 100文字 | 全角・半角文字 |
| 所属 (`department`) | 任意 | 0 〜 100文字 | 全角・半角文字 |
| 氏名 (`name`) | 必須 | 1 〜 50文字 | 全角・半角文字 |
| 連絡先電話番号 (`phone`) | 必須 | 10 〜 15文字 | 半角数字・半角ハイフン（`^[0-9\-]{10,15}$`） |
| 連絡先メールアドレス (`email`) | 必須 | 5 〜 254文字 | `@` を含むメールアドレス形式 |
