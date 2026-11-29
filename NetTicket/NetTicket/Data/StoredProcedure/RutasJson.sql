CREATE TABLE RutasJson(
    id INT PRIMARY KEY AUTO_INCREMENT,
    entidad VARCHAR(100) NOT NULL,
    ruta VARCHAR(255) NOT NULL
);

INSERT INTO RutasJson (entidad, ruta) VALUES ('CategoriasApi', 'NetTicket/Api/Input/CategoriasApi/CategoriasApi.json');
INSERT INTO RutasJson (entidad, ruta) VALUES ('ComentariosApi', 'NetTicket/Api/Input/ComentariosApi/ComentariosApi.json');
INSERT INTO RutasJson (entidad, ruta) VALUES ('EstadosApi', 'NetTicket/Api/Input/EstadosApi/EstadosApi.json');
INSERT INTO RutasJson (entidad, ruta) VALUES ('TicketsApi', 'NetTicket/Api/Input/TicketsApi/TicketsApi.json');
INSERT INTO RutasJson (entidad, ruta) VALUES ('UsuariosApi', 'NetTicket/Api/Input/UsuariosApi/UsuariosApi.json');
