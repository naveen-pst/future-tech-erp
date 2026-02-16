-- ============================================
-- CRITICAL FIX: Add Missing Columns to StoreIss
-- ============================================
-- Issue: Code in SaveMaterialIssueWithTransaction (lines 167-170) references
--        RouteCardNo, WorkOrderNo, ExpectedFGItemId, ExpectedFGQty
--        but these columns don't exist in the database.
-- Impact: Material Issue Save will fail with "Unknown column" error
-- ============================================

USE future_tech_erp;

-- Add RouteCardNo column (used to identify production route card)
SET @columnname = 'RouteCardNo';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
   WHERE table_name = 'StoreIss'
   AND table_schema = DATABASE()
   AND column_name = @columnname) > 0,
  'SELECT 1',
  'ALTER TABLE StoreIss ADD COLUMN RouteCardNo VARCHAR(50) NULL COMMENT ''Route Card Number for production tracking'''
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- Add WorkOrderNo column (used to identify work order)
SET @columnname = 'WorkOrderNo';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
   WHERE table_name = 'StoreIss'
   AND table_schema = DATABASE()
   AND column_name = @columnname) > 0,
  'SELECT 1',
  'ALTER TABLE StoreIss ADD COLUMN WorkOrderNo VARCHAR(50) NULL COMMENT ''Work Order Number'''
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- Add ExpectedFGItemId column (expected finished goods item)
SET @columnname = 'ExpectedFGItemId';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
   WHERE table_name = 'StoreIss'
   AND table_schema = DATABASE()
   AND column_name = @columnname) > 0,
  'SELECT 1',
  'ALTER TABLE StoreIss ADD COLUMN ExpectedFGItemId INT NULL COMMENT ''Expected Finished Goods Item ID'''
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- Add ExpectedFGQty column (expected FG quantity)
SET @columnname = 'ExpectedFGQty';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
   WHERE table_name = 'StoreIss'
   AND table_schema = DATABASE()
   AND column_name = @columnname) > 0,
  'SELECT 1',
  'ALTER TABLE StoreIss ADD COLUMN ExpectedFGQty DECIMAL(18,4) NULL COMMENT ''Expected Finished Goods Quantity'''
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- Add IssueType column (material issue type)
SET @columnname = 'IssueType';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
   WHERE table_name = 'StoreIss'
   AND table_schema = DATABASE()
   AND column_name = @columnname) > 0,
  'SELECT 1',
  'ALTER TABLE StoreIss ADD COLUMN IssueType INT NULL COMMENT ''Issue Type: 1=Production, 2=Sample, 3=R&D'''
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- Create index on RouteCardNo for duplicate checking
SET @indexname = 'idx_routecardno';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
   WHERE table_name = 'StoreIss'
   AND table_schema = DATABASE()
   AND index_name = @indexname) > 0,
  'SELECT 1',
  'CREATE INDEX idx_routecardno ON StoreIss(RouteCardNo)'
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- Create index on WorkOrderNo for duplicate checking
SET @indexname = 'idx_workorderno';
SET @preparedStatement = (SELECT IF(
  (SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
   WHERE table_name = 'StoreIss'
   AND table_schema = DATABASE()
   AND index_name = @indexname) > 0,
  'SELECT 1',
  'CREATE INDEX idx_workorderno ON StoreIss(WorkOrderNo)'
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

-- Verification
SELECT 'Migration 002 Complete' as Status;

SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME = 'StoreIss'
  AND COLUMN_NAME IN ('RouteCardNo', 'WorkOrderNo', 'ExpectedFGItemId', 'ExpectedFGQty', 'IssueType')
ORDER BY ORDINAL_POSITION;
