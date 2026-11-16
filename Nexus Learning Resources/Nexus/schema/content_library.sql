-- Reference schema only. Contains no personal records or databases.
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS documents (
    id INTEGER PRIMARY KEY,
    kind TEXT NOT NULL CHECK (kind IN ('video', 'ai_session', 'note')),
    external_id TEXT NOT NULL,
    title TEXT NOT NULL DEFAULT '',
    source_path TEXT NOT NULL DEFAULT '',
    captured_at TEXT,
    caption TEXT NOT NULL DEFAULT '',
    transcript TEXT NOT NULL DEFAULT '',
    visual_text TEXT NOT NULL DEFAULT '',
    raw_text TEXT NOT NULL DEFAULT '',
    summary TEXT NOT NULL DEFAULT '',
    review_state TEXT NOT NULL DEFAULT '' CHECK (review_state IN ('', 'quality_review', 'manual_review')),
    layer TEXT CHECK (layer IS NULL OR layer IN ('research', 'wiki')),
    content_hash TEXT,
    file_size_bytes INTEGER,
    source_mtime TEXT,
    warning_count INTEGER NOT NULL DEFAULT 0 CHECK (warning_count >= 0),
    metadata_json TEXT NOT NULL DEFAULT '{}',
    created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (kind, external_id)
);

CREATE TABLE IF NOT EXISTS segments (
    document_id INTEGER NOT NULL REFERENCES documents(id) ON DELETE CASCADE,
    ordinal INTEGER NOT NULL,
    speaker TEXT NOT NULL DEFAULT '',
    text TEXT NOT NULL,
    start_ms INTEGER,
    end_ms INTEGER,
    heading_path TEXT,
    start_line INTEGER,
    end_line INTEGER,
    PRIMARY KEY (document_id, ordinal)
);

CREATE TABLE IF NOT EXISTS import_runs (
    id INTEGER PRIMARY KEY,
    scope TEXT NOT NULL,
    research_root TEXT NOT NULL DEFAULT '',
    wiki_root TEXT NOT NULL DEFAULT '',
    started_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    completed_at TEXT,
    status TEXT NOT NULL CHECK (status IN ('dry_run', 'success', 'failed')),
    files_seen INTEGER NOT NULL DEFAULT 0,
    files_added INTEGER NOT NULL DEFAULT 0,
    files_updated INTEGER NOT NULL DEFAULT 0,
    files_renamed INTEGER NOT NULL DEFAULT 0,
    files_deleted INTEGER NOT NULL DEFAULT 0,
    warnings_count INTEGER NOT NULL DEFAULT 0,
    report_path TEXT NOT NULL DEFAULT '',
    error_text TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS import_run_files (
    id INTEGER PRIMARY KEY,
    run_id INTEGER NOT NULL REFERENCES import_runs(id) ON DELETE CASCADE,
    external_id TEXT NOT NULL,
    layer TEXT NOT NULL CHECK (layer IN ('research', 'wiki')),
    content_hash TEXT,
    action TEXT NOT NULL CHECK (action IN ('unchanged', 'added', 'updated', 'renamed', 'deleted')),
    warning_count INTEGER NOT NULL DEFAULT 0,
    error_text TEXT NOT NULL DEFAULT '',
    UNIQUE (run_id, external_id)
);

CREATE TABLE IF NOT EXISTS relationships (
    id INTEGER PRIMARY KEY,
    source_document_id INTEGER NOT NULL REFERENCES documents(id) ON DELETE CASCADE,
    source_segment_ordinal INTEGER,
    raw_target TEXT NOT NULL,
    display_text TEXT NOT NULL DEFAULT '',
    normalized_target TEXT NOT NULL DEFAULT '',
    anchor TEXT NOT NULL DEFAULT '',
    resolved_document_id INTEGER REFERENCES documents(id) ON DELETE SET NULL,
    resolution_status TEXT NOT NULL CHECK (resolution_status IN ('resolved', 'ambiguous', 'missing')),
    occurrence_ordinal INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS tags (
    document_id INTEGER NOT NULL REFERENCES documents(id) ON DELETE CASCADE,
    tag TEXT NOT NULL,
    tag_type TEXT NOT NULL CHECK (tag_type IN ('category', 'topic', 'tool', 'entity', 'format')),
    confidence REAL CHECK (confidence IS NULL OR (confidence >= 0 AND confidence <= 1)),
    source TEXT NOT NULL DEFAULT 'manual',
    CHECK (tag = lower(tag)),
    PRIMARY KEY (document_id, tag, tag_type)
);

CREATE INDEX IF NOT EXISTS idx_documents_kind ON documents(kind);
CREATE INDEX IF NOT EXISTS idx_documents_captured_at ON documents(captured_at);
CREATE INDEX IF NOT EXISTS idx_tags_tag ON tags(tag, tag_type);
CREATE INDEX IF NOT EXISTS idx_documents_layer ON documents(layer);
CREATE INDEX IF NOT EXISTS idx_import_run_files_run ON import_run_files(run_id);
CREATE INDEX IF NOT EXISTS idx_relationships_source ON relationships(source_document_id);
CREATE INDEX IF NOT EXISTS idx_relationships_target ON relationships(resolved_document_id);

CREATE VIRTUAL TABLE IF NOT EXISTS documents_fts USING fts5(
    title, caption, transcript, visual_text, raw_text, summary, tags,
    document_id UNINDEXED,
    tokenize = 'porter unicode61'
);

CREATE VIRTUAL TABLE IF NOT EXISTS segments_fts USING fts5(
    heading_path,
    text,
    tags,
    document_id UNINDEXED,
    segment_ordinal UNINDEXED,
    tokenize = 'porter unicode61'
);
