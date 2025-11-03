CREATE SEQUENCE id
    START WITH 1000
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;

CREATE TABLE bank_account (
        id BIGINT PRIMARY KEY DEFAULT nextval('id'),
        global_id UUID NOT NULL,
        sync_forced boolean NOT NULL,
        created TIMESTAMP WITH TIME ZONE NOT NULL,
        updated TIMESTAMP WITH TIME ZONE NOT NULL,
        deleted TIMESTAMP WITH TIME ZONE,
        currency VARCHAR(3) NOT NULL,
        name VARCHAR(255) NOT NULL,
        balance_signed DECIMAL(19,4) NOT NULL,
        balance_absolute DECIMAL(19,4) NOT NULL,
        number VARCHAR(255) NOT NULL,
        iban VARCHAR(26) NOT NULL,
        customer_id VARCHAR(255) NOT NULL,
        comment TEXT,
        balance_last_updated TIMESTAMP WITH TIME ZONE NULL,
        bank_name VARCHAR(255) NOT NULL,
        bic VARCHAR(255) NOT NULL,
        bank_logo VARCHAR(255) NOT NULL
);