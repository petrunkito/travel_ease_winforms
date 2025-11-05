--procedimientos almanceados



create proc sp_ObtenerServiciosPorPaquete
(
 @idPaqueteTuristico as int
)
as
begin

	select p.Id idPaqueteTuristico, s.IdVuelo idServicio ,v.Destino detalle, v.Precio, s.Cantidad, s.Total, 'Vuelo' TipoServicio  
	from dbo.PaqueteTuristico p
	inner join dbo.ServicioVuelo s on p.Id = s.IdPaqueteTuristico
	inner join dbo.Vuelo v on s.IdVuelo = v.Id
	where s.activo = 1 and p.Id = @idPaqueteTuristico

	UNION ALL

	select p.Id idPaqueteTuristico, s.IdHotel idServicio ,h.Nombre detalle, h.Precio, s.Cantidad, s.Total, 'Hotel' TipoServicio 
	from dbo.PaqueteTuristico p
	inner join dbo.ServicioHotel s on p.Id = s.IdPaqueteTuristico
	inner join dbo.Hotel h on s.IdHotel = h.Id
	where s.activo = 1 and p.Id = @idPaqueteTuristico

	UNION ALL

	select p.Id idPaqueteTuristico, s.IdTransporte idServicio ,t.Destino detalle, t.Precio, s.Cantidad, s.Total, 'Transporte' TipoServicio 
	from dbo.PaqueteTuristico p
	inner join dbo.ServicioTransporte s on p.Id = s.IdPaqueteTuristico
	inner join dbo.Transporte t on s.IdTransporte = t.Id
	where s.activo = 1 and p.Id = @idPaqueteTuristico
end;


create proc sp_ObtenerDetallesReservas
as
begin
	select 
	r.Id,
	r.IdCliente,
	r.IdPaqueteTuristico,
	r.IdEstadoReserva, 
	r.Fecha,
	c.Nombre NombreCliente,
	p.Nombre NombrePaquete,
	p.Total,
	e.Descripcion EstadoReserva
	from Reserva r
	inner join PaqueteTuristico p on r.IdPaqueteTuristico = p.Id
	inner join Cliente c on r.IdCliente = c.Id
	inner join EstadoReserva e on r.IdEstadoReserva = e.Id 
end;


CREATE PROCEDURE sp_insertarTelefonoCliente
    @idCliente INT,
    @numero VARCHAR(20)
AS
BEGIN
    INSERT INTO dbo.TelefonoCliente (IdCliente, Numero)
    VALUES (@idCliente, @numero);
END;

CREATE PROCEDURE sp_insertarCliente
    @idMunicipio INT,
    @idEmpleado INT,
    @nombre NVARCHAR(100),
    @cedula VARCHAR(50),
    @direccion NVARCHAR(200)
AS
BEGIN
    INSERT INTO dbo.Cliente (IdMunicipio, IdEmpleado, Nombre, Cedula, Direccion)
    VALUES (@idMunicipio, @idEmpleado, @nombre, @cedula, @direccion);
END;

CREATE PROCEDURE sp_eliminarTelefonoCliente
    @id INT
AS
BEGIN
    UPDATE dbo.TelefonoCliente
    SET Activo = 0
    WHERE Id = @id;
END;

CREATE PROCEDURE sp_eliminarCliente
    @id INT
AS
BEGIN
    UPDATE dbo.Cliente
    SET Activo = 0
    WHERE Id = @id;
END;

CREATE PROCEDURE sp_actualizarCliente
    @id INT,
    @idMunicipio INT,
    @nombre NVARCHAR(100),
    @cedula VARCHAR(50),
    @direccion NVARCHAR(200)
AS
BEGIN
    UPDATE dbo.Cliente
    SET 
        IdMunicipio = @idMunicipio,
        Nombre = @nombre,
        Cedula = @cedula,
        Direccion = @direccion
    WHERE Id = @id;
END;


CREATE PROCEDURE sp_actualizarTelefonoCliente
    @id INT,
    @numero VARCHAR(20)
AS
BEGIN
    UPDATE dbo.TelefonoCliente
    SET Numero = @numero
    WHERE Id = @id;
END;

------------------

CREATE PROCEDURE sp_insertarHotel
    @nombre NVARCHAR(100),
    @ciudad NVARCHAR(100),
    @estrellas INT,
    @precio DECIMAL(10, 2)
AS
BEGIN
    INSERT INTO dbo.Hotel (Nombre, Ciudad, Estrellas, Precio)
    VALUES (@nombre, @ciudad, @estrellas, @precio);
END;

CREATE PROCEDURE sp_eliminarHotel
    @id INT
