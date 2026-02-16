-- ===================================================================
-- Migration: Migrate Material Issue Tables from MyISAM to InnoDB
-- Date: 2026-02-13
-- Issue: HIGH-6 - MyISAM engine limitations (no FK, no transactions, no crash recovery)
-- Evidence: Analysis Part 3, Phase 24.2, Recommendation #5
-- ===================================================================

-- CRITICAL: This migration enables:
-- 1. Foreign Key constraints (data integrity)
-- 2. Transaction support at engine level (ACID compliance)
-- 3. Crash recovery (durability)
-- 4. Row-level locking (better concurrency)

-- WARNING: Table must have PRIMARY KEY before migration
-- Prerequisites: Run migration 005 (Add PRIMARY Keys) first

-- Verify prerequisites
-- ===================================================================
SELECT
    TABLE_NAME,
    ENGINE,
    (SELECT COUNT(*)
     FROM information_schema.KEY_COLUMN_USAGE
     WHERE TABLE_SCHEMA='future_tech_erp'
       AND TABLE_NAME=t.TABLE_NAME
       AND CONSTRAINT_NAME='PRIMARY') as HasPrimaryKey
FROM information_schema.TABLES t
WHERE TABLE_SCHEMA = 'future_tech_erp'
  AND TABLE_NAME IN ('storeiss', 'storeisssub', 'storeaddsub');

-- Expected: All 3 tables should show HasPrimaryKey=1
-- If HasPrimaryKey=0, STOP and run migration 005 first!


-- Migrate to InnoDB
-- ===================================================================

-- StoreIss (Material Issue Header)
ALTER TABLE storeiss ENGINE=InnoDB;

-- StoreIssSub (Material Issue Details)
ALTER TABLE storeisssub ENGINE=InnoDB;

-- StoreAddSub (Stock Records)
ALTER TABLE storeaddsub ENGINE=InnoDB;


-- Verify migration
-- ===================================================================
SELECT TABLE_NAME, ENGINE, TABLE_ROWS
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = 'future_tech_erp'
  AND TABLE_NAME IN ('storeiss', 'storeisssub', 'storeaddsub');

-- Expected: All 3 tables show ENGINE='InnoDB'


-- Add Foreign Key Constraints (Now possible with InnoDB)
-- ===================================================================

-- FK: StoreIssSub.Id -> StoreIss.Id
-- Ensures material issue details belong to valid header
ALTER TABLE storeisssub
ADD CONSTRAINT fk_storeisssub_storeiss
FOREIGN KEY (Id) REFERENCES storeiss(Id)
ON DELETE RESTRICT  -- Prevent deleting header if details exist
ON UPDATE CASCADE;   -- Update details if header Id changes

-- FK: StoreIssSub.ItemId -> Item.ItemId
-- Ensures material issue references valid items
-- COMMENTED OUT - Requires Item table to have PRIMARY KEY first
-- ALTER TABLE storeisssub
-- ADD CONSTRAINT fk_storeisssub_item
-- FOREIGN KEY (ItemId) REFERENCES item(ItemId)
-- ON DELETE RESTRICT
-- ON UPDATE CASCADE;


-- Verify Foreign Keys
-- ===================================================================
SELECT
    CONSTRAINT_NAME,
    TABLE_NAME,
    COLUMN_NAME,
    REFERENCED_TABLE_NAME,
    REFERENCED_COLUMN_NAME
FROM information_schema.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA = 'future_tech_erp'
  AND CONSTRAINT_NAME LIKE 'fk_%'
  AND TABLE_NAME IN ('storeiss', 'storeisssub', 'storeaddsub');


-- Performance comparison
-- ===================================================================
-- MyISAM: Table-level locking (blocks entire table during write)
-- InnoDB: Row-level locking (only locks affected rows)

-- Test concurrent writes (before vs after):
-- Before (MyISAM): User A saves MI, User B blocked until A completes
-- After (InnoDB): User A saves MI #1, User B saves MI #2 concurrently


-- ===================================================================
-- ROLLBACK SCRIPT (Use with caution - loses FK constraints)
-- ===================================================================
-- ALTER TABLE storeisssub DROP FOREIGN KEY fk_storeisssub_storeiss;
-- ALTER TABLE storeiss ENGINE=MyISAM;
-- ALTER TABLE storeisssub ENGINE=MyISAM;
-- ALTER TABLE storeaddsub ENGINE=MyISAM;


-- ===================================================================
-- BENEFITS GAINED
-- ===================================================================
-- ✅ Foreign Key constraints enforce referential integrity
-- ✅ Transaction support at storage engine level
-- ✅ Crash recovery protects against data corruption
-- ✅ Row-level locking improves concurrent user performance
-- ✅ Better memory utilization (buffer pool)
-- ✅ Full-text search capabilities (InnoDB supports FULLTEXT in MySQL 5.6+)
