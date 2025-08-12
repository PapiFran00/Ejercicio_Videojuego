using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clase_Videojuego;

namespace Ejercicio_Videojuego
{
    internal class Program
    {

        static List<Personaje> personajes = new List<Personaje>();
        static List<Guerrero> guerreros = new List<Guerrero>();
        static List<Arquero> arqueros = new List<Arquero>();
        static List<Mago> magos = new List<Mago>();
        static List<Combate> combates = new List<Combate>();
        static void Main(string[] args)
        {

            int opcion;

            while (true)
            {
                Console.Clear();

                Console.WriteLine("Videojuego\n");
                Console.WriteLine("1- Registrar personajes (Guerrero, Mago, Arquero).");
                Console.WriteLine("2- Ver lista de personajes creados.");
                Console.WriteLine("3- Iniciar un combate entre dos personajes.");
                Console.WriteLine("4- Ver historial de combates.");
                Console.WriteLine("5- Ver estadísticas globales de cada personaje");
                Console.WriteLine("6- Salir.");

                int.TryParse(Console.ReadLine(), out opcion);

                switch (opcion)
                {
                    case 1:
                        RegistrarPersonaje();
                        break;

                    case 2:

                        if (personajes.Count == 0)
                        {
                            Console.WriteLine("No hay personajes registrados.");
                        }
                        else
                        {
                            Console.WriteLine("Lista de personajes:");
                            foreach (var personaje in personajes)
                            {
                                Console.WriteLine($"{personaje.Nombre} - {personaje.GetType().Name} - Nivel: {personaje.Nivel} - Vida: {personaje.Vida} - Ataque: {personaje.Ataque} - Defensa: {personaje.Defensa}");
                            }
                        }
                        Console.WriteLine("\nPresione una tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case 3:
                        Pelear();
                        Console.WriteLine("\nPresione una tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case 4:
                           if (combates.Count == 0)
                           {
                              Console.WriteLine("No hay combates registrados.");
                              Console.WriteLine("Presione una tecla para continuar...");
                              Console.ReadKey();
                           }
                           else
                           {
                               foreach (var combate in combates)
                               {
                                   Console.WriteLine(combate.ToString());
                               }
                           }
                            break;

                    case 5:
                        foreach (var personaje in personajes)
                        {
                            Console.WriteLine(personaje.ToString());
                        }
                        Console.WriteLine("Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case 6:
                        Console.WriteLine("Saliendo...");
                        Console.ReadKey();
                        return;

                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;




                }
            }
        }


        static void RegistrarPersonaje()
        {
            Console.Clear();
            Console.WriteLine("\nRegistrar Personaje\n");
            Console.WriteLine("Seleccione la clase del personaje:");
            Console.WriteLine("1- Guerrero");
            Console.WriteLine("2- Mago");
            Console.WriteLine("3- Arquero");

            int.TryParse(Console.ReadLine(), out int opcionclase);

            Console.WriteLine("Ingrese el nombre del personaje:");
            string nombre = Console.ReadLine();

            Console.WriteLine("\nIngrese su nivel:");
            int nivel = int.Parse(Console.ReadLine());

            Personaje nuevoPersonaje = null;

            switch (opcionclase)
            {
                case 1:
                    nuevoPersonaje = new Guerrero(nombre, nivel);
                    guerreros.Add((Guerrero)nuevoPersonaje);
                    break;


                case 2:
                    nuevoPersonaje = new Mago(nombre, nivel);
                    magos.Add((Mago)nuevoPersonaje);
                    break;
                case 3:
                    nuevoPersonaje = new Arquero(nombre, nivel);
                    arqueros.Add((Arquero)nuevoPersonaje);
                    break;
                default:
                    Console.WriteLine("Clase no válida.");
                    return;
            }


            personajes.Add(nuevoPersonaje);
            Console.WriteLine($"Personaje creado: {nuevoPersonaje.Nombre} ({nuevoPersonaje.GetType().Name})  (Nivel: {nuevoPersonaje.Nivel})");
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();

        }

        static void Pelear()
        {

            if (personajes.Count < 2)
            {
                Console.WriteLine("No hay suficientes personajes para iniciar un combate.");
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
                return;
            }

            else
            {
                Console.WriteLine("Seleccione los personajes para el combate:");

                for (int i = 0; i < personajes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}- {personajes[i].Nombre} ({personajes[i].GetType().Name})");
                }
                Console.WriteLine("Seleccione el primer personaje:");
                int p1 = int.Parse(Console.ReadLine()) - 1;

                Console.WriteLine("\nSeleccione el segundo personaje:");
                int p2 = int.Parse(Console.ReadLine()) - 1;

                if (p1 < 0 || p1 >= personajes.Count || p2 < 0 || p2 >= personajes.Count || p1 == p2)
                {
                    Console.WriteLine("Selección de personajes no válida.");
                    Console.WriteLine("Presione una tecla para continuar...");
                    Console.ReadKey();
                    return;
                }

                Personaje personaje1 = personajes[p1];
                Personaje personaje2 = personajes[p2];

                Combate combate = new Combate();
                combates.Add(combate);
                combate.IniciarCombate(personaje1, personaje2);

            }
        }




    }
}
