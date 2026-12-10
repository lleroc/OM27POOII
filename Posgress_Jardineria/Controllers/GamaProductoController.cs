using Microsoft.EntityFrameworkCore;
using Npgsql;
using Posgress_Jardineria.Models;
using Posgress_Jardineria.Models.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Posgress_Jardineria.Controllers
{
    public class GamaProductoController
    {
        private readonly JardineriaContext _jardineriaDbContext = new JardineriaContext();

        
        public List<GamaProducto> todos() { 
            return _jardineriaDbContext.GamaProductos.ToList();
        }

        public GamaProducto uno(string id)
        {
            return _jardineriaDbContext.GamaProductos.FirstOrDefault(g => g.Gama == id);
        }
        public bool insertar(GamaProducto gama)
        {
            try
            {
                _jardineriaDbContext.GamaProductos.Add(gama);
                _jardineriaDbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool actualizar(GamaProducto gama)
        {
            try
            {
                var gamaExistente = _jardineriaDbContext.GamaProductos  
                    .FirstOrDefault(g => g.Gama == gama.Gama);
                if (gamaExistente == null)
                {
                    return false;
                }
                gamaExistente.DescripcionTexto = gama.DescripcionTexto;
                gamaExistente.DescripcionHtml = gama.DescripcionHtml;
                gamaExistente.Imagen = gama.Imagen;
                _jardineriaDbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public (bool exitoso, string mensaje) eliminar(string id)
        {
            try
            {
                var gamaExistente = _jardineriaDbContext.GamaProductos
                    .FirstOrDefault(g => g.Gama == id);
                if (gamaExistente == null)
                {
                    return (false, "Gama no encontrada");
                }
                _jardineriaDbContext.GamaProductos.Remove(gamaExistente);
                _jardineriaDbContext.SaveChanges();
                return (true, "Gama eliminada correctamente");
            }
            catch (DbUpdateException ex)
            when (ex.InnerException is NpgsqlException sql && sql.ErrorCode == 547)
            {
                return (false, "Error al eliminar la gama: Existen registros relacionados");
            }
            catch (Exception ex)
            {
                return (false, "Error al eliminar la gama: " + ex.Message);
            }
        }

    }
}
