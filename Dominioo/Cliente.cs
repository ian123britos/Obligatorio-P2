using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Dominio
{
    public class Cliente : Usuario,IValidable
    {

        public double SaldoBilletera { get; set; }


        public Cliente()
        {
        }

        public Cliente(double saldoBilletera, string nombreU, string apellidoU, string emailU, string pswU) : base(nombreU, apellidoU, emailU, pswU)
        {        

            SaldoBilletera = saldoBilletera;
    
        }



        public override void Validar()
        {
            base.Validar();
            ValidarPwdU();
          
        }
   

        //solo el cliente tiene la restriccion en la pwdU
        public override void ValidarPwdU()
        {
            base.ValidarPwdU();
            if (PwdU.Length < 8)
            {
                throw new Exception("La contraseña debe tener un minimo de 8 caracteres");
            }
            //verifico que la contraseña sea alfanumérica
            //!PwdU.Any(char.IsLetter): Verifica si no hay ninguna letra en la contraseña.
            //!PwdU.Any(char.IsDigit): Verifica si no hay ningún número en la contraseña.
            if (PwdU.Length == 0 || !PwdU.Any(char.IsLetter) || !PwdU.Any(char.IsDigit))
            {
                throw new Exception("La contraseña debe ser alfanumérica (debe tener almenos una letra y número).");
            }
        }

        //luego para validar que pueda hacer una compra o una oferta debo llamar a este metodo para saber si tiene saldo
        public bool TieneSaldo(double monto)
        {
          return  SaldoBilletera >= monto;
        }

        // Método para descontar el saldo después de una compra
        public void DescontarSaldo(double monto)
        {
            if (TieneSaldo(monto))
            {
                SaldoBilletera -= monto;
            }
            else
            {
                throw new Exception("Saldo insuficiente.");
            }
        }

        public override bool RealizarAccion(Subasta subasta)
        {
           if (!subasta.EstaAbierta())
            {
                throw new Exception("La subasta no esta abierta");

            }
           if(!TieneSaldo(subasta.MontoS))
            {
                return false;//no tiene saldo para participar
            }
           //aca descuenta el saldo despues de realizar oferta
            DescontarSaldo(subasta.MontoS);
                return true;
        }

        //public override string ToString()
        //{
        //    return $"Nombre del cliente: {NombreU} {ApellidoU}, email del cliente: {EmailU}" /*- Saldo: {SaldoBilletera:C}*/;
        //}

      

    }
}
