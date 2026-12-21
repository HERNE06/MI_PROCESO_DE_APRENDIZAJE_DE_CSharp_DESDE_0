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
        public static void Ejercicio0()
        {
            FileStream ficheroEntrada, ficheroSalida;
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
                ficheroEntrada = File.OpenRead(nombreFichero);
                cantidadALeer = (int)ficheroEntrada.Length;
                datos = new byte[cantidadALeer];

                cantidadLeida = ficheroEntrada.Read(datos, posicion, cantidadALeer);
                ficheroEntrada.Close();

                if(cantidadLeida < cantidadALeer) Console.WriteLine("\nNo se ha podido leer todo fichero...");
                else 
                {
                    ficheroSalida = File.Create(nombreCopia);
                    ficheroSalida.Write(datos, posicion, cantidadALeer);
                    ficheroSalida.Close();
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

//---------------------------------------------------------------------------------------------------------------------------------------------------------------
        
        public static void Ejercicio1() 
        {
            FileStream ficheroEntrada, ficheroSalida;
            string nombre = "numeros.dat";
            byte[] datosGuardados, datosLeidos;
            int pocicion = 0;

            datosGuardados = new byte[10];
            for (byte i = 0; i < 10; i++)
            {
                datosGuardados[i] = (byte)(i + 1);
            }

            try
            {
                ficheroEntrada = File.Create(nombre);
                ficheroEntrada.Write(datosGuardados, pocicion, 10);
                ficheroEntrada.Close();

                Console.WriteLine("Datos Guardados.\n");

                ficheroSalida = File.OpenRead(nombre);
                datosLeidos = new byte[10];

                for (byte i = 0; i < 10; i++)
                {
                    datosLeidos[i] = (byte)ficheroSalida.ReadByte();
                    Console.WriteLine(datosLeidos[i]);
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("ERROR: {0}", e);
                throw;
            }
        }

//----------------------------------------------------------------------------------------------------------------------------------------------------------------

        public static void Ejercicio2()
        {
            FileStream ficheroGuardado, ficheroLeido;
            string nombre = "temperatura.dat";
            byte[] datosGuardado, datosLeidos;
            byte[] temperatura = { 20, 22, 25, 28, 20 };
            byte[] nuevosValores = { 32, 35, 37 };

            int posicion = 0;

            Console.WriteLine("Guardar los Siguientes valores en una fichero.dat \"20, 22, 25, 28, 20\" \n");

            datosGuardado = new byte[8];
            for(byte i = 0; i < temperatura.Length; i++)
            {
                datosGuardado[i] = temperatura[i];
            }
            try
            {
                Console.WriteLine("Guardando...");
                ficheroGuardado = File.Create(nombre);
                ficheroGuardado.Write(datosGuardado, posicion, 5);
                ficheroGuardado.Close();

                Console.WriteLine("Agregar los siguientes valores al final del fichero: \"32, 35, 37\" \n");

                Console.WriteLine("Agregando y guardando....");

                ficheroGuardado = File.OpenWrite(nombre);
                ficheroGuardado.Seek(0, SeekOrigin.End);
                for (byte i = 0; i < nuevosValores.Length; i++)
                {
                     datosGuardado[i] = (nuevosValores[i]);
                }
                ficheroGuardado.Write(nuevosValores, posicion, nuevosValores.Length);
                ficheroGuardado.Close();

                Console.WriteLine("\nMostrando todos los valores guardados en el fichero temperatura.dat");
                ficheroLeido = File.OpenRead(nombre);
                datosLeidos = new byte[datosGuardado.Length];

                for(int i = 0; i < datosGuardado.Length; i++)
                {
                    datosLeidos[i] = (byte)ficheroLeido.ReadByte();
                    Console.WriteLine("Dato {0}: {1} ", i+1, datosLeidos[i]);
                }
                ficheroLeido.Close();
            }
            catch (IOException e)
            {
                Console.WriteLine("ERROR: {0}", e);
            }

        }

//----------------------------------------------------------------------------------------------------------------------------------------------------------------

        public static void Ejercicio3()
        {
            FileStream ficheroEscritura, ficheroLectura;
            string nombre = "datos.dat";
            byte[] datos = {10, 20, 30, 40, 50, 60 };
            byte[] datosLeidos;
            int posicion = 0;

            Console.WriteLine("INSERTAR DATOS EN UN POSICION ESPECIFICA.\n");
            Console.WriteLine("datos: 10, 20, 30, 40, 50, 60");

            try
            {
                ficheroEscritura = File.Create(nombre);
                ficheroEscritura.Write(datos, posicion, datos.Length);
                ficheroEscritura.Close();

                Console.WriteLine("\nCAMBIAR EL 4TO BYTE POR 99.");

                ficheroEscritura = File.OpenWrite(nombre);
                ficheroEscritura.Seek(3, SeekOrigin.Begin);
                ficheroEscritura.WriteByte(99);
                ficheroEscritura.Close();

                Console.WriteLine("\nMOSTRAMOS TODOS LOS DATOS DE FICHERO.");

                ficheroLectura = File.OpenRead(nombre);
                datosLeidos = new byte[ficheroLectura.Length];
                for(byte i = 0; i < ficheroLectura.Length; i++)
                {
                    datosLeidos[i] = (byte)ficheroLectura.ReadByte();
                    Console.WriteLine("Dato {0}: {1}", i+1, datosLeidos[i]);
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("ERROR: {0}", e);
            }
        }

//----------------------------------------------------------------------------------------------------------------------------------------------------------------

        public static void Ejercicio4()
        {
            BinaryWriter ficheroEscritura;
            BinaryReader ficheroLectura;

            string nombreFichero = "estudiante.dat";
            string nombreEstudiante = "Carlos";
            int edad = 21;
            float nota = 8.5f;
            double promedio = 9.25f;

            string nombreEstudiante1;
            int edad1;
            float nota1;
            double promedio1;

            try
            {

                ficheroEscritura = new BinaryWriter(File.Open(nombreFichero, FileMode.Create));
                ficheroEscritura.Write(nombreEstudiante);
                ficheroEscritura.Write(edad);
                ficheroEscritura.Write(nota);
                ficheroEscritura.Write(promedio);
                ficheroEscritura.Close();

            }
            catch (IOException e)
            {
                Console.WriteLine("ERROR: {0}", e);
            }

            try
            {
                ficheroLectura = new BinaryReader(File.Open(nombreFichero, FileMode.Open));
                nombreEstudiante1 = ficheroLectura.ReadString();
                edad1 = ficheroLectura.ReadInt32();
                nota1 = ficheroLectura.ReadSingle();
                promedio1 = ficheroLectura.ReadDouble();
                ficheroLectura.Close();

                Console.WriteLine("Nombre: {0}\nEdad: {1}\nNota: {2}\nPromedio: {3}", nombreEstudiante1, edad1, nota1, promedio1);

            }
            catch (IOException e)
            {
                Console.WriteLine("ERROR: {0}", e);
            }
        }

        //----------------------------------------------------------------------------------------------------------------------------------------------------------------

        /*Ejercicio 5. Consultar y modificar información de un fichero
        
        Crea un programa que:
        1. Cree un fichero llamado inventario.dat.
        2. Guarde los siguientes valores: 5, 10, 15, 20, 25, 30, 35, 40.
        3. Muestre el tamaño del fichero en bytes.
        4. Muestre el primer byte.
        5. Muestre el último byte.
        6. Cambie el segundo byte por 99.
        7. Vuelva a leer el segundo byte y muestre su nuevo valor.*/

        public static void Ejercicio5()
        {

            FileStream ficheroEscritura;
            FileStream ficheroLectura;

            string nombre = "inventario.dat";
            int primerByte, segundoByte, ultimoByte;
            int posicion = 0;
            byte[] inventario = { 5, 10, 15, 20, 25, 30, 35, 40 };

            try
            {
                Console.WriteLine("FICHERO INVENTARIO CON LOS SIGUIENTES DATOS \"5, 10, 15, 20, 25, 30, 35, 40\"\n");
                ficheroEscritura = File.Create(nombre);
                ficheroEscritura.Write(inventario, posicion, inventario.Length);
                
                Console.WriteLine("El tamaño del fichero \"inventario.dat\" es: {0} byte.\n", ficheroEscritura.Length);
                ficheroEscritura.Close();

                ficheroLectura = File.OpenRead(nombre);
                ficheroLectura.Seek(0, SeekOrigin.Begin);
                primerByte = ficheroLectura.ReadByte();
                Console.WriteLine("Primer Byte: {0}",primerByte);

                ficheroLectura.Seek(7, SeekOrigin.Begin);
                ultimoByte = ficheroLectura.ReadByte();
                Console.WriteLine("Ultimo Byte: {0}", ultimoByte);

                ficheroLectura.Close();

                Console.WriteLine("Cambiar segundo byte por 99");
                ficheroEscritura = File.OpenWrite(nombre);
                ficheroEscritura.Seek(1, SeekOrigin.Begin);
                ficheroEscritura.WriteByte(99);
                ficheroEscritura.Close();

                ficheroLectura = File.OpenRead(nombre);
                ficheroLectura.Seek(1, SeekOrigin.Begin);
                segundoByte = ficheroLectura.ReadByte();
                Console.WriteLine("Segundo Byte: {0}", segundoByte);

            }
            catch (IOException e)
            {
                Console.WriteLine("ERROR: {0}", e);
            }
        }
    }
}
