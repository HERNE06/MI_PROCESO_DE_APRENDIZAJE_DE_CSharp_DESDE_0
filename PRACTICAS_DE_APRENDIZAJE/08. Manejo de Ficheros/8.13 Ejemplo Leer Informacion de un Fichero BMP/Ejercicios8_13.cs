using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICAS_DE_APRENDIZAJE._08._Manejo_de_Ficheros._8._13_Ejemplo_Leer_Informacion_de_un_Fichero_BMP
{
    internal class Ejercicios8_13
    {
        public static void Ejercicio8_13_1()
        {
            /*Localiza en Internet información sobre el formato de imágenes PCX. 
             *Crea un programa que diga el ancho, alto y número de colores de una imagen PCX.*/

            Console.WriteLine("BUSCAR EL ANCHO, ALTO Y NUMERO DE COLORES DE IMAGENES.PCX\n");
            
            FileStream fichero;
            string nombre;
            int ancho, alto,numColores;
            int xMinAncho, xMaxAncho, yMinAlto, yMaxAlto, bitsPorPlano, numDePlanos, bitTotales;
            byte[] datos = new byte [2];

            Console.Write("Nombre de la imagen: ");
            nombre = Console.ReadLine();

            try
            {
                fichero = File.OpenRead(nombre);
                fichero.Seek(4, SeekOrigin.Begin);
                fichero.Read(datos, 0, 2);
                xMinAncho = datos[0] + (datos[1] * 256);
                fichero.Read(datos, 0, 2);
                yMinAlto = datos[0] + (datos[1] * 256);
                fichero.Read(datos, 0, 2);
                xMaxAncho = datos[0] + (datos[1] * 256);
                fichero.Read(datos, 0, 2);
                yMaxAlto = datos[0] + (datos[1] * 256);

                ancho = xMaxAncho - xMinAncho + 1;
                alto = yMaxAlto - yMinAlto + 1;

                fichero.Seek(3, SeekOrigin.Begin);
                bitsPorPlano = fichero.ReadByte();

                fichero.Seek(65, SeekOrigin.Begin);
                numDePlanos = fichero.ReadByte();

                bitTotales = bitsPorPlano * numDePlanos;
                numColores = (int)Math.Pow(2,bitTotales);

                fichero.Close();

                Console.WriteLine("Las dimenciones de {0} son: {1} ancho x {2} alto. \nSu numero de colores son: {3}.", nombre, ancho, alto, numColores);
                
            }
            catch (IOException e)
            {
                Console.WriteLine("Error: {0}", e);
            }
        }

        public static void Ejercicio8_13_2()
        {
            /*Localiza en Internet información sobre el formato de imágenes GIF. 
             *Crea un programa que diga el subformato, ancho, alto y número de colores de una imagen GIF.*/

            FileStream fichero;

            string nombreFichero, subFormato = "";
            int ancho, alto, numColores;
            byte[] subFormatodatos = new byte[6];
            byte[] datos = new byte[2];

            Console.WriteLine("FICHORES: IMAGENES.GIF\n");

            Console.Write("Nombre de la imagen: ");
            nombreFichero = Console.ReadLine();

            try
            {
                fichero = File.OpenRead(nombreFichero);
                fichero.Read(subFormatodatos, 0, 6);
                for(int i = 0; i < subFormatodatos.Length; i++)
                {
                    char carat = (char) subFormatodatos[i];
                    subFormato += carat;
                }

                fichero.Seek(6, SeekOrigin.Begin);
                fichero.Read(datos, 0, 2);
                ancho = datos[0] + (datos[1] * 256);
                fichero.Read(datos, 0, 2);
                alto = datos[0] + (datos[1] * 256);


                Console.WriteLine("{0}\nSubformato: {1}\nAncho: {2}\n Alto: {3}\n Numero de Colores: {4}", nombreFichero, subFormato, ancho, alto);
            }
            catch (IOException e)
            {
                Console.WriteLine("Error: {0}", e);
            }

        }
    }
}
