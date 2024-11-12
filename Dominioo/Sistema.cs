using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Sistema
    {


        #region InicializarListas
        private List<Usuario> _Usuarioslist = new List<Usuario>();
        private List<Articulo> _ArticulosList = new List<Articulo>();
        private List<Publicacion> _PublicacionesList = new List<Publicacion>();
        private List<Oferta> _OfertasList = new List<Oferta>();

        private static Sistema _instance;

        public Sistema()
        {
            PreCargaDatos();
        }
        #endregion

        #region devolucion de instancia y si no tengo una que la cree
        public static Sistema Instance()
        {
            if (_instance == null)
            {
                _instance = new Sistema();
            }
            return _instance;
        }
        #endregion

        //doy de alta todas mis lista y las devuelvo
        #region DevolverListas y AltaListas
        public List<Usuario> GetUsuarios()
        {
            return _Usuarioslist;
        }
        public void AltaUsuario(Usuario usuario)
        {
            try
            {
                //No va agregar a un Usuario que tenga EmailU igual a otro usuario
                if (!_Usuarioslist.Contains(usuario))
                {
                    usuario.Validar();
                    _Usuarioslist.Add(usuario);
                }
                else
                {
                    throw new Exception("El Email ingresado ya existe, ingrese otro!");

                }
            }
            catch (Exception)
            {
                throw;
            }
        }


        public List<Articulo> GetArticulos()
        {
            return _ArticulosList;
        }
        public void AltaArticulo(Articulo articulo)
        {
            try
            {


                articulo.Validar();
                _ArticulosList.Add(articulo);


            }
            catch (Exception)
            {
                throw;
            }
        }



        public List<Publicacion> GetPublicaciones()
        {
            return _PublicacionesList;
        }
        public void AltaPublicacion(Publicacion publicacion)
        {
            try
            {
                publicacion.Validar();
                _PublicacionesList.Add(publicacion);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public List<Oferta> GetOfertas()
        {
            return _OfertasList;
        }
        public void AltaOferta(Oferta oferta)
        {
            try
            {

                {
                    oferta.Validar();
                    _OfertasList.Add(oferta);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        public List<Subasta> GetSubastaOrdenadoPorFecha()
        {
            List<Subasta> listOrdenadoPorFecha = _PublicacionesList.OfType<Subasta>().ToList();
            listOrdenadoPorFecha.Sort();
            return listOrdenadoPorFecha;
        }



        private void PreCargaDatos()
        {

            #region Listado Clientes
            Cliente cliente1 = new Cliente(500.00, "Esteban", "Martinez", "esteban@email.com", "contrasenia1");
            Cliente cliente2 = new Cliente(600.30, "Lucia", "Gomez", "lucia@email.com", "contrasenia2");
            Cliente cliente3 = new Cliente(300.00, "Carlos", "Lopez", "carlos@email.com", "contrasenia3");
            Cliente cliente4 = new Cliente(1200.00, "Ana", "Fernandez", "ana@email.com", "contrasenia4");
            Cliente cliente5 = new Cliente(950.20, "Javier", "Perez", "javier@email.com", "contrasenia5");
            Cliente cliente6 = new Cliente(400.00, "Marta", "Sanchez", "marta@email.com", "contrasenia6");
            Cliente cliente7 = new Cliente(650.90, "Diego", "Hernandez", "diego@email.com", "contrasenia7");
            Cliente cliente8 = new Cliente(800.45, "Sofia", "Morales", "sofia@email.com", "contrasenia8");
            Cliente cliente9 = new Cliente(1000, "Felipe", "Castro", "felipe@email.com", "contrasenia9");
            Cliente cliente10 = new Cliente(800, "Valeria", "Reyes", "valeria@email.com", "contrasenia10");
            AltaUsuario(cliente1);
            AltaUsuario(cliente2);
            AltaUsuario(cliente3);
            AltaUsuario(cliente4);
            AltaUsuario(cliente5);
            AltaUsuario(cliente6);
            AltaUsuario(cliente7);
            AltaUsuario(cliente8);
            AltaUsuario(cliente9);
            AltaUsuario(cliente10);
            #endregion

            #region Listado Administradores
            Administrador admin1 = new Administrador("Juan", "fernandez", "hola@gmail.com", "contraseniaJ");
            Administrador admin2 = new Administrador("alex", "Lugo", "hola2@gmail.com", "contraseniaA");
            AltaUsuario(admin2);
            AltaUsuario(admin1);
            #endregion


            #region ListadoArticulos
            Articulo articulo1 = new Articulo("Balde", "Playa", 300);
            Articulo articulo2 = new Articulo("Sombrilla", "Playa", 150);
            Articulo articulo3 = new Articulo("Protector solar", "Playa", 80);
            Articulo articulo4 = new Articulo("Salvavidas", "Playa", 200);
            Articulo articulo5 = new Articulo("Toalla", "Playa", 50);
            Articulo articulo6 = new Articulo("Flotador", "Playa", 250);
            Articulo articulo7 = new Articulo("Gafas de sol", "Playa", 100);
            Articulo articulo8 = new Articulo("Manta de playa", "Playa", 120);
            Articulo articulo9 = new Articulo("Sombrero", "Playa", 90);
            Articulo articulo10 = new Articulo("Silla plegable", "Playa", 350);

            Articulo articulo11 = new Articulo("Mochila de senderismo", "Montaña", 250);
            Articulo articulo12 = new Articulo("Botiquín de emergencia", "Montaña", 60);
            Articulo articulo13 = new Articulo("Tienda de campaña", "Montaña", 400);
            Articulo articulo14 = new Articulo("Saco de dormir", "Montaña", 150);
            Articulo articulo15 = new Articulo("Linterna", "Montaña", 80);
            Articulo articulo16 = new Articulo("Estufa portátil", "Montaña", 200);
            Articulo articulo17 = new Articulo("Ropa térmica", "Montaña", 120);
            Articulo articulo18 = new Articulo("Cuerda de escalada", "Montaña", 100);
            Articulo articulo19 = new Articulo("Bastones de senderismo", "Montaña", 70);
            Articulo articulo20 = new Articulo("Mapa de senderos", "Montaña", 15);

            Articulo articulo21 = new Articulo("Altavoz Bluetooth", "Fiesta", 300);
            Articulo articulo22 = new Articulo("Decoraciones", "Fiesta", 50);
            Articulo articulo23 = new Articulo("Mesa de picnic", "Fiesta", 200);
            Articulo articulo24 = new Articulo("Sillas plegables", "Fiesta", 150);
            Articulo articulo25 = new Articulo("Luces LED", "Fiesta", 100);
            Articulo articulo26 = new Articulo("Vasos desechables", "Fiesta", 20);
            Articulo articulo27 = new Articulo("Platos de papel", "Fiesta", 25);
            Articulo articulo28 = new Articulo("Servilletas", "Fiesta", 15);
            Articulo articulo29 = new Articulo("Bolsas de basura", "Fiesta", 10);
            Articulo articulo30 = new Articulo("Juegos de mesa", "Fiesta", 120);

            Articulo articulo31 = new Articulo("Bicicleta de carrera", "Ciclismo", 1000);
            Articulo articulo32 = new Articulo("Malla", "Ciclismo", 60);
            Articulo articulo33 = new Articulo("Zapatilla de ciclismo", "Ciclismo", 150);
            Articulo articulo34 = new Articulo("Casco de seguridad", "Ciclismo", 90);
            Articulo articulo35 = new Articulo("Guantes de ciclismo", "Ciclismo", 30);
            Articulo articulo36 = new Articulo("Bidón de agua", "Ciclismo", 20);
            Articulo articulo37 = new Articulo("Gafas de ciclismo", "Ciclismo", 80);
            Articulo articulo38 = new Articulo("Luces para bicicleta", "Ciclismo", 40);
            Articulo articulo39 = new Articulo("Paracaídas para ciclismo", "Ciclismo", 150);
            Articulo articulo40 = new Articulo("Pantalones cortos de ciclismo", "Ciclismo", 70);

            Articulo articulo41 = new Articulo("GPS portátil", "Aventura", 250);
            Articulo articulo42 = new Articulo("Kit de supervivencia", "Aventura", 100);
            Articulo articulo43 = new Articulo("Linterna de mano", "Aventura", 50);
            Articulo articulo44 = new Articulo("Cuerda de escalada", "Aventura", 75);
            Articulo articulo45 = new Articulo("Brújula", "Aventura", 30);
            Articulo articulo46 = new Articulo("Mochila táctica", "Aventura", 150);
            Articulo articulo47 = new Articulo("Cuchillo de supervivencia", "Aventura", 60);
            Articulo articulo48 = new Articulo("Bolsas impermeables", "Aventura", 20);
            Articulo articulo49 = new Articulo("Batería portátil", "Aventura", 40);
            Articulo articulo50 = new Articulo("Botella de agua", "Aventura", 15);
            AltaArticulo(articulo1);
            AltaArticulo(articulo2);
            AltaArticulo(articulo3);
            AltaArticulo(articulo4);
            AltaArticulo(articulo5);
            AltaArticulo(articulo6);
            AltaArticulo(articulo7);
            AltaArticulo(articulo8);
            AltaArticulo(articulo9);
            AltaArticulo(articulo10);
            AltaArticulo(articulo11);
            AltaArticulo(articulo12);
            AltaArticulo(articulo13);
            AltaArticulo(articulo14);
            AltaArticulo(articulo15);
            AltaArticulo(articulo16);
            AltaArticulo(articulo17);
            AltaArticulo(articulo18);
            AltaArticulo(articulo19);
            AltaArticulo(articulo20);
            AltaArticulo(articulo21);
            AltaArticulo(articulo22);
            AltaArticulo(articulo23);
            AltaArticulo(articulo24);
            AltaArticulo(articulo25);
            AltaArticulo(articulo26);
            AltaArticulo(articulo27);
            AltaArticulo(articulo28);
            AltaArticulo(articulo29);
            AltaArticulo(articulo30);
            AltaArticulo(articulo31);
            AltaArticulo(articulo32);
            AltaArticulo(articulo33);
            AltaArticulo(articulo34);
            AltaArticulo(articulo35);
            AltaArticulo(articulo36);
            AltaArticulo(articulo37);
            AltaArticulo(articulo38);
            AltaArticulo(articulo39);
            AltaArticulo(articulo40);
            AltaArticulo(articulo41);
            AltaArticulo(articulo42);
            AltaArticulo(articulo43);
            AltaArticulo(articulo44);
            AltaArticulo(articulo45);
            AltaArticulo(articulo46);
            AltaArticulo(articulo47);
            AltaArticulo(articulo48);
            AltaArticulo(articulo49);
            AltaArticulo(articulo50);
            #endregion

            #region Venta y Subasta
            Venta venta1 = new Venta(true, "Verano en la playa", Estado.Cerrado, new DateTime(2024, 2, 9), cliente1, admin1, new DateTime(2025, 3, 9));
            Venta venta2 = new Venta(false, "Escapada a la montaña", Estado.Abierto, new DateTime(2024, 3, 15), cliente2, admin2, new DateTime(2025, 4, 15));
            Venta venta3 = new Venta(true, "Noche de Fiesta", Estado.Abierto, new DateTime(2024, 1, 5), cliente3, admin1, new DateTime(2025, 2, 5));
            Venta venta4 = new Venta(false, "Rodeo en bicicleta", Estado.Abierto, new DateTime(2024, 6, 20), cliente4, admin1, new DateTime(2025, 7, 20));
            Venta venta5 = new Venta(true, "Verano en la playa", Estado.Abierto, new DateTime(2024, 5, 10), cliente5, admin2, new DateTime(2025, 6, 10));
            Venta venta6 = new Venta(true, "Rodeo en bicicleta", Estado.Abierto, new DateTime(2024, 4, 12), cliente6, admin2, new DateTime(2025, 5, 12));
            Venta venta7 = new Venta(false, "Rodeo en bicicleta", Estado.Abierto, new DateTime(2024, 7, 18), cliente7, admin2, new DateTime(2025, 8, 18));
            Venta venta8 = new Venta(true, "Aventura en Australia", Estado.Abierto, new DateTime(2024, 8, 1), cliente8, admin2, new DateTime(2025, 9, 1));
            Venta venta9 = new Venta(false, "Rodeo en bicicleta", Estado.Abierto, new DateTime(2024, 9, 25), cliente9, admin1, new DateTime(2025, 10, 25));
            Venta venta10 = new Venta(true, "Escapada a la montaña", Estado.Abierto, new DateTime(2024, 12, 1), cliente10, admin2, new DateTime(2025, 1, 1));
            AltaPublicacion(venta1);
            AltaPublicacion(venta2);
            AltaPublicacion(venta3);
            AltaPublicacion(venta4);
            AltaPublicacion(venta5);
            AltaPublicacion(venta6);
            AltaPublicacion(venta7);
            AltaPublicacion(venta8);
            AltaPublicacion(venta9);
            AltaPublicacion(venta10);

            Subasta subasta1 = new Subasta("Verano en la playa", Estado.Abierto, new DateTime(2022, 2, 9), cliente1, admin1, new DateTime(2025, 3, 9));
            Subasta subasta2 = new Subasta("Escapada a la montaña", Estado.Abierto, new DateTime(2024, 3, 15), cliente2, admin2, new DateTime(2025, 4, 15));
            Subasta subasta3 = new Subasta("Noche de Fiesta", Estado.Abierto, new DateTime(2022, 1, 5), cliente3, admin1, new DateTime(2025, 2, 5));
            Subasta subasta4 = new Subasta("Rodeo en bicicleta", Estado.Abierto, new DateTime(2024, 6, 20), cliente4, admin1, new DateTime(2025, 7, 20));
            Subasta subasta5 = new Subasta("Verano en la playa", Estado.Abierto, new DateTime(2024, 5, 10), cliente5, admin2, new DateTime(2025, 6, 10));
            Subasta subasta6 = new Subasta("Rodeo en bicicleta", Estado.Abierto, new DateTime(2024, 4, 12), cliente6, admin2, new DateTime(2025, 5, 12));
            Subasta subasta7 = new Subasta("Rodeo en bicicleta", Estado.Abierto, new DateTime(2024, 7, 18), cliente7, admin2, new DateTime(2025, 8, 18));
            Subasta subasta8 = new Subasta("Aventura en Australia", Estado.Abierto, new DateTime(2024, 8, 1), cliente8, admin2, new DateTime(2025, 9, 1));
            Subasta subasta9 = new Subasta("Rodeo en bicicleta", Estado.Abierto, new DateTime(2024, 9, 25), cliente9, admin1, new DateTime(2025, 10, 25));
            Subasta subasta10 = new Subasta("Escapada a la montaña", Estado.Abierto, new DateTime(2024, 12, 1), cliente10, admin2, new DateTime(2025, 1, 1));
            AltaPublicacion(subasta1);
            AltaPublicacion(subasta2);
            AltaPublicacion(subasta3);
            AltaPublicacion(subasta4);
            AltaPublicacion(subasta5);
            AltaPublicacion(subasta6);
            AltaPublicacion(subasta7);
            AltaPublicacion(subasta8);
            AltaPublicacion(subasta9);
            AltaPublicacion(subasta10);
            #endregion

            #region Oferta
            Oferta oferta1 = new Oferta(100, new DateTime(2024, 3, 16), cliente1);
            Oferta oferta2 = new Oferta(150, new DateTime(2024, 6, 21), cliente2);
            Oferta oferta3 = new Oferta(300, new DateTime(2024, 6, 21), cliente5);
            Oferta oferta4 = new Oferta(700, new DateTime(2024, 6, 22), cliente6);
            Oferta oferta5 = new Oferta(750, new DateTime(2024, 6, 23), cliente8);
            Oferta oferta6 = new Oferta(120, new DateTime(2024, 4, 5), cliente3);
            Oferta oferta7 = new Oferta(250, new DateTime(2024, 5, 10), cliente4);
            Oferta oferta8 = new Oferta(450, new DateTime(2024, 7, 1), cliente7);
            Oferta oferta9 = new Oferta(900, new DateTime(2024, 7, 15), cliente9);
            Oferta oferta10 = new Oferta(1000, new DateTime(2024, 8, 3), cliente10);
            AltaOferta(oferta1);
            AltaOferta(oferta2);
            AltaOferta(oferta3);
            AltaOferta(oferta4);
            AltaOferta(oferta5);


            #endregion

            ////agrego la oferta a subasta:
            subasta1.AgregarOferta(oferta1);
            ////el de oferta3 le debe de ganar la subasta a el de oferta1 ya que dio una mejor oferta
            subasta1.AgregarOferta(oferta3);

            //este ofecio 1000 pero solo tenia 800,este cliente no va a tener saldo suficiente entonces la oferta va a ir para el de oferta9 el segundo mejor oferente.
            subasta6.AgregarOferta(oferta10);
            //este es el segundo mejor y tiene saldo suficiente, este ofrecio 900 y si tenia los 900
            subasta6.AgregarOferta(oferta9);

            subasta8.AgregarOferta(oferta7);
            subasta8.AgregarOferta(oferta5);

            //Este administrador es el encargado de cerrar la subasta 1
            //Aun no sirve :(
            subasta1.CerrarSubasta(admin1);
            subasta6.CerrarSubasta(admin2);


        }

        public List<Publicacion> MostrarVentas()
        {
            List<Publicacion> listaVentas = new List<Publicacion>();
            foreach (Publicacion p in _PublicacionesList)
            {
                if (p is Venta vent)
                {
                    listaVentas.Add(vent);
                }

            }
            return listaVentas;
        }
        public List<Publicacion> MostrarSubastas()
        {
            List<Publicacion> ListaSubastas = new List<Publicacion>();
            foreach (Publicacion p in _PublicacionesList)
            {
                if (p is Subasta sub)
                {
                    ListaSubastas.Add(sub);
                }

            }
            return ListaSubastas;
        }

        #region metodo para mostrar lista de solo clientes
        public List<Usuario> MostrarClientes()
        {
            List<Usuario> cliAux = new List<Usuario>();
            foreach (Usuario usr in _Usuarioslist)
            {

                if (usr is Cliente cli)
                {
                    cliAux.Add(cli);
                }

            }
            return cliAux;
        }
        #endregion


        #region Metodo para devolver un articulo segun su categoria
        public List<Articulo> GetArticuloPorCategoria(string categoria)
        {
            List<Articulo> articulosAux = new List<Articulo>();

            foreach (Articulo art in _ArticulosList)
            {
                if (art.CategoriaA.Equals(categoria))
                {
                    articulosAux.Add(art);
                }

            }
            return articulosAux;
        }
        //Utilizo EQUALS para comparar y saber si la categoria que ingreso esta en algun parametro de mis articulos
        #endregion

        //metodo para saber si mi publicacion esta entre una fecha y otra y si esta que esta me la devuelva
        #region Metodo para devolver una publicacion entre dos fechas
        public List<Publicacion> GetPublicacionesEntreDosFechas(DateTime Fecha1, DateTime Fecha2)
        {
            List<Publicacion> publiAux = new List<Publicacion>();
            foreach (Publicacion publi in _PublicacionesList)
            {
                if (publi.FechaPubli >= Fecha1 && publi.FechaPubli <= Fecha2)
                {
                    publiAux.Add(publi);
                }
            }
            return publiAux;
        }
        //aca muestro una publicacion, el usuario ingresa dos fechas una al inicio y otra al final y si en mi publicacion tengo subastas o ventas que se 
        //se les haya pasado una fecha por paramtero que este entre medio de esas dos entonces muestro esa publicacion.
        #endregion

        #region metodo para devolver un articulo segun los parametros que le pase el usuario
        public List<Articulo> GetAltaArticulo(string nombre, string categoria, string precio)
        {
            List<Articulo> articuloAuxAlta = new List<Articulo>();
            if (double.TryParse(precio, out double precioDouble))//debo pasar mi string de precio a un double con TryParse
            {

                foreach (Articulo art in _ArticulosList)
                {
                    if (art.NombreA.Equals(nombre) && art.CategoriaA.Equals(categoria) && art.PrecioVentaA.Equals(precioDouble))
                    {
                        articuloAuxAlta.Add(art);
                    }
                }
            }
            return articuloAuxAlta;
        }
        #endregion


        //metodo para obtener ventas por id
        public Venta GetVentas(int id)
        {
            foreach (Venta v in _PublicacionesList)
            {
                if (v.Id == id)
                {
                    return v;
                }

            }
            return null;
        }


        //metodo para devolver cliente por el id
        public Cliente GetClientes(int id)
        {
            foreach (Usuario usuario in _Usuarioslist)
            {
                // Verificamos si el objeto es realmente un Cliente antes de hacer el cast
                if (usuario is Cliente cliente)
                {
                    if (cliente.Id == id)
                    {
                        return cliente;  // Retorna el cliente encontrado
                    }
                }
                else
                {
                    // Si el objeto no es un Cliente, puedes decidir si lanzar una excepción o manejar el caso.
                    // Esto depende de cómo quieras manejar a los Administradores en este contexto.
                    Console.WriteLine($"El usuario con id {id} no es un cliente.");
                }
            }

            // Si no se encuentra el cliente, retornar null o lanzar una excepción
            return null;

        }


        //metodo para actualizar mis cambios de los clientes en edit
        public void ActualizarCliente(Cliente cli)
        {
            foreach (Usuario u in _Usuarioslist)
            {
                if (u is Cliente cliente)
                {
                    if (cliente.Id == cli.Id)
                    {
                        cliente.NombreU = cli.NombreU;
                        cliente.ApellidoU = cli.ApellidoU;
                        cliente.EmailU = cli.EmailU;
                        cliente.SaldoBilletera = cli.SaldoBilletera;
                    }
                }
            }
        }
    }
}



