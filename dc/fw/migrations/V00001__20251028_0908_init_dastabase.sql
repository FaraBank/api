CREATE SEQUENCE id START WITH 1000 INCREMENT BY 1 NO MINVALUE NO MAXVALUE CACHE 1;

CREATE TABLE bank_accounts (
	id BIGINT PRIMARY KEY DEFAULT nextval('id'),
	balance_last_update_seconds int8,
	balance_last_update_nanoseconds int4,
	balance_last_update_timestamp timestamp,
	created_seconds int8,
	created_nanoseconds int4,
	created_timestamp timestamp,
	updated_seconds int8,
	updated_nanoseconds int4,
	updated_timestamp timestamp,
	deleted_seconds int8,
	deleted_nanoseconds int4,
	deleted_timestamp timestamp,
	owner_id uuid,
	currency varchar(255),
	name varchar(255),
	balance_signed decimal(19, 5),
	balance_absolute decimal(19, 5),
	number varchar(255),
	iban varchar(255),
	customer_id varchar(255),
	comment varchar(255),
	bank_official_id int8,
	global_id uuid,
	sync_forced boolean
);

CREATE TABLE bank_enterprises (
	id BIGINT PRIMARY KEY DEFAULT nextval('id'),
	created_seconds int8,
	created_nanoseconds int4,
	created_timestamp timestamp,
	updated_seconds int8,
	updated_nanoseconds int4,
	updated_timestamp timestamp,
	deleted_seconds int8,
	deleted_nanoseconds int4,
	deleted_timestamp timestamp,
	name varchar(255),
	bic varchar(255),
	logo_id int8,
	global_id uuid,
	sync_forced boolean
);

CREATE TABLE files (
	id BIGINT PRIMARY KEY DEFAULT nextval('id'),
	created_seconds int8,
	created_nanoseconds int4,
	created_timestamp timestamp,
	updated_seconds int8,
	updated_nanoseconds int4,
	updated_timestamp timestamp,
	deleted_seconds int8,
	deleted_nanoseconds int4,
	deleted_timestamp timestamp,
	path varchar(255),
	global_id uuid,
	sync_forced boolean
);

create table policy_requirements (
	id BIGINT PRIMARY KEY DEFAULT nextval('id'),
	created_seconds int8,
	created_nanoseconds int4,
	created_timestamp timestamp,
	updated_seconds int8,
	updated_nanoseconds int4,
	updated_timestamp timestamp,
	deleted_seconds int8,
	deleted_nanoseconds int4,
	deleted_timestamp timestamp,
	policy varchar(255),
	requirement_id int8,
	global_id uuid,
	sync_forced boolean,
	primary key (id)
);

create table role_permissions (
	id BIGINT PRIMARY KEY DEFAULT nextval('id'),
	created_seconds int8,
	created_nanoseconds int4,
	created_timestamp timestamp,
	updated_seconds int8,
	updated_nanoseconds int4,
	updated_timestamp timestamp,
	deleted_seconds int8,
	deleted_nanoseconds int4,
	deleted_timestamp timestamp,
	role varchar(255),
	permission varchar(255),
	global_id uuid,
	sync_forced boolean,
	primary key (id)
);

create table security_requirements (
	id BIGINT PRIMARY KEY DEFAULT nextval('id'),
	created_seconds int8,
	created_nanoseconds int4,
	created_timestamp timestamp,
	updated_seconds int8,
	updated_nanoseconds int4,
	updated_timestamp timestamp,
	deleted_seconds int8,
	deleted_nanoseconds int4,
	deleted_timestamp timestamp,
	name varchar(255),
	type varchar(255),
	data varchar(255),
	global_id uuid,
	sync_forced boolean,
	primary key (id)
);

ALTER TABLE
	bank_account
add
	CONSTRAINT FK_98A5B8ED FOREIGN key (bank_official_id) REFERENCES bank_official;

ALTER TABLE
	bank_official
add
	CONSTRAINT FK_CDDDE635 FOREIGN key (logo_id) REFERENCES file;

alter table
	bank_accounts
add
	constraint FK_8EE01756 foreign key (bank_enterprise_id) references bank_enterprises;

alter table
	bank_enterprises
add
	constraint FK_80187FE8 foreign key (logo_id) references files;

alter table
	policy_requirements
add
	constraint FK_35CF692D foreign key (requirement_id) references security_requirements;