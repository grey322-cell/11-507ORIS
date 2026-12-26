-- 1. Справочник рас
CREATE TABLE IF NOT EXISTS public.races (
    id SERIAL PRIMARY KEY,
    name VARCHAR(64) NOT NULL UNIQUE,
    code VARCHAR(32) NOT NULL UNIQUE
);

-- 2. Справочник механизмов
CREATE TABLE IF NOT EXISTS public.mechs (
    id SERIAL PRIMARY KEY,
    name VARCHAR(64) NOT NULL UNIQUE,
    code VARCHAR(32) NOT NULL UNIQUE
);

-- 3. Карточки / жетоны
CREATE TABLE IF NOT EXISTS public.cards (
    id SERIAL PRIMARY KEY,
    name VARCHAR(120) NOT NULL,
    description TEXT NOT NULL DEFAULT '',
    image_url VARCHAR(255) NOT NULL DEFAULT '',
    unit_type VARCHAR(16) NOT NULL,
    race_id INTEGER REFERENCES public.races (id) ON DELETE RESTRICT,
    mech_id INTEGER REFERENCES public.mechs (id) ON DELETE RESTRICT,
    attack_rating SMALLINT NOT NULL DEFAULT 0,
    move_rating SMALLINT NOT NULL DEFAULT 0,
    is_holo BOOLEAN NOT NULL DEFAULT FALSE,
    created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT cards_attack_rating_check CHECK (attack_rating >= 0 AND attack_rating <= 5),
    CONSTRAINT cards_move_rating_check CHECK (move_rating >= 0 AND move_rating <= 5),
    CONSTRAINT cards_unit_type_check CHECK (unit_type IN ('entity', 'mech')),
    CONSTRAINT chk_card_race_xor_mech CHECK (
        (unit_type = 'entity' AND race_id IS NOT NULL AND mech_id IS NULL)
        OR
        (unit_type = 'mech' AND mech_id IS NOT NULL AND race_id IS NULL)
    )
);

CREATE INDEX IF NOT EXISTS idx_cards_attack_rating ON public.cards (attack_rating);
CREATE INDEX IF NOT EXISTS idx_cards_mech_id ON public.cards (mech_id);
CREATE INDEX IF NOT EXISTS idx_cards_move_rating ON public.cards (move_rating);
CREATE INDEX IF NOT EXISTS idx_cards_race_id ON public.cards (race_id);

-- 4. Пользователи
CREATE TABLE IF NOT EXISTS public.users (
    id SERIAL PRIMARY KEY,
    login VARCHAR(64) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(20) NOT NULL DEFAULT 'User',
    created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT users_role_check CHECK (role IN ('User', 'Admin'))
);