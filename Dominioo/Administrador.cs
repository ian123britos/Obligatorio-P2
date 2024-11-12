using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Administrador : Usuario,IValidable
    {
        public Administrador()
        {

        }

        public Administrador(string nombreU, string apellidoU, string emailU, string pwdU) : base(nombreU, apellidoU, emailU, pwdU)
        {

        }

       
        public override void Validar()
        {
            base.Validar();
        }

        public override bool RealizarAccion(Subasta subasta)
        {
            throw new Exception("Los administradores no pueden participar en subastas.");
        }




    }
}



   

    




