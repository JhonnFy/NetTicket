
USE ticketsdb;

DELIMITER $$

CREATE PROCEDURE ConsultarRutasJson(
    IN p_Entidad VARCHAR(100)
)

BEGIN
    SELECT UNIQUE id, entidad, ruta FROM RutasJson
    WHERE entidad = p_Entidad;
END $$

DELIMITER ;


