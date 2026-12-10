using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICAS_DE_APRENDIZAJE._08._Manejo_de_Ficheros._8._12_Escribir_en_un_Fichero_Binario
{
    /*Crear una copia de un fichero con extensión EXE. La copia debe tener el mismo nombre y extensión BAK.*/

    public class Ejercicio8_12_1
    {
        public static void Ejercicio()
        {
            FileStream fichero;
            byte[] datos;
            string nombreFichero, nombreCopia;
            int posicion = 0;
            int cantidadALeer, cantidadLeida;

            Console.WriteLine("COPIAR UN FICHERO \".exe\" A FORMATO \".bak\"\n");
            Console.Write("Nombre del Fichero a copiar: ");
            nombreFichero = Console.ReadLine();
            nombreCopia = nombreFichero.Replace(".exe".ToLower(), ".bak");

            Console.WriteLine("\nCopiando y Pegando...");

            try
            {
                fichero = File.OpenRead(nombreFichero);
                cantidadALeer = (int)fichero.Length;
                datos = new byte[cantidadALeer];

                cantidadLeida = fichero.Read(datos, posicion, cantidadALeer);
                fichero.Close();

                if(cantidadLeida < cantidadALeer) Console.WriteLine("\nNo se ha podido leer todo fichero...");
                else
                {
                    fichero = File.Create(nombreCopia);
                    fichero.Write(datos, posicion, cantidadALeer);
                    fichero.Close();
                    Console.WriteLine("Fichero copiado correctamente.");
                }


            }
            catch (FileNotFoundException) 
            {
                Console.WriteLine("El archivo que intenta abrir no fue encontrado.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("No tienes permiso para usar este archivo.");
            }
            catch (IOException e)
            {
                Console.WriteLine("ERROR: {0}", e);
            }
        }
    }
}
