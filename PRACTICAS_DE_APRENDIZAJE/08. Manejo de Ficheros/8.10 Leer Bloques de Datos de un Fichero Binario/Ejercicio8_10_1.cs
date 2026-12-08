using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICAS_DE_APRENDIZAJE._08._Manejo_de_Ficheros._8._10_Leer_Bloques_de_Datos_de_un_Fichero_Binario
{
    /*(8.10.1) Abrir un fichero con extensión EXE y comprobar si realmente se trata de un ejecutable, mirando si los dos primeros 
     * bytes del fichero corresponden a una letra "M" y una letra "Z", respectivamente. Se deben leer ambos bytes a la vez, usando un array.*/

    internal class Ejercicio8_10_1
    {
        public static void Ejercicio()
        {
            FileStream fichero;
            string nombreFichero;
            byte[] datos;
            int cantidadLeida;

            Console.Write("Nombre del fichero: ");
            nombreFichero = Console.ReadLine();

            try
            {
                fichero = File.OpenRead(nombreFichero);
                datos = new byte[2];
                int posicion = 0;
                int cantidadALeer = 2;
                cantidadLeida = fichero.Read(datos, posicion, cantidadALeer);

                //Console.WriteLine("La longitud del fichero es {0} ",fichero.Length);
                //Console.WriteLine("Estamos en la posicion {0} de fichero", fichero.Position);

                if (cantidadLeida < 2) Console.WriteLine("No se ha podido leer todo el fichero");
                else if (datos[0] == 'M' && datos[1] == 'Z') Console.WriteLine("Efectivamente, este es una ejecutable \".exe\"");
                else Console.WriteLine("No es un ejecutable \".exe\"");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Fichero no encontrado");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("No tienes permiso para usar este archivo");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: {0}", e);
            }
        }
        
    }
}
