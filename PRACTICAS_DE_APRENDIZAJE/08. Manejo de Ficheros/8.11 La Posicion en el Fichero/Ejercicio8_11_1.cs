using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICAS_DE_APRENDIZAJE._08._Manejo_de_Ficheros._8._11_La_Posicion_en_el_Fichero
{
    public class Ejercicio8_11_1
    {
        /*Abrir un fichero con extensión EXE y comprobar si su segundo byte corresponde a una letra "Z", sin leer su primer byte.*/

        public static void Ejercicio()
        {
            FileStream fichero;
            string nombreFichero;
            int segundoByte;

            Console.Write("Nombre de fichero: ");
            nombreFichero = Console.ReadLine();

            try
            {
                fichero = File.OpenRead(nombreFichero);

                fichero.Seek(1, SeekOrigin.Begin);
                segundoByte = fichero.ReadByte();

                if(segundoByte == 'Z') Console.WriteLine("Si el segundo byte corresponde a una letra 'Z'.");
                else Console.WriteLine("No el segundo byte no corresponde a la letra 'Z'. ");

                fichero.Close();

            }
            catch (Exception e)
            {
                Console.WriteLine("Error: {0}.", e);
            }
        }
    }
}
