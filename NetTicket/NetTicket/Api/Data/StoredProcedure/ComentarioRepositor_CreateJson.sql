USE ticketsdb;

DELIMITER $$

CREATE PROCEDURE ComentarioRepositor_CreateJson(
    IN TicketId INT,
    IN UsuarioId INT,
    IN Texto VARCHAR(100)
)
BEGIN
    INSERT INTO comentarios (ticket_id,usuario_id,texto)
    VALUES (TicketId,UsuarioId,Texto);
    SELECT ROW_COUNT() AS insertados;        
END $$

DELIMITER ;

