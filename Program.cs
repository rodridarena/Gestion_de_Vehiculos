namespace Gestion_de_Vehiculos

{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Vehiculo> listaVehiculos = new List<Vehiculo>();

            // lista vehículos
            listaVehiculos.Add(new Auto(1, "peugeot", "208", 2019, 5));
            listaVehiculos.Add(new Moto(2, "zanella", "rx150", 2021, 150));
            listaVehiculos.Add(new Camion(3, "iveco", "tector", 2015, 8000));

            Console.WriteLine("vehiculos registrados:");
            foreach (Vehiculo v in listaVehiculos)
            {
                v.mostrar();
                Console.WriteLine();
            }

            // Se agrega nuevo vehículo
            AgregarVehiculo(new Auto(4, "Fiat", "Palio", 2015, 5));

            Console.WriteLine("vehiculos registrados despues de agregar:");
            foreach (Vehiculo v in listaVehiculos)
            {
                v.mostrar();
                Console.WriteLine();
            }

            // Se modifica 1 vehículo x ID
            ModificarVehiculo(1, "chevrolet", "meriva", 2012);

            Console.WriteLine("vehiculos registrados despues de modificar:");
            foreach (Vehiculo v in listaVehiculos)
            {
                v.mostrar();
                Console.WriteLine();
            }

            // Se elimina 1 vehículo x ID
            EliminarVehiculo(4);

            Console.WriteLine("vehiculos registrados despues de eliminar:");
            foreach (Vehiculo v in listaVehiculos)
            {
                v.mostrar();
                Console.WriteLine();
            }

            void AgregarVehiculo(Vehiculo vehiculo)
            {
                listaVehiculos.Add(vehiculo);
            }

            void ModificarVehiculo(int id, string marca, string modelo, int anio)
            {
                foreach (Vehiculo v in listaVehiculos)
                {
                    if (v.Id == id) 
                    {
                        v.Marca = marca;  
                        v.Modelo = modelo;
                        v.Anio = anio;
                    }
                }
            }

            void EliminarVehiculo(int id)
            {
                Vehiculo vehiculoAEliminar = null;

                foreach (Vehiculo v in listaVehiculos)
                {
                    if (v.Id == id) 
                    {
                        vehiculoAEliminar = v;
                    }
                }

                if (vehiculoAEliminar != null) listaVehiculos.Remove(vehiculoAEliminar);
            }
        }
    }
}
