📘 團購平台系統規格書 v1.0
1. 系統概述
1.1 系統名稱

團購管理平台（Group Buying Platform）

1.2 系統目標

建立一個可供會員發起團購、參與跟團、查詢歷史紀錄的平台，並提供管理員進行平台管理與監控。

2. 技術架構
2.1 技術選型
類別	技術
前端	Angular
後端	.NET Core Web API
ORM	Dapper（主要）+ EF Core（輔助）
資料庫	PostgreSQL
認證	JWT
排程	Quartz.NET / Hangfire
Logging	Serilog
部署	Docker
2.2 架構原則（重要）
採用 Clean Architecture
Controller 不直接操作 DB
使用 Service 層集中商業邏輯
Repository 負責資料存取
支援未來微服務拆分
2.3 分層架構
API Layer (Controller)
    ↓
Application Layer (Service)
    ↓
Domain Layer (Entity / Business Rule)
    ↓
Infrastructure Layer (DB / External Service)
3. 使用者角色
角色	說明
Guest	未登入使用者
Member	一般會員
Admin	管理員
4. 功能模組
4.1 認證模組（Auth）
功能
註冊
登入
登出
API
POST /api/auth/register
POST /api/auth/login
POST /api/auth/logout
設計規則
密碼需加密（BCrypt）
使用 JWT 驗證
Token 過期機制
支援未來 Refresh Token
4.2 會員模組（User）
功能
查看個人資料
修改資料
修改密碼
API
GET /api/users/me
PUT /api/users/me
PUT /api/users/password
4.3 團購模組（GroupBuy）
功能
建立團購
編輯團購
查詢團購
管理團購狀態
API
GET /api/groupbuys
GET /api/groupbuys/{id}
POST /api/groupbuys
PUT /api/groupbuys/{id}
PATCH /api/groupbuys/{id}/status
團購狀態
0 = Draft
1 = Active
2 = Closed
3 = Completed
4 = Cancelled
4.4 跟團模組（Order）
功能
跟團
修改跟團
取消跟團
API
POST /api/groupbuys/{id}/orders
PUT /api/orders/{id}
DELETE /api/orders/{id}
⚠️ 關鍵設計（重要）

必須使用 快照欄位

避免資料被修改後歷史錯亂：

商品名稱快照
價格快照
4.5 儀錶板（Dashboard）
API
GET /api/dashboard
回傳內容
今日可跟團
即將截止
我的團購
我的訂單
4.6 歷史紀錄
API
GET /api/history/groupbuys
GET /api/history/orders
4.7 管理員模組（Admin）
API
GET /api/admin/users
PATCH /api/admin/users/{id}/status
GET /api/admin/groupbuys
PATCH /api/admin/groupbuys/{id}/status
5. 資料庫設計（PostgreSQL）
5.1 users
create table users (
    id uuid primary key,
    account varchar(50) unique not null,
    password_hash varchar(255) not null,
    name varchar(100),
    email varchar(100),
    phone varchar(20),
    role smallint not null,
    status smallint not null,
    created_at timestamp default now()
);
5.2 group_buys
create table group_buys (
    id uuid primary key,
    creator_id uuid not null,
    title varchar(200),
    product_name varchar(200),
    description text,
    price numeric(10,2),
    max_qty int,
    start_at timestamp,
    end_at timestamp,
    status smallint,
    created_at timestamp default now()
);
5.3 orders
create table orders (
    id uuid primary key,
    groupbuy_id uuid,
    user_id uuid,
    qty int,
    price_snapshot numeric(10,2),
    product_snapshot varchar(200),
    note text,
    status smallint,
    created_at timestamp default now()
);
6. 系統設計重點（維護與擴充）
6.1 高維護性設計
使用 Interface + DI（依賴注入）
Service 與 Repository 解耦
DTO 與 Entity 分離
API Response 統一格式
6.2 擴充性設計
狀態使用 Enum（可擴充）
設計軟刪除（避免資料遺失）
預留 Audit Log
支援事件機制（未來可加 Message Queue）
6.3 不建議做的事情（避免踩雷）
❌ Controller 直接寫 SQL
❌ 不做快照欄位
❌ 沒有狀態設計
❌ 所有邏輯寫在前端
7. 非功能需求
7.1 安全性
防 SQL Injection
防 XSS
防 CSRF
JWT 驗證
7.2 效能
API 分頁
查詢加 Index
避免 N+1 Query
7.3 Logging
使用 Serilog
記錄：
登入
錯誤
管理操作
8. 未來擴充功能（重要）

這段是為了讓你之後系統「長大不會爆炸」。

8.1 通知系統
Email 通知
Web Push
LINE Notify

用途：

有人跟團通知
即將截止提醒
8.2 金流整合
信用卡
Line Pay
Apple Pay
8.3 評價系統
發起人評價
成員評價
8.4 即時功能
WebSocket
即時跟團數更新
8.5 團購留言 / 討論區
8.6 多商家 / 多團主系統

（進化成平台型產品）

8.7 權限系統強化（RBAC）
8.8 報表系統
熱門商品
成交量
使用者行為分析
8.9 行動裝置（APP）
9. 開發建議（實戰重點）
9.1 MVP 建議

先做：

登入
發團
跟團
Dashboard
9.2 開發順序建議
Auth
User
GroupBuy
Order
Dashboard
Admin
9.3 你這個系統最大風險

不是技術，是「規則不清楚」。

請務必先定義：

截止後能不能取消=>只能團主協助修改
發起人能不能改價格=>不行
跟團後能不能改內容=>不行
10. 驗收標準
必須完成
可註冊 / 登入
可發團
可跟團
可查詢歷史
管理員可控管