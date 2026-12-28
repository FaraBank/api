-- Every column name in lower case, with words separated by _.
ALTER TABLE audit.revinfo RENAME TO rev_info;
ALTER TABLE audit.rev_info RENAME COLUMN revtstmp TO rev_timestamp;
ALTER SEQUENCE audit.revinfo_rev_seq RENAME TO rev_info_rev_seq;
ALTER TABLE audit.transactions_revisions RENAME COLUMN revtype TO rev_type;
ALTER TABLE audit.transactions_revisions RENAME COLUMN ownerglobalid_modified TO owner_global_id_modified;
ALTER TABLE audit.file_version_properties_revisions RENAME COLUMN revtype TO rev_type;
ALTER TABLE audit.file_version_properties_revisions RENAME COLUMN fileversion_modified TO file_version_modified;
ALTER TABLE audit.file_versions_revisions RENAME COLUMN revtype TO rev_type;
ALTER TABLE audit.file_versions_revisions RENAME COLUMN mimetype_modified TO mime_type_modified;
ALTER TABLE audit.file_versions_revisions RENAME COLUMN bytescount_modified TO bytes_count_modified;
ALTER TABLE audit.files_revisions RENAME COLUMN revtype TO rev_type;
ALTER TABLE audit.files_revisions RENAME COLUMN lastdownloaded_modified TO last_downloaded_modified;
ALTER TABLE audit.files_revisions RENAME COLUMN versionglobalid_modified TO version_global_id_modified;
ALTER TABLE audit.files_revisions RENAME COLUMN versionpermanenturl_modified TO version_permanent_url_modified;
ALTER TABLE audit.files_revisions RENAME COLUMN customurl_modified TO custom_url_modified;
ALTER TABLE audit.files_revisions RENAME COLUMN entityglobalid_modified TO entity_global_id_modified;
ALTER TABLE audit.files_revisions RENAME COLUMN filename_modified TO file_name_modified;
ALTER TABLE audit.files_revisions RENAME COLUMN ownerglobalid_modified TO owner_global_id_modified;
ALTER TABLE audit.files_revisions RENAME COLUMN uploaderid_modified TO uploader_id_modified;
ALTER TABLE audit.files_revisions RENAME COLUMN downloadscount_modified TO downloads_count_modified;

-- Meaningful names of foreign keys.
ALTER TABLE bank_accounts RENAME CONSTRAINT fk_fda74a2d TO fk__bank_accounts__currency_id;
ALTER TABLE bank_accounts RENAME CONSTRAINT fk_8ee01756 TO fk__bank_accounts__bank_enterprise_id;
ALTER TABLE bank_enterprises RENAME CONSTRAINT fk_80187fe8 TO fk__bank_enterprises__logo_id;
ALTER TABLE clients RENAME CONSTRAINT fk_68b4b6f2 TO fk__clients__latest_version_id;
ALTER TABLE client_platforms RENAME CONSTRAINT fk_6ad936a1 TO fk__client_platforms__client_id;
ALTER TABLE client_platforms RENAME CONSTRAINT fk_a7c2a245 TO fk__client_platforms__platform_id;
ALTER TABLE client_versions RENAME CONSTRAINT fk_8a733fa6 TO fk__client_versions__client_id;
ALTER TABLE endpoints_version_clients RENAME CONSTRAINT fk_c2fb3fcd TO fk__endpoints_version_clients__client_version_id;
ALTER TABLE files RENAME CONSTRAINT fk_eae00b32 TO fk__files__pattern_id;
ALTER TABLE file_versions RENAME CONSTRAINT fk_5170269d TO fk__file_versions__file_id;
ALTER TABLE file_version_properties RENAME CONSTRAINT fk_218fa428 TO fk__file_version_properties__file_version_id;
ALTER TABLE transactions RENAME CONSTRAINT fk_7124626f TO fk__transactions__picture_id;
ALTER TABLE audit.transactions_revisions RENAME CONSTRAINT fk_b258e5a8 TO fk__transactions_revisions__rev;
ALTER TABLE audit.file_version_properties_revisions RENAME CONSTRAINT fk_1e47d03d TO fk__file_version_properties_revisions__rev;
ALTER TABLE audit.file_versions_revisions RENAME CONSTRAINT fk_93560dd TO fk__file_versions_revisions__rev;
ALTER TABLE audit.files_revisions RENAME CONSTRAINT fk_ef80983b TO fk__files_revisions__rev;

