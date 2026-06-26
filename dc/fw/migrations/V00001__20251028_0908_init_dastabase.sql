CREATE SEQUENCE id START WITH 1000 INCREMENT BY 1 NO MINVALUE NO MAXVALUE CACHE 1;

create table bank_accounts (
	id BIGINT default nextval('id') not null,
	balance_last_update timestamp,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	owner_id uuid not null,
	currency varchar(255) not null,
	name varchar(255),
	balance_signed decimal(19, 5) not null,
	balance_absolute decimal(19, 5) not null,
	number varchar(255) not null,
	iban varchar(255) not null,
	customer_id varchar(255) not null,
	comment varchar(255) not null,
	bank_enterprise_id int8,
	global_id uuid not null,
	sync_forced boolean not null,
	primary key (id)
);

create table bank_enterprises (
	id BIGINT default nextval('id') not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	name varchar(255) not null,
	bic varchar(255) not null,
	logo_id int8,
	global_id uuid not null,
	sync_forced boolean not null,
	primary key (id)
);

create table files (
	id BIGINT default nextval('id') not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	path varchar(255) not null,
	global_id uuid not null,
	sync_forced boolean not null,
	primary key (id)
);

create table authorization_permissions (
	id BIGINT default nextval('id') not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	name varchar(255) not null unique,
	global_id uuid not null,
	sync_forced boolean not null,
	primary key (id)
);

create table authorization_requirements (
	id BIGINT default nextval('id') not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	name varchar(255) not null unique,
	class varchar(255) not null,
	data varchar(255) not null,
	global_id uuid not null,
	sync_forced boolean not null,
	primary key (id)
);

create table authorization_roles (
	id BIGINT default nextval('id') not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	name varchar(255) not null unique,
	global_id uuid not null,
	sync_forced boolean not null,
	primary key (id)
);

create table authorization_role_permissions (
	id BIGINT default nextval('id') not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	role_id int8 not null,
	permission_id int8 not null,
	global_id uuid not null,
	sync_forced boolean not null,
	primary key (id),
	unique (role_id, permission_id)
);

create table authorization_role_permission_requirements (
	id BIGINT default nextval('id') not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	role_permission_id int8 not null,
	requirement_id int8 not null,
	global_id uuid not null,
	sync_forced boolean not null,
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