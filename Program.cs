using System;

class Libro
{
    // Atributos
    public string Titulo;
    public string Autor;
    public int AñoPublicacion;
    public string Editorial;

    // Método para mostrar datos
    public void MostrarDatos()
    {
        Console.WriteLine("===== Datos del Libro =====");
        Console.WriteLine("Título: " + Titulo);
        Console.WriteLine("Autor: " + Autor);
        Console.WriteLine("Año de publicación: " + AñoPublicacion);
        Console.WriteLine("Editorial: " + Editorial);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Crear objeto de tipo Libro
        Libro miLibro = new Libro();

        // Solicitar datos al usuario
        Console.Write("Ingrese el título del libro: ");
        miLibro.Titulo = Console.ReadLine();

        Console.Write("Ingrese el autor: ");
        miLibro.Autor = Console.ReadLine();

        Console.Write("Ingrese el año de publicación: ");
        miLibro.AñoPublicacion = int.Parse(Console.ReadLine());

        Console.Write("Ingrese la editorial: ");
        miLibro.Editorial = Console.ReadLine();

        Console.WriteLine(); // Espacio

        // Mostrar la información
        miLibro.MostrarDatos();

        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}
