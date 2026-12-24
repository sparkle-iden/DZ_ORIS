BEGIN;
CREATE TABLE IF NOT EXISTS "Users" (
    "Id" INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "Email" VARCHAR(255) NOT NULL,
    "Age" INTEGER NOT NULL
);
CREATE TABLE IF NOT EXISTS "Products" (
    "Id" INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "Price" DECIMAL(12,2) NOT NULL
);
INSERT INTO "Users" ("Name", "Email", "Age")
SELECT * FROM (VALUES
    ('Alex', 'alex@example.com', 20),
    ('Maria', 'maria@example.com', 21),
    ('Ivan', 'ivan@example.com', 19)
) AS sample WHERE NOT EXISTS (SELECT 1 FROM "Users");
INSERT INTO "Products" ("Name", "Price")
SELECT 'Notebook', 149.50 WHERE NOT EXISTS (SELECT 1 FROM "Products");
COMMIT;
