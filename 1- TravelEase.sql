create database TravelEase;
--drop database TravelEase


-------------------------


create table Puesto
(
	Id int primary key identity(1,1),
	Nombre varchar(50),
	Activo bit not null default 1
)

create Table Empleado
(
	Id int primary key identity(1,1),
	IdPuesto int,
	Nombre varchar(50),
	Correo varchar(50),
	Contrasena varchar(20),
	foreign key (IdPuesto) references Puesto(Id),
	Activo bit not null default 1
)

create table TelefonoEmpleado
(
	Id int primary key identity(1,1),
	IdEmpleado int,
	Numero varchar(50),
	foreign key (IdEmpleado) references Empleado(Id),
	Activo bit not null default 1
)

create table Departamento
(
	Id int primary key identity(1,1),
	Nombre varchar(20),
	Activo bit not null default 1
)

create table Municipio
(
	Id int primary key identity(1,1),
	IdDepartamento int,
	Nombre varchar(30),
	foreign key (IdDepartamento) references Departamento(Id),
	Activo bit not null default 1
)

create table Cliente
(
	Id int primary key identity(1,1),
	IdMunicipio int,
	IdEmpleado int,
	Nombre varchar(50),
	Cedula varchar(20) not null,
	Direccion varchar(250),
	foreign key (IdMunicipio) references Municipio(Id),
	foreign key (IdEmpleado) references Empleado(Id),
	Activo bit not null default 1
)

create table TelefonoCliente
(
	Id int primary key identity(1,1),
	IdCliente int,
	Numero varchar(15),
	foreign key (IdCliente) references Cliente(Id),
	Activo bit not null default 1
)

create table PaqueteTuristico
(
	Id int primary key identity (1,1),
	IdEmpleado int,
	Nombre varchar(50),
	Descripcion varchar(250),
	Fecha datetime2,
	foreign key (IdEmpleado) references Empleado(Id),
	Total decimal(10,2),
	Activo bit not null default 1
)

create table EstadoReserva
(
	Id int primary key identity(1,1),
	Descripcion varchar(20),
	Activo bit not null default 1
)

create table Reserva
(
	Id int primary key identity(1,1),
	IdCliente int,
	IdPaqueteTuristico int,
	IdEmpleado int,
	IdEstadoReserva int,
	Fecha datetime2,
	foreign key (IdCliente) references Cliente(Id),
	foreign key (IdPaqueteTuristico) references PaqueteTuristico(Id),
	foreign key (IdEmpleado) references Empleado(Id),
	foreign key (IdEstadoReserva) references EstadoReserva(Id),
	Activo bit not null default 1
)


create table Vuelo
(
	Id int primary key identity(1,1),
	Aerolinea varchar(50),
	Origen varchar(30),
	Destino varchar(30),
	FechaSalida datetime2,
	FechaEntrada datetime2,
	Precio decimal(10,2),
	Activo bit not null default 1
)

create table ServicioVuelo
(
	Id int primary key identity(1,1),
	IdVuelo int,
	IdPaqueteTuristico int,
	Cantidad int,
	Total decimal(10,2)
	foreign key (IdVuelo) references Vuelo(Id),
	foreign key (IdPaqueteTuristico) references PaqueteTuristico(Id),
	Activo bit not null default 1
)

create table Hotel
(
	Id int primary key identity(1,1),
	Nombre varchar(30),
	Ciudad varchar(30),
	Estrellas int,
	Precio decimal(10, 2),
	Activo bit not null default 1
)

create table ServicioHotel (
    Id int primary key identity(1,1),
	IdHotel int,
	IdPaqueteTuristico int,
	Cantidad int,
	Total decimal(10,2)
	foreign key (IdHotel) references Hotel(Id),
	foreign key (IdPaqueteTuristico) references PaqueteTuristico(Id),
	Activo bit not null default 1

)

create table TipoTransporte
(
	Id int primary key identity(1,1),
	Nombre varchar(10),
	Activo bit not null default 1
)

create table Transporte
(
	Id int primary key identity(1,1),
	IdTipoTransporte int,
	Origen varchar(30),
	Destino varchar(30),
	Precio decimal(10,2),
	foreign key (IdTipoTransporte) references TipoTransporte(Id),
	Activo bit not null default 1
)

