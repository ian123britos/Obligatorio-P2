using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Oferta : IValidable
    {
        public int Id { get; set; }
        public static int UltimoId { get; set; } = 1;
        public double Monto { get; set; }
        public DateTime FechaRealizoOferta { get; set; }
        public Cliente Clientes { get; set; }

        public Oferta()
        {
            Id = UltimoId++;
        }

        public Oferta(double monto, DateTime fechaRealizoOferta, Cliente clientes)
        {
            Id = UltimoId++;

            Monto = monto;
            FechaRealizoOferta = fechaRealizoOferta;
            Clientes = clientes;

        }

        public void Validar()
        {
            ValidarMonto();
        }

        private void ValidarMonto()
        {
            if (Monto <= 0)
            {
                throw new Exception("El monto de la oferta debe ser un valor mayor a 0");
            }
        }
    }
}

