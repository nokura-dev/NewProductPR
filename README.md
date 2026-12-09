# エバーグリーンエコシステムズ株式会社（仮称）新製品発表イベント PRサイト

新製品発表イベントのPRサイト（ASP.NET Core）および、問い合わせフォーム受付用のバックエンドAPI（ASP.NET Core Minimal API）を含むリポジトリです。

## ディレクトリ構成

- `SPEC.md`: システム仕様書
- `antigravity/asp/`: フロントエンド配信用 ASP.NET Core プロジェクト (`http://localhost:5000`)
- `antigravity/webapi/`: バックエンド Minimal API プロジェクト (`http://localhost:5001`)
- `antigravity/src/Class/`: 共通クラスライブラリ (`Evergreen.Common`)
- `antigravity/docs/`: ドキュメント・単体テストケース一覧

## ローカル起動方法

### 1. バックエンド Web API の起動
```bash
cd antigravity/webapi
dotnet run
```

### 2. フロントエンドの起動
```bash
cd antigravity/asp
dotnet run
```

起動後、ブラウザで `http://localhost:5000` にアクセスしてください。
詳細は [SPEC.md](./SPEC.md) を参照してください。
