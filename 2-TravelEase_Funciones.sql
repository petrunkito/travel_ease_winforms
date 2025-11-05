--funciones

create function dbo.ObtenerTelefonosPorCliente (@idCliente int)
returns table
as 
  return (select * from dbo.TelefonoCliente where Activo = 1 and idCliente = @idCliente)




