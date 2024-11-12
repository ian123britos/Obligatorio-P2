using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class PublicacionController : Controller
    {

        Sistema sis = Sistema.Instance();
     

        public IActionResult Index()
        {
            return View();
        }


        //ver todas las publicaciones
        public IActionResult Publicacion()
        {
            //voy a devolver publicaciones de mi sistema osea al GetPublicaciones pero en subasta y oferta
            List<Publicacion> publicacionesVentas = sis.MostrarVentas();
            ViewBag.TodasLasPublicacionesVentas = publicacionesVentas;
            
            List<Publicacion> publicacionesSubastas = sis.MostrarSubastas();
            ViewBag.TodasLasPublicacionesSubastas = publicacionesSubastas;

            //seteo en un ViewBag para enviar la informacion a la View();

            return View();
        }


        public IActionResult CompraFinalizada(int id)
        {
            //voy a buscar la venta
            Venta VentaComprada = sis.GetVentas(id);

            return View(VentaComprada);
        }
        [HttpPost]
        public IActionResult CompraFinalizada(Cliente cliente)
        {

            return RedirectToAction("Publicacion");

        }
    }
}
