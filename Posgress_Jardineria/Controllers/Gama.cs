using Microsoft.EntityFrameworkCore;
using Posgress_Jardineria.Models;
using Posgress_Jardineria.Models.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Posgress_Jardineria.Controllers
{
    public class Gama
    {
        private readonly JardineriaContext _mysql = new JardineriaContext(true);
        private readonly JardineriaContext _postgres = new JardineriaContext(false);
      
        public List<GamaProducto> todosmysql()
        {
            return _mysql.GamaProductos.ToList();
        }

        public List<GamaProducto> todospostgres()
        {
            return _postgres.GamaProductos.ToList();
        }

        public List<GamaProducto> SPtodos() { 
            return _postgres.GamaProductos
                .FromSqlRaw("")
                .ToList();
        }

        public List<GamaProducto> Reporte(string pais)
        {

            var resporte = _postgres.GamaProductos
                .FromSqlRaw("WITH RECURSIVE\r\n\r\n-- 1) Jerarquía de empleados: nivel y ruta de jefes hasta el director\r\njerarquia AS (\r\n    SELECT  e.codigo_empleado,\r\n            e.codigo_jefe,\r\n            1 AS nivel,\r\n            CAST(e.nombre || ' ' || e.apellido1 AS VARCHAR(500)) AS ruta\r\n    FROM    empleado e\r\n    WHERE   e.codigo_jefe IS NULL\r\n\r\n    UNION ALL\r\n\r\n    SELECT  e.codigo_empleado,\r\n            e.codigo_jefe,\r\n            j.nivel + 1,\r\n            CAST(j.ruta || ' > ' || e.nombre || ' ' || e.apellido1 AS VARCHAR(500))\r\n    FROM    empleado e\r\n    JOIN    jerarquia j ON e.codigo_jefe = j.codigo_empleado\r\n),\r\n\r\n-- 2) Total y margen de cada pedido\r\npedido_totales AS (\r\n    SELECT  dp.codigo_pedido,\r\n            SUM(dp.cantidad * dp.precio_unidad)                                  AS total_pedido,\r\n            SUM(dp.cantidad * (dp.precio_unidad - COALESCE(pr.precio_proveedor, 0))) AS margen_pedido,\r\n            COUNT(*)                                                             AS lineas\r\n    FROM    detalle_pedido dp\r\n    JOIN    producto pr ON pr.codigo_producto = dp.codigo_producto\r\n    GROUP BY dp.codigo_pedido\r\n),\r\n\r\n-- 3) Resumen de pedidos por cliente (incluye entregas tardías)\r\nresumen_pedidos AS (\r\n    SELECT  p.codigo_cliente,\r\n            COUNT(DISTINCT p.codigo_pedido)                                   AS num_pedidos,\r\n            SUM(pt.total_pedido)                                              AS total_facturado,\r\n            SUM(pt.margen_pedido)                                             AS margen_total,\r\n            SUM(CASE WHEN p.estado = 'Rechazado' THEN 1 ELSE 0 END)           AS pedidos_rechazados,\r\n            SUM(CASE WHEN p.fecha_entrega > p.fecha_esperada THEN 1 ELSE 0 END) AS entregas_tardias,\r\n            ROUND(AVG(CASE WHEN p.fecha_entrega > p.fecha_esperada\r\n                           THEN p.fecha_entrega - p.fecha_esperada END), 1)   AS dias_retraso_prom,\r\n            MIN(p.fecha_pedido)                                               AS primer_pedido,\r\n            MAX(p.fecha_pedido)                                               AS ultimo_pedido\r\n    FROM    pedido p\r\n    JOIN    pedido_totales pt ON pt.codigo_pedido = p.codigo_pedido\r\n    GROUP BY p.codigo_cliente\r\n),\r\n\r\n-- 4) Pagos por cliente\r\nresumen_pagos AS (\r\n    SELECT  codigo_cliente,\r\n            SUM(total)      AS total_pagado,\r\n            COUNT(*)        AS num_pagos,\r\n            MAX(fecha_pago) AS ultimo_pago\r\n    FROM    pago\r\n    GROUP BY codigo_cliente\r\n),\r\n\r\n-- 5) Gama favorita: la de más unidades compradas por cliente\r\ngama_ranking AS (\r\n    SELECT  p.codigo_cliente,\r\n            pr.gama,\r\n            SUM(dp.cantidad) AS unidades,\r\n            ROW_NUMBER() OVER (PARTITION BY p.codigo_cliente\r\n                               ORDER BY SUM(dp.cantidad) DESC, pr.gama) AS rn\r\n    FROM    pedido p\r\n    JOIN    detalle_pedido dp ON dp.codigo_pedido = p.codigo_pedido\r\n    JOIN    producto pr       ON pr.codigo_producto = dp.codigo_producto\r\n    GROUP BY p.codigo_cliente, pr.gama\r\n),\r\n\r\n-- 6) Reporte completo (rankings calculados sobre TODOS los clientes)\r\nreporte AS (\r\nSELECT\r\n    c.codigo_cliente,\r\n    c.nombre_cliente,\r\n    COALESCE(c.pais, 'Sin país')                                      AS pais,\r\n    e.nombre || ' ' || e.apellido1                                    AS representante,\r\n    o.ciudad                                                          AS oficina,\r\n    j.nivel                                                           AS nivel_representante,\r\n    j.ruta                                                            AS cadena_de_mando,\r\n\r\n    rp.num_pedidos,\r\n    rp.total_facturado,\r\n    rp.margen_total,\r\n    ROUND(100.0 * rp.margen_total / NULLIF(rp.total_facturado, 0), 2) AS margen_pct,\r\n    ROUND(rp.total_facturado / rp.num_pedidos, 2)                     AS ticket_promedio,\r\n    rp.pedidos_rechazados,\r\n    rp.entregas_tardias,\r\n    COALESCE(rp.dias_retraso_prom, 0)                                 AS dias_retraso_prom,\r\n\r\n    COALESCE(pg.total_pagado, 0)                                      AS total_pagado,\r\n    rp.total_facturado - COALESCE(pg.total_pagado, 0)                 AS saldo_pendiente,\r\n    c.limite_credito,\r\n    CASE\r\n        WHEN pg.total_pagado IS NULL                                        THEN 'Sin pagos'\r\n        WHEN rp.total_facturado - pg.total_pagado <= 0                      THEN 'Al día'\r\n        WHEN rp.total_facturado - pg.total_pagado > c.limite_credito        THEN 'Excede crédito'\r\n        ELSE 'Con saldo'\r\n    END                                                               AS estado_credito,\r\n\r\n    gr.gama                                                           AS gama_favorita,\r\n    gr.unidades                                                       AS unidades_gama_favorita,\r\n\r\n    RANK() OVER (PARTITION BY c.pais ORDER BY rp.total_facturado DESC) AS ranking_en_pais,\r\n    ROUND(100.0 * rp.total_facturado\r\n          / SUM(rp.total_facturado) OVER (PARTITION BY c.pais), 2)    AS pct_del_pais,\r\n    NTILE(4) OVER (ORDER BY rp.total_facturado DESC)                  AS cuartil_global,\r\n    ROUND(rp.total_facturado\r\n      - AVG(rp.total_facturado) OVER (), 2)                           AS diferencia_vs_promedio,\r\n\r\n    ROUND(AVG(rp.total_facturado) OVER (PARTITION BY c.pais), 2)      AS promedio_pais,\r\n    rp.primer_pedido,\r\n    rp.ultimo_pedido,\r\n    pg.ultimo_pago\r\n\r\nFROM        cliente c\r\nJOIN        resumen_pedidos rp ON rp.codigo_cliente = c.codigo_cliente\r\nLEFT JOIN   resumen_pagos  pg  ON pg.codigo_cliente = c.codigo_cliente\r\nLEFT JOIN   empleado       e   ON e.codigo_empleado = c.codigo_empleado_rep_ventas\r\nLEFT JOIN   oficina        o   ON o.codigo_oficina  = e.codigo_oficina\r\nLEFT JOIN   jerarquia      j   ON j.codigo_empleado = e.codigo_empleado\r\nLEFT JOIN   gama_ranking   gr  ON gr.codigo_cliente = c.codigo_cliente AND gr.rn = 1\r\n\r\n)\r\n\r\n-- 7) Resultado: solo clientes que facturaron por encima del promedio de su país\r\nSELECT  *\r\nFROM    reporte r\r\nWHERE   r.total_facturado > r.promedio_pais\r\n   OR   r.estado_credito = 'Excede crédito'\r\nORDER BY r.pais, r.ranking_en_pais;")
                .ToList();
            return resporte;
        }


    }
}
