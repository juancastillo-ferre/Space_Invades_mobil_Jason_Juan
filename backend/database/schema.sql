CREATE TABLE rols (
    id_rol SERIAL PRIMARY KEY,
    nom VARCHAR(50) NOT NULL UNIQUE,
    descripcio TEXT
);

CREATE TABLE usuaris (
    id_usuari SERIAL PRIMARY KEY,
    id_rol INTEGER NOT NULL DEFAULT 2,
    nom_usuari VARCHAR(50) NOT NULL UNIQUE,
    correu VARCHAR(120) NOT NULL UNIQUE,
    contrasenya_hash VARCHAR(255) NOT NULL,
    monedes INTEGER NOT NULL DEFAULT 0 CHECK (monedes >= 0),
    data_registre TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actiu BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT fk_usuari_rol FOREIGN KEY (id_rol) REFERENCES rols(id_rol) ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE TABLE nivells_dificultat (
    id_dificultat SERIAL PRIMARY KEY,
    nom VARCHAR(50) NOT NULL UNIQUE,
    multiplicador_velocitat NUMERIC(4, 2) NOT NULL DEFAULT 1.00 CHECK (multiplicador_velocitat > 0),
    multiplicador_puntuacio NUMERIC(4, 2) NOT NULL DEFAULT 1.00 CHECK (multiplicador_puntuacio > 0),
    vida_enemics_extra INTEGER NOT NULL DEFAULT 0 CHECK (vida_enemics_extra >= 0)
);

CREATE TABLE tipus_invasor (
    id_tipus_invasor SERIAL PRIMARY KEY,
    nom VARCHAR(50) NOT NULL UNIQUE,
    punts_base INTEGER NOT NULL CHECK (punts_base >= 0),
    vida_base INTEGER NOT NULL DEFAULT 1 CHECK (vida_base > 0),
    velocitat_base NUMERIC(5, 2) NOT NULL DEFAULT 1.00 CHECK (velocitat_base > 0),
    prefab_unity_id VARCHAR(100) NOT NULL
);

CREATE TABLE partides (
    id_partida SERIAL PRIMARY KEY,
    id_usuari INTEGER NOT NULL,
    id_dificultat INTEGER NOT NULL,
    puntuacio INTEGER NOT NULL DEFAULT 0 CHECK (puntuacio >= 0),
    onada_assolida INTEGER NOT NULL DEFAULT 1 CHECK (onada_assolida >= 1),
    enemics_eliminats INTEGER NOT NULL DEFAULT 0 CHECK (enemics_eliminats >= 0),
    monedes_guanyades INTEGER NOT NULL DEFAULT 0 CHECK (monedes_guanyades >= 0),
    durada_segons INTEGER NOT NULL DEFAULT 0 CHECK (durada_segons >= 0),
    data_partida TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_partida_usuari FOREIGN KEY (id_usuari) REFERENCES usuaris(id_usuari) ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_partida_dificultat FOREIGN KEY (id_dificultat) REFERENCES nivells_dificultat(id_dificultat) ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE TABLE millores (
    id_millora SERIAL PRIMARY KEY,
    codi_intern VARCHAR(50) NOT NULL UNIQUE,
    nom VARCHAR(100) NOT NULL,
    descripcio TEXT,
    cost_base INTEGER NOT NULL CHECK (cost_base >= 0),
    increment_cost_per_nivell NUMERIC(4, 2) NOT NULL DEFAULT 1.50 CHECK (increment_cost_per_nivell >= 1.00),
    nivell_maxim INTEGER NOT NULL DEFAULT 5 CHECK (nivell_maxim >= 1),
    valor_increment NUMERIC(6, 2) NOT NULL
);

CREATE TABLE usuari_millores (
    id_usuari INTEGER NOT NULL,
    id_millora INTEGER NOT NULL,
    nivell_actual INTEGER NOT NULL DEFAULT 1 CHECK (nivell_actual >= 1),
    data_ultima_compra TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id_usuari, id_millora),
    CONSTRAINT fk_usuari_millores_usuari FOREIGN KEY (id_usuari) REFERENCES usuaris(id_usuari) ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_usuari_millores_millora FOREIGN KEY (id_millora) REFERENCES millores(id_millora) ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE INDEX idx_partides_usuari ON partides(id_usuari);
CREATE INDEX idx_partides_puntuacio ON partides(puntuacio DESC);
CREATE INDEX idx_usuaris_correu ON usuaris(correu);

INSERT INTO rols (id_rol, nom, descripcio) VALUES
    (1, 'ADMIN', 'Administrador del sistema amb accés total'),
    (2, 'JUGADOR', 'Usuari estàndard del joc mòbil AR');

SELECT setval('rols_id_rol_seq', (SELECT MAX(id_rol) FROM rols));

INSERT INTO nivells_dificultat (nom, multiplicador_velocitat, multiplicador_puntuacio, vida_enemics_extra) VALUES
    ('Fàcil', 0.80, 0.75, 0),
    ('Normal', 1.00, 1.00, 0),
    ('Difícil', 1.35, 1.50, 1);

INSERT INTO tipus_invasor (nom, punts_base, vida_base, velocitat_base, prefab_unity_id) VALUES
    ('Invasor Bàsic', 100, 1, 1.00, 'Invader_Basic_01'),
    ('Invasor Ràpid', 200, 1, 1.75, 'Invader_Fast_02'),
    ('Invasor Tanc', 500, 3, 0.65, 'Invader_Tank_03');

INSERT INTO millores (codi_intern, nom, descripcio, cost_base, increment_cost_per_nivell, nivell_maxim, valor_increment) VALUES
    ('FIRE_RATE', 'Cadència de Dispar', 'Redueix el temps de refredament entre trets làser', 100, 1.50, 5, 0.15),
    ('MAX_HP', 'Blindatge de Nau', 'Augmenta els punts de vida màxims en partida', 150, 1.75, 4, 1.00),
    ('COIN_MAGNET', 'Multiplicador de Monedes', 'Augmenta el percentatge de monedes obtingudes en eliminar invasors', 200, 2.00, 3, 0.25);
