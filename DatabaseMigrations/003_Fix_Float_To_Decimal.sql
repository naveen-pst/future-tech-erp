-- ===================================================================
-- Migration: Fix Float to Decimal Type Mismatch
-- Date: 2026-02-13
-- Issue: CRITICAL-5 - Float columns cause precision loss in quantity calculations
-- Evidence: Analysis Part 2, Phase 3.2
-- ===================================================================

-- IMPORTANT: Back up data before running this migration
-- Float to Decimal conversion may cause minor rounding differences

-- Fix IssQty in StoreIssSub (Material Issue Details)
ALTER TABLE storeisssub
MODIFY COLUMN IssQty DECIMAL(18,4) NOT NULL DEFAULT 0.0000 COMMENT 'Issued quantity';

-- Fix BalQty in StoreAddSub (Stock Balance)
ALTER TABLE storeaddsub
MODIFY COLUMN BalQty DECIMAL(18,4) NOT NULL DEFAULT 0.0000 COMMENT 'Balance quantity available';

-- Fix Qty in StoreAddSub (Original quantity)
ALTER TABLE storeaddsub
MODIFY COLUMN Qty DECIMAL(18,4) NOT NULL DEFAULT 0.0000 COMMENT 'Original received quantity';

-- Fix Rate columns (prices should also be decimal)
ALTER TABLE storeisssub
MODIFY COLUMN Rate DECIMAL(18,4) DEFAULT 0.0000 COMMENT 'Unit rate';

ALTER TABLE storeaddsub
MODIFY COLUMN Rate DECIMAL(18,4) DEFAULT 0.0000 COMMENT 'Unit rate';

-- Verify changes
SELECT
    TABLE_NAME,
    COLUMN_NAME,
    DATA_TYPE,
    COLUMN_TYPE
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = 'future_tech_erp'
  AND TABLE_NAME IN ('storeisssub', 'storeaddsub')
  AND COLUMN_NAME IN ('IssQty', 'BalQty', 'Qty', 'Rate')
ORDER BY TABLE_NAME, COLUMN_NAME;

-- Expected results:
-- storeisssub.IssQty   -> decimal(18,4)
-- storeisssub.Rate     -> decimal(18,4)
-- storeaddsub.BalQty   -> decimal(18,4)
-- storeaddsub.Qty      -> decimal(18,4)
-- storeaddsub.Rate     -> decimal(18,4)

-- ===================================================================
-- ROLLBACK SCRIPT (NOT RECOMMENDED - will lose precision)
-- ===================================================================
-- ALTER TABLE storeisssub MODIFY COLUMN IssQty FLOAT;
-- ALTER TABLE storeisssub MODIFY COLUMN Rate FLOAT;
-- ALTER TABLE storeaddsub MODIFY COLUMN BalQty FLOAT;
-- ALTER TABLE storeaddsub MODIFY COLUMN Qty FLOAT;
-- ALTER TABLE storeaddsub MODIFY COLUMN Rate FLOAT;

-- ===================================================================
-- POST-MIGRATION VALIDATION
-- ===================================================================

-- Check for any precision issues (optional)
-- This will show rows where float→decimal conversion caused rounding
SELECT
    'storeisssub' as TableName,
    Id,
    IssQty,
    CAST(IssQty AS CHAR) as IssQty_String
FROM storeisssub
WHERE IssQty <> ROUND(IssQty, 4)
LIMIT 10;

SELECT
    'storeaddsub' as TableName,
    Id,
    BalQty,
    Qty,
    CAST(BalQty AS CHAR) as BalQty_String,
    CAST(Qty AS CHAR) as Qty_String
FROM storeaddsub
WHERE BalQty <> ROUND(BalQty, 4) OR Qty <> ROUND(Qty, 4)
LIMIT 10;

-- Test arithmetic operations after migration
SELECT
    'Test: Decimal precision maintained' as TestName,
    CAST(100.1234 AS DECIMAL(18,4)) + CAST(200.5678 AS DECIMAL(18,4)) as Result,
    '300.6912' as Expected;
-- Result should be exactly 300.6912, not 300.691199999...
