using System;

namespace Repaso
{
    public class Artillero : Tripulante
    {
        private int punteria;
        private int balas;

        public Artillero(string nombre)
            : base(nombre, 5)
        {
            punteria = 55;
            balas = 20;
        }

        public override void Atacar(Tripulante enemigo)
        {
            if (balas > 0)
            {
                int danio = 20 + (punteria / 10);
                Console.WriteLine($"¡{Nombre} dispara el cañón a {enemigo.Nombre} causando {danio} de daño!");
                enemigo.RecibirDanio(danio);
                balas--;
                Console.WriteLine($"Balas restantes: {balas}");
            }
            else
            {
                Console.WriteLine($"{Nombre} no tiene balas. ¡Recarga!");
            }
        }

        public override void RealizarTrabajo()
        {
            Console.WriteLine($"{Nombre} está limpiando los cañones");
            punteria += 3;
        }

        public void Recargar()
        {
            balas = 20;
            Console.WriteLine($"{Nombre} recargó todos los cañones");
        }
    }
}