-- Очистка существующих данных (если нужно пересоздать)
DROP TABLE IF EXISTS "WarehouseOperations" CASCADE;
DROP TABLE IF EXISTS "StockBatches" CASCADE;
DROP TABLE IF EXISTS "Bom" CASCADE;
DROP TABLE IF EXISTS "Item" CASCADE;

-- Таблица для хранения всех элементов (изделий, узлов, деталей, материалов)
CREATE TABLE "Item" (
    "ItemId" SERIAL PRIMARY KEY,
    "ItemName" VARCHAR(100) NOT NULL,
    "CurrentQuantity" INT NOT NULL DEFAULT 0,
    "PurchasePrice" DECIMAL(18,2) NOT NULL DEFAULT 0
);

-- Таблица для хранения структуры сборки (BOM)
CREATE TABLE "Bom" (
    "BomId" SERIAL PRIMARY KEY,
    "ParentId" INT REFERENCES "Item"("ItemId") ON DELETE CASCADE,
    "ComponentId" INT REFERENCES "Item"("ItemId") ON DELETE CASCADE,
    "Quantity" INT NOT NULL DEFAULT 1 CHECK ("Quantity" > 0)
);

-- Таблица для хранения партий товаров (FIFO)
CREATE TABLE "StockBatches" (
    "StockBatchId" SERIAL PRIMARY KEY,
    "ItemId" INT NOT NULL REFERENCES "Item"("ItemId") ON DELETE CASCADE,
    "Quantity" INT NOT NULL DEFAULT 0,
    "InitialQuantity" INT NOT NULL DEFAULT 0,
    "UnitPrice" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT NOW()
);

-- Таблица для хранения складских операций
CREATE TABLE "WarehouseOperations" (
    "OperationId" SERIAL PRIMARY KEY,
    "ItemId" INT NOT NULL REFERENCES "Item"("ItemId") ON DELETE CASCADE,
    "OperationType" VARCHAR(20) NOT NULL,
    "Quantity" INT NOT NULL,
    "UnitPrice" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "Comment" TEXT,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT NOW()
);

-- Индексы для производительности
CREATE INDEX "IX_Bom_ParentId" ON "Bom"("ParentId");
CREATE INDEX "IX_Bom_ComponentId" ON "Bom"("ComponentId");
CREATE INDEX "IX_StockBatches_ItemId" ON "StockBatches"("ItemId");
CREATE INDEX "IX_WarehouseOperations_ItemId" ON "WarehouseOperations"("ItemId");
CREATE INDEX "IX_StockBatches_CreatedAt" ON "StockBatches"("CreatedAt");

-- Заполнение таблицы Item 
INSERT INTO "Item" ("ItemName", "CurrentQuantity", "PurchasePrice") VALUES
    -- Готовое изделие (уровень 0)
    ('Топливная рампа (000)', 0, 0),

    -- Сборочные единицы (уровень 1)
    ('Трубка-аккумулятор (001)', 0, 0),
    ('Датчик давления (002)', 0, 0),
    ('Крепежи и штуцера (003)', 0, 0),

    -- Компоненты (уровень 2)
    ('Трубка толстостенная кованая (011)', 0, 0),
    ('Чувствительный элемент (022)', 0, 0),
    ('Корпус датчика (021)', 0, 0),
    ('Электронная плата датчика (023)', 0, 0),
    ('Винт (024)', 0, 0),
    ('Штуцер высокого давления (031)', 0, 0),
    ('Гайка соединительная (032)', 0, 0),
    ('Прокладка уплотнительная (033)', 0, 0),

    -- Материалы (уровень 3)
    ('Сталь легированная (111)', 100, 1500.00),
    ('Пластик (211)', 200, 500.00),
    ('Нержавеющая сталь мембранная (212)', 50, 2500.00),
    ('Стальной пруток (213)', 300, 800.00),
    ('Медь листовая (313)', 150, 1200.00);

-- Заполнение структуры сборки (BOM)
INSERT INTO "Bom" ("ParentId", "ComponentId", "Quantity") VALUES
    -- Корневой элемент (финальное изделие)
    (NULL, 1, 1),

    -- Состав топливной рампы (уровень 1)
    (1, 2, 1),  -- Топливная рампа -> Трубка-аккумулятор
    (1, 3, 1),  -- Топливная рампа -> Датчик давления
    (1, 4, 1),  -- Топливная рампа -> Крепежи и штуцера

    -- Состав трубки-аккумулятора (уровень 2)
    (2, 5, 1),  -- Трубка-аккумулятор -> Трубка толстостенная кованая

    -- Состав датчика давления (уровень 2)
    (3, 6, 1),  -- Датчик давления -> Чувствительный элемент
    (3, 7, 1),  -- Датчик давления -> Корпус датчика
    (3, 8, 1),  -- Датчик давления -> Электронная плата датчика
    (3, 9, 4),  -- Датчик давления -> Винт (4 шт)

    -- Состав крепежей и штуцеров (уровень 2)
    (4, 10, 4), -- Крепежи и штуцера -> Штуцер высокого давления (4 шт)
    (4, 11, 4), -- Крепежи и штуцера -> Гайка соединительная (4 шт)
    (4, 12, 4), -- Крепежи и штуцера -> Прокладка уплотнительная (4 шт)

    -- Состав компонентов из материалов (уровень 3)
    (5, 13, 1), -- Трубка кованая -> Сталь легированная (1 заготовка)
    (6, 15, 1), -- Чувствительный элемент -> Нержавеющая сталь мембранная (1 заготовка)
    (7, 14, 1), -- Корпус датчика -> Пластик (1 заготовка)
    (9, 16, 4), -- Винт (4 шт) -> Стальной пруток (4 заготовки)
    (10, 16, 4),-- Штуцер (4 шт) -> Стальной пруток (4 заготовки)
    (11, 16, 4),-- Гайка (4 шт) -> Стальной пруток (4 заготовки)
    (12, 17, 4);-- Прокладка (4 шт) -> Медь листовая (4 заготовки)
