using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase_Videojuego
{
    public class Guerrero : Personaje
    {

        public Guerrero(string nombre, int nivel) : base(nombre, nivel)
        {
            Vida = 150 + nivel * 15;
            Ataque = 30;
            Defensa = 15;
        }

        public override int Atacar()
        {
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