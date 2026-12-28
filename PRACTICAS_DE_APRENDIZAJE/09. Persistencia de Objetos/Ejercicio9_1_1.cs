using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICAS_DE_APRENDIZAJE._09._Persistencia_de_Objetos._9._1_Por_que_la_Persitencia
{
    /*Amplía la clase Persona (ejercicio 6.2.1), para que permita guardar su estado y recuperarlo posteriormente.*/
    
    /*Crear una clase llamada Persona, en el fichero "persona.cs". Esta clase deberá tener un atributo "nombre", de tipo string. 
     * También deberá tener un método "SetNombre", de tipo void y con un parámetro string, que permita cambiar el valor del nombre. 
     * Finalmente, también tendrá un método "Saludar", que escribirá en pantalla "Hola, soy " seguido de su nombre.  
     * Crear también una clase llamada PruebaPersona. Esta clase deberá contener sólo la función Main, que creará dos objetos de 
     * tipo Persona, les asignará un nombre y les pedirá que saluden.*/

    public class Ejercicio9_1_1 
    {
        public static void Persona()
        {
            Persona persona = new Persona();
            //persona.set("Ructhy Herne");
            //persona.Guardar("Persona.bin");
            persona.Cargar("Persona.bin");
            persona.Saludar();
        }
    }
    
    public class Persona
    {
        string nombre;

        public void set(string nombre)
        {
            this.nombre = nombre;
        }

        public void Saludar()
        {
            Console.WriteLine("Hola {0}, como estas.", nombre);
        }

        public void Guardar(string nombreFichero)
        {
            BinaryWriter ficheroEscritura;

            ficheroEscritura = new BinaryWriter(File.Open(nombreFichero, FileMode.Create));
            ficheroEscritura.Write(nombre);
            ficheroEscritura.Close();
        }

        public void Cargar(string nombrefichero)
        {
            BinaryReader ficheroLectura;

            ficheroLectura = new BinaryReader(File.Open(nombrefichero, FileMode.Open));
            nombre = ficheroLectura.ReadString();
            ficheroLectura.Close();
        }

    }
}
