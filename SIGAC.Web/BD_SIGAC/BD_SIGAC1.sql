IF DB_ID(N'BD_SIGAC') IS NULL
BEGIN
    CREATE DATABASE BD_SIGAC;
END;
GO

USE BD_SIGAC;
GO

SELECT DB_NAME() AS BaseDeDatosActual;
GO

USE BD_SIGAC;
GO

CREATE TABLE Asociacion
(
    AsociacionId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(150) NOT NULL
);
GO

INSERT INTO Asociacion (Nombre)
VALUES (N'Asociación de Comerciantes San José');
GO
SELECT * FROM Asociacion;

USE BD_SIGAC;
GO

CREATE TABLE Socio
(
    SocioId INT IDENTITY(1,1) PRIMARY KEY,
    AsociacionId INT NOT NULL,
    Documento NVARCHAR(20) NOT NULL,
    Nombres NVARCHAR(120) NOT NULL,
    Apellidos NVARCHAR(120) NOT NULL,
    Telefono NVARCHAR(20) NULL,
    Activo BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_Socio_Asociacion
        FOREIGN KEY (AsociacionId)
        REFERENCES Asociacion(AsociacionId),

    CONSTRAINT UQ_Socio_Documento
        UNIQUE (AsociacionId, Documento)
);
GO

INSERT INTO Socio
(
    AsociacionId,
    Documento,
    Nombres,
    Apellidos,
    Telefono
)
VALUES
(1, '12345678', N'Llaneza', N'Vilchez Mendoza', '900000001'),
(1, '87654321', N'Carlos', N'García Pérez', '900000002'),
(1, '45678912', N'Ana', N'Torres Ruiz', '900000003');
GO

SELECT * FROM Socio;

SELECT
    s.SocioId,
    s.Documento,
    s.Nombres,
    s.Apellidos,
    a.Nombre AS Asociacion
FROM Socio s
INNER JOIN Asociacion a
    ON s.AsociacionId = a.AsociacionId;

    USE BD_SIGAC;
GO

ALTER TABLE Socio
ADD CONSTRAINT UQ_Socio_Asociacion_Socio
    UNIQUE (AsociacionId, SocioId);
GO

CREATE TABLE Propietario
(
    PropietarioId INT IDENTITY(1,1) PRIMARY KEY,
    AsociacionId INT NOT NULL,
    SocioId INT NULL,
    Tipo CHAR(1) NOT NULL,

    CONSTRAINT FK_Propietario_Asociacion
        FOREIGN KEY (AsociacionId)
        REFERENCES Asociacion(AsociacionId),

    CONSTRAINT FK_Propietario_Socio
        FOREIGN KEY (AsociacionId, SocioId)
        REFERENCES Socio(AsociacionId, SocioId),

    CONSTRAINT CK_Propietario_Tipo
        CHECK
        (
            (Tipo = 'A' AND SocioId IS NULL)
            OR
            (Tipo = 'S' AND SocioId IS NOT NULL)
        ),

    CONSTRAINT UQ_Propietario
        UNIQUE (AsociacionId, SocioId)
);
GO

INSERT INTO Propietario
(
    AsociacionId,
    SocioId,
    Tipo
)
VALUES
(1, NULL, 'A'),
(1, 1, 'S'),
(1, 2, 'S'),
(1, 3, 'S');
GO

SELECT * FROM Propietario;

SELECT
    p.PropietarioId,
    p.Tipo,
    CASE
        WHEN p.Tipo = 'A' THEN a.Nombre
        ELSE CONCAT(s.Nombres, ' ', s.Apellidos)
    END AS NombrePropietario
FROM Propietario p
INNER JOIN Asociacion a
    ON p.AsociacionId = a.AsociacionId
LEFT JOIN Socio s
    ON p.SocioId = s.SocioId;

    USE BD_SIGAC;
GO

CREATE TABLE Puesto
(
    PuestoId INT IDENTITY(1,1) PRIMARY KEY,
    PropietarioId INT NOT NULL,
    Codigo NVARCHAR(20) NOT NULL,
    Descripcion NVARCHAR(150) NULL,
    Activo BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_Puesto_Propietario
        FOREIGN KEY (PropietarioId)
        REFERENCES Propietario(PropietarioId),

    CONSTRAINT UQ_Puesto_Codigo
        UNIQUE (Codigo)
);
GO

INSERT INTO Puesto
(
    PropietarioId,
    Codigo,
    Descripcion
)
VALUES
(2, 'A-001', N'Venta de frutas'),
(2, 'A-002', N'Venta de verduras'),
(3, 'A-003', N'Venta de abarrotes'),
(4, 'A-004', N'Venta de ropa'),
(1, 'A-005', N'Puesto de la asociación');
GO

SELECT * FROM Puesto;

SELECT
    pu.PuestoId,
    pu.Codigo,
    pu.Descripcion,
    CASE
        WHEN p.Tipo = 'A' THEN a.Nombre
        ELSE CONCAT(s.Nombres, ' ', s.Apellidos)
    END AS NombrePropietario,
    pu.Activo
FROM Puesto pu
INNER JOIN Propietario p
    ON pu.PropietarioId = p.PropietarioId
INNER JOIN Asociacion a
    ON p.AsociacionId = a.AsociacionId
LEFT JOIN Socio s
    ON p.SocioId = s.SocioId;

USE BD_SIGAC;
GO

