--drop database BSC
use master
create database BSC
use BSC

--################################### CREACION DE TABLAS ###################################

--CREACION DE TABLA ROL
CREATE TABLE Rol(
	IdRol INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
	Descripcion VARCHAR(20) NULL,
	Eliminado BIT DEFAULT 0, 
)

--CREACION DE TABLA LOGIN
CREATE TABLE Login(
	IdLogin INT NOT NULL IDENTITY PRIMARY KEY,
	Nombre VARCHAR(100) NOT NULL,
	Correo VARCHAR(100) NOT NULL,
	Contrasena VARCHAR(100) NULL,
	IdRol INT NULL,
	Eliminado BIT DEFAULT 0,
	Bloqueado BIT DEFAULT 0,
	FOREIGN KEY (IdRol) REFERENCES Rol(IdRol)
)

--CREACION DE TABLA PRODUCTOS
CREATE TABLE Producto(
	IdProducto INT NOT NULL IDENTITY PRIMARY KEY,
	Nombre VARCHAR(100),
	Clave VARCHAR(50) NOT NULL,
	Cantidad INT NOT NULL,
	Eliminado BIT DEFAULT 0, 
)

--CREACION DE TABLA PEDIDOS
CREATE TABLE Pedido(
	IdPedido INT NOT NULL IDENTITY PRIMARY KEY,
	Cantidad INT NOT NULL,
	Eliminado BIT DEFAULT 0, 
	IdUsuarioMov INT,
	Cliente VARCHAR(100),
	IdProducto INT,
	FechaPedido DATETIME,
	FOREIGN KEY (IdUsuarioMov) REFERENCES Login(IdLogin),
	FOREIGN KEY (IdProducto) REFERENCES Producto(IdProducto)
)

--################################### CREACION DE PROCEDIMIENTOS ALMACENADOS DE LOGIN ###################################

--CREACION SP INICIO DE SESION
CREATE PROCEDURE Usp_IniciaSesion
    @Correo VARCHAR(100),
    @Contrasena VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM Login
    WHERE Correo = @Correo
      AND Contrasena = @Contrasena
      AND Eliminado = 0
      AND Bloqueado = 0;
END
GO

--CREACION SP BUSCAR LOGIN
CREATE PROCEDURE Usp_Login_Obt
	@IdLogin INT = null
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint
	 ,@EstatusExistente int

	SET 
	 @EstatusExistente = 0

	BEGIN TRY
	IF @IdLogin is not null
		BEGIN
			SELECT 
				L.*
			FROM 
				Login L
			WHERE 
				L.Eliminado = @EstatusExistente and L.IdLogin = @IdLogin
		END
	ELSE 
		BEGIN
			SELECT 
				L.*
			FROM 
				Login L
			WHERE 
				L.Eliminado = @EstatusExistente
		END
	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO
--CREACION SP BUSCAR SI EXTISTE LOGIN
CREATE PROCEDURE Usp_Login_Exist
	@Correo VARCHAR(100)
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint
	 ,@EstatusExistente int

	SET 
	 @EstatusExistente = 0

	BEGIN TRY

		SELECT 
			L.*
		FROM 
			Login L
		WHERE 
			L.Eliminado = @EstatusExistente and L.Correo = @Correo

	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--CREACION SP ELIMINAR LOGIN
CREATE PROCEDURE Usp_Login_Eli
	@IdLogin INT
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint
	 ,@EstatusEliminado int

	SET 
	 @EstatusEliminado = 1

	BEGIN TRY

		UPDATE L 
		SET 
			L.Eliminado = @EstatusEliminado
		FROM 
			Login L
		WHERE 
			L.IdLogin = @IdLogin

	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--CREACION SP ACTUALIZAR LOGIN
CREATE PROCEDURE Usp_Login_Act
	@IdLogin INT, 
	@Nombre VARCHAR(100),
	@Correo VARCHAR(100),
	@IdRol INT
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint

	BEGIN TRY

		UPDATE L 
		SET 
			L.Nombre = @Nombre
			,L.Correo = @Correo
			,L.IdRol = @IdRol
		FROM 
			Login L
		WHERE 
			L.IdLogin = @IdLogin

	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--CREACION SP INSERTAR LOGIN
CREATE PROCEDURE Usp_Login_Ins
	@Nombre VARCHAR(100),
	@Correo VARCHAR(100),
	@Contrasena VARCHAR(100),
	@IdRol INT
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint

	BEGIN TRY

		INSERT INTO Login (Nombre, Correo, Contrasena, IdRol) VALUES ( @Nombre, @Correo, @Contrasena, @IdRol)

	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--CREACION SP ACTUALIZAR CONTRASEÑA
