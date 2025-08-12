using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Clase_Videojuego
{
    public class Combate
    {     

        public string P1 { get; set; }
        public string P2 { get; set; }
        public string Resultado { get; set; }
        public int Turno { get; set; }

        public Combate(string p1, string p2)
        {
            P1 = p1;
            P2 = p2;
        }

        public Combate()
        {
        }

        public void IniciarCombate(Personaje p1, Personaje p2)
        {
            Turno = 1;



            while (p1.Vida > 0 && p2.Vida > 0)
            {
               
                Console.WriteLine($"\nTurno {Turno}:");
                Console.WriteLine($"{p1.Nombre} ataca a {p2.Nombre}");
                p2.RecibirAtaque(p1.Atacar());
                p1.danoCausado += p1.Atacar();
                p2.danoRecibido += p1.Atacar();
                if (p2.Vida <= 0)
                {
                    Resultado = $"\n{p1.Nombre} ha ganado el combate.";
                    p1.Victorias++;
                    p2.Derrotas++;
                    break;
                }
                Console.WriteLine($"{p2.Nombre} ataca a {p1.Nombre}");
                p1.RecibirAtaque(p2.Atacar());
                p2.danoCausado += p2.Atacar();
                p1.danoRecibido += p2.Atacar();
                if (p1.Vida <= 0)
                {
                    Resultado = $"\n{p2.Nombre} ha ganado el combate.";
                    break;
                    p2.Victorias++;
                    p1.Derrotas++;
                }
                Turno++;
                Console.WriteLine("Toque una tecla para el siguiente turno...");
                Console.ReadKey();
            }
            Console.WriteLine(Resultado);
            p1.Jugados++;
            p2.Jugados++;

        }
    

        public override string ToString()
        {
            return $"Combate entre {P1} y {P2} duro {Turno} turnos y gano: {Resultado}";
        }
    }
}