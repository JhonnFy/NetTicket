USE ticketsdb;

DELIMITER $$

CREATE PROCEDURE CategoriaRepository_CreateJson(IN Nombre VARCHAR(100))
BEGIN
    INSERT INTO categorias (nombre) VALUES (Nombre);
    SELECT ROW_COUNT() AS insertados;
END $$

DELIMITER ;