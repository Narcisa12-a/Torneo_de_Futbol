using System;
namespace TorneoFutbol
{
    //Clase que representa a un jugador de fútbol
    public class Jugador
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Posicion { get; set; }
        //Constructor para inicializar un jugador
        public Jugador(string nombre, int edad, string posicion)
        {
            Nombre = nombre;
            Edad = edad;
            Posicion = posicion;
        }
        //Representación en texto de un jugador
        public override string ToString()
        {
            return $"{Nombre} - {Posicion} ({Edad} años)";
        }
        //Sobreescribimos Equals y GetHashCode para que HashSet evite duplicados
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Jugador j = (Jugador)obj;
            //Se considera igual si el nombre coincide, ignorando mayusculas / minusculas
            return Nombre.Equals(j.Nombre, StringComparison.OrdinalIgnoreCase);
        }
        public override int GetHashCode()
        {
            return Nombre.ToLower().GetHashCode();
        }
    }
}