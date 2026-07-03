create table bank_accounts (
	id BIGINT default nextval('id') not null,
	Version int4 not null,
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
	Version int4 not null,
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

create table clients (
	id BIGINT default nextval('id') not null,
	Version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	name varchar(255) not null,
	latest_version_id int8,
	global_id uuid not null,
	sync_forced boolean not null,
	primary key (id),
	unique (name)
);

create table client_platforms (
	id BIGINT default nextval('id') not null,
	Version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	client_id int8 not null,
	platform_id int8 not null,
	global_id uuid not null,
	sync_forced boolean not null,
	primary key (id),
	unique (client_id, platform_id)
);

create table client_versions (
	id BIGINT default nextval('id') not null,
	Version int4 not null,
	released timestamp not null,
	deprecation timestamp,
	expiration timestamp,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	client_id int8 not null,
	version_code varchar(255) not null,
	version_number int4 not null,
	version_key varchar(255) not null,
	download_link varchar(255) not null,
	changes varchar(255) not null,
	global_id uuid not null,
	sync_forced boolean not null,
	primary key (id),
	unique (client_id, version_code),
	unique (client_id, version_number),
	unique (version_key)
);

create table endpoints_version_clients (
	id BIGINT default nextval('id') not null,
	Version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	endpoints_version int4 not null,
	client_version_id int8 not null,
	global_id uuid not null,
	sync_forced boolean not null,
	primary key (id),
	unique (endpoints_version, client_version_id)
);

create table platforms (
	id BIGINT default nextval('id') not null,
	Version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	name varchar(255) not null,
	global_id uuid not null,
	sync_forced boolean not null,
	primary key (id),
	unique (name)
);

create table files (
	id BIGINT default nextval('id') not null,
	Version int4 not null,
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
	Version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	name varchar(255) not null,
	global_id uuid not null,
	sync_forced boolean not null,
	primary key (id),
	unique (name)
);

create table authorization_roles (
	id BIGINT default nextval('id') not null,
	Version int4 not null,
	created timestamp not null,
	updated timestamp not null,
	deleted timestamp,
	name varchar(255) not null,
	global_id uuid not null,
	sync_forced boolean not null,
	primary key (id),
	unique (name)
);

create table authorization_role_permissions (
	id BIGINT default nextval('id') not null,
	Version int4 not null,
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

alter table
	bank_accounts
add
	constraint FK_8EE01756 foreign key (bank_enterprise_id) references bank_enterprises;

alter table
	bank_enterprises
add
	constraint FK_80187FE8 foreign key (logo_id) references files;

alter table
	clients
add
	constraint FK_1E7E19D3 foreign key (latest_version_id) references client_versions;

alter table
	client_platforms
add
	constraint FK_6AD936A1 foreign key (client_id) references clients;

alter table
	client_platforms
add
	constraint FK_A7C2A245 foreign key (platform_id) references platforms;

alter table
	client_versions
add
	constraint FK_8A733FA6 foreign key (client_id) references clients;

alter table
	endpoints_version_clients
add
	constraint FK_C2FB3FCD foreign key (client_version_id) references client_versions;

alter table
	authorization_role_permissions
add
	constraint FK_B749DB76 foreign key (role_id) references authorization_roles;

alter table
	authorization_role_permissions
add
	constraint FK_8A65ECAA foreign key (permission_id) references authorization_permissions;