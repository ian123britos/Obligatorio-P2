using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Subasta : Publicacion,IComparable<Subasta>
    {
        //Aca va una lista de oferta
        public List<Oferta> _OfertaLista { get; set; } = new List<Oferta>();
        public Oferta MejorOferta { get; set; }
        //agrego el monto para saber que 
        public double MontoS {  get; set; }

        public Subasta()
        {

        }

        public Subasta(string nombreP, Estado estado, DateTime fechaPubli, Cliente cliente, Administrador usuarioFinalizoCompra, DateTime fechaFinalizacion) : base(nombreP, estado, fechaPubli, cliente, usuarioFinalizoCompra, fechaFinalizacion)
        {
                               
        }

        public List<Oferta> GetOfertas()
        {
            return _OfertaLista;
        }
        public void AgregarOferta(Oferta oferta)
        {
            try
            {
                oferta.Validar();
                _OfertaLista.Add(oferta);
            }
            catch (Exception)
            {
                throw;

            }
        }


        //me deja saber si la subasta esta en estado abierto, sirve para lo que me pide el cliente
        public bool EstaAbierta()
        {
            return Estado == Estado.Abierto;
        }

        public override void Validar()
        {
            base.Validar();
        }

        //El precio final de una subasta es siempre la mejor oferta realizada hasta el momento:
        public override double CalcularPrecio()
        {
            double MejorOferta = 0;
            foreach (Oferta oferta in _OfertaLista)
            {
                if (oferta.Monto > MejorOferta)
                {
                    MejorOferta = oferta.Monto;
                }
            }
            return MejorOferta;
        }

        #region metodos para saber la mejor oferta y si no tiene saldo pasar a la siguiente mejor oferta
        public  Oferta ObtenerOfertaMasAlta()
        {
            if (_OfertaLista.Count == 0)// me fijo si hay ofertas en la subasta
            {
                throw new Exception($"No se han realizado ofertas en la subasta");
            }
            foreach (Oferta of in _OfertaLista)
                {
                    if (MejorOferta == null || of.Monto > MejorOferta.Monto)
                    {
                        MejorOferta = of;
                    }
                }
                // verifico si el mejor oferente tiene suficiente saldo
                if (MejorOferta != null && !MejorOferta.Clientes.TieneSaldo(MejorOferta.Monto))
                {
                    // Si no tiene saldo busco al segundo mejor creando un metodo
                    MejorOferta = ObtenerSegundoMejorOferente();
                }                      
            return MejorOferta;
        }

        private Oferta ObtenerSegundoMejorOferente()
        {
            Oferta segundaMejor = null;
            foreach (Oferta of in _OfertaLista)
            {
                //me aseguro que el segundo mejor tiene menos que el mejor monto pero al mejor monto no tener suficiente saldo no ganara
                if (of != MejorOferta && (segundaMejor==null || MejorOferta.Monto > segundaMejor.Monto))
                {
                    //tambien compruebo si segundamejor tiene saldo
                    if (of.Clientes.TieneSaldo(of.Monto))
                    {
                        //entonces segundo mejor sera la mejor oferta
                        segundaMejor = of;
                    }
                }
            }
            return segundaMejor;
        }
        #endregion


        ////y será un administrador quien pueda cerrarla disparando la lógica de adjudicación de la
        ////compra al usuario que hizo la mejor oferta.
        public void CerrarSubasta(Administrador admin)
        {
            if(EstaAbierta() && MejorOferta != null) 
            {
                //si la condicion se cumple esto va a pasar a estar asi ahora:
                Estado = Estado.Cerrado;
                UsuarioFinalizoCompra = admin;
                FechaFinalizacion = DateTime.Now;

                //tambien asigno el cliente ganador:
                ClienteCompra = MejorOferta.Clientes;
                Console.WriteLine($"La subasta '{NombreP}' ha sido cerrada correctamente.");
            }
        }

        //metodo para el segundo obligatorio
        //El Administrador verá la lista de subastas tanto abiertas como cerradas,ordenadas por fecha de publicación
        public int CompareTo(Subasta? other)
        {
            if (FechaPubli.CompareTo(other.FechaPubli) > 0)
            {
                return 1;
            }
            if (FechaPubli.CompareTo(other.FechaPubli) < 0)
            {
                return -1;
            }
            else
            {
                return 0;
            }
        }


    }
}


