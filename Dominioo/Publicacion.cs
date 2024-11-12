using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{

    public abstract class Publicacion : IValidable
    {
        public int Id { get; set; }
        public static int UltimoId { get; set; } = 1;
        public string NombreP { get; set; }
        public Estado Estado { get; set; }
        public DateTime FechaPubli { get; set; }
        //Aca va una lista de articulo
        private List<Articulo> _articulosList { get; set; } = new List<Articulo>();
        public Cliente ClienteCompra { get; set; }
        public Administrador UsuarioFinalizoCompra { get; set; }
        public DateTime FechaFinalizacion { get; set; }

        public Publicacion()
        {
            Id = UltimoId++;
            _articulosList = new List<Articulo>();
        }

        public Publicacion(string nombreP, Estado estado, DateTime fechaPubli, Cliente cliente, Administrador usuarioFinalizoCompra, DateTime fechaFinalizacion)
        {
            Id = UltimoId++;


            NombreP = nombreP;
            Estado = estado;
            FechaPubli = fechaPubli;
            ClienteCompra = cliente;
            UsuarioFinalizoCompra = usuarioFinalizoCompra;
            FechaFinalizacion = fechaFinalizacion;
        }
        public abstract double CalcularPrecio();
        //public abstract void CerrarSubasta();

        //public abstract Oferta ObtenerOfertaMasAlta();
        public virtual void Validar()
        {
            ValidarNombreP();
                  
        }

        private void ValidarNombreP()
        {
          if(string.IsNullOrEmpty(NombreP))
            {
                throw new Exception("Nombre de publicacion no puede ser vacio");
            }
        }

        public void AgregarArticulo(Articulo articulo)
        {
            try
            {
                articulo.Validar();
                _articulosList.Add(articulo);

            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Articulo> GetArticulos()
        {
            return _articulosList;
        }
    }
}