-- Time of deletion, for every entity.
ALTER TABLE authorization_role_permissions ADD COLUMN deleted timestamp;
ALTER TABLE bank_accounts ADD COLUMN deleted timestamp;
ALTER TABLE bank_enterprises ADD COLUMN deleted timestamp;
ALTER TABLE clients ADD COLUMN deleted timestamp;
ALTER TABLE client_platforms ADD COLUMN deleted timestamp;
ALTER TABLE client_versions ADD COLUMN deleted timestamp;
ALTER TABLE currencies ADD COLUMN deleted timestamp;
ALTER TABLE endpoints_version_clients ADD COLUMN deleted timestamp;
ALTER TABLE files ADD COLUMN deleted timestamp;
ALTER TABLE file_patterns ADD COLUMN deleted timestamp;
ALTER TABLE file_versions ADD COLUMN deleted timestamp;
ALTER TABLE file_version_properties ADD COLUMN deleted timestamp;
ALTER TABLE localized_resources ADD COLUMN deleted timestamp;
ALTER TABLE platforms ADD COLUMN deleted timestamp;
ALTER TABLE transactions ADD COLUMN deleted timestamp;

-- Length of every text.
ALTER TABLE authorization_role_permissions
	ALTER COLUMN role TYPE varchar(64),
	ALTER COLUMN permission TYPE varchar(64);
ALTER TABLE bank_accounts
	ALTER COLUMN helper_name TYPE varchar(256),
	ALTER COLUMN holder_name TYPE varchar(256),
	ALTER COLUMN number TYPE varchar(32),
	ALTER COLUMN iban TYPE varchar(26),
	ALTER COLUMN customer_id TYPE varchar(32),
	ALTER COLUMN comment TYPE varchar(1024);
ALTER TABLE bank_enterprises
	ALTER COLUMN name TYPE varchar(256),
	ALTER COLUMN bic TYPE varchar(11);
ALTER TABLE clients
	ALTER COLUMN name TYPE varchar(64);
ALTER TABLE client_versions
	ALTER COLUMN version_code TYPE varchar(64),
	ALTER COLUMN version_key TYPE varchar(80),
	ALTER COLUMN download_link TYPE varchar(1024),
	ALTER COLUMN changes TYPE varchar(4000);
ALTER TABLE currencies
	ALTER COLUMN key TYPE varchar(3),
	ALTER COLUMN flag TYPE varchar(16),
	ALTER COLUMN symbol TYPE varchar(16);
ALTER TABLE files
	ALTER COLUMN version_permanent_url TYPE varchar(1024),
	ALTER COLUMN custom_url TYPE varchar(1024),
	ALTER COLUMN bucket TYPE varchar(64),
	ALTER COLUMN file_name TYPE varchar(256),
	ALTER COLUMN title TYPE varchar(256),
	ALTER COLUMN description TYPE varchar(4000);
ALTER TABLE file_patterns
	ALTER COLUMN key TYPE varchar(256),
	ALTER COLUMN entity_type TYPE varchar(128),
	ALTER COLUMN property_name TYPE varchar(128),
	ALTER COLUMN extensions TYPE varchar(256),
	ALTER COLUMN authorization_expression TYPE varchar(1024),
	ALTER COLUMN download_mode TYPE varchar(64);
ALTER TABLE file_versions
	ALTER COLUMN extension TYPE varchar(16),
	ALTER COLUMN mime_type TYPE varchar(256),
	ALTER COLUMN sha512 TYPE varchar(128);
ALTER TABLE file_version_properties
	ALTER COLUMN key TYPE varchar(256),
	ALTER COLUMN value TYPE varchar(4000);
ALTER TABLE localized_resources
	ALTER COLUMN entity_class TYPE varchar(128),
	ALTER COLUMN key TYPE varchar(128),
	ALTER COLUMN value TYPE varchar(1024);
ALTER TABLE platforms
	ALTER COLUMN name TYPE varchar(64);
ALTER TABLE audit.file_version_properties_revisions
	ALTER COLUMN key TYPE varchar(256),
	ALTER COLUMN value TYPE varchar(4000);
