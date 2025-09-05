using System;
using System.Collections.Generic;
namespace TorneoFutbol
{
    //Clase que representa a un equipo de fútbol
    public class Equipo
    {
        public string Nombre { get; set; }  // Nombre del equipo
        public HashSet<Jugador> Jugadores { get; private set; } // Conjunto de jugadores (sin duplicados)
        //Constructor que inicializa el equipo con su nombre
        public Equipo(string nombre)
        {
            Nombre = nombre;
            Jugadores = new HashSet<Jugador>();
        }
        //Método para agregar un jugador al equipo
        //Devuelve true si se agregó correctamente, false si ya existía
        public bool AgregarJugador(Jugador jugador)
        {
            return Jugadores.Add(jugador);
        }
        //Método para mostrar todos los jugadores de un equipo
        public void MostrarJugadores()
        {
            Console.WriteLine($"\nJugadores del equipo '{Nombre}':");
            foreach (var jugador in Jugadores)
            {
                Console.WriteLine(jugador);
            }
        }
    }
}