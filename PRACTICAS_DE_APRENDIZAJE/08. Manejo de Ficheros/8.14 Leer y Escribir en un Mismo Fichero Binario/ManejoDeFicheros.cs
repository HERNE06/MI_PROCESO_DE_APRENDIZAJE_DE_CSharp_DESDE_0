using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICAS_DE_APRENDIZAJE._08._Manejo_de_Ficheros._8._14_Leer_y_Escribir_en_un_Mismo_Fichero_Binario
{
    /*Mejorar la base de datos de ficheros (ejemplo 46) para que los datos almacenados se guarden automáticamente 
     *en fichero al terminar una ejecución, y se vuelvan a cargar al principio de la siguiente.*/

    public class ManejoDeFicheros
    {

        static string nombrefichero = "BaseDeDatos.txt";
        static StreamWriter EscrituraFichero;
        static StreamReader LecturaFechero;
        static int  cantidad = 0;

        struct Fichero
        {
            public string nombre;
            public long tamanyoKB;
        }

        static Fichero[] fichero = new Fichero[1000];


        public static void IniciarPrograma()
        {
            CrearCargarFichero();
            Menu();
        }

        public static void CrearCargarFichero() 
        {
            if (File.Exists(nombrefichero))
            {
                LecturaFechero = File.OpenText(nombrefichero);
                string nombre;
                while ((nombre = LecturaFechero.ReadLine()) != null)
                {
                    fichero[cantidad].nombre = nombre;
                    fichero[cantidad].tamanyoKB = Convert.ToInt64(LecturaFechero.ReadLine());
                    cantidad++;
                }
                LecturaFechero.Close();
            }
            else EscrituraFichero = File.CreateText(nombrefichero);
        }

        public static  void Menu()
        {
            int opcion = 0;
            do
            {
                try
                {
                    Console.WriteLine("MENU PRINCIPAL\n");

                    Console.WriteLine("1- Añadir datos de un nuevo fichero.");
                    Console.WriteLine("2- Mostrar los nombres de todos los ficheros almacenados.");
                    Console.WriteLine("3- Mostrar ficheros que sean de más de un cierto tamaño(por ejemplo, 2000 KB).");
                    Console.WriteLine("4- Ver todos los datos de un cierto fichero(a partir de su nombre).");
                    Console.WriteLine("5- Salir de la aplicación.");
                    Console.Write("\nElige una opcion: ");
                    opcion = Convert.ToInt32(Console.ReadLine());

                    Console.Clear();

                    switch (opcion)
                    {
                        case 1:
                            Agregar();
                            break;
                        case 2:
                            MostrarTodos();
                            break;
                        case 3:
                            BuscarPorTamanyo();
                            break;
                        case 4:
                            BuscarPorNombre();
                            break;
                        case 5:
                            GuargarySalir();
                            break;

                        default:
                            Console.WriteLine("Debe elegir una opcion valida \"1-5\".");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error de formato, debe elegir un numero.");
                }
            } while (opcion!= 5);
        }

        private static void Agregar()
        {
            Console.WriteLine("AGREGAR FICHERO.\n");
            Console.WriteLine("Datos del fichero.\n");

            if (cantidad < 1000)
            {
                Console.Write("Nombre: ");
                fichero[cantidad].nombre = Console.ReadLine();
                Console.Write("Tamaño: ");
                fichero[cantidad].tamanyoKB = Convert.ToInt64(Console.ReadLine());
                cantidad++;


                Console.WriteLine("Fichero agregado correctamente.\n");
                Console.WriteLine("Preciona enter para volver al menu.");
                Console.ReadKey();
                Console.Clear();
            }
            else
            {
                Console.WriteLine("Limite alcanzado, no puede agregar mas ficheros a la base de datos.\n");
                Console.WriteLine("Preciona enter para volver al menu.");
                Console.ReadKey();
                Console.Clear();
            }
        }

        private static void MostrarTodos()
        {
            Console.WriteLine("LISTA DE FICHEROS ALMACENADOS\n");

            for(int i = 0; i < cantidad; i++)
            {
                Console.WriteLine("Fichero #{0}", i+1);
                Console.WriteLine("Nombre: {0}\nTamaño: {1} KB\n", fichero[i].nombre, fichero[i].tamanyoKB);
            }

            Console.WriteLine("Preciona enter para volver al menu.");
            Console.ReadKey();
            Console.Clear();
        }

        private static void BuscarPorTamanyo() 
        {
            Console.WriteLine("MOSTRAS TODOS LOS FICHEROS DE UN CIERTO TAMAÑO.\n");

            Console.Write("Tamaño a buscar: ");
            long tamanyo = Convert.ToInt64(Console.ReadLine());
            
            for(int i = 0; i < cantidad; i++)
            {
                if (fichero[i].tamanyoKB == tamanyo)
                {
                    Console.WriteLine("Fichero #{0}", i + 1);
                    Console.WriteLine("Nombre: {0}\nTamaño: {1} KB\n", fichero[i].nombre, fichero[i].tamanyoKB);
                }
            }

            Console.WriteLine("Preciona enter para volver al menu.");
            Console.ReadKey();
            Console.Clear();
        }

        private static void BuscarPorNombre()
        {
            Console.WriteLine("BUSCAR FICHERO POR NOMBRE.\n");

            Console.Write("Nombre a buscar: ");
            string nombre = Console.ReadLine();

            for (int i = 0; i < cantidad; i++)
            {
                if (fichero[i].nombre == nombre)
                {
                    Console.WriteLine("Fichero #{0}", i + 1);
                    Console.WriteLine("Nombre: {0}\nTamaño: {1} KB\n", fichero[i].nombre, fichero[i].tamanyoKB);
                }
            }

            Console.WriteLine("Preciona enter para volver al menu.");
            Console.ReadKey();
            Console.Clear();

        }

        private static void GuargarySalir()
        {
            EscrituraFichero = File.CreateText(nombrefichero);
            for(int i = 0; i < cantidad; i++)
            {
                EscrituraFichero.WriteLine(fichero[i].nombre);
                EscrituraFichero.WriteLine(fichero[i].tamanyoKB);
            }
            EscrituraFichero.Close();
            Console.WriteLine("Datos guardador correctamente.\nSaliendo...");
        }
    }
}
