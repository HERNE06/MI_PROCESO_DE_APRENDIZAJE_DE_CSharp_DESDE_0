using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace PRACTICAS_DE_APRENDIZAJE._09._Persistencia_de_Objetos
{
    internal class DatoDePersonas
    {
        public static void DatosDePersona()
        {
            string nombre = "Persona3.bin";

            Persona persona1 = new Persona();
            persona1.set("Rutchy Herne", 25, 198);
            Console.WriteLine("Persona 1: {0}", persona1.get());

            ClaseGuardar guardado = new ClaseGuardar();
            guardado.set(persona1);

            Serializador serial = new Serializador(nombre);
            serial.Guardar(guardado);

            Persona persona2 = new Persona();
            Console.WriteLine("Persona 2: {0}", persona2.get());
            persona2 = serial.Carga().get();
            Console.WriteLine("Y ahora: {0}", persona2.get());
        }
    }

    [Serializable]
    public class Persona
    {
        string nombre;
        int edad;
        float altura;

        public void set(string nombre, int edad, float altura)
        {
            this.nombre = nombre;
            this.edad = edad;
            this.altura = altura;
        }

        public (string nombre, int edad, float altura) get()
        {
            return(nombre, edad, altura);
        }
    }

    [Serializable]
    public class ClaseGuardar
    {
        Persona p;

        public void set(Persona p)
        {
            this.p = p;
        }

        public Persona get()
        {
            return p;
        }
    }

    public class Serializador
    {
        string nombre;

        public Serializador(string nombre)
        {
            this.nombre = nombre;
        }

        public void Guardar(ClaseGuardar objeto)
        {
            IFormatter formatter = new BinaryFormatter();
            Stream stream = new FileStream(nombre, 
                FileMode.Create, 
                FileAccess.Write, 
                FileShare.None);
            formatter.Serialize(stream, objeto);
            stream.Close();
        }

        public ClaseGuardar Carga()
        {
            ClaseGuardar objeto;
            IFormatter formatter = new BinaryFormatter();
            Stream stream = new FileStream(nombre, 
                FileMode.Open, 
                FileAccess.Read, 
                FileShare.Read);
            objeto = (ClaseGuardar)formatter.Deserialize(stream);
            stream.Close();
            return objeto;
        }
    }
}
