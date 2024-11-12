using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Articulo : IValidable
    {
        public int Id { get; set; }
        public int UltimoId { get; set; }
        public string NombreA{get; set; }
        public string CategoriaA{ get; set; }
        public double PrecioVentaA {  get; set; }

        public Articulo()
        {
            Id = UltimoId++;
        }

        public Articulo(string nombre, string categoria, double precioVenta)
        {
            Id = UltimoId++;

            NombreA = nombre;
            CategoriaA= categoria;
            PrecioVentaA = precioVenta;

  
        }


        //constructor para que el usuario ingrese una categoria
        public Articulo(string categoriaA)
        {
            CategoriaA = categoriaA;
        }

        public void Validar()
        {
            ValidarNombreA();
            ValidarCategoriaA();
            ValidarPrecioVentaA();
        }


        #region ValidacionArticulo 
        private void ValidarNombreA()
        {
           if(string.IsNullOrEmpty(NombreA))
            {
                throw new Exception("Nombre del articulo no puede ser vacio");
            }
        }
     
        private void ValidarCategoriaA()
        {
            if(string.IsNullOrEmpty(CategoriaA))
            {
                throw new Exception("Categoria del articulo no puede ser vacio");
            }
        }

      private void ValidarPrecioVentaA()
        {
            if (PrecioVentaA <= 0)
            {
                throw new Exception("El precio de venta del articulo debe ser mayor a $0");
            }
        }
        
        #endregion




    }
}
