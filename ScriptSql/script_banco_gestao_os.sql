DROP TABLE IF EXISTS auditoria CASCADE;
DROP TABLE IF EXISTS historico_status_os CASCADE;
DROP TABLE IF EXISTS ordens_servico_itens CASCADE;
DROP TABLE IF EXISTS ordens_servico CASCADE;
DROP TABLE IF EXISTS servicos CASCADE;
DROP TABLE IF EXISTS clientes CASCADE;

CREATE TABLE clientes (
    id SERIAL PRIMARY KEY,
    nome VARCHAR(150) NOT NULL,
    documento VARCHAR(20) NOT NULL,
    tipo VARCHAR(10) NOT NULL,
    email VARCHAR(150),
    telefone VARCHAR(30),
    data_cadastro TIMESTAMP NOT NULL DEFAULT NOW(),
    ativo BOOLEAN NOT NULL DEFAULT TRUE,

    CONSTRAINT uq_clientes_documento UNIQUE (documento),
    CONSTRAINT ck_clientes_tipo CHECK (tipo IN ('Física', 'Jurídica'))
);

CREATE INDEX idx_clientes_documento ON clientes(documento);
CREATE INDEX idx_clientes_ativo ON clientes(ativo);
CREATE INDEX idx_clientes_nome ON clientes(nome);

CREATE TABLE servicos (
    id SERIAL PRIMARY KEY,
    nome VARCHAR(150) NOT NULL,
    valor_base NUMERIC(12,2) NOT NULL,
    percentual_imposto NUMERIC(5,2) NOT NULL,
    ativo BOOLEAN NOT NULL DEFAULT TRUE,

    CONSTRAINT ck_servicos_valor_base CHECK (valor_base > 0),
    CONSTRAINT ck_servicos_percentual CHECK (percentual_imposto >= 0 AND percentual_imposto <= 100)
);

CREATE INDEX idx_servicos_nome ON servicos(nome);
CREATE INDEX idx_servicos_ativo ON servicos(ativo);

CREATE TABLE ordens_servico (
    id SERIAL PRIMARY KEY,
    cliente_id INT NOT NULL,
    data_abertura TIMESTAMP NOT NULL DEFAULT NOW(),
    data_conclusao TIMESTAMP NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'Aberta',
    observacao TEXT,
    valor_total NUMERIC(12,2) NOT NULL DEFAULT 0,
    versao INT NOT NULL DEFAULT 1,

    CONSTRAINT fk_os_cliente FOREIGN KEY (cliente_id) REFERENCES clientes(id),
    CONSTRAINT ck_os_status CHECK (status IN ('Aberta', 'Em Andamento', 'Concluída', 'Cancelada')),
    CONSTRAINT ck_os_valor_total CHECK (valor_total >= 0)
);

CREATE INDEX idx_os_data_abertura ON ordens_servico(data_abertura);
CREATE INDEX idx_os_status ON ordens_servico(status);
CREATE INDEX idx_os_cliente_id ON ordens_servico(cliente_id);

CREATE INDEX idx_os_abertas_cliente_data
ON ordens_servico(cliente_id, data_abertura)
WHERE status IN ('Aberta', 'Em Andamento');

CREATE TABLE ordens_servico_itens (
    id SERIAL PRIMARY KEY,
    ordem_servico_id INT NOT NULL,
    servico_id INT NOT NULL,
    quantidade NUMERIC(12,2) NOT NULL,
    valor_unitario NUMERIC(12,2) NOT NULL,
    percentual_imposto_aplicado NUMERIC(5,2) NOT NULL,
    valor_total_item NUMERIC(12,2) NOT NULL,

    CONSTRAINT fk_item_os FOREIGN KEY (ordem_servico_id) REFERENCES ordens_servico(id) ON DELETE CASCADE,
    CONSTRAINT fk_item_servico FOREIGN KEY (servico_id) REFERENCES servicos(id),
    CONSTRAINT ck_item_quantidade CHECK (quantidade > 0),
    CONSTRAINT ck_item_valor_unitario CHECK (valor_unitario > 0),
    CONSTRAINT ck_item_percentual CHECK (percentual_imposto_aplicado >= 0 AND percentual_imposto_aplicado <= 100),
    CONSTRAINT ck_item_valor_total CHECK (valor_total_item > 0)
);

CREATE INDEX idx_itens_os_id ON ordens_servico_itens(ordem_servico_id);
CREATE INDEX idx_itens_servico_id ON ordens_servico_itens(servico_id);

