USE ticketsdb;

DELIMITER $$

CREATE PROCEDURE ComentarioRepository_CreateJson(
    IN TicketId INT,
    IN UsuarioId INT,
    IN Texto VARCHAR(100),
    IN Fecha DATE
)
BEGIN
    INSERT INTO comentarios (ticket_id,usuario_id,texto, fecha)
    VALUES (TicketId,UsuarioId,Texto, Fecha);
    SELECT ROW_COUNT() AS insertados;        
END $$

DELIMITER ;

