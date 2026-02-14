using System;

namespace Repaso
{
    public class Espadachin : Tripulante
    {
        private int destreza;

        public Espadachin(string nombre)
            : base(nombre, 6)
        {
            destreza = 60;
        }

        public override void Atacar(Tripulante enemigo)
        {
            int danio = 10 + (destreza / 10);
            Console.WriteLine($"¡{Nombre} ataca con su espada a {enemigo.Nombre} causando {danio} de daño!");
            enemigo.RecibirDanio(danio);
            destreza += 2;
        }

        public override void RealizarTrabajo()
        {
            Console.WriteLine($"{Nombre} está afilando su espada");
            destreza += 5;
        }

        public void TecnicaEspecial(Tripulante enemigo)
        {
            if (destreza >= 80)
            {
                int danio = 30;
                Console.WriteLine($"¡{Nombre} usa REMOLINO DE ESPADAS contra {enemigo.Nombre} causando {danio} de daño!");
                enemigo.RecibirDanio(danio);
                destreza -= 15;
            }
            else
            {
                Console.WriteLine($"{Nombre} necesita más destreza. Actual: {destreza}/80");
            }
        }
    }
}