create table ServicioTransporte (
    Id int primary key identity(1,1),
	IdTransporte int,
	IdPaqueteTuristico int,
	Cantidad int,
	Total decimal(10,2)
	foreign key (IdTransporte) references Transporte(Id),
	foreign key (IdPaqueteTuristico) references PaqueteTuristico(Id),
	Activo bit not null default 1
)

--creacion de puestos de empleados, sus puestos de trabajo y sus telefonos

INSERT INTO Puesto (Nombre) VALUES
('Agente de Ventas'),
('Gerente de Operaciones'),
('Asistente Administrativo'),
('Guía Turístico'),
('Soporte Técnico');

INSERT INTO Empleado (IdPuesto, Nombre, Correo, Contrasena) VALUES
(1, 'Aurelio Obando', 'aurelio.obando@travelease.com', 'Aurelio123'),
(2, 'Luis Hernández', 'luis.hernandez@travelease.com', 'Luis2025'),
(3, 'Sofía Martínez', 'sofia.martinez@travelease.com', 'Sofia!89'),
(4, 'José Ramírez', 'jose.ramirez@travelease.com', 'GuiaJose'),
(5, 'Ana Torres', 'ana.torres@travelease.com', 'AnaTech1');

INSERT INTO TelefonoEmpleado (IdEmpleado, Numero) VALUES
(1, '+505 8234 5678'),
(1, '+505 8899 1122'),
(2, '+505 7543 2198'),
(3, '+505 8888 4444'),
(3, '+505 8675 3322'),
(4, '+505 8765 4321'),
(5, '+505 8123 4567'),
(5, '+505 8547 6589'),
(5, '+505 8999 0001');


--creacion de los detalles de un empleado, departamento, ciudad, y telefono de cliente

INSERT INTO Departamento (Nombre) VALUES
('Managua'),
('León'),
('Masaya'),
('Granada'),
('Chinandega');


INSERT INTO Municipio (IdDepartamento, Nombre) VALUES
(1, 'Tipitapa'),
(1, 'Ciudad Sandino'),
(1, 'El Crucero'),
(1, 'San Rafael del Sur'),
(1, 'Villa El Carmen'),
(1, 'San Francisco Libre'),
(1, 'Mateare'),
(1, 'Ticuantepe'),
(2, 'León'),
(2, 'La Paz Centro'),
(2, 'Nagarote'),
(2, 'Telica'),
(2, 'El Sauce'),
(3, 'Masaya'),
(3, 'Nindirí'),
(3, 'Niquinohomo'),
(3, 'Catarina'),
(3, 'San Juan de Oriente'),
(4, 'Granada'),
(4, 'Diriomo'),
(4, 'Diriá'),
(4, 'Nandaime'),
(5, 'Chinandega'),
(5, 'El Viejo'),
(5, 'Corinto'),
(5, 'Somotillo'),
(5, 'Puerto Morazán')

INSERT INTO Cliente (IdMunicipio, IdEmpleado, Nombre, Cedula, Direccion) VALUES
(1, 1, 'Juan Pérez','0010203031234R' , 'De la entrada principal de Tipitapa, 2 cuadras al sur, 1 cuadra al este, casa color crema'),
(2, 1, 'María López','0010304039387S' , 'Del parque central de Ciudad Sandino, 3 cuadras al norte, frente a pulpería La Bendición'),
(3, 1, 'Carlos Ruiz','0010408233445K' , 'Frente a la alcaldía de El Crucero, contiguo a la ferretería El Constructor'),
(6, 1, 'Ana González','0032211151456J' , 'Del hospital primario de San Rafael del Sur, 2 cuadras al este, casa con portón negro'),
(9, 1, 'Pedro Jiménez','0020987653456B' , 'Del parque central de Masatepe, 1 cuadra al sur, 2 cuadras al oeste, casa esquinera'),
(12, 1, 'Laura Castellón','0012405671234Y' , 'Calle principal de Diriomo, contiguo a farmacia San José'),
(14, 1, 'Esteban Velásquez','0040506783493D' , 'De la iglesia católica de Catarina, 1 cuadra al sur, casa con portón azul'),
(17, 1, 'Lucía Mendoza','0010904341234A' , 'Del parque central de Chinandega, 3 cuadras al norte, 1 cuadra al este, casa con muro verde'),
(22, 1, 'Diego Morales','0012812055432T' , 'Del mercado de Ocotal, 1 cuadra al este, 2 al norte, frente a escuela Andrés Castro'),
(25, 1, 'Jazmín Sandoval','0010902164321W' , 'Del parque de Estelí, 2 cuadras al oeste, media cuadra al sur, portón blanco con rejas');

