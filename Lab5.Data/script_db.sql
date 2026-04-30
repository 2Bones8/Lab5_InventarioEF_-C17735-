-- Script Date: 30/4/2026 00:57  - ErikEJ.SqlCeScripting version 3.5.2.103
-- Database information:
-- Database: C:\Users\Dani\source\repos\Lab5_InventarioEF_[C17735]\Lab5.WebUI\InventarioLab5.db
-- ServerVersion: 3.46.1
-- DatabaseSize: 12 KB
-- Created: 29/4/2026 23:56

-- User Table information:
-- Number of tables: 1
-- Productos: -1 row(s)

SELECT 1;
PRAGMA foreign_keys=OFF;
BEGIN TRANSACTION;
CREATE TABLE [Productos] (
  [Id] INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL
, [Nombre] text NOT NULL
, [Precio] real NOT NULL
, [Categoria] text NOT NULL
, [Activo] bigint NOT NULL
, [FechaIngreso] text NOT NULL
);
COMMIT;

