
USE ticketsdb;

DELIMITER $$

CREATE PROCEDURE EstadoRepository_CreateJson(
   IN nombre VARCHAR(100)
)
BEGIN
    INSERT INTO estados (nombre) VALUES (Nombre);
    SELECT ROW_COUNT() AS insertados;
END $$

DELIMITER ;