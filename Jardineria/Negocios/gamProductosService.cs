using Jardineria.Datos;
using Jardineria.Datos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Jardineria.Negocios
{
    public class gamProductosService
    {
        private readonly jarineriaDbContext _jardineriaDbContext = new jarineriaDbContext();

        public List<gama_producto> todos()
        {
            return _jardineriaDbContext.gama_productos.ToList();
        }
        public gama_producto uno(string id) { 
            return _jardineriaDbContext.gama_productos.FirstOrDefault(g => g.gama == id);
        }
        public bool insertar(gama_producto gama) {
            try
            {
                _jardineriaDbContext.gama_productos.Add(gama);
                _jardineriaDbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool actualizar(gama_producto gama)
        {
            try
            {
                var gamaExistente = _jardineriaDbContext.gama_productos
                    .FirstOrDefault(g => g.gama == gama.gama);
                if (gamaExistente == null)
                {
                    return false;
                }
                gamaExistente.descripcion_texto = gama.descripcion_texto;
                gamaExistente.descripcion_html = gama.descripcion_html;
                gamaExistente.imagen = gama.imagen;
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
                var gamaExistente = _jardineriaDbContext.gama_productos
                    .FirstOrDefault(g => g.gama == id);
                if (gamaExistente == null)
                {
                    return (false, "Gama no encontrada");
                }
                _jardineriaDbContext.gama_productos.Remove(gamaExistente);
                _jardineriaDbContext.SaveChanges();
                return (true, "Gama eliminada correctamente");
            }
            catch (DbUpdateException ex)
            when(ex.InnerException is MySqlException sql && sql.Number == 547)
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
