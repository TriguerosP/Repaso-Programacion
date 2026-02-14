using System;
using System.Collections.Generic;

namespace Repaso
{
    public class BarcoPirata
    {
        public string Nombre { get; private set; }
        public Capitan Capitan { get; private set; }
        public List<Tripulante> Tripulacion { get; private set; }

        public BarcoPirata(string nombre, Capitan capitan)
        {
            Nombre = nombre;
            Capitan = capitan;
            Tripulacion = new List<Tripulante>();
        }

        public void AgregarTripulante(Tripulante tripulante)
        {
            Tripulacion.Add(tripulante);
            Console.WriteLine($"✓ {tripulante.Nombre} se unió al {Nombre}");
        }

        public void MostrarTripulacion()
        {
            Console.WriteLine($"\n=== TRIPULACIÓN DEL {Nombre.ToUpper()} ===");
            Console.WriteLine($"Capitán: {Capitan.Nombre}");
            Console.WriteLine($"Tripulantes: {Tripulacion.Count}");

            foreach (var t in Tripulacion)
            {
                Console.WriteLine($"  • {t.Nombre} ({t.GetType().Name})");
            }
        }
    }
}
