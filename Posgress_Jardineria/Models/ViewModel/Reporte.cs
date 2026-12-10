using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Posgress_Jardineria.Models.ViewModel
{
    public class Reporte
    {
        [Column("codigo_cliente")] public int CodigoCliente { get; set; }
        [Column("nombre_cliente")] public string NombreCliente { get; set; } = "";
        [Column("pais")] public string? Pais { get; set; }
        [Column("representante")] public string? Representante { get; set; }
        [Column("oficina")] public string? Oficina { get; set; }
        [Column("nivel_representante")] public int? NivelRepresentante { get; set; }
        [Column("cadena_de_mando")] public string? CadenaDeMando { get; set; }
        [Column("num_pedidos")] public long NumPedidos { get; set; }
        [Column("total_facturado")] public decimal TotalFacturado { get; set; }
        [Column("margen_total")] public decimal MargenTotal { get; set; }
        [Column("margen_pct")] public decimal? MargenPct { get; set; }
        [Column("ticket_promedio")] public decimal TicketPromedio { get; set; }
        [Column("pedidos_rechazados")] public long PedidosRechazados { get; set; }
        [Column("entregas_tardias")] public long EntregasTardias { get; set; }
        [Column("dias_retraso_prom")] public decimal DiasRetrasoProm { get; set; }
        [Column("total_pagado")] public decimal TotalPagado { get; set; }
        [Column("saldo_pendiente")] public decimal SaldoPendiente { get; set; }
        [Column("limite_credito")] public decimal? LimiteCredito { get; set; }
        [Column("estado_credito")] public string EstadoCredito { get; set; } = "";
        [Column("gama_favorita")] public string? GamaFavorita { get; set; }
        [Column("unidades_gama_favorita")] public long? UnidadesGamaFavorita { get; set; }
        [Column("ranking_en_pais")] public long RankingEnPais { get; set; }
        [Column("pct_del_pais")] public decimal PctDelPais { get; set; }
        [Column("cuartil_global")] public int CuartilGlobal { get; set; }
        [Column("diferencia_vs_promedio")] public decimal DiferenciaVsPromedio { get; set; }
        [Column("promedio_pais")] public decimal PromedioPais { get; set; }
        [Column("primer_pedido")] public DateOnly PrimerPedido { get; set; }
        [Column("ultimo_pedido")] public DateOnly UltimoPedido { get; set; }
        [Column("ultimo_pago")] public DateOnly? UltimoPago { get; set; }


    }
}
