using System;
using System.Collections.Generic;
namespace TorneoFutbol
{
    class Program
    {
        //Diccionario que almacena equipos con su nombre como clave
        static Dictionary<string, Equipo> equipos = new Dictionary<string, Equipo>();
        static void Main(string[] args)
        {
            //=============================
            //     DATOS PRECARGADOS
            //=============================
            RegistrarEquipo("Bastard Munchen");
            equipos["Bastard Munchen"].AgregarJugador(new Jugador("Noel Noa", 22, "Delantero"));
            equipos["Bastard Munchen"].AgregarJugador(new Jugador("Michael Kaiser", 25, "Defensa"));
            equipos["Bastard Munchen"].AgregarJugador(new Jugador("Yoichi Isagi", 24, "Mediocampista"));
            equipos["Bastard Munchen"].AgregarJugador(new Jugador("Gin Gagamaru", 27, "Portero"));

            RegistrarEquipo("Manshine City");
            equipos["Manshine City"].AgregarJugador(new Jugador("Hyoma Chigiri", 23, "Mediocampista"));
            equipos["Manshine City"].AgregarJugador(new Jugador("Rook", 21, "Portero"));
            equipos["Manshine City"].AgregarJugador(new Jugador("Reo Mikage", 26, "Delantero"));
            equipos["Manshine City"].AgregarJugador(new Jugador("Seishiro Nagi", 24, "Defensa"));
            //=============================
            //    MENÚ INTERACTIVO
            //=============================
            int opcion;
            do
            {
                Console.WriteLine("\n--- TORNEO DE FÚTBOL ---");
                Console.WriteLine("1. Registrar equipo");
                Console.WriteLine("2. Registrar jugador en un equipo");
                Console.WriteLine("3. Mostrar todos los equipos");
                Console.WriteLine("4. Mostrar jugadores de un equipo");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        //Registrar un nuevo equipo
                        Console.Write("Ingrese el nombre del equipo: ");
                        string nombreEquipo = Console.ReadLine();
                        RegistrarEquipo(nombreEquipo);
                        break;
                    case 2:
                        //Registrar un nuevo jugador en un equipo existente
                        Console.Write("Ingrese el nombre del equipo: ");
                        nombreEquipo = Console.ReadLine();
                        if (equipos.ContainsKey(nombreEquipo))
                        {
                            Console.Write("Ingrese nombre del jugador: ");
                            string nombre = Console.ReadLine();
                            Console.Write("Ingrese edad del jugador: ");
                            int edad = int.Parse(Console.ReadLine());
                            Console.Write("Ingrese posición del jugador: ");
                            string posicion = Console.ReadLine();
                            Jugador nuevoJugador = new Jugador(nombre, edad, posicion);
                            if (equipos[nombreEquipo].AgregarJugador(nuevoJugador))
                                Console.WriteLine($"Jugador {nombre} agregado al equipo '{nombreEquipo}'.");
                            else
                                Console.WriteLine($"El jugador {nombre} ya está en el equipo '{nombreEquipo}'.");
                        }
                        else
                        {
                            Console.WriteLine($"El equipo '{nombreEquipo}' no existe.");
                        }
                        break;
                    case 3:
                        //Mostrar lista de equipos
                        MostrarEquipos();
                        break;
                    case 4:
                        //Mostrar jugadores de un equipo específico
                        Console.Write("Ingrese el nombre del equipo: ");
                        nombreEquipo = Console.ReadLine();
                        if (equipos.ContainsKey(nombreEquipo))
                            equipos[nombreEquipo].MostrarJugadores();
                        else
                            Console.WriteLine($"El equipo '{nombreEquipo}' no existe.");
                        break;
                    case 5:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcion != 5);
        }
        //Método para registrar un nuevo equipo en el diccionario
        static void RegistrarEquipo(string nombreEquipo)
        {
            if (!equipos.ContainsKey(nombreEquipo))
            {
                equipos[nombreEquipo] = new Equipo(nombreEquipo);
                Console.WriteLine($"Equipo '{nombreEquipo}' registrado con éxito.");
            }
            else
            {
                Console.WriteLine($"El equipo '{nombreEquipo}' ya existe.");
            }
        }
        //Método para mostrar todos los equipos registrados
        static void MostrarEquipos()
        {
            Console.WriteLine("\nEquipos registrados:");
            foreach (var equipo in equipos.Keys)
            {
                Console.WriteLine($"- {equipo}");
            }
        }
    }
}
