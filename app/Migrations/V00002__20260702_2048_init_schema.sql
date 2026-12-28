create table authorization_role_permissions (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	role varchar(64) not null,
	permission varchar(64) not null,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id),
	unique (role, permission)
);

create table bank_accounts (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	balance_last_update timestamp,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	currency_id int8 not null,
	helper_name varchar(256),
	holder_name varchar(256),
	balance_signed decimal(19, 5) not null,
	balance_absolute decimal(19, 5) not null,
	number varchar(32),
	iban varchar(26) not null,
	customer_id varchar(32),
	comment varchar(1024),
	bank_enterprise_id int8 not null,
	owner_global_id uuid not null,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id)
);

create table bank_enterprises (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	name varchar(256) not null,
	bic varchar(11) not null,
	logo_id int8,
	order_index int4 not null,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id)
);

create table clients (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	name varchar(64) not null,
	latest_version_id int8,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id),
	unique (name)
);

create table client_platforms (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	client_id int8 not null,
	platform_id int8 not null,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id),
	unique (client_id, platform_id)
);

create table client_versions (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	released timestamp not null,
	deprecation timestamp,
	expiration timestamp,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	client_id int8 not null,
	version_code varchar(64) not null,
	version_number int4 not null,
	version_key varchar(80) not null,
	download_link varchar(1024) not null,
	changes varchar(4000) not null,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id),
	unique (client_id, version_code),
	unique (client_id, version_number),
	unique (version_key)
);

create table currencies (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	key varchar(3) not null,
	enabled boolean not null,
	flag varchar(16) not null,
	symbol varchar(16) not null,
	order_index int4 not null,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id)
);

create table endpoints_version_clients (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	endpoints_version int4 not null,
	client_version_id int8 not null,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id),
	unique (endpoints_version, client_version_id)
);

create table files (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	last_downloaded timestamp,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	version_global_id uuid not null,
	version_permanent_url varchar(1024),
	custom_url varchar(1024),
	bucket varchar(64) not null,
	pattern_id int8 not null,
	entity_global_id uuid not null,
	file_name varchar(256) not null,
	title varchar(256) not null,
	description varchar(4000) not null,
	owner_global_id uuid,
	uploader_id uuid not null,
	downloads_count int8 not null,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id),
	unique (pattern_id, entity_global_id)
);

create table file_patterns (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	key varchar(256) not null unique,
	entity_type varchar(128) not null,
	property_name varchar(128) not null,
	extensions varchar(256) not null,
	max_length int8 not null,
	authorization_expression varchar(1024) not null,
	download_mode varchar(64) not null,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id)
);

create table file_versions (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	file_id int8 not null,
	extension varchar(16) not null,
	mime_type varchar(256) not null,
	bytes_count int8 not null,
	sha512 varchar(128) not null,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id)
);

create table file_version_properties (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	file_version_id int8 not null,
	key varchar(256) not null,
	value varchar(4000) not null,
	position int4 not null,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id),
	unique (file_version_id, key)
);

create table localized_resources (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	entity_class varchar(128) not null,
	entity_global_id uuid not null,
	key varchar(128) not null,
	culture varchar(50) not null,
	value varchar(1024) not null,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id)
);

create table platforms (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	name varchar(64) not null,
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id),
	unique (name)
);

create table transactions (
	id BIGINT default nextval('id') not null,
	version int4 not null,
	initialized timestamp not null,
	finished timestamp,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	picture_id int8,
	owner_global_id uuid not null,
	amount_abs decimal(19, 5) not null,
	amount_signed decimal(19, 5) not null,
	original_amount decimal(19, 5) not null,
	original_currency_id int8 not null,
	bank_account_id int8,
	status varchar(64) not null,
	source varchar(64) not null,
	comment varchar(1024),
	remained_signed decimal(19, 5),
	global_id uuid not null unique,
	sync_forced boolean not null,
	primary key (id)
);