CREATE TABLE historico_status_os (
    id SERIAL PRIMARY KEY,
    ordem_servico_id INT NOT NULL,
    status_anterior VARCHAR(20),
    status_novo VARCHAR(20) NOT NULL,
    data_hora TIMESTAMP NOT NULL DEFAULT NOW(),
    usuario VARCHAR(100) NOT NULL,

    CONSTRAINT fk_historico_os FOREIGN KEY (ordem_servico_id) REFERENCES ordens_servico(id),
    CONSTRAINT ck_historico_status_anterior CHECK (
        status_anterior IS NULL OR status_anterior IN ('Aberta', 'Em Andamento', 'Concluída', 'Cancelada')
    ),
    CONSTRAINT ck_historico_status_novo CHECK (status_novo IN ('Aberta', 'Em Andamento', 'Concluída', 'Cancelada'))
);

CREATE INDEX idx_historico_os_id ON historico_status_os(ordem_servico_id);
CREATE INDEX idx_historico_data_hora ON historico_status_os(data_hora);

CREATE TABLE auditoria (
    id SERIAL PRIMARY KEY,
    entidade VARCHAR(100) NOT NULL,
    id_registro INT NOT NULL,
    operacao VARCHAR(20) NOT NULL,
    data_hora TIMESTAMP NOT NULL DEFAULT NOW(),
    usuario VARCHAR(100) NOT NULL,
    snapshot_json TEXT NOT NULL,

    CONSTRAINT ck_auditoria_operacao CHECK (operacao IN ('INSERT', 'UPDATE', 'DELETE'))
);

CREATE INDEX idx_auditoria_entidade_registro ON auditoria(entidade, id_registro);
CREATE INDEX idx_auditoria_data_hora ON auditoria(data_hora);

CREATE OR REPLACE FUNCTION fn_auditoria_ordens_servico()
RETURNS TRIGGER AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        INSERT INTO auditoria 
        (entidade, id_registro, operacao, data_hora, usuario, snapshot_json)
        VALUES 
        ('ordens_servico', NEW.id, 'INSERT', NOW(), CURRENT_USER, row_to_json(NEW)::TEXT);

        RETURN NEW;
    END IF;

    IF TG_OP = 'UPDATE' THEN
        INSERT INTO auditoria 
        (entidade, id_registro, operacao, data_hora, usuario, snapshot_json)
        VALUES 
        ('ordens_servico', NEW.id, 'UPDATE', NOW(), CURRENT_USER, row_to_json(NEW)::TEXT);

        RETURN NEW;
    END IF;

    IF TG_OP = 'DELETE' THEN
        INSERT INTO auditoria 
        (entidade, id_registro, operacao, data_hora, usuario, snapshot_json)
        VALUES 
        ('ordens_servico', OLD.id, 'DELETE', NOW(), CURRENT_USER, row_to_json(OLD)::TEXT);

        RETURN OLD;
    END IF;

    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_auditoria_ordens_servico
AFTER INSERT OR UPDATE OR DELETE ON ordens_servico
FOR EACH ROW
EXECUTE FUNCTION fn_auditoria_ordens_servico();

CREATE OR REPLACE FUNCTION fn_auditoria_ordens_servico_itens()
RETURNS TRIGGER AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        INSERT INTO auditoria 
        (entidade, id_registro, operacao, data_hora, usuario, snapshot_json)
        VALUES 
        ('ordens_servico_itens', NEW.id, 'INSERT', NOW(), CURRENT_USER, row_to_json(NEW)::TEXT);

        RETURN NEW;
    END IF;

    IF TG_OP = 'UPDATE' THEN
        INSERT INTO auditoria 
        (entidade, id_registro, operacao, data_hora, usuario, snapshot_json)
        VALUES 
        ('ordens_servico_itens', NEW.id, 'UPDATE', NOW(), CURRENT_USER, row_to_json(NEW)::TEXT);

        RETURN NEW;
    END IF;

    IF TG_OP = 'DELETE' THEN
        INSERT INTO auditoria 
        (entidade, id_registro, operacao, data_hora, usuario, snapshot_json)
        VALUES 
        ('ordens_servico_itens', OLD.id, 'DELETE', NOW(), CURRENT_USER, row_to_json(OLD)::TEXT);

        RETURN OLD;
    END IF;

    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_auditoria_ordens_servico_itens
AFTER INSERT OR UPDATE OR DELETE ON ordens_servico_itens
FOR EACH ROW
EXECUTE FUNCTION fn_auditoria_ordens_servico_itens();
