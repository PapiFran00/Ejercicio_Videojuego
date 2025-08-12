using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase_Videojuego
{
    public abstract class Personaje
    {
        public string Nombre { get; set; }

        public int  Nivel { get; set; }

        public int Victorias { get; set; }
        public int Derrotas { get; set; }

        public int Jugados { get; set; }

        public int danoRecibido { get; set; }

        public int danoCausado { get; set; }

        public int  Vida { get; set; }
        public int  Ataque { get; set; }

        public int  Defensa { get; set; }

        public Personaje(string nombre, int nivel)
        { 
            Nombre = nombre;
            Nivel = nivel;
        }

        public abstract int Atacar();
        public abstract int RecibirAtaque (int vida);

        public override string ToString()
        {
            return $"{Nombre} - Clase: {GetType().Name} - Partidas Jugadas: {Jugados} - Victorias: {Victorias} - Derrotas: {Derrotas} - Daño Causado: {danoCausado} - Daño Recibido: {danoRecibido}";
        }

    }
}