CREATE TABLE ConceptoCobro
(
    ConceptoId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    ImporteReferencial DECIMAL(12,2) NOT NULL,
    Activo BIT NOT NULL DEFAULT 1,

    CONSTRAINT UQ_ConceptoCobro_Nombre
        UNIQUE (Nombre),

    CONSTRAINT CK_ConceptoCobro_Importe
        CHECK (ImporteReferencial > 0)
);
GO

INSERT INTO ConceptoCobro
(
    Nombre,
    ImporteReferencial
)
VALUES
(N'Mantenimiento', 50.00),
(N'Seguridad', 30.00),
(N'Limpieza', 20.00),
(N'Electricidad', 40.00),
(N'Cuota extraordinaria', 100.00);
GO

SELECT * FROM ConceptoCobro;

UPDATE ConceptoCobro
SET ImporteReferencial = 60.00
WHERE ConceptoId = 1;
GO

USE BD_SIGAC;
GO

CREATE TABLE Rol
(
    RolId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(30) NOT NULL,

    CONSTRAINT UQ_Rol_Nombre
        UNIQUE (Nombre)
);
GO

INSERT INTO Rol (Nombre)
VALUES
(N'Administrador'),
(N'Cajero');
GO

SELECT * FROM Rol;

CREATE TABLE Usuario
(
    UsuarioId INT IDENTITY(1,1) PRIMARY KEY,
    RolId INT NOT NULL,
    NombreUsuario NVARCHAR(80) NOT NULL,
    ClaveHash NVARCHAR(500) NOT NULL,
    Activo BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_Usuario_Rol
        FOREIGN KEY (RolId)
        REFERENCES Rol(RolId),

    CONSTRAINT UQ_Usuario_NombreUsuario
        UNIQUE (NombreUsuario)
);
GO

SELECT * FROM Rol;

SELECT * FROM Usuario;

USE BD_SIGAC;
GO

CREATE TABLE Deuda
(
    DeudaId INT IDENTITY(1,1) PRIMARY KEY,
    PuestoId INT NOT NULL,
    PropietarioId INT NOT NULL,
    FechaGeneracion DATETIME2 NOT NULL
        DEFAULT SYSUTCDATETIME(),
    UsuarioId INT NOT NULL,

    CONSTRAINT FK_Deuda_Puesto
        FOREIGN KEY (PuestoId)
        REFERENCES Puesto(PuestoId),

    CONSTRAINT FK_Deuda_Propietario
        FOREIGN KEY (PropietarioId)
        REFERENCES Propietario(PropietarioId),

    CONSTRAINT FK_Deuda_Usuario
        FOREIGN KEY (UsuarioId)
        REFERENCES Usuario(UsuarioId)
);
GO

CREATE TABLE DetalleDeuda
(
    DetalleDeudaId INT IDENTITY(1,1) PRIMARY KEY,
    DeudaId INT NOT NULL,
    ConceptoId INT NOT NULL,
    ConceptoNombre NVARCHAR(100) NOT NULL,
    Importe DECIMAL(12,2) NOT NULL,
    Estado VARCHAR(10) NOT NULL DEFAULT 'PENDIENTE',

    CONSTRAINT FK_DetalleDeuda_Deuda
        FOREIGN KEY (DeudaId)
        REFERENCES Deuda(DeudaId),

    CONSTRAINT FK_DetalleDeuda_Concepto
        FOREIGN KEY (ConceptoId)
        REFERENCES ConceptoCobro(ConceptoId),

    CONSTRAINT CK_DetalleDeuda_Importe
        CHECK (Importe > 0),

    CONSTRAINT CK_DetalleDeuda_Estado
        CHECK (Estado IN ('PENDIENTE', 'PAGADO')),

    CONSTRAINT UQ_DetalleDeuda_Concepto
        UNIQUE (DeudaId, ConceptoId)
);
GO

SELECT * FROM Deuda;

SELECT * FROM DetalleDeuda;

USE BD_SIGAC;
GO

CREATE TABLE Pago
(
    PagoId INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId INT NOT NULL,
    FechaPago DATETIME2 NOT NULL
        DEFAULT SYSUTCDATETIME(),
    Total DECIMAL(12,2) NOT NULL,

    CONSTRAINT FK_Pago_Usuario
        FOREIGN KEY (UsuarioId)
        REFERENCES Usuario(UsuarioId),

    CONSTRAINT CK_Pago_Total
        CHECK (Total > 0)
);
GO

CREATE TABLE DetallePago
(
    DetallePagoId INT IDENTITY(1,1) PRIMARY KEY,
    PagoId INT NOT NULL,
    DetalleDeudaId INT NOT NULL,
    Importe DECIMAL(12,2) NOT NULL,

    CONSTRAINT FK_DetallePago_Pago
        FOREIGN KEY (PagoId)
        REFERENCES Pago(PagoId),

    CONSTRAINT FK_DetallePago_DetalleDeuda
        FOREIGN KEY (DetalleDeudaId)
        REFERENCES DetalleDeuda(DetalleDeudaId),

    CONSTRAINT CK_DetallePago_Importe
        CHECK (Importe > 0),

    CONSTRAINT UQ_DetallePago_DetalleDeuda
        UNIQUE (DetalleDeudaId)
);
GO

USE BD_SIGAC;
GO

SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
  AND TABLE_SCHEMA = 'dbo'
ORDER BY TABLE_NAME;