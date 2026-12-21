using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICAS_DE_APRENDIZAJE._08._Manejo_de_Ficheros._8._14_Leer_y_Escribir_en_un_Mismo_Fichero_Binario
{
    internal class RegistroDeNotas
    {
        struct Estudiantes
        {
            public string nombreCompleto;
            public int calificacion;
            public string estado;
        }

        static Estudiantes[] estudiante = new Estudiantes[30];

        private static string nombreFichero = "Calificaciones.txt";
        private static int cantidad;

        private static StreamReader ficheroLectura;
        private static StreamWriter ficheroEscritura;

        public static void IniciarPrograma()
        {
            CrearCargarDatos();
            Menu();
        }

        public static void Menu()
        {
            Console.WriteLine("REGISTRO DE CALIFICACIONES.\n");
            int opcion;
            do
            {
                Console.WriteLine("MENU PRINCIPAL.\n");
                Console.WriteLine("1: Registrar estudiantes y calificaciones.");
                Console.WriteLine("2: Mostrar todos los estudiante y calificaciones.");
                Console.WriteLine("3: Mostrar la cantidad de aprovados y reprovados.");
                Console.WriteLine("4: Guardar y Salir.");

                Console.Write("\nElige una opcion: ");
                opcion = Convert.ToInt16(Console.ReadLine());

                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        Registrar();
                        break;
                    case 2:
                        Mostrar();
                        break;
                    case 3:
                        Aprovados();
                        break;
                    case 4:
                        GuardarSalir();
                        break;
                    default:
                        Console.WriteLine("Error: Debes elegir una opcion valida \'1-4\'");
                        break;
                }

            } while (opcion != 4);
        }

        private static void Registrar()
        {
            Console.WriteLine("REGISTRO DE ESTUDIANTES Y CALIFICACIONES.\n");

            if(cantidad < 30)
            {
                Console.Write("Nombre Completo: ");
                estudiante[cantidad].nombreCompleto = Console.ReadLine();
                Console.Write("Calificacion: ");
                estudiante[cantidad].calificacion = Convert.ToInt32(Console.ReadLine());
                if (estudiante[cantidad].calificacion >= 70) estudiante[cantidad].estado = "Aprovado";
                else estudiante[cantidad].estado = "Reprovado";
                cantidad++;

                Console.WriteLine("\nPreciona enter para volver al menu.");
                Console.ReadKey();
                Console.Clear();
            }
            else
            {
                Console.WriteLine("\nPreciona enter para volver al menu.");
                Console.ReadKey();
                Console.Clear();
            }
        }

        private static void Mostrar()
        {

        }

        private static void Aprovados()
        {

        }
        
        private static void GuardarSalir()
        {
            ficheroEscritura = File.CreateText(nombreFichero);
            for (int i = 0; i < cantidad; i++)
            {
                ficheroEscritura.WriteLine(estudiante[i].nombreCompleto);
                ficheroEscritura.WriteLine(estudiante[i].calificacion);
                ficheroEscritura.WriteLine(estudiante[i].estado);               
            }
            ficheroEscritura.Close();
            Console.WriteLine("Datos guardados correctamente,\nSaliendo...");
        }

        private static void CrearCargarDatos()
        {
            if (File.Exists(nombreFichero))
            {
                ficheroLectura = File.OpenText(nombreFichero);
                string nombre;
                while ((nombre = ficheroLectura.ReadLine()) != null)
                {
                    estudiante[cantidad].nombreCompleto = nombre;
                    estudiante[cantidad].calificacion = Convert.ToInt32(ficheroLectura.ReadLine());
                    estudiante[cantidad].estado = ficheroLectura.ReadLine();
                    cantidad++;
                }
                ficheroLectura.Close();
            }
            else ficheroEscritura = File.CreateText(nombreFichero);
        }
    }
}
