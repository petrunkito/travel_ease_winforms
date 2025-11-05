--vistas
create view v_ObtenerClientes as
select Id, IdEmpleado, IdMunicipio, Nombre, Direccion,Cedula from dbo.Cliente where Activo = 1

create view v_ObtenerDepartamentos as
select Id, Nombre from dbo.Departamento where Activo = 1

create view v_ObtenerMunicipios as
select Id, IdDepartamento, Nombre from dbo.Municipio where Activo = 1

CREATE VIEW vista_HotelesActivos AS
SELECT 
    Id,
    Nombre,
    Ciudad,
    Estrellas,
    Precio
FROM dbo.Hotel
WHERE Activo = 1;


CREATE VIEW vista_PaquetesTuristicosActivos
AS
SELECT 
    Id,
    IdEmpleado,
    Nombre,
    Descripcion,
    Total,
    Fecha
FROM dbo.PaqueteTuristico
WHERE Activo = 1;

CREATE VIEW vista_EstadosReservaActivos
AS
SELECT 
    Id,
    Descripcion
FROM dbo.EstadoReserva
WHERE Activo = 1;

CREATE VIEW vista_TiposTransporteActivos
AS
SELECT 
    Id,
    Nombre
FROM dbo.TipoTransporte
WHERE Activo = 1;


CREATE VIEW vista_DetalleTransporteActivo
AS
SELECT 
    t.Id,
    tt.Nombre,
    t.Origen,
    t.Destino,
    t.Precio
FROM dbo.Transporte t
INNER JOIN dbo.TipoTransporte tt ON t.IdTipoTransporte = tt.Id
WHERE t.Activo = 1 AND tt.Activo = 1;


CREATE VIEW vista_VuelosActivos
AS
SELECT 
    Id,
    Aerolinea,
    Origen,
    Destino,
    FechaSalida,
    FechaEntrada,
    Precio
FROM dbo.Vuelo
WHERE Activo = 1;







