create database ContactosDB;
go

USE ContactosDB;
GO

create table Contactos
(
    IdContacto varchar(5) primary key,
    Nombre varchar(100) not null,
    Telefono varchar(20),
    Email varchar(150) unique
);
go


-- Procedimiento para listar contactos
create proc sp_listar_contactos
as
select * from Contactos order by IdContacto;
go

-- Procedimiento para buscar contacto por nombre
create proc sp_buscar_contacto
@Nombre varchar(100)
as
select * from Contactos where Nombre like @Nombre + '%';
go


create proc  sp_mantenimiento_contactos
    @IdContacto VARCHAR(5) = NULL,
    @Nombre VARCHAR(100) = NULL,
    @Telefono VARCHAR(20) = NULL,
    @Email VARCHAR(150) = NULL,
    @Accion VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Accion = '1' -- Insertar
    BEGIN
        declare @codnuevo varchar(5), @codmax varchar(5), @codnumerico int

        set @codmax = (select max(IdContacto) from Contactos)
        if @codmax is null set @codmax = 'C0000'

        set @codnumerico = TRY_CONVERT(int, RIGHT( @codmax, 4))
        if @codnumerico is null set @codnumerico = 0

        set @codnumerico = @codnumerico + 1
        set @codnuevo = 'C' + RIGHT('0000' + CAST( @codnumerico AS varchar(4)), 4)

        insert into Contactos (IdContacto, Nombre, Telefono, Email)
        values ( @codnuevo, @Nombre, @Telefono, @Email)
    END
    ELSE IF @Accion = '2' -- Actualizar
    BEGIN
        UPDATE Contactos
        SET Nombre = @Nombre,
            Telefono = @Telefono,
            Email = @Email
        WHERE IdContacto = @IdContacto;
    END
    ELSE IF @Accion = '3' -- Eliminar
    BEGIN
        DELETE FROM Contactos WHERE IdContacto = @IdContacto;
    END
END
GO