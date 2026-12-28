using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICAS_DE_APRENDIZAJE._09._Persistencia_de_Objetos._9._2_Creando_un_Objeto_Serializable
{
    /*Crea una variante del ejercicio 9.1.1, que use serialización para guardar y recuperar los datos.*/

    internal class EJercicio9_2_1
    {
        public static void Personaa()
        {
            string nombre = "Persona1.bin";
            Persona persona0 = new Persona();
            persona0.set("Rutchy", "Herne", 25, 'M');
            Console.WriteLine("persona0: {0}", persona0.get());
            Persona.Guardar(nombre, persona0);

            Persona persona1 = new Persona();
            Console.WriteLine("persona1: {0}", persona1.get());
            persona1 = Persona.Cargar(nombre);
            Console.WriteLine("y ahora: {0}", persona1.get());


        }
    }

    [Serializable]
    public class Persona
    {
        string nombre;
        string apellido;
        int edad;
        char sexo;

        public void set(string nombre, string apellido, int edad, char sexo)
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.edad = edad;
            this.sexo = sexo;
        }

        public (string nombre, string apellido, int edad, char sexo) get()
        {
            return (nombre, apellido, edad, sexo);
        }

        public static void Guardar(string nombre, Persona objeto)
        {
            IFormatter formater = new BinaryFormatter();
            Stream stream = new FileStream(
                nombre, 
                FileMode.Create, 
                FileAccess.Write, 
                FileShare.None);
            formater.Serialize(stream, objeto);
            stream.Close();
        }

        public static Persona Cargar(string nombre)
        {
            Persona objeto;
            IFormatter formatter = new BinaryFormatter();
            Stream stream = new FileStream(nombre, 
                FileMode.Open, 
                FileAccess.Read, 
                FileShare.Read);

            objeto = (Persona)formatter.Deserialize(stream);
            stream.Close();
            return objeto;
        }


    }
}