AS
BEGIN
    UPDATE dbo.Hotel
    SET Activo = 0
    WHERE Id = @id;
END;

CREATE PROCEDURE sp_actualizarHotel
    @id INT,
    @nombre NVARCHAR(100),
    @ciudad NVARCHAR(100),
    @estrellas INT,
    @precio DECIMAL(10, 2)
AS
BEGIN
    UPDATE dbo.Hotel
    SET 
        Nombre = @nombre,
        Ciudad = @ciudad,
        Estrellas = @estrellas,
        Precio = @precio
    WHERE Id = @id;
END;

---------------

CREATE PROCEDURE sp_eliminarPaqueteTuristico
    @id INT
AS
BEGIN
    UPDATE dbo.PaqueteTuristico
    SET Activo = 0
    WHERE Id = @id;
END;

CREATE PROCEDURE sp_actualizarPaqueteTuristico
    @id INT,
    @nombre NVARCHAR(100),
    @descripcion NVARCHAR(MAX)
AS
BEGIN
    UPDATE dbo.PaqueteTuristico
    SET 
        Nombre = @nombre,
        Descripcion = @descripcion
    WHERE Id = @id AND Activo = 1;
END;

CREATE PROCEDURE sp_insertarReserva
    @idCliente INT,
    @idPaqueteTuristico INT,
    @idEmpleado INT,
    @idEstadoReserva INT
AS
BEGIN
    INSERT INTO dbo.Reserva 
    (IdCliente, IdPaqueteTuristico, IdEmpleado, IdEstadoReserva, Fecha)
    VALUES 
    (@idCliente, @idPaqueteTuristico, @idEmpleado, @idEstadoReserva, GETDATE());
END;


CREATE PROCEDURE sp_actualizarReserva
    @id INT,
    @idCliente INT,
    @idPaqueteTuristico INT,
    @idEstadoReserva INT
AS
BEGIN
    UPDATE dbo.Reserva
    SET 
        IdCliente = @idCliente,
        IdPaqueteTuristico = @idPaqueteTuristico,
        IdEstadoReserva = @idEstadoReserva
    WHERE Id = @id;
END;




CREATE PROCEDURE sp_insertarTransporte
    @idTipoTransporte INT,
    @origen NVARCHAR(100),
    @destino NVARCHAR(100),
    @precio DECIMAL(10, 2)
AS
BEGIN
    INSERT INTO dbo.Transporte (IdTipoTransporte, Origen, Destino, Precio)
    VALUES (@idTipoTransporte, @origen, @destino, @precio);
END;


CREATE PROCEDURE sp_eliminarTransporte
    @id INT
AS
BEGIN
    UPDATE dbo.Transporte
    SET Activo = 0
    WHERE Id = @id;
END;



CREATE PROCEDURE sp_actualizarTransporte
    @id INT,
    @idTipoTransporte INT,
    @origen NVARCHAR(100),
    @destino NVARCHAR(100),
    @precio DECIMAL(10, 2)
AS
BEGIN
    UPDATE dbo.Transporte
    SET 
        IdTipoTransporte = @idTipoTransporte,
        Origen = @origen,
        Destino = @destino,
        Precio = @precio
    WHERE Id = @id AND Activo = 1;
END;


CREATE PROCEDURE sp_insertarVuelo
    @aerolinea NVARCHAR(100),
    @origen NVARCHAR(100),
    @destino NVARCHAR(100),
    @fechasalida DATETIME,
    @fechaentrada DATETIME,
    @precio DECIMAL(10, 2)
AS
BEGIN
    INSERT INTO dbo.Vuelo 
    (Aerolinea, Origen, Destino, FechaSalida, FechaEntrada, Precio)
    VALUES 
    (@aerolinea, @origen, @destino, @fechasalida, @fechaentrada, @precio);
END;


CREATE PROCEDURE sp_desactivarVuelo
    @id INT
AS
BEGIN
    UPDATE dbo.Vuelo
    SET Activo = 0
    WHERE Id = @id;
END;


CREATE PROCEDURE sp_actualizarVuelo
    @id INT,
    @aerolinea NVARCHAR(100),
    @origen NVARCHAR(100),
    @destino NVARCHAR(100),
    @fechasalida DATETIME,
    @fechaentrada DATETIME,
    @precio DECIMAL(10, 2)
AS
BEGIN
    UPDATE dbo.Vuelo
    SET 
        Aerolinea = @aerolinea,
        Origen = @origen,
        Destino = @destino,
        FechaSalida = @fechasalida,
        FechaEntrada = @fechaentrada,
        Precio = @precio
    WHERE Id = @id;
END;
