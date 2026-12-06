USE BD_SIGAC;
GO

SELECT
    SERVERPROPERTY('ServerName') AS Servidor,
    DB_NAME() AS BaseDeDatos,
    ORIGINAL_LOGIN() AS Usuario,
    CONNECTIONPROPERTY('auth_scheme') AS Autenticacion;

    USE BD_SIGAC;
GO

SELECT * FROM Socio;

SELECT * FROM Propietario;

USE BD_SIGAC;
GO

SELECT * FROM ConceptoCobro;

USE BD_SIGAC;
GO

SELECT
    u.UsuarioId,
    u.NombreUsuario,
    r.Nombre AS Rol,
    LEN(u.ClaveHash) AS LongitudHash,
    u.Activo
FROM dbo.Usuario u
INNER JOIN dbo.Rol r
    ON u.RolId = r.RolId;

    USE BD_SIGAC;
GO

SELECT * FROM Deuda;

SELECT * FROM DetalleDeuda;

DECLARE @DeudasGeneradas TABLE
(
    DeudaId INT PRIMARY KEY
);

USE BD_SIGAC;
GO

SELECT * FROM dbo.Deuda;

SELECT * FROM dbo.DetalleDeuda;

SELECT
    d.DeudaId,
    p.Codigo AS Puesto,
    dd.ConceptoNombre AS Concepto,
    dd.Importe,
    dd.Estado
FROM dbo.Deuda d

INNER JOIN dbo.Puesto p
    ON d.PuestoId = p.PuestoId

INNER JOIN dbo.DetalleDeuda dd
    ON d.DeudaId = dd.DeudaId

ORDER BY d.DeudaId, dd.DetalleDeudaId;

USE BD_SIGAC;
GO

EXEC sp_help 'dbo.Pago';

EXEC sp_help 'dbo.DetallePago';

USE BD_SIGAC;
GO

SELECT * FROM dbo.Pago;

SELECT * FROM dbo.DetallePago;

SELECT * FROM dbo.DetalleDeuda;

SELECT
    p.PagoId,
    u.NombreUsuario AS Cajero,
    pu.Codigo AS Puesto,
    dd.ConceptoNombre AS Concepto,
    dp.Importe,
    p.FechaPago,
    dd.Estado
FROM dbo.Pago p

INNER JOIN dbo.Usuario u
    ON p.UsuarioId = u.UsuarioId

INNER JOIN dbo.DetallePago dp
    ON p.PagoId = dp.PagoId

INNER JOIN dbo.DetalleDeuda dd
    ON dp.DetalleDeudaId = dd.DetalleDeudaId

INNER JOIN dbo.Deuda d
    ON dd.DeudaId = d.DeudaId

INNER JOIN dbo.Puesto pu
    ON d.PuestoId = pu.PuestoId

ORDER BY p.PagoId;

USE BD_SIGAC;
GO

SELECT * FROM dbo.Pago;

SELECT * FROM dbo.DetallePago;

SELECT * FROM dbo.DetalleDeuda;

SELECT
    DetalleDeudaId,
    COUNT(*) AS CantidadPagos
FROM dbo.DetallePago
GROUP BY DetalleDeudaId
HAVING COUNT(*) > 1;