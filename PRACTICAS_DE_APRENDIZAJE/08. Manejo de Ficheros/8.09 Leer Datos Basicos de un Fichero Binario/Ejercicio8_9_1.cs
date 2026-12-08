using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICAS_DE_APRENDIZAJE._08._Manejo_de_Ficheros._8._09_Leer_Datos_Basicos_de_un_Fichero_Binario
{
    /*(8.9.1) Abrir un fichero con extensión EXE (cuyo nombre introducirá el usuario) y comprobar si realmente se trata de un ejecutable,
     * mirando si los dos primeros bytes del fichero corresponden a una letra "M" y una letra "Z", respectivamente.*/

    public class Ejercicio8_9_1
    {

        public static void Ejercicio()
        {
            string nombre;
            byte primerByte, segundoByte;
            try
            {
                Console.WriteLine("Buscar fichero con extencion .EXE");
                Console.Write("\nNombre: ");
                nombre = Console.ReadLine();

                BinaryReader fichero;
                fichero = new BinaryReader(File.Open(nombre, FileMode.Open));
                primerByte = fichero.ReadByte();
                segundoByte = fichero.ReadByte();
                fichero.Close();

                if (primerByte == 'M' && segundoByte == 'Z') Console.WriteLine("El fichero si es una ejecutable");
                else Console.WriteLine("El fichero no es una ejecutable");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: {0}", e.Message);
            }
        }

        public static void Ejercicioo()
        {
            byte primerByte, segundoByte, tercerByte;
            BinaryReader fichero;

            Console.WriteLine("BUSCAR FICHERO.");

            Console.Write("\nNombre: ");
            string nombre = Console.ReadLine();

            try
            {
                fichero = new BinaryReader(File.Open(nombre, FileMode.Open));
                primerByte = fichero.ReadByte();
                segundoByte = fichero.ReadByte();
                tercerByte = fichero.ReadByte();

                Console.WriteLine("Primer Byte: {0}", primerByte);
                Console.WriteLine("Segundo Byte: {0}", segundoByte);
                Console.WriteLine("Tercer Byte: {0}", tercerByte);
            }
            catch (FileNotFoundException e) { Console.WriteLine(e); }
            catch (UnauthorizedAccessException e) { Console.WriteLine(e); }
            catch (IOException e) { Console.WriteLine(e);  }

        }

        public static void Ejerciciooo()
        {
            byte primerByte, segundoByte;
            BinaryReader fichero;

            Console.WriteLine("BUSCAR FICHERO.");

            Console.Write("\nNombre: ");
            string nombre = Console.ReadLine();

            try
            {
                fichero = new BinaryReader(File.Open(nombre, FileMode.Open));
                primerByte = fichero.ReadByte();
                segundoByte = fichero.ReadByte();

                if (primerByte == 'P' && segundoByte == 'k')
                {
                    Console.WriteLine("Si el archivo comimienza con las letras P y K");
                }
                else Console.WriteLine("No el archivo no empieza con la letra P y K");
            }
            catch (IOException e)
            {
                Console.WriteLine("Error: {0}", e);
            }
        }
    }
}
