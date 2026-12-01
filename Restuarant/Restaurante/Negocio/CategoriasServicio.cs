using Restaurante.Datos;
using Restaurante.Datos.Entidades;
using Restaurante.Migrations;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Security.Permissions;
using System.Text;

namespace Restaurante.Negocio
{
    public class CategoriasServicio
    {
        private readonly RestauranteDbContext _dbContext = new RestauranteDbContext();

        public List<Categorias> todos() {
            return _dbContext.Categorias.ToList();
        }

        public Categorias uno(int id) {
            return _dbContext.Categorias.
                    FirstOrDefault(c => c.id == id);
        }

        public bool insertar(Categorias categorias) {
            try
            {
                _dbContext.Categorias.Add(categorias);
                _dbContext.SaveChanges();
                return true;

            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool atualizar(Categorias categoria) {
            try
            {
                var categoriabase = _dbContext.Categorias.
                    FirstOrDefault(c => c.id == categoria.id);
                if (categoriabase == null)
                {
                    return false;
                }
                categoriabase.detalle = categoria.detalle;
                _dbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool eliminar(int id) {
            try
            {
                var categoriabase = _dbContext.Categorias.
                    FirstOrDefault(c => c.id == id);
                if (categoriabase == null)
                {
                    return false;
                }
                _dbContext.Categorias.Remove(categoriabase);
                _dbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;                
            }
        }
    }
}
