CREATE SEQUENCE id
    START WITH 1000
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


CREATE TABLE bank_account (
  id BIGINT PRIMARY KEY DEFAULT nextval('id'),
  CreatedSeconds int8,
  CreatedNanoseconds int4,
  CreatedTimestamp timestamp,
  UpdatedSeconds int8,
  UpdatedNanoseconds int4,
  UpdatedTimestamp timestamp,
  owner_id uuid,
  currency varchar(255),
  name varchar(255),
  balance_signed decimal(19, 5),
  balance_absolute decimal(19, 5),
  number varchar(255),
  iban varchar(255),
  customer_id varchar(255),
  comment varchar(255),
  BalanceLastUpdateSeconds int8,
  BalanceLastUpdateNanoseconds int4,
  BalanceLastUpdateTimestamp timestamp,
  bank_official_id int8,
  global_id uuid,
  sync_forced boolean,
  DeletedSeconds int8,
  DeletedNanoseconds int4,
  DeletedTimestamp timestamp,
  PRIMARY key (id)
);


CREATE TABLE bank_official (
  id BIGINT PRIMARY KEY DEFAULT nextval('id'),
  CreatedSeconds int8,
  CreatedNanoseconds int4,
  CreatedTimestamp timestamp,
  UpdatedSeconds int8,
  UpdatedNanoseconds int4,
  UpdatedTimestamp timestamp,
  name varchar(255),
  bic varchar(255),
  logo_id int8,
  global_id uuid,
  sync_forced boolean,
  DeletedSeconds int8,
  DeletedNanoseconds int4,
  DeletedTimestamp timestamp,
  PRIMARY key (id)
);


CREATE TABLE file (
  id BIGINT PRIMARY KEY DEFAULT nextval('id'),
  CreatedSeconds int8,
  CreatedNanoseconds int4,
  CreatedTimestamp timestamp,
  UpdatedSeconds int8,
  UpdatedNanoseconds int4,
  UpdatedTimestamp timestamp,
  path varchar(255),
  global_id uuid,
  sync_forced boolean,
  DeletedSeconds int8,
  DeletedNanoseconds int4,
  DeletedTimestamp timestamp,
  PRIMARY key (id)
);


ALTER TABLE bank_account add CONSTRAINT FK_98A5B8ED FOREIGN key (bank_official_id) REFERENCES bank_official;


ALTER TABLE bank_official add CONSTRAINT FK_CDDDE635 FOREIGN key (logo_id) REFERENCES file;