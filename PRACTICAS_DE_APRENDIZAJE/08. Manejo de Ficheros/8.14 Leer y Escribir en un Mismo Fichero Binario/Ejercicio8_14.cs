using System;
using System.IO;
using System.Linq.Expressions;

namespace PRACTICAS_DE_APRENDIZAJE._08._Manejo_de_Ficheros._8._14_Leer_y_Escribir_en_un_Mismo_Fichero_Binario
{
    internal class Ejercicio8_14
    {
        public static void Ejercicio8_14_1()
        {
            /*Un programa que "encripte" el contenido de un fichero BMP, intercambiando los dos primeros bytes. 
             *Para desencriptar, bastará con volver a intercambiar esos dos bytes.*/
            
            Console.WriteLine("CIFRADO DE FICHEROS.BMP\n");

            FileStream fichero;
            string nombre;
            byte primerByte, segundoByte;

            Console.Write("Nombre del fichero: ");
            nombre = Console.ReadLine();

            try
            {
                fichero = File.Open(nombre, FileMode.Open, FileAccess.ReadWrite);

                fichero.Seek(0, SeekOrigin.Begin);
                primerByte = (byte)fichero.ReadByte();
                fichero.Seek(1, SeekOrigin.Begin);
                segundoByte = (byte)fichero.ReadByte();

                fichero.Seek(0, SeekOrigin.Begin);
                fichero.WriteByte(segundoByte);
                fichero.Seek(1, SeekOrigin.Begin);
                fichero.WriteByte(primerByte);

                fichero.Close();
            }
            catch (IOException e)
            {
                Console.WriteLine("Error: {0}", e);
            }
        }

