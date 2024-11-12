using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Venta : Publicacion
    {
   
        public bool OfertaRelampago {  get; set; }

        public Venta()
        {

        }

        public Venta(bool ofertaRelampago, string nombreP, Estado estado, DateTime fechaPubli, Cliente cliente, Administrador usuarioFinalizoCompra, DateTime fechaFinalizacion) : base(nombreP, estado, fechaPubli, cliente, usuarioFinalizoCompra, fechaFinalizacion)
        {
            OfertaRelampago = ofertaRelampago;
        }

        public override void Validar()
        {
            base.Validar();
        }


        //. Para las ventas es la suma de los precios de los artículos teniendo en cuenta que si está en “oferta relámpago” aplica un 20% de descuento.
        public override double CalcularPrecio()
        {
          List<Articulo> ListaDeArticulos = GetArticulos();
          double totalPrecio = 0;
          foreach (Articulo art in ListaDeArticulos)
          {
             totalPrecio += art.PrecioVentaA;
          }
          if (OfertaRelampago)
          {
              totalPrecio *= 0.80;
          }
            return totalPrecio;
        }

     
    }

}
