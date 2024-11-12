using Dominio;
using System.IO.Pipes;
using System.Timers;

namespace IU
{
    public class Program
    {
        static void Main(string[] args)
        {

            Sistema sis = Sistema.Instance();

            //subasta ordenada por fecha , lo pide el segundo obligatorio
            List<Subasta> subastas = sis.GetSubastaOrdenadoPorFecha();
            if (subastas.Count > 0)
            {
                foreach (Subasta s in subastas)
                {

                    try
                    {
                        // Intentar obtener la mejor oferta y manejar el caso de no tener ninguna
                        Oferta mejorOferta = null;
                        mejorOferta = s.ObtenerOfertaMasAlta();
                        if (mejorOferta != null)
                        {
                            Console.WriteLine($"{s.NombreP} - {s.Estado} - Mejor Oferta: {mejorOferta.Monto} - {s.FechaPubli}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                } 
            }
            else
            {
                Console.WriteLine("No existen ofertas en la precarga");
            }

        

            //--------------------------------- Menu de opciones ---------------------------------------------//
            do
            {
                Console.WriteLine("Seleccione una de las opciones");
                Console.WriteLine("1- Ver todos los clientes");
                Console.WriteLine("2- Ver articulos por categoria");
                Console.WriteLine("3- Ver publicaciones por fechas ingresadas");
                Console.WriteLine("4- Alta de articulo");
                Console.WriteLine("5- Ingreso de articulo");
                Console.WriteLine("6- Salir");
                Console.WriteLine("Opcion: ");

                string opcion = Console.ReadLine();
                switch (opcion)
                {
                    case "1":
                        MostrarClientes(sis);
                        break;
                    case "2":
                        MostrarArticulosPorCategoria(sis);
                        break;
                    case "3":
                        MostrarPublicacionesPorFechas(sis);
                        break;
                    case "4":
                        MostrarAltaArticulosPorIngreso(sis);
                        break;
                    case "5":
                        IngresoDeArticulo(sis);
                        break;
                    case "6":
                        Console.WriteLine("Saliendo del sistema");
                        return;
                    default:
                        Console.WriteLine("Opcion no valida, intentalo de nuevo");
                        break;
                }
                Console.WriteLine();
            }
            while (true);
        }

        //-----------------------------------------------------------------------------------------------------------//

        //---------------------------------- Muestra mi precarga de clientes -----------------------------//
        private static void MostrarClientes(Sistema sis)
        {
            try
            {
                Console.WriteLine("PreCarga de clientes");

                List<Usuario> cliAuxiliar = sis.MostrarClientes();
                if (cliAuxiliar.Count > 0)
                {
                    foreach (Usuario usr in cliAuxiliar)
                    {
                        Console.WriteLine(usr);
                    }
                }
                else
                {
                    Console.WriteLine("No existen clientes en la PreCarga ");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        //--------------------------------------------------------------------------------------------------//


        //-------------------------------- Ingreso de nombre de categoria y devolver lista ----------------------------------//
        private static void MostrarArticulosPorCategoria(Sistema sis)
        {
            try
            {
                // aca Solicita el ingreso de un nombre de categoría
                Console.WriteLine("Ingrese una categoría:");
                string nombreCategoria = Console.ReadLine();

                List<Articulo> articuloCategorias = sis.GetArticuloPorCategoria(nombreCategoria);

                if (articuloCategorias.Count > 0)
                {
                    Console.WriteLine($"Articulos de la categoria {nombreCategoria}");
                    foreach (Articulo art in articuloCategorias)
                    {
                        Console.WriteLine($"Nombre: {art.NombreA}, Categoría: {art.CategoriaA}, Precio: {art.PrecioVentaA}");
                    }
                }
                else
                {
                    Console.WriteLine($"No se encontraron articulos en la categoria {nombreCategoria} :( ");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        //---------------------------------------------------------------------------------------------------------------------------//


        //-------------------------------- Ingreso de fechas para devolver lista de publicacion entre ellas ----------------------------------//

        private static void MostrarPublicacionesPorFechas(Sistema sis)
        {
            try
            {
                //aca voy a solicitar la primer fecha
                Console.WriteLine("Ingrese la primer fecha asi: Anio/mes/dia");
                string primeraFecha = Console.ReadLine();

                Console.WriteLine("Ingrese la segunda fecha asi: Anio/mes/dia");
                string segundaFecha = Console.ReadLine();

                if (DateTime.TryParse(primeraFecha, out DateTime fechaInicio) && DateTime.TryParse(segundaFecha, out DateTime fechaFinal))
                {                                          //segundaFecha,fechaFinal son cadenas que representan las fechas que se deben ingresar
                                                           //TryParse convierte mi fechaIngresada(primeraFecha,segundaFecha) en un DateTime y lo guarda en la variable creada(primeraFecha,fechaFinal)
                                                           //si ambas condiciones de conversion son exitosas devolvera true y estas nuevas variables podran manipularse
                    if (fechaInicio <= fechaFinal) //si se cumple que mi fecha de inicio es anterior a fecha final entonces sigo
                    {
                        List<Publicacion> pAuxiliarFechas = sis.GetPublicacionesEntreDosFechas(fechaInicio, fechaFinal);
                        if (pAuxiliarFechas.Count > 0)
                        {
                            foreach (Publicacion p in pAuxiliarFechas)
                            {
                                Console.WriteLine($"ID: {p.Id}, Nombre: {p.NombreP}, Estado: {p.Estado}, Fecha: {p.FechaPubli}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No se encontraron publicaciones en el rango de fechas ingresadas.");
                        }

                    }
                    else
                    {
                        Console.WriteLine("La primer fecha ingresada debe ser anterior a la segunda fecha ingresada.");
                    }
                }
                else
                {
                    Console.WriteLine("Las fechas ingresadas no son válidas.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        //--------------------------------------------------------------------------------------------------------------------------------//


        //------------------------------------------------------ Alta de articulo ----------------------------------------------------------//
        public static void MostrarAltaArticulosPorIngreso(Sistema sis)
        {
            Console.WriteLine("Ingresa todos los datos para dar de alta un Articulo");

            Console.WriteLine("Ingrese el nombre del articulo");
            string articuloNombre = Console.ReadLine();

            Console.WriteLine("Ingrese la categoria del articulo");
            string categoriaNombre = Console.ReadLine();

            Console.WriteLine("Ingrese el precio del articulo");
            string articuloPrecio = Console.ReadLine();
            try
            {
                List<Articulo> articuloAlta = sis.GetAltaArticulo(articuloNombre, categoriaNombre, articuloPrecio);

                if (articuloAlta.Count > 0)
                {
                    Console.WriteLine($"El articulo con dato {articuloNombre} , {categoriaNombre}, {articuloPrecio} fue cargado exitosamente:");
                    foreach (Articulo art in articuloAlta)
                    {
                        Console.WriteLine($"Nombre: {art.NombreA}, Categoría: {art.CategoriaA}, Precio: {art.PrecioVentaA}");
                    }
                }
                else
                {
                    Console.WriteLine("No existe un articulo con esos datos");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
        //--------------------------------------------------------------------------------------------------------------------------------//

        //___________________________Dar de alta un articulo con los datos que el usuario ingrese______________________________________//
        //aqui el usuario crea un metodo y lo agrega a la lista luego en el punto dos yo pongo la categoria de ese metodo creado y me aparece en la lista de esa categoria//
        private static void IngresoDeArticulo(Sistema sis)
        {
            Console.WriteLine("Ingrese el nombre del articulo");
            string NombreArticulo = Console.ReadLine();

            Console.WriteLine("Ingrese la categoria del articulo");
            string CategoriaArticulo = Console.ReadLine();

            Console.WriteLine("Ingrese el precio de la categoria");
            string PrecioArticulo = Console.ReadLine();
            try
            {
                if (double.TryParse(PrecioArticulo, out double precioArt))
                {
                    Articulo ArticuloIngresado = new Articulo(NombreArticulo, CategoriaArticulo, precioArt);
                    sis.AltaArticulo(ArticuloIngresado);
                    Console.WriteLine("Articulo creado correctamente");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
        ////----------------------------------------------------------------------------------------------------------------------------------//


    }
}





        

    
    
