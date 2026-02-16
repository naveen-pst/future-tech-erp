-- ===================================================================
-- Migration: Add Performance Indexes
-- Date: 2026-02-13
-- Issue: HIGH-3 - Missing indexes causing slow queries
-- Evidence: Analysis Part 2, Phase 3.2
-- ===================================================================

-- STOREISS Table Indexes
-- ===================================================================

-- Index on TI (Transaction Type) - Used in WHERE TI=6
CREATE INDEX idx_storeiss_ti ON storeiss(TI);

-- Index on CompanyId - Used in WHERE CompanyId=X
CREATE INDEX idx_storeiss_companyid ON storeiss(CompanyId);

-- Index on DOI (Date of Issue) - Used in date range queries
CREATE INDEX idx_storeiss_doi ON storeiss(DOI);

-- Composite index for common query pattern
CREATE INDEX idx_storeiss_ti_companyid ON storeiss(TI, CompanyId);

-- Index on RouteCardNo for LIKE searches
CREATE INDEX idx_storeiss_routecardno ON storeiss(RouteCardNo);

-- Index on WorkOrderNo for LIKE searches
CREATE INDEX idx_storeiss_workorderno ON storeiss(WorkOrderNo);


-- STOREISSSUB Table Indexes
-- ===================================================================

-- Index on Id (Foreign key to StoreIss)
CREATE INDEX idx_storeisssub_id ON storeisssub(Id);

-- Index on ItemId - Used in joins and lookups
CREATE INDEX idx_storeisssub_itemid ON storeisssub(ItemId);

-- Composite index for common join pattern
CREATE INDEX idx_storeisssub_id_itemid ON storeisssub(Id, ItemId);


-- STOREADDSUB Table Indexes
-- ===================================================================

-- Index on ItemId - Used in WHERE ItemId=X for stock lookups
CREATE INDEX idx_storeaddsub_itemid ON storeaddsub(ItemId);

-- Index on BalQty - Used in WHERE BalQty > 0
CREATE INDEX idx_storeaddsub_balqty ON storeaddsub(BalQty);

-- Composite index for FIFO stock query (most critical)
-- SELECT Id, BalQty FROM StoreAddSub WHERE ItemId=X AND BalQty > 0 ORDER BY Id ASC
CREATE INDEX idx_storeaddsub_itemid_balqty_id ON storeaddsub(ItemId, BalQty, Id);

-- Index on trak field for traceability queries
CREATE INDEX idx_storeaddsub_trak ON storeaddsub(trak(100));


-- Verify indexes created
-- ===================================================================
SELECT
    TABLE_NAME,
    INDEX_NAME,
    COLUMN_NAME,
    SEQ_IN_INDEX,
    NON_UNIQUE
FROM information_schema.STATISTICS
WHERE TABLE_SCHEMA = 'future_tech_erp'
  AND TABLE_NAME IN ('storeiss', 'storeisssub', 'storeaddsub')
  AND INDEX_NAME LIKE 'idx_%'
ORDER BY TABLE_NAME, INDEX_NAME, SEQ_IN_INDEX;


-- Performance validation queries
-- ===================================================================

-- Test 1: Material issue list query (should use idx_storeiss_ti_companyid)
EXPLAIN SELECT * FROM StoreIss WHERE TI=6 AND CompanyId=1 ORDER BY DOI DESC LIMIT 100;

-- Test 2: FIFO stock query (should use idx_storeaddsub_itemid_balqty_id)
EXPLAIN SELECT Id, BalQty FROM StoreAddSub WHERE ItemId=123 AND BalQty > 0 ORDER BY Id ASC;

-- Test 3: Material issue details (should use idx_storeisssub_id)
EXPLAIN SELECT * FROM StoreIssSub WHERE Id=100;

-- Expected: All queries should show "Using index" or "Using where; Using index" in Extra column


-- ===================================================================
-- ROLLBACK SCRIPT
-- ===================================================================
-- DROP INDEX idx_storeiss_ti ON storeiss;
-- DROP INDEX idx_storeiss_companyid ON storeiss;
-- DROP INDEX idx_storeiss_doi ON storeiss;
-- DROP INDEX idx_storeiss_ti_companyid ON storeiss;
-- DROP INDEX idx_storeiss_routecardno ON storeiss;
-- DROP INDEX idx_storeiss_workorderno ON storeiss;
-- DROP INDEX idx_storeisssub_id ON storeisssub;
-- DROP INDEX idx_storeisssub_itemid ON storeisssub;
-- DROP INDEX idx_storeisssub_id_itemid ON storeisssub;
-- DROP INDEX idx_storeaddsub_itemid ON storeaddsub;
-- DROP INDEX idx_storeaddsub_balqty ON storeaddsub;
-- DROP INDEX idx_storeaddsub_itemid_balqty_id ON storeaddsub;
-- DROP INDEX idx_storeaddsub_trak ON storeaddsub;