        public static void Ejercicio8_14_2(string nombreFichero1, string nombreFichero2)
        {
            /*Un programa que vuelque todo el contenido de un fichero de texto a otro, convirtiendo cada frase 
             *a mayúsculas. Los nombres de ambos ficheros se deben indican como parámetros en la línea de comandos.*/

            Console.WriteLine("MOVER CONTENIDO DE UN FICHERO A OTRO.\n");

            FileStream fichero;
            byte[] datos;
            int cantidadALeer;
            int cantidadLeida;

            try
            {

                fichero = File.OpenRead(nombreFichero1);
                datos = new byte[fichero.Length];
                cantidadALeer = (int)fichero.Length;

                cantidadLeida = fichero.Read(datos, 0, cantidadALeer);
                fichero.Close();

                if(cantidadLeida < cantidadALeer) Console.WriteLine("No se ha podido leer todo el fichero.");
                else
                {
                    fichero = File.OpenWrite(nombreFichero2);
                    fichero.Write(datos, 0, cantidadALeer);
                    fichero.Close();
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("Error: {0}", e);
            }
        }

        public static void Ejercicio8_14_3()
        {
            /*Un programa que pida al usuario el nombre de un fichero de texto y una frase a buscar, y que muestre en 
             * pantalla todas las frases de ese fichero que contengan esa frase. Cada frase se debe preceder del número 
             * de línea (la primera línea del fichero será la 1, la segunda será la 2, y así sucesivamente).*/

            Console.WriteLine("BUSCAR UNA FRASE EN UN FICHERO DE TEXTO.\n");

            StreamReader fichero;
            string nombreFichero, frase, linea;
            int contador = 0;

            Console.Write("Nombre del fichero: ");
            nombreFichero = Console.ReadLine();

            Console.Write("Frase a buscar en el fichero: ");
            frase = Console.ReadLine();

            try
            {
                fichero = File.OpenText(nombreFichero);
                Console.WriteLine("\nLista de frases del fichero: {0} que contengan: {1}", nombreFichero, frase);
                do
                {
                    linea = fichero.ReadLine();
                    contador++;
                    if (linea != null && linea.ToLower().Contains(frase.ToLower()))
                    {
                        Console.WriteLine("{0}: {1}", contador, linea);
                    }
                } while (linea != null);
                fichero.Close();

            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Fichero no encontrado.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("No tienes permiso para usar este fichero.");
            }
            catch(IOException e)
            {
                Console.WriteLine("Error: {0}", e);
            }
        }

        public static void Ejercicio8_14_5()
        {
            /*Crea un "traductor de C# a C " básico, que volcará todo el contenido de un fichero de texto a otro, pero reemplazando
             *"Console.WriteLine" con "printf", "Main" con "main", "string" con "char[80]", "Console.ReadLine" con "scanf", y 
             *eliminando "static" y "public" y las líneas que comiencen con "Using".*/

            Console.WriteLine("TRADUCTOS DE C# A C.\n");

            StreamReader ficheroLectura;
            StreamWriter ficheroEscritura;

            string ficheroCSharp, ficheroC, linea;

            Console.Write("Nombre del fichero: ");
            ficheroCSharp = Console.ReadLine();

            ficheroC = ficheroCSharp.Replace(".cs", ".c");

            try
            {
                ficheroLectura = File.OpenText(ficheroCSharp);
                ficheroEscritura = File.CreateText(ficheroC);
                ficheroEscritura.WriteLine("#include <stdio.h>");

                do
                {
                    linea = ficheroLectura.ReadLine();

                        if (linea != null && !linea.Contains("using"))
                        {
                            linea = linea
                                .Replace("public", "")
                                .Replace("static", "")
                                .Replace("Console.WriteLine", "printf")
                                .Replace("Main", "main")
                                .Replace("string", "char[80]")
                                .Replace("Console.ReadLine", "scanf");

                            ficheroEscritura.WriteLine(linea);

                        }
                } while (linea != null);

                ficheroLectura.Close();
                ficheroEscritura.Close();

                Console.WriteLine("Traduccion realizada correctamente...");
            }
            catch (IOException e)
            {
                Console.WriteLine("Error: {0}", e);
            }
        }

        public static void Ejercicio8_14_55()
        {
            /*Un programa que pida al usuario el nombre de un fichero y una secuencia de 4 bytes, y diga si el fichero contiene esa 
             *secuencia de bytes.*/

            Console.WriteLine("BUSCAR SECUENCUA DE BYTE EN UN FICHERIO.\n");

            FileStream fichero;
            string nombre;
            byte[] secuencia, datos;

            Console.Write("Nombre del fichero: ");
            nombre = Console.ReadLine();

            Console.Write("Escribe una secuencia de byte: ");
            secuencia = new byte[4];
            Console.WriteLine();
            for(int i = 0; i<4; i++)
            {
                Console.Write("byte {0}: ",i+1);
                secuencia[i] = Convert.ToByte(Console.ReadLine());
            }

            fichero = File.Open(nombre, FileMode.Open, FileAccess.ReadWrite);
            datos = new byte[fichero.Length];
            fichero.Read(datos, 0, (int)fichero.Length);

            bool encontrado = false;

            for(int i = 0; i <= datos.Length - secuencia.Length; i++)
            {
                bool coincide = true;
                
                for(int j = 0; j < secuencia.Length; j++)
                {
                    if(datos[i+j] != secuencia[j])
                    {
                        coincide = false;
                        break;
                    }
                }

                if (coincide)
                {
                    encontrado = true;
                    break;
                }
            }

            if (encontrado) Console.WriteLine("La secuencia de byte: {0},{1},{2},{3} se encuentra en el fichero: {4}", secuencia[0],secuencia[1],secuencia[2],secuencia[3], nombre);
            else Console.WriteLine("La secuencia de byte: {0},{1},{2},{3} no se encuentra en el fichero: {4}", secuencia[0], secuencia[1], secuencia[2], secuencia[3], nombre);
        }

        public static void Ejercicio8_14_6(string ficheroOriginal, string ficheroCopia)
        {
            /*Un programa que duplique un fichero, copiando todo su contenido a un nuevo fichero, byte a byte. El nombre de ambos 
             *ficheros se debe leer de la línea de comandos.*/

            Console.WriteLine("COPIAS FICHERO Y PEGARLO EN OTRO BYTE A BYTE\n");

            FileStream ficheroLectura, ficheroEscritura;
            byte datos;

            ficheroLectura = File.OpenRead(ficheroOriginal);
            ficheroEscritura = File.Create(ficheroCopia);

            for(int i = 0; i < ficheroLectura.Length; i++)
            {
                datos = (byte)ficheroLectura.ReadByte();
                ficheroEscritura.WriteByte(datos);
            }

            ficheroLectura.Close();
            ficheroEscritura.Close();
        }

        public static void Ejercicio8_14_7(string ficheroOriginal, string ficheroCopia)
        {
            /*Un programa que duplique un fichero, copiando todo su contenido a un nuevo fichero, volcando todo el contenido en un array. 
             *El nombre de ambos ficheros se debe leer de la línea de comandos.*/

            Console.WriteLine("COPIAS FICHERO Y PEGARLO EN OTRO CON UN ARRAY\n");

            FileStream ficheroLectura, ficheroEscritura;
            byte[] datos;

            try
            {
                ficheroLectura = File.OpenRead(ficheroOriginal);
                datos = new byte[ficheroLectura.Length];
                ficheroLectura.Read(datos, 0, (byte)ficheroLectura.Length);
                
                ficheroEscritura = File.Create(ficheroCopia);
                ficheroEscritura.Write(datos, 0, (byte)ficheroLectura.Length);
                ficheroLectura.Close();
                ficheroEscritura.Close();

                Console.WriteLine("Fichero copiado correctamente...");
            }
            catch (IOException e)
            {
                Console.WriteLine("Error: {0}", e);
            }
        }

        public static void Ejercicio8_14_8()
        {
            ///*Un programa que muestre el nombre del autor de un fichero de música en formato MP3 (tendrás que localizar en Internet la 
            // *información sobre dicho formato).*/

            //Console.WriteLine("AUTOR DE UN FICHERO .MP3\n");

            //Console.Write("Nombre del fichero: ");
            //string nombre = Console.ReadLine();
            //byte[] datos = new byte[30];

            //FileStream fichero = File.OpenRead(nombre);
            //fichero.Seek(33, SeekOrigin.Begin);
            //fichero.Read(datos, 0, 30);

            //for(int i = 0; i < datos.Length; i++)
            //{
            //    Console.Write(datos[i]);
            //}
                     
        }
    }
}
