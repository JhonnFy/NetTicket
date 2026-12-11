
USE ticketsdb;

DELIMITER $$

CREATE PROCEDURE UsuarioRepository_CreateJson(
    IN Nombre VARCHAR(100),
    IN Email VARCHAR(100),
    IN Area VARCHAR(100)
)
BEGIN
    INSERT INTO usuarios (nombre, email, area) VALUES (Nombre, Email, Area);
    SELECT ROW_COUNT() AS Insertados;
END $$

DELIMITER ;