create table transaction_references (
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

create table audit.transaction_references_revisions (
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

create table audit.transactions_revisions (
	id BIGINT not null,
	rev int4 not null,
	rev_type int2 not null,
	initialized timestamp,
	initialized_modified boolean,
	finished timestamp,
	finished_modified boolean,
	owner_global_id uuid,
	owner_global_id_modified boolean,
	amount_abs decimal(19, 5),
	amount_abs_modified boolean,
	amount_signed decimal(19, 5),
	amount_signed_modified boolean,
	original_amount decimal(19, 5),
	original_amount_modified boolean,
	status varchar(64),
	status_modified boolean,
	source varchar(64),
	source_modified boolean,
	comment varchar(1024),
	comment_modified boolean,
	remained_signed decimal(19, 5),
	remained_signed_modified boolean,
	picture_id BIGINT,
	picture_modified boolean,
	original_currency_id BIGINT,
	original_currency_modified boolean,
	bank_account_id BIGINT,
	bank_account_modified boolean,
	references_modified boolean,
	primary key (id, rev)
);

create table audit.file_version_properties_revisions (
	id BIGINT not null,
	rev int4 not null,
	rev_type int2 not null,
	key varchar(256),
	key_modified boolean,
	value varchar(4000),
	value_modified boolean,
	position int4,
	position_modified boolean,
	file_version_id BIGINT,
	file_version_modified boolean,
	primary key (id, rev)
);

create table audit.file_versions_revisions (
	id BIGINT not null,
	rev int4 not null,
	rev_type int2 not null,
	extension varchar(16),
	extension_modified boolean,
	mime_type varchar(256),
	mime_type_modified boolean,
	bytes_count int8,
	bytes_count_modified boolean,
	sha512 varchar(128),
	sha512_modified boolean,
	file_id BIGINT,
	file_modified boolean,
	properties_modified boolean,
	primary key (id, rev)
);

create table audit.files_revisions (
	id BIGINT not null,
	rev int4 not null,
	rev_type int2 not null,
	last_downloaded timestamp,
	last_downloaded_modified boolean,
	version_global_id uuid,
	version_global_id_modified boolean,
	version_permanent_url varchar(1024),
	version_permanent_url_modified boolean,
	custom_url varchar(1024),
	custom_url_modified boolean,
	bucket varchar(64),
	bucket_modified boolean,
	entity_global_id uuid,
	entity_global_id_modified boolean,
	file_name varchar(256),
	file_name_modified boolean,
	title varchar(256),
	title_modified boolean,
	description varchar(4000),
	description_modified boolean,
	owner_global_id uuid,
	owner_global_id_modified boolean,
	uploader_id uuid,
	uploader_id_modified boolean,
	downloads_count int8,
	downloads_count_modified boolean,
	pattern_id BIGINT,
	pattern_modified boolean,
	versions_modified boolean,
	primary key (id, rev)
);

create table audit.rev_info (
	rev serial,
	rev_timestamp timestamp,
	primary key (rev)
);

alter table
	bank_accounts
add
	constraint fk__bank_accounts__currency_id foreign key (currency_id) references currencies;

alter table
	bank_accounts
add
	constraint fk__bank_accounts__bank_enterprise_id foreign key (bank_enterprise_id) references bank_enterprises;

alter table
	bank_enterprises
add
	constraint fk__bank_enterprises__logo_id foreign key (logo_id) references files;

alter table
	clients
add
	constraint fk__clients__latest_version_id foreign key (latest_version_id) references client_versions;

alter table
	client_platforms
add
	constraint fk__client_platforms__client_id foreign key (client_id) references clients;

alter table
	client_platforms
add
	constraint fk__client_platforms__platform_id foreign key (platform_id) references platforms;

alter table
	client_versions
add
	constraint fk__client_versions__client_id foreign key (client_id) references clients;

alter table
	endpoints_version_clients
add
	constraint fk__endpoints_version_clients__client_version_id foreign key (client_version_id) references client_versions;

create index files__version_global_id on files (version_global_id);

alter table
	files
add
	constraint fk__files__pattern_id foreign key (pattern_id) references file_patterns;

create index file_versions__file on file_versions (file_id);

alter table
	file_versions
add
	constraint fk__file_versions__file_id foreign key (file_id) references files;

create index file_version_properties__file_version on file_version_properties (file_version_id);

alter table
	file_version_properties
add
	constraint fk__file_version_properties__file_version_id foreign key (file_version_id) references file_versions;

alter table
	transactions
add
	constraint fk__transactions__picture_id foreign key (picture_id) references files;

alter table
	transactions
add
	constraint fk__transactions__original_currency_id foreign key (original_currency_id) references currencies;

alter table
	transactions
add
	constraint fk__transactions__bank_account_id foreign key (bank_account_id) references bank_accounts;

alter table
	transaction_references
add
	constraint fk__transaction_references__transaction_id foreign key (transaction_id) references transactions;

alter table
	audit.transaction_references_revisions
add
	constraint fk__transaction_references_revisions__rev foreign key (rev) references audit.rev_info;

alter table
	audit.transactions_revisions
add
	constraint fk__transactions_revisions__rev foreign key (rev) references audit.rev_info;

alter table
	audit.file_version_properties_revisions
add
	constraint fk__file_version_properties_revisions__rev foreign key (rev) references audit.rev_info;

alter table
	audit.file_versions_revisions
add
	constraint fk__file_versions_revisions__rev foreign key (rev) references audit.rev_info;

alter table
	audit.files_revisions
add
	constraint fk__files_revisions__rev foreign key (rev) references audit.rev_info;