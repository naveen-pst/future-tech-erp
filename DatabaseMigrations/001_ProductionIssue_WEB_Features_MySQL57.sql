-- ============================================
-- AUTO-GENERATED MIGRATION SCRIPT (MySQL 5.7 Compatible)
-- Migration: WEB Process Features for Production Material Issue
-- Date: 2026-02-14
-- Purpose: Bring DESKTOP to WEB quality level
-- ============================================

USE future_tech_erp;

-- ============================================
-- FEATURE 4: Reversal Validation (Duplicate Prevention)
-- ============================================

-- Check if column exists before adding
SET @dbname = DATABASE();
SET @tablename = 'StoreIss';
SET @columnname = 'IsReversed';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
   WHERE (table_name = @tablename)
   AND (table_schema = @dbname)
   AND (column_name = @columnname)
  ) > 0,
  'SELECT 1',
  CONCAT('ALTER TABLE ', @tablename, ' ADD COLUMN ', @columnname, ' TINYINT DEFAULT 0 COMMENT ''Flag: 0=active, 1=reversed. Prevents duplicate reversals''')
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- Create index for performance
SET @indexname = 'idx_isreversed';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
   WHERE (table_name = @tablename)
   AND (table_schema = @dbname)
   AND (index_name = @indexname)
  ) > 0,
  'SELECT 1',
  CONCAT('CREATE INDEX ', @indexname, ' ON ', @tablename, '(IsReversed)')
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- ============================================
-- FEATURE 6: Soft Delete with Audit Trail
-- ============================================

-- Add IsDeleted column
SET @columnname = 'IsDeleted';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
   WHERE (table_name = @tablename)
   AND (table_schema = @dbname)
   AND (column_name = @columnname)
  ) > 0,
  'SELECT 1',
  CONCAT('ALTER TABLE ', @tablename, ' ADD COLUMN ', @columnname, ' TINYINT DEFAULT 0 COMMENT ''Flag: 0=active, 1=deleted/reversed''')
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- Add DeletedReason column
SET @columnname = 'DeletedReason';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
   WHERE (table_name = @tablename)
   AND (table_schema = @dbname)
   AND (column_name = @columnname)
  ) > 0,
  'SELECT 1',
  CONCAT('ALTER TABLE ', @tablename, ' ADD COLUMN ', @columnname, ' VARCHAR(200) NULL COMMENT ''Reason for deletion/reversal''')
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- Add DeletedBy column
SET @columnname = 'DeletedBy';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
   WHERE (table_name = @tablename)
   AND (table_schema = @dbname)
   AND (column_name = @columnname)
  ) > 0,
  'SELECT 1',
  CONCAT('ALTER TABLE ', @tablename, ' ADD COLUMN ', @columnname, ' INT NULL COMMENT ''User ID who deleted''')
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- Add DeletedOn column
SET @columnname = 'DeletedOn';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
   WHERE (table_name = @tablename)
   AND (table_schema = @dbname)
   AND (column_name = @columnname)
  ) > 0,
  'SELECT 1',
  CONCAT('ALTER TABLE ', @tablename, ' ADD COLUMN ', @columnname, ' DATETIME NULL COMMENT ''Timestamp of deletion''')
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- Create composite index for soft delete queries
SET @indexname = 'idx_deleted';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
   WHERE (table_name = @tablename)
   AND (table_schema = @dbname)
   AND (index_name = @indexname)
  ) > 0,
  'SELECT 1',
  CONCAT('CREATE INDEX ', @indexname, ' ON ', @tablename, '(IsDeleted, TI)')
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- ============================================
-- FEATURE 3: Normalized Batch Traceability
-- ============================================

CREATE TABLE IF NOT EXISTS ConsumptionLog (
    Id INT PRIMARY KEY AUTO_INCREMENT COMMENT 'Primary key',
    StoreIssId INT NOT NULL COMMENT 'FK to StoreIss.Id',
    StockAddSubId INT NOT NULL COMMENT 'FK to StoreAddSub.Id',
    ConsumedQuantity DECIMAL(18,4) NOT NULL COMMENT 'Quantity consumed from this batch',
    ConsumedDate DATETIME NOT NULL COMMENT 'When this batch was consumed',
    INDEX idx_storeissid (StoreIssId),
    INDEX idx_stockaddsubid (StockAddSubId),
    INDEX idx_consumeddate (ConsumedDate)
) ENGINE=InnoDB DEFAULT CHARSET=utf8
COMMENT='Tracks which material batches were consumed in each production issue';

-- ============================================
-- FEATURE 2: Warehouse-Aware Validation
-- ============================================

SET @tablename = 'StoreAddSub';
SET @columnname = 'WarehouseId';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
   WHERE (table_name = @tablename)
   AND (table_schema = @dbname)
   AND (column_name = @columnname)
  ) > 0,
  'SELECT 1',
  CONCAT('ALTER TABLE ', @tablename, ' ADD COLUMN ', @columnname, ' INT NULL COMMENT ''Warehouse location of this stock batch''')
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- Add index for warehouse-aware queries
SET @indexname = 'idx_warehouse_item_balqty';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
   WHERE (table_name = @tablename)
   AND (table_schema = @dbname)
   AND (index_name = @indexname)
  ) > 0,
  'SELECT 1',
  CONCAT('CREATE INDEX ', @indexname, ' ON ', @tablename, '(WarehouseId, ItemId, BalQty)')
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- ============================================
-- DATA MIGRATION: Initialize flags for existing records
-- ============================================

UPDATE StoreIss SET IsDeleted=0 WHERE IsDeleted IS NULL;
UPDATE StoreIss SET IsReversed=0 WHERE IsReversed IS NULL;

-- ============================================
-- END OF MIGRATION
-- ============================================

SELECT 'Migration completed successfully' AS Status;
