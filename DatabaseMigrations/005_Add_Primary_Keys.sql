-- ===================================================================
-- Migration: Add PRIMARY KEYs to Material Issue Tables
-- Date: 2026-02-13
-- Issue: HIGH-4 - Missing PRIMARY KEYs allow duplicate records
-- Evidence: Analysis Part 2, Phase 3.2
-- ===================================================================

-- CRITICAL: Backup data before running this migration
-- This will fail if duplicate records exist

-- Check for duplicates BEFORE adding PRIMARY KEY
-- ===================================================================
SELECT 'storeiss' as TableName, Id, COUNT(*) as DuplicateCount
FROM storeiss
WHERE TI=6
GROUP BY Id
HAVING COUNT(*) > 1;

SELECT 'storeisssub' as TableName, Id, SlNo, COUNT(*) as DuplicateCount
FROM storeisssub
GROUP BY Id, SlNo
HAVING COUNT(*) > 1;

SELECT 'storeaddsub' as TableName, Id, COUNT(*) as DuplicateCount
FROM storeaddsub
GROUP BY Id
HAVING COUNT(*) > 1;

-- If any results above, STOP and clean duplicates first!


-- Add PRIMARY KEYs
-- ===================================================================

-- StoreIss: PRIMARY KEY on Id
ALTER TABLE storeiss
ADD PRIMARY KEY (Id);

-- StoreIssSub: Composite PRIMARY KEY on (Id, SlNo)
-- Id = Material Issue Id, SlNo = Line number within that issue
ALTER TABLE storeisssub
ADD PRIMARY KEY (Id, SlNo);

-- StoreAddSub: PRIMARY KEY on Id
ALTER TABLE storeaddsub
ADD PRIMARY KEY (Id);


-- Verify PRIMARY KEYs added
-- ===================================================================
SELECT
    TABLE_NAME,
    COLUMN_NAME,
    CONSTRAINT_NAME
FROM information_schema.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA = 'future_tech_erp'
  AND TABLE_NAME IN ('storeiss', 'storeisssub', 'storeaddsub')
  AND CONSTRAINT_NAME = 'PRIMARY'
ORDER BY TABLE_NAME, ORDINAL_POSITION;

-- Expected results:
-- storeiss -> PRIMARY on Id
-- storeisssub -> PRIMARY on (Id, SlNo)
-- storeaddsub -> PRIMARY on Id


-- ===================================================================
-- ROLLBACK SCRIPT (Use with caution)
-- ===================================================================
-- ALTER TABLE storeiss DROP PRIMARY KEY;
-- ALTER TABLE storeisssub DROP PRIMARY KEY;
-- ALTER TABLE storeaddsub DROP PRIMARY KEY;
