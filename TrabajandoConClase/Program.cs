namespace ClasesPrograma
{
    class Cliente
    {
        public string nombre { get; }
        public string direccion { get; }
        public string telefono { get; }
        public string DatosReferenciaDireccion { get; }

        public Cliente(string nombre, string direccion, string telefono, string referencia)
        {
            this.nombre = nombre;
            this.direccion = direccion;
            this.telefono = telefono;
            this.DatosReferenciaDireccion = referencia;
        }
    }
    class Pedido
    {
        public int numero { get; }
        public string observacion { get; }

        public string estado { get; private set; }
        public Cliente cliente { get; }



        public Pedido(int numero, string obs)
        {
            this.numero = numero;
            this.observacion = obs;
            this.estado = "Pendiente";

        }

        public void CambiarEstado(string nuevoEstado)
        {


            if (nuevoEstado == "Pendiente" || nuevoEstado == "Realizado" || nuevoEstado == "Cancelado")
            {
                this.estado = nuevoEstado;
            }


        }

        public string VerDireccionCliente()
        {
            return cliente.direccion;
        }

        public Cliente VerDatosCliente()
        {
            return cliente;
        }




    }

    class Cadete
    {
        public int id { get; private set; }
        public string nombre { get; }
        public string direccion { get; }
        public string telefono { get; }
        public List<Pedido> listaDePedidos { get; } = new List<Pedido>();
        public double precioPorPedido { get; }

        public Cadete(int id, string nombre, string direccion, string tel)
        {
            this.id = id;
            this.nombre = nombre;
            this.direccion = direccion;
            this.telefono = tel;
            precioPorPedido = 1000;
        }

        public int ContarPedidos()
        {
            int cantPedidos = 0;

            foreach (var pedido in listaDePedidos)
            {

                cantPedidos++;

            }

            return cantPedidos;
        }

        public double JornalAcobrar()
        {
            int cantidadPedidosRealizados = 0;
            foreach (var pedidos in listaDePedidos)
            {
                if (pedidos.estado == "Realizado")
                {
                    cantidadPedidosRealizados++;
                }
            }

            double total;
            total = cantidadPedidosRealizados * precioPorPedido;
            return total;

        }
    }





    class Cadeteria
    {
        public string nombre { get; }
        public double telefono { get; }

        public List<Cadete> ListadoCadetes { get; } = new List<Cadete>();
        public Cadeteria(string P_nombre, double P_telefono)
        {
            this.nombre = P_nombre;
            this.telefono = P_telefono;
        }

    }
}