CREATE PROCEDURE Usp_Login_CambiarContrasena
	@IdLogin INT,
	@Contrasena VARCHAR(100)
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint

	BEGIN TRY

		UPDATE L
		SET 
			L.Contrasena = @Contrasena
		FROM
			Login L
		WHERE 
			L.IdLogin = @IdLogin

	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO


--################################### CREACION DE PROCEDIMIENTOS ALMACENADOS DE ROL ###################################

--CREACION SP OBTENER ROLES
CREATE PROCEDURE Usp_Rol_Obt
	@IdRol INT = null
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint
	 ,@EstatusExistente int

	SET 
	 @EstatusExistente = 0

	BEGIN TRY
		IF @IdRol IS NOT NULL
			BEGIN
				SELECT 
					IdRol
					, Descripcion 
				FROM 
					Rol 
				WHERE 
					Eliminado = @EstatusExistente and IdRol = @IdRol
			END
		ELSE
			BEGIN
				SELECT 
					IdRol
					, Descripcion 
				FROM 
					Rol 
				WHERE 
					Eliminado = @EstatusExistente
			END
	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--CREACION SP EXISTE UN ROL
CREATE PROCEDURE Usp_Rol_Exi
@IdRol INT
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint
	 ,@EstatusExistente int

	SET 
	 @EstatusExistente = 0

	BEGIN TRY
		
		IF EXISTS( 
					SELECT 
						1	
					FROM 
						Rol 
					WHERE 
						Eliminado = @EstatusExistente AND IdRol = @IdRol) 
			return 1
		else
			return 0

	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--CREACION SP ELIMINAR ROL
CREATE PROCEDURE Usp_Rol_Eli
	@IdRol INT
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint
	 ,@EstatusEliminado int

	SET 
	 @EstatusEliminado = 1

	BEGIN TRY

		UPDATE R
		SET 
			R.Eliminado = @EstatusEliminado 
		FROM 
			ROL R
		WHERE 
			R.IdRol = @IdRol

	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--CREACION SP ACTUALIZAR ROL
CREATE PROCEDURE Usp_Rol_Act
	@IdRol INT,
	@Descripcion VARCHAR(100)
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint

	BEGIN TRY

		UPDATE R
		SET 
			R.Descripcion = @Descripcion
		FROM 
			ROL R
		WHERE 
			R.IdRol = @IdRol

	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--CREACION SP INSERTAR ROL
CREATE PROCEDURE Usp_Rol_Ins
	@Descripcion VARCHAR(100)
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint

	BEGIN TRY
		INSERT INTO Rol(Descripcion) VALUES(@Descripcion)
	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--################################### CREACION DE PROCEDIMIENTOS ALMACENADOS DE PRODUCTOS ###################################

--CREACION SP OBTENER PRODUCTO
CREATE PROCEDURE Usp_Producto_Obt
	@IdProducto int 
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint
	 ,@EstatusExistente int

	SET 
	 @EstatusExistente = 0

	BEGIN TRY
			SELECT 
				*
			FROM 
				Producto 
			WHERE 
				Eliminado = @EstatusExistente and IdProducto = @IdProducto
	
	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--CREACION SP OBTENER TODOS PRODUCTOS
CREATE PROCEDURE Usp_Producto_ObtAll
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint
	 ,@EstatusExistente int

	SET 
	 @EstatusExistente = 0

	BEGIN TRY
			SELECT 
				* 
			FROM 
				Producto 
			WHERE 
				Eliminado = @EstatusExistente
		END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--CREACION SP EXISTE UN PRODUCTO
CREATE PROCEDURE Usp_Producto_Exi
	@IdProducto INT
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint
	 ,@EstatusExistente int

	SET 
	 @EstatusExistente = 0

	BEGIN TRY
		
		IF EXISTS( SELECT 
					1	
				   FROM 
					Producto 
				   WHERE 
					Eliminado = @EstatusExistente AND IdProducto = @IdProducto) 
			RETURN 1
		ELSE
			RETURN 0

	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO


--CREACION SP ELIMINAR PRODUCTO
CREATE PROCEDURE Usp_Producto_Eli
	@IdProducto INT
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint
	 ,@EstatusEliminado int

	SET 
	 @EstatusEliminado = 1

	BEGIN TRY

		UPDATE P 
		SET 
			P.Eliminado = @EstatusEliminado 
		FROM
			Producto P
		WHERE 
			P.IdProducto = @IdProducto

	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--CREACION SP ACTUALIZAR PRODUCTO
CREATE PROCEDURE Usp_Producto_Act
	@IdProducto INT,
	@Nombre VARCHAR(100),
	@Clave VARCHAR(50),
	@Cantidad INT
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint

	BEGIN TRY

		UPDATE
			P 
		SET 
			P.Nombre = @Nombre
			, P.Clave = @Clave
			, P.Cantidad = @Cantidad
		FROM
			Producto P
		WHERE 
			P.IdProducto = @IdProducto

	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--CREACION SP INSERTAR PRODUCTO
