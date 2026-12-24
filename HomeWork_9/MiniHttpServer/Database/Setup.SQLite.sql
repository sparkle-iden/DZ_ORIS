BEGIN;
CREATE TABLE IF NOT EXISTS "Users" (
    "Id" INTEGER PRIMARY KEY,
    "Name" TEXT NOT NULL,
    "Email" TEXT NOT NULL,
    "Age" INTEGER NOT NULL
);
CREATE TABLE IF NOT EXISTS "Products" (
    "Id" INTEGER PRIMARY KEY,
    "Name" TEXT NOT NULL,
    "Price" NUMERIC NOT NULL
);
INSERT INTO "Users" ("Name", "Email", "Age")
SELECT 'Alex', 'alex@example.com', 20 WHERE NOT EXISTS (SELECT 1 FROM "Users")
UNION ALL SELECT 'Maria', 'maria@example.com', 21 WHERE NOT EXISTS (SELECT 1 FROM "Users")
UNION ALL SELECT 'Ivan', 'ivan@example.com', 19 WHERE NOT EXISTS (SELECT 1 FROM "Users");
INSERT INTO "Products" ("Name", "Price")
SELECT 'Notebook', 149.50 WHERE NOT EXISTS (SELECT 1 FROM "Products");
COMMIT;
