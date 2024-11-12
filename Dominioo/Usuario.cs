using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public abstract class Usuario : IValidable
    {
        public int Id {  get; set; }
        public static int UltimoId { get; set; } = 1;
        public string NombreU {  get; set; }
        public string ApellidoU {  get; set; }
        public string EmailU { get; set; }
        public string PwdU { get; set; }

        public Usuario()
        {
            Id = UltimoId++;
        }

        public Usuario(string nombreU, string apellidoU, string emailU, string pwdU)
        {
            Id = UltimoId++;

            NombreU = nombreU;
            ApellidoU = apellidoU;
            EmailU = emailU;
            PwdU = pwdU;
        }

        public virtual void Validar()
        {
            ValidarNombreU();
            ValidarApellidoU();
            ValidarEmailU();
            ValidarPwdU();
        }


        #region Validacion Usuarios
        private void ValidarNombreU()
        {
            if(string.IsNullOrEmpty(NombreU))
            {
                throw new Exception("El nombre del usuario no puede ser vacio");
            }
        }

        private void ValidarApellidoU()
        {
            if (string.IsNullOrEmpty(ApellidoU))
            {
                throw new Exception("El apellido del usuario no puede ser vacio");
            }
        }

        private void ValidarEmailU()
        {

            if (string.IsNullOrEmpty(EmailU))
            {
                throw new Exception("El Email del usuario no puede ser vacio");
            }
        }

        public virtual void ValidarPwdU()
        {
            if (string.IsNullOrEmpty(PwdU))
            {
                throw new Exception("La contrasenia no puede ser vacia");
                
            }
        }
        #endregion

        //cuando un usuario se registre en la app no podra tener igual estos objetos a otro usuario ya registrado
        #region usuario no puede ser igual a otro usuario
        public override bool Equals(object? obj)
        {
            return obj is Usuario usuario &&
                   EmailU == usuario.EmailU;
            //No va agregar a un Usuario que tenga EmailU igual a otro usuario ya agregado

        }
        #endregion

        public abstract bool RealizarAccion(Subasta subasta);
   
    }
}

