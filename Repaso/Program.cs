using System;

namespace Repaso
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE PIRATAS ===\n");

            Capitan barbanegra = new Capitan("Barbanegra", "Venganza Negra");
            Espadachin jack = new Espadachin("Jack Sparrow");
            Artillero gibbs = new Artillero("Gibbs");

            BarcoPirata venganza = new BarcoPirata("Venganza Negra", barbanegra);
            venganza.AgregarTripulante(jack);
            venganza.AgregarTripulante(gibbs);

            venganza.MostrarTripulacion();

            Espadachin enemigo = new Espadachin("Capitán Salazar");

            Console.WriteLine("\n=== COMBATE ===");
            barbanegra.Atacar(enemigo);
            jack.Atacar(enemigo);
            gibbs.Atacar(enemigo);

            Console.WriteLine("\n=== HABILIDADES ESPECIALES ===");
            gibbs.Recargar();
            gibbs.Atacar(enemigo);
            jack.TecnicaEspecial(enemigo);

            Console.WriteLine("\n=== TRABAJOS DIARIOS ===");
            barbanegra.RealizarTrabajo();
            jack.RealizarTrabajo();
            gibbs.RealizarTrabajo();

            Console.WriteLine("\n✓ ¡Programa ejecutado correctamente!");
            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}