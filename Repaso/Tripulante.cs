using System;

namespace Repaso
{
    public abstract class Tripulante
    {
        private string nombre;
        private int salud;
        private int nivelPelea;

        public string Nombre
        {
            get { return nombre; }
            protected set { nombre = value; }
        }

        public int Salud
        {
            get { return salud; }
            protected set { salud = Math.Max(0, Math.Min(100, value)); }
        }

        public Tripulante(string nombre, int nivelPelea)
        {
            this.nombre = nombre;
            this.nivelPelea = nivelPelea;
            this.salud = 100;
        }

        public abstract void Atacar(Tripulante enemigo);
        public abstract void RealizarTrabajo();

        public virtual void RecibirDanio(int danio)
        {
            Salud -= danio;
            Console.WriteLine($"{Nombre} recibe {danio} de daño. Salud: {Salud}");
        }

        public virtual void MostrarInfo()
        {
            Console.WriteLine($"Nombre: {Nombre}, Salud: {Salud}");
        }
    }
}