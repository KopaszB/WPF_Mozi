CREATE DATABASE IF NOT EXISTS mozi 
DEFAULT CHARACTER SET utf8 
COLLATE utf8_hungarian_ci;
USE mozi;


DROP TABLE IF EXISTS filmek;

CREATE TABLE filmek (
id INT AUTO_INCREMENT PRIMARY KEY,
cim VARCHAR(255) NOT NULL,
hossz INT NOT NULL,
korhatar VARCHAR(10) NOT NULL,
mufaj VARCHAR(100) NOT NULL
);


INSERT INTO filmek (cim, hossz, korhatar, mufaj) VALUES
('Lúdas Matyi', 70, 'KN', 'Családi'),
('Vuk', 74, 'KN', 'Animáció'),
('Szaffi', 76, 'KN', 'Animáció'),
('A miniszter félrelép', 103, '12', 'Vígjáték'),
('Valami Amerika', 110, '16', 'Vígjáték'),
('Kincsem', 121, '12', 'Történelmi'),
('A tanú', 105, '12', 'Szatíra'),
('Kontroll', 111, '16', 'Thriller'),
('Liza, a rókatündér', 98, '12', 'Romantikus vígjáték'),
('Üvegtigris', 100, '12', 'Vígjáték'),
('Testről és lélekről', 116, '16', 'Dráma'),
('Saul fia', 107, '16', 'Történelmi dráma'),
('Blokád', 115, '12', 'Történelmi'),
('Pál utcai fiúk', 110, 'KN', 'Ifjúsági'),
('Macskafogó', 96, 'KN', 'Animáció'),
('Kojot négy lelke', 104, '12', 'Akció'),
('A Viszkis', 126, '16', 'Akció'),
('Fehér tenyér', 102, '12', 'Sportdráma'),
('Nyolc évszak', 84, '18', 'Dráma'),
('Biblia a betörő ellen', 89, '12', 'Vígjáték');