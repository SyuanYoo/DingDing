-- 建立資料庫初始化 Script
-- DingDing 團購平台

-- 使用者表
CREATE TABLE IF NOT EXISTS users (
    id UUID PRIMARY KEY,
    account VARCHAR(50) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    name VARCHAR(100),
    email VARCHAR(100),
    phone VARCHAR(20),
    role SMALLINT NOT NULL DEFAULT 0,   -- 0=Member, 1=Admin
    status SMALLINT NOT NULL DEFAULT 0, -- 0=Active, 1=Disabled
    created_at TIMESTAMP DEFAULT NOW()
);

-- 團購表
CREATE TABLE IF NOT EXISTS group_buys (
    id UUID PRIMARY KEY,
    creator_id UUID NOT NULL REFERENCES users(id),
    title VARCHAR(200),
    product_name VARCHAR(200),
    description TEXT,
    price NUMERIC(10,2),
    max_qty INT,
    start_at TIMESTAMP,
    end_at TIMESTAMP,
    status SMALLINT DEFAULT 0, -- 0=Draft, 1=Active, 2=Closed, 3=Completed, 4=Cancelled
    created_at TIMESTAMP DEFAULT NOW()
);

-- 訂單表
CREATE TABLE IF NOT EXISTS orders (
    id UUID PRIMARY KEY,
    groupbuy_id UUID NOT NULL REFERENCES group_buys(id),
    user_id UUID NOT NULL REFERENCES users(id),
    qty INT NOT NULL,
    price_snapshot NUMERIC(10,2) NOT NULL, -- 快照：下單時的價格
    product_snapshot VARCHAR(200),          -- 快照：下單時的商品名稱
    note TEXT,
    status SMALLINT NOT NULL DEFAULT 0,    -- 0=Active, 1=Cancelled
    created_at TIMESTAMP DEFAULT NOW()
);

-- Indexes
CREATE INDEX IF NOT EXISTS idx_group_buys_creator ON group_buys(creator_id);
CREATE INDEX IF NOT EXISTS idx_group_buys_status ON group_buys(status);
CREATE INDEX IF NOT EXISTS idx_group_buys_end_at ON group_buys(end_at);
CREATE INDEX IF NOT EXISTS idx_orders_groupbuy ON orders(groupbuy_id);
CREATE INDEX IF NOT EXISTS idx_orders_user ON orders(user_id);
CREATE INDEX IF NOT EXISTS idx_orders_status ON orders(status);

-- 預設管理員 (密碼: Admin@123)
INSERT INTO users (id, account, password_hash, name, role, status, created_at)
VALUES (
    gen_random_uuid(),
    'admin',
    '$2a$11$gLis/BW.OyPN4.yMhR814.hN.5A0VRC/XuY4CbZETta/aywVUWI5O',
    '系統管理員',
    1, -- Admin
    0, -- Active
    NOW()
)
ON CONFLICT (account) DO NOTHING;
