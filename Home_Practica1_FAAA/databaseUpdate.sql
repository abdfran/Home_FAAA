USE catalogo_videojuegos;

DROP TABLE IF EXISTS Juegos;

CREATE TABLE Juegos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    titulo VARCHAR(100) NOT NULL,
    plataforma VARCHAR(50) NOT NULL,
    precio DECIMAL(10, 2) NOT NULL,
    imagen VARCHAR(150) NOT NULL
);

INSERT INTO Juegos (titulo, plataforma, precio, imagen) VALUES 
('World of Warcraft', 'PC', 39.99, 'Imagenes/wow_boa.webp'),
('Diablo IV', 'PC / PS5', 59.99, 'Imagenes/diablo.webp'),
('Overwatch 2', 'PC / Xbox', 19.99, 'Imagenes/overwatch.webp'),
('StarCraft II', 'PC', 29.99, 'Imagenes/starcraft.webp'),
('Hearthstone Pack', 'PC / Móvil', 14.99, 'Imagenes/hearthstone.webp'),
('Warcraft III Reforged', 'PC', 24.99, 'Imagenes/starcraft.webp');