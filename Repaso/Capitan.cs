using System;

namespace Repaso
{
    public class Capitan : Tripulante
    {
        private string barco;
        private int liderazgo;

        public string Barco
        {
            get { return barco; }
            private set { barco = value; }
        }

        public Capitan(string nombre, string nombreBarco)
            : base(nombre, 8)
        {
            barco = nombreBarco;
            liderazgo = 70;
        }

        public override void Atacar(Tripulante enemigo)
        {
            int danio = 15 + (liderazgo / 10);
            Console.WriteLine($"¡{Nombre} dispara su pistola a {enemigo.Nombre} causando {danio} de daño!");
            enemigo.RecibirDanio(danio);
        }

        public override void RealizarTrabajo()
        {
            Console.WriteLine($"{Nombre} está dirigiendo el barco {Barco}");
            liderazgo += 5;
        }

        public void RepartirBotin()
        {
            Console.WriteLine($"{Nombre} reparte el botín entre la tripulación");
        }
    }
}