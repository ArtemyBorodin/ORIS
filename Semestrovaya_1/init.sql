-- Создаем таблицу карточек
CREATE TABLE IF NOT EXISTS cards (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    description TEXT NOT NULL,
    color VARCHAR(20) NOT NULL,
    type VARCHAR(50),
    usage VARCHAR(50),
    frequency VARCHAR(50)
);

-- Создаем таблицу пользователей
CREATE TABLE IF NOT EXISTS users (
    id SERIAL PRIMARY KEY,
    login VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(50) NOT NULL
);

-- Заполняем карточки
INSERT INTO cards (name, description, color, type, usage, frequency) VALUES 
('Дерево', 'Ресурс для строительства дорог и поселений.', '#8b4513', 'Базовый', 'Дороги, поселения', 'Высокая'),
('Кирпич', 'Ресурс для строительства дорог и городов.', '#b22222', 'Базовый', 'Дороги, города', 'Высокая'),
('Пшеница', 'Ресурс для найма рыцарей и строительства городов.', '#f0e68c', 'Базовый', 'Города, рыцари', 'Средняя'),
('Овца', 'Ресурс для найма рыцарей и покупки карт развития.', '#f5f5dc', 'Базовый', 'Рыцари, развитие', 'Средняя'),
('Руда', 'Ресурс для строительства городов и найма рыцарей.', '#708090', 'Базовый', 'Города, рыцари', 'Низкая');

-- Создаем админа (логин: admin, пароль: 123)
INSERT INTO users (login, password) VALUES ('admin', '123') ON CONFLICT DO NOTHING;