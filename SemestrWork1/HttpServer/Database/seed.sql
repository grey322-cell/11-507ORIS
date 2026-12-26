CREATE EXTENSION IF NOT EXISTS pgcrypto;
BEGIN;

INSERT INTO races (id, name, code) VALUES
    (13, 'Люди', 'HUMAN'),
    (14, 'Тви''леки', 'TWILEK'),
    (15, 'Вуки', 'WOOKIEE'),
    (16, 'Тогруты', 'TOGRUTA'),
    (22, 'Вид Йоды', 'YODA_SPECIES')
ON CONFLICT (code) DO NOTHING;

INSERT INTO mechs (id, name, code) VALUES
    (10, 'Дроид', 'DROID'),
    (11, 'Шагоход', 'WALKER'),
    (12, 'Звездолёт', 'STARSHIP')
ON CONFLICT (code) DO NOTHING;

INSERT INTO cards (id, name, description, image_url, unit_type, race_id, mech_id, attack_rating, move_rating, is_holo) VALUES
    (1, 'Оби-Ван Кеноби', 'Мастер-джедай и генерал Республики.', '/images/obiwan.png', 'entity', 13, NULL, 4, 4, true),
    (2, 'Магистр Йода', 'Гранд-мастер Ордена джедаев.', '/images/yoda.png', 'entity', 22, NULL, 5, 3, true),
    (3, 'Люк Скайуокер', 'Рыцарь-джедай и герой Восстания.', '/images/luke.png', 'entity', 13, NULL, 5, 4, true),
    (4, 'Лея Органа', 'Принцесса Альдераана и лидер Альянса повстанцев.', '/images/leia.png', 'entity', 13, NULL, 3, 3, false),
    (5, 'Дарт Вейдер', 'Тёмный лорд ситхов и главнокомандующий имперским флотом.', '/images/vader.png', 'entity', 13, NULL, 5, 3, true),
    (6, 'Чубакка', 'Воин-вуки и второй пилот «Тысячелетнего сокола».', '/images/chewie.png', 'entity', 15, NULL, 4, 3, false),
    (7, 'AT-ST', 'Лёгкий разведывательный шагоход Империи.', '/images/atst.png', 'mech', NULL, 11, 4, 3, false),
    (8, 'R2-D2', 'Незаменимый астромеханик.', '/images/r2d2.png', 'mech', NULL, 10, 1, 2, false)
ON CONFLICT (id) DO NOTHING;

INSERT INTO users (id, login, password_hash, role, created_at) VALUES
    (1, 'admin', '$2a$06$LGRf0YWGggz6V9VSglh/iuGveDE4239fmKyadOEZBuIj1Fr6Jkzei', 'Admin', '2026-12-25 16:52:22.016657'),
    (3, 'user1', '$2a$06$CX62CFlk2tN3BmJejtVoCu8G9bGXR951iphTDxJKihop0NP1rFf/6', 'User', '2026-12-26 02:47:04.99467')
ON CONFLICT (login) DO NOTHING;

SELECT setval(pg_get_serial_sequence('public.races', 'id'), COALESCE((SELECT MAX(id) FROM races), 1), true);
SELECT setval(pg_get_serial_sequence('public.mechs', 'id'), COALESCE((SELECT MAX(id) FROM mechs), 1), true);
SELECT setval(pg_get_serial_sequence('public.cards', 'id'), COALESCE((SELECT MAX(id) FROM cards), 1), true);
SELECT setval(pg_get_serial_sequence('public.users', 'id'), COALESCE((SELECT MAX(id) FROM users), 1), true);

COMMIT;