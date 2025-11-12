using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_de_Vehiculos
{
    internal class Moto : Vehiculo
    {
        protected int cilindrada;

        public Moto() { }

        public Moto(int id, string marca, string modelo, int anio, int cilindrada)
            : base(id, marca, modelo, anio)
        {
            this.cilindrada = cilindrada;
        }

        // Getter y Setter
        public int Cilindrada
        {
            get => cilindrada;
            set => cilindrada = value;
        }

        public override void mostrar()
        {
            base.mostrar();
            Console.WriteLine("cilindrada: " + cilindrada);
        }
    }
}