ALTER TABLE audit.file_versions_revisions
	ALTER COLUMN extension TYPE varchar(16),
	ALTER COLUMN mime_type TYPE varchar(256),
	ALTER COLUMN sha512 TYPE varchar(128);
ALTER TABLE audit.files_revisions
	ALTER COLUMN version_permanent_url TYPE varchar(1024),
	ALTER COLUMN custom_url TYPE varchar(1024),
	ALTER COLUMN bucket TYPE varchar(64),
	ALTER COLUMN file_name TYPE varchar(256),
	ALTER COLUMN title TYPE varchar(256),
	ALTER COLUMN description TYPE varchar(4000);

-- Columns and tables that entities have, but the first schema did not.
ALTER TABLE transactions
	ADD COLUMN initialized timestamp not null,
	ADD COLUMN finished timestamp,
	ADD COLUMN amount_abs decimal(19, 5) not null,
	ADD COLUMN amount_signed decimal(19, 5) not null,
	ADD COLUMN original_amount decimal(19, 5) not null,
	ADD COLUMN original_currency_id int8 not null,
	ADD COLUMN bank_account_id int8,
	ADD COLUMN status varchar(64) not null,
	ADD COLUMN source varchar(64) not null,
	ADD COLUMN comment varchar(1024),
	ADD COLUMN remained_signed decimal(19, 5);
ALTER TABLE audit.transactions_revisions
	ADD COLUMN initialized timestamp,
	ADD COLUMN initialized_modified boolean,
	ADD COLUMN finished timestamp,
	ADD COLUMN finished_modified boolean,
	ADD COLUMN amount_abs decimal(19, 5),
	ADD COLUMN amount_abs_modified boolean,
	ADD COLUMN amount_signed decimal(19, 5),
	ADD COLUMN amount_signed_modified boolean,
	ADD COLUMN original_amount decimal(19, 5),
	ADD COLUMN original_amount_modified boolean,
	ADD COLUMN status varchar(64),
	ADD COLUMN status_modified boolean,
	ADD COLUMN source varchar(64),
	ADD COLUMN source_modified boolean,
	ADD COLUMN comment varchar(1024),
	ADD COLUMN comment_modified boolean,
	ADD COLUMN remained_signed decimal(19, 5),
	ADD COLUMN remained_signed_modified boolean,
	ADD COLUMN original_currency_id BIGINT,
	ADD COLUMN original_currency_modified boolean,
	ADD COLUMN bank_account_id BIGINT,
	ADD COLUMN bank_account_modified boolean,
	ADD COLUMN references_modified boolean;
CREATE TABLE transaction_references (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	transaction_id int8 not null,
	label varchar(256) not null,
	reference varchar(256) not null,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id)
);
CREATE TABLE audit.transaction_references_revisions (
	id BIGINT not null,
	rev int4 not null,
	rev_type int2 not null,
	label varchar(256),
	label_modified boolean,
	reference varchar(256),
	reference_modified boolean,
	transaction_id BIGINT,
	transaction_modified boolean,
	primary key (id, rev)
);
ALTER TABLE transactions ADD CONSTRAINT fk__transactions__original_currency_id FOREIGN KEY (original_currency_id) REFERENCES currencies;
ALTER TABLE transactions ADD CONSTRAINT fk__transactions__bank_account_id FOREIGN KEY (bank_account_id) REFERENCES bank_accounts;
ALTER TABLE transaction_references ADD CONSTRAINT fk__transaction_references__transaction_id FOREIGN KEY (transaction_id) REFERENCES transactions;
ALTER TABLE audit.transaction_references_revisions ADD CONSTRAINT fk__transaction_references_revisions__rev FOREIGN KEY (rev) REFERENCES audit.rev_info;

-- fab_ddl runs the migrations and owns the objects. fab_owner can use all of them too, now and later.
GRANT USAGE, CREATE ON SCHEMA audit TO fab_owner;
GRANT ALL ON ALL TABLES IN SCHEMA public, audit TO fab_owner;
GRANT ALL ON ALL SEQUENCES IN SCHEMA public, audit TO fab_owner;
ALTER DEFAULT PRIVILEGES GRANT ALL ON TABLES TO fab_owner;
ALTER DEFAULT PRIVILEGES GRANT ALL ON SEQUENCES TO fab_owner;
ALTER DEFAULT PRIVILEGES GRANT ALL ON SCHEMAS TO fab_owner;