CREATE PROCEDURE Usp_Producto_Ins
	@Nombre VARCHAR(100),
	@Clave VARCHAR(50),
	@Cantidad INT
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint

	BEGIN TRY
		INSERT INTO Producto(Nombre, Clave, Cantidad) VALUES(@Nombre, @Clave, @Cantidad)
	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--################################### CREACION DE PROCEDIMIENTOS DE PEDIDO ###################################
--CREACION SP INSERTAR PEDIDO
CREATE PROCEDURE Usp_Pedido_Ins
	@IdProducto INT,
	@Cantidad INT,
	@IdUsuarioMov INT,
	@Cliente VARCHAR(100)
AS
BEGIN
	
	DECLARE
	  @ErrorMessage   varchar(2000)
	 ,@ErrorSeverity  tinyint
	 ,@ErrorState     tinyint
	 ,@EsVendedor int
	 ,@Rol varchar(50)
	 ,@CantidadActual int

	 SET
	 @Rol='Vendedor'
	 SET
	 @EsVendedor = (Select 1 From Login l
					inner join Rol r on l.IdRol=r.IdRol
					where l.IdLogin=@IdUsuarioMov and r.Descripcion=@Rol)
	SET
	@CantidadActual=(Select Cantidad From Producto where IdProducto=@IdProducto)

	BEGIN TRY
	IF @CantidadActual < @Cantidad
		THROW 50001, 'NO CUENTAS CON LA EXISTENCIA NECESARIA PARA ESTE PEDIDO',1

	IF @EsVendedor = 1
		BEGIN
			INSERT INTO Pedido(IdProducto, Cantidad, IdUsuarioMov, FechaPedido, Cliente) VALUES ( @IdProducto, @Cantidad, @IdUsuarioMov, getdate(), @Cliente)
		END 
	ELSE
			THROW 50001, 'NO TIENES PERMITIDO REALIZAR PEDIDOS',1
	END TRY

	BEGIN CATCH
		SET @ErrorMessage  = ERROR_MESSAGE()
		SET @ErrorSeverity = ERROR_SEVERITY()
		SET @ErrorState    = ERROR_STATE()
		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState)

	END CATCH

END
GO

--################################### CREACION DE VISTAS DE PRODUCTOSxPEDIDO ###################################
CREATE VIEW Vista_ProductosPorPedido AS
SELECT 
    ped.IdPedido AS No_Pedido,
	lg.Nombre AS Usuario,
	ped.Cliente,
    prod.Nombre AS Producto,
    prod.Clave,
    ped.Cantidad AS Cantidad,
    ped.FechaPedido AS Fecha
FROM Pedido ped
INNER JOIN Producto prod ON ped.IdProducto = prod.IdProducto
INNER JOIN LOGIN lg ON ped.IdUsuarioMov=lg.IdLogin
WHERE ped.Eliminado = 0 AND prod.Eliminado = 0;

CREATE VIEW ExistenciasPorProducto AS
SELECT 
    prod.IdProducto,
    prod.Nombre AS Producto,
    prod.Clave,
    prod.Cantidad AS Cantidad
FROM Producto prod 
WHERE prod.Eliminado = 0 AND prod.Eliminado = 0;

--################################### CREACION DE TRIGGERS ###################################
CREATE TRIGGER tr_ActualizarCantidadProducto
ON Pedido
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE p
    SET p.Cantidad = p.Cantidad - i.Cantidad
    FROM Producto p
    INNER JOIN INSERTED i ON p.IdProducto = i.IdProducto;

	UPDATE PE 
	SET PE.FechaPedido=GETDATE()
	FROM Pedido PE
	INNER JOIN INSERTED i ON PE.IdPedido = i.IdPedido;
END
GO

CREATE TRIGGER tr_ActualizarBloqEli
ON Login
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE l
    SET l.Bloqueado=0, l.Eliminado=0
    FROM Login l
    INNER JOIN INSERTED i ON l.IdLogin = i.IdLogin;

END
GO

--################################### INSERT ###################################

INSERT INTO Rol (Descripcion,Eliminado) VALUES('Administrador', 0)
INSERT INTO Rol (Descripcion,Eliminado) VALUES('PerAdmin',  0)
INSERT INTO Rol (Descripcion,Eliminado) VALUES('Vendedor',  0)

exec BSC.dbo.Usp_Login_Ins
	@Nombre = 'ELIZABETH RAMIREZ',
    @Correo = 'ely9302@hotmail.com',
    @Contrasena = 'Password',
    @IdRol = 1

exec BSC.dbo.Usp_Producto_Ins  'Paq. Hojas Oficio','HOF01',10
exec BSC.dbo.Usp_Producto_Ins  'Paq. Hojas Carta','HO001',10

insert into Pedido values(2,0,1,'OFFICE',2,getdate())
