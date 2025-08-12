using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase_Videojuego
{
    public class Arquero : Personaje
    {
        private static Random random = new Random();

        public Arquero(string nombre, int nivel) : base(nombre, nivel)
        {

            Vida = 120 + nivel * 12;
            Ataque = 25;
            Defensa = 10;
        }

        public override int Atacar()
        {
            if (random.Next(1, 101) <= 25)
            {
                Console.WriteLine($"{Nombre} golpe critico");
                return Ataque * 2;
            }
            return Ataque;
        }

        public override int RecibirAtaque(int vida)
        {
            int danoRecibido = vida - Defensa;
            if (danoRecibido < 0) danoRecibido = 0;
            Vida -= danoRecibido;
            if (Vida < 0) Vida = 0;
            return danoRecibido;
        }
    }
}