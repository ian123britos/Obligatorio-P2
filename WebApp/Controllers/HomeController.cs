using Dominio;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;


namespace WebApp.Controllers
{
    public class HomeController : Controller
    {


        Sistema sis = Sistema.Instance();

        public HomeController()
        {
          

        }


        //metodo en controlller para mostrar lista de clientes llamando a un metodo de sistema y luego creando la vista en privacy.cshmtl
        public IActionResult Privacy()
        {
            //CREO QUE ASI VOY A TENER QUE HACER EL LOGIN JUSTO AQUIIIIIIIII
            List<Usuario> listClientes = sis.MostrarClientes();

            ViewBag.TodosLosClientesInclusoRecienRegistrados = listClientes;
            return View();
        }

        #region si quiero mostrar en una tabla debo ir por get osea por el primer index y luego debo ir por post osea por el segundo Ia index 
        //siempre que necesite un registro voy a hacer dos metodos IActionResult
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(Cliente cli)//debo llamar como parametro al cliente no al usuario jaja
         {
            try
            {
                //doy de alta al cliente que ingrese
                sis.AltaUsuario(cli);//ahora me va a cumplir las exeption o no
                ViewBag.msj = "Cliente registrado correctamente"; // luego este lo llevo a la view de index.cs para mostrar el mensaje si se creo correctamente
                return RedirectToAction("Privacy");//el cliente recien registrado se mostrara en la tabla que esta creada en rpivacy
            }
            catch (Exception ex)
            {
                //si no se cumple alguna exeption le paso el mensaje de error que no cumplio: alguna exception va a picar
               ViewBag.msj = ex.Message;
              
            }
                  return View();
        }
        //necesito ese doble index pasando parametros para que se sepa que se registra un cliente por [httpPost]
        #endregion

        public IActionResult edit(int id)
        {
            Cliente ModificarCliente = sis.GetClientes(id);
            return View(ModificarCliente);
    

        }
        [HttpPost]
        public IActionResult edit(Cliente cliente)
        {
            //este metodo va aparecer cuando yo de click en editar asique aqui necesito llamar un metodo de actualizarCliente
            sis.ActualizarCliente(cliente);

            return RedirectToAction("Privacy"); //luego de que se modifico y click en editar lo mando a la vista de las listas de clientes para verificar si se edito

        }
 

    }
}
