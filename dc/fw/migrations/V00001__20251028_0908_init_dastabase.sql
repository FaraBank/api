CREATE SEQUENCE id START WITH 1000 INCREMENT BY 1 NO MINVALUE NO MAXVALUE CACHE 1;

create table bank_accounts (
	id BIGINT default nextval('id') not null,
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
	bank_enterprise_id int8,
	global_id uuid,
	sync_forced boolean,
	primary key (id)
);

create table bank_enterprises (
	id BIGINT default nextval('id') not null,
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
	sync_forced boolean,
	primary key (id)
);

create table files (
	id BIGINT default nextval('id') not null,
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
	sync_forced boolean,
	primary key (id)
);

create table authorization_permissions (
	id BIGINT default nextval('id') not null,
	created_seconds int8,
	created_nanoseconds int4,
	created_timestamp timestamp,
	updated_seconds int8,
	updated_nanoseconds int4,
	updated_timestamp timestamp,
	deleted_seconds int8,
	deleted_nanoseconds int4,
	deleted_timestamp timestamp,
	name varchar(255) unique,
	global_id uuid,
	sync_forced boolean,
	primary key (id)
);

create table authorization_requirements (
	id BIGINT default nextval('id') not null,
	created_seconds int8,
	created_nanoseconds int4,
	created_timestamp timestamp,
	updated_seconds int8,
	updated_nanoseconds int4,
	updated_timestamp timestamp,
	deleted_seconds int8,
	deleted_nanoseconds int4,
	deleted_timestamp timestamp,
	name varchar(255) unique,
	class varchar(255),
	data varchar(255),
	global_id uuid,
	sync_forced boolean,
	primary key (id)
);

create table authorization_roles (
	id BIGINT default nextval('id') not null,
	created_seconds int8,
	created_nanoseconds int4,
	created_timestamp timestamp,
	updated_seconds int8,
	updated_nanoseconds int4,
	updated_timestamp timestamp,
	deleted_seconds int8,
	deleted_nanoseconds int4,
	deleted_timestamp timestamp,
	name varchar(255) unique,
	global_id uuid,
	sync_forced boolean,
	primary key (id)
);

create table authorization_role_permissions (
	id BIGINT default nextval('id') not null,
	created_seconds int8,
	created_nanoseconds int4,
	created_timestamp timestamp,
	updated_seconds int8,
	updated_nanoseconds int4,
	updated_timestamp timestamp,
	deleted_seconds int8,
	deleted_nanoseconds int4,
	deleted_timestamp timestamp,
	role_id int8,
	permission_id int8,
	global_id uuid,
	sync_forced boolean,
	primary key (id),
	unique (role_id, permission_id)
);

create table authorization_role_permission_requirements (
	id BIGINT default nextval('id') not null,
	created_seconds int8,
	created_nanoseconds int4,
	created_timestamp timestamp,
	updated_seconds int8,
	updated_nanoseconds int4,
	updated_timestamp timestamp,
	deleted_seconds int8,
	deleted_nanoseconds int4,
	deleted_timestamp timestamp,
	role_permission_id int8,
	requirement_id int8,
	global_id uuid,
	sync_forced boolean,
	primary key (id)
);

alter table
	bank_accounts
add
	constraint FK_8EE01756 foreign key (bank_enterprise_id) references bank_enterprises;

alter table
	bank_enterprises
add
	constraint FK_80187FE8 foreign key (logo_id) references files;

alter table
	authorization_role_permissions
add
	constraint FK_B749DB76 foreign key (role_id) references authorization_roles;

alter table
	authorization_role_permissions
add
	constraint FK_8A65ECAA foreign key (permission_id) references authorization_permissions;

alter table
	authorization_role_permission_requirements
add
	constraint FK_B525E76E foreign key (role_permission_id) references authorization_role_permissions;

alter table
	authorization_role_permission_requirements
add
	constraint FK_3A877A34 foreign key (requirement_id) references authorization_requirements;