INSERT INTO TelefonoCliente (IdCliente, Numero) VALUES
(1, '+505 8799 1234'),
(1, '+505 8456 7890'),
(2, '+505 8765 4321'),
(3, '+505 8888 1111'),
(3, '+505 8999 2222'),
(4, '+505 8333 4455'),
(5, '+505 8191 5678'),
(6, '+505 8787 9090'),
(6, '+505 8654 1212'),
(7, '+505 8990 1122'),
(8, '+505 8901 3344'),
(9, '+505 8567 7852'),
(9, '+505 8777 4343'),
(10, '+505 8678 9090');


--creacion de los estados de la reserva

INSERT INTO EstadoReserva (Descripcion) VALUES
('Reservado'),     
('Cancelado'),    
('Pagado'),            
('Finalizado');    

--creacion de los distintos tipos de servicios y la creacion de tipos de transporte
INSERT INTO TipoTransporte (Nombre) VALUES 
('Taxi'),
('Tren'),
('Bus'),
('Metro'),
('Lancha');

-- 🧳 Paquete 1: Madrid, España
INSERT INTO Vuelo (Aerolinea, Origen, Destino, FechaSalida, FechaEntrada, Precio) VALUES
('Iberia', 'Managua', 'Madrid', '2025-07-10 08:00', '2025-07-11 02:00', 32500.00);

INSERT INTO Hotel (Nombre, Ciudad, Estrellas, Precio) VALUES
('Puerta del Sol Madrid Hotel', 'Madrid', 4, 4800.00);

INSERT INTO Transporte (IdTipoTransporte, Origen, Destino, Precio) VALUES
(1, 'Aeropuerto de Madrid', 'Hotel Puerta del Sol', 800.00),
(2, 'Centro de Madrid', 'Parque Warner', 1000.00);

-- 🧳 Paquete 2: París, Francia
INSERT INTO Vuelo (Aerolinea, Origen, Destino, FechaSalida, FechaEntrada, Precio) VALUES
('Air France', 'Managua', 'París', '2025-08-01 09:00', '2025-08-02 03:00', 34500.00);

INSERT INTO Hotel (Nombre, Ciudad, Estrellas, Precio) VALUES
('Eiffel View Hotel', 'París', 5, 6300.00);

INSERT INTO Transporte (IdTipoTransporte, Origen, Destino, Precio) VALUES
(1, 'Aeropuerto Charles de Gaulle', 'Eiffel View Hotel', 900.00),
(4, 'Eiffel View Hotel', 'Museo del Louvre', 600.00);

-- 🧳 Paquete 3: Roma, Italia
INSERT INTO Vuelo (Aerolinea, Origen, Destino, FechaSalida, FechaEntrada, Precio) VALUES
('Alitalia', 'Managua', 'Roma', '2025-09-05 10:00', '2025-09-06 05:00', 31000.00);

INSERT INTO Hotel (Nombre, Ciudad, Estrellas, Precio) VALUES
('Colosseo Palace', 'Roma', 4, 5100.00);

INSERT INTO Transporte (IdTipoTransporte, Origen, Destino, Precio) VALUES
(1, 'Aeropuerto Fiumicino', 'Hotel Colosseo Palace', 850.00),
(3, 'Hotel Colosseo Palace', 'Coliseo Romano', 400.00);

-- 🧳 Paquete 4: Cancún, México
INSERT INTO Vuelo (Aerolinea, Origen, Destino, FechaSalida, FechaEntrada, Precio) VALUES
('Avianca', 'Managua', 'Cancún', '2025-06-20 07:00', '2025-06-20 11:30', 18500.00);

INSERT INTO Hotel (Nombre, Ciudad, Estrellas, Precio) VALUES
('Beach Paradise Resort', 'Cancún', 5, 5700.00);

INSERT INTO Transporte (IdTipoTransporte, Origen, Destino, Precio) VALUES
(1, 'Aeropuerto de Cancún', 'Beach Paradise Resort', 750.00),
(5, 'Hotel', 'Isla Mujeres', 1200.00);

-- 🧳 Paquete 5: Buenos Aires, Argentina
INSERT INTO Vuelo (Aerolinea, Origen, Destino, FechaSalida, FechaEntrada, Precio) VALUES
('Aerolineas Argentinas', 'Managua', 'Buenos Aires', '2025-10-10 06:00', '2025-10-10 20:00', 29000.00);

INSERT INTO Hotel (Nombre, Ciudad, Estrellas, Precio) VALUES
('Palacio Tango Hotel', 'Buenos Aires', 4, 4600.00);

INSERT INTO Transporte (IdTipoTransporte, Origen, Destino, Precio) VALUES
(1, 'Aeropuerto Ezeiza', 'Palacio Tango Hotel', 700.00),
(3, 'Hotel', 'Teatro Colón', 350.00);

-- 🧳 Paquete 6: Cartagena, Colombia
INSERT INTO Vuelo (Aerolinea, Origen, Destino, FechaSalida, FechaEntrada, Precio) VALUES
('Copa Airlines', 'Managua', 'Cartagena', '2025-11-15 12:00', '2025-11-15 15:00', 16000.00);

INSERT INTO Hotel (Nombre, Ciudad, Estrellas, Precio) VALUES
('Muralla Colonial Hotel', 'Cartagena', 3, 3900.00);

INSERT INTO Transporte (IdTipoTransporte, Origen, Destino, Precio) VALUES
(1, 'Aeropuerto Rafael Núñez', 'Muralla Colonial Hotel', 600.00),
(2, 'Hotel', 'Castillo San Felipe', 400.00);

-- 🧳 Paquete 7: Punta Cana, República Dominicana
INSERT INTO Vuelo (Aerolinea, Origen, Destino, FechaSalida, FechaEntrada, Precio) VALUES
('Spirit Airlines', 'Managua', 'Punta Cana', '2025-12-20 08:00', '2025-12-20 14:00', 19000.00);

INSERT INTO Hotel (Nombre, Ciudad, Estrellas, Precio) VALUES
('Punta Cana Dreams Resort', 'Punta Cana', 5, 6500.00);

INSERT INTO Transporte (IdTipoTransporte, Origen, Destino, Precio) VALUES
(1, 'Aeropuerto de Punta Cana', 'Dreams Resort', 800.00),
(5, 'Resort', 'Isla Saona', 1500.00);

-- 🧳 Paquete 8: Río de Janeiro, Brasil
INSERT INTO Vuelo (Aerolinea, Origen, Destino, FechaSalida, FechaEntrada, Precio) VALUES
('LATAM', 'Managua', 'Río de Janeiro', '2025-07-05 09:00', '2025-07-06 06:00', 29500.00);

INSERT INTO Hotel (Nombre, Ciudad, Estrellas, Precio) VALUES
('Copacabana Beach Hotel', 'Río de Janeiro', 4, 5200.00);

INSERT INTO Transporte (IdTipoTransporte, Origen, Destino, Precio) VALUES
(1, 'Aeropuerto Galeão', 'Copacabana Beach Hotel', 900.00),
(3, 'Hotel', 'Cristo Redentor', 700.00);

-- 🧳 Paquete 9: New York, EE.UU.
INSERT INTO Vuelo (Aerolinea, Origen, Destino, FechaSalida, FechaEntrada, Precio) VALUES
('American Airlines', 'Managua', 'New York', '2025-09-01 06:00', '2025-09-01 15:00', 27000.00);

INSERT INTO Hotel (Nombre, Ciudad, Estrellas, Precio) VALUES
('Times Square Inn', 'New York', 4, 5800.00);

INSERT INTO Transporte (IdTipoTransporte, Origen, Destino, Precio) VALUES
(1, 'JFK Airport', 'Times Square Inn', 950.00),
(4, 'Times Square', 'Central Park', 500.00);

-- 🧳 Paquete 10: Estambul, Turquía
INSERT INTO Vuelo (Aerolinea, Origen, Destino, FechaSalida, FechaEntrada, Precio) VALUES
('Turkish Airlines', 'Managua', 'Estambul', '2025-10-01 07:00', '2025-10-02 04:00', 35000.00);

INSERT INTO Hotel (Nombre, Ciudad, Estrellas, Precio) VALUES
('Hotel Sultanahmet View', 'Estambul', 4, 4900.00);

INSERT INTO Transporte (IdTipoTransporte, Origen, Destino, Precio) VALUES
(1, 'Aeropuerto de Estambul', 'Hotel Sultanahmet View', 950.00),
(2, 'Hotel', 'Santa Sofía', 600.00);


--creacion de paquete turistico con respectivos servicios relacionados

-- 🌍 Paquete 1: España - Madrid
INSERT INTO PaqueteTuristico (IdEmpleado, Nombre, Descripcion, Total, Fecha)
VALUES (1, 'Tour Madrid Clásico', 'Viaje a Madrid con vuelo, hotel céntrico y transporte incluido.', 38100, GETDATE());

-- Suponiendo que este es el primer paquete, su Id será 1

-- Relacionar servicios al paquete 1
INSERT INTO ServicioVuelo (IdVuelo, IdPaqueteTuristico, Cantidad, Total)
VALUES (1, 1, 1.00, 32500.00); -- Vuelo a España

INSERT INTO ServicioHotel (IdHotel, IdPaqueteTuristico, Cantidad, Total)
VALUES (1, 1, 1.00, 4800.00); -- Hotel Puerta del Sol de Madrid

INSERT INTO ServicioTransporte (IdTransporte, IdPaqueteTuristico, Cantidad, Total)
VALUES (1, 1, 1.00, 800.00); -- Taxi turístico en Madrid


-- 🌍 Paquete 2: Francia - París
INSERT INTO PaqueteTuristico (IdEmpleado, Nombre, Descripcion, Total, Fecha)
VALUES (2, 'Encanto de París', 'Paquete completo a París: vuelo, hotel y transporte turístico.', 41800, GETDATE());

-- Id = 2

INSERT INTO ServicioVuelo (IdVuelo, IdPaqueteTuristico, Cantidad, Total)
VALUES (2, 2, 1.00, 34500.00); -- Vuelo a Francia

INSERT INTO ServicioHotel (IdHotel, IdPaqueteTuristico, Cantidad, Total)
VALUES (2, 2, 1.00, 6300.00); -- Hotel Eiffel Dreams

INSERT INTO ServicioTransporte (IdTransporte, IdPaqueteTuristico, Cantidad, Total)
VALUES (2, 2, 1.00, 1000.00); -- Metro turístico en París


-- 🌍 Paquete 3: Italia - Roma
INSERT INTO PaqueteTuristico (IdEmpleado, Nombre, Descripcion, Total, Fecha)
VALUES (3, 'Roma Histórica', 'Explora Roma con vuelo, hospedaje y transporte incluido.', 37000, GETDATE());

-- Id = 3

INSERT INTO ServicioVuelo (IdVuelo, IdPaqueteTuristico, Cantidad, Total)
VALUES (3, 3, 1.00, 31000.00); -- Vuelo a Italia

INSERT INTO ServicioHotel (IdHotel, IdPaqueteTuristico, Cantidad, Total)
VALUES (3, 3, 1.00, 5100.00); -- Hotel Colosseum View

INSERT INTO ServicioTransporte (IdTransporte, IdPaqueteTuristico, Cantidad, Total)
VALUES (3, 3, 1.00, 900.00); -- Bus turístico en Roma


INSERT INTO Reserva (IdCliente, IdPaqueteTuristico, IdEmpleado, IdEstadoReserva, Fecha)
VALUES (1, 1, 1, 1, GETDATE());

-- Reserva 2: Cliente 2 reserva Paquete 2 (París), hecho por Empleado 2
INSERT INTO Reserva (IdCliente, IdPaqueteTuristico, IdEmpleado, IdEstadoReserva, Fecha)
VALUES (2, 2, 1, 2, GETDATE());

-- Reserva 3: Cliente 3 reserva Paquete 3 (Roma), hecho por Empleado 3, pero fue cancelada
INSERT INTO Reserva (IdCliente, IdPaqueteTuristico, IdEmpleado, IdEstadoReserva, Fecha)
VALUES (3, 3, 1, 3, GETDATE());






