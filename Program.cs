// EJEMPLO DE COMO CREAR UNA CLASE EN POO
using System;
using Microsoft.VisualBasic;
//Clase que representa un vehiculo
public class Libro
{
    //Atributos de la clase Vehiculo
    public string Nombre { get; set; }
    public string Autor { get; set; }
    public int Anio { get; set; }

    //Constructor de la clase Vehiculo
    public Libro(string nombre, string autor, int anio)
    {
        this.Nombre = nombre;
        this.Autor = autor;
        this.Anio = anio;
    }
    // Metodo para acceder a los atributos
    public string nombre
    {
        get => Nombre;
        set => Nombre = value;
    }
    public string autor
    {
        get => Autor;
        set => Autor = value;
    }
    public int anio
    {
        get => Anio;
        set
        {
            if (value > 1990 && value < DateTime.Now.Year)
            {
                Anio = value;
            }
            else
            {
                throw new ArgumentException("El año debe ser mayor que 1990.");
            }
        }
    }
    //Metodo para mostrar informacion de la clase
    public void MostrarInformacion()
    {
        Console.WriteLine($"Marca: {Nombre}, Modelo: {Autor}, Año: {Anio}");
    }

}
    //CODIGO PARA EVALUAR MI VEHICULO SEGUN EL AÑO
    public class Program
    {
        public static void Main(string[] args)
        {
            var miLibro = new Libro("Luna de pluton", "Dross", 2008);
            miLibro.MostrarInformacion();
            miLibro.anio = 2008;
            miLibro.MostrarInformacion();
        }
    }
