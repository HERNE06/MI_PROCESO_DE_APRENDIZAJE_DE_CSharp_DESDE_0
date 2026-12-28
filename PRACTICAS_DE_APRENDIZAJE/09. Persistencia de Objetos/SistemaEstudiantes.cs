using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace PRACTICAS_DE_APRENDIZAJE._09._Persistencia_de_Objetos
{
    internal class SistemaEstudiantes
    {
        public static void SistemaEstudiante()
        {
            string nombre = "SistemaEstudiantes.bin";
            Estudiantes[] estudiante = new Estudiantes[10];

            for(int i = 0; i < 5; i++)
            {
                estudiante[i] = new Estudiantes();
            }

            estudiante[0].set("20240252", "Ructhy Herne", 99);
            estudiante[1].set("20250209", "Manuel Montero", 85);
            estudiante[2].set("20260915", "Ezmeralda Moreta", 79);
            estudiante[3].set("20279912", "Juan Pablo", 50);
            estudiante[4].set("20286573", "Carlos Medina", 69);

            ClaseGuardarr guardado = new ClaseGuardarr();
            
            guardado.set(estudiante);

            Serializadorr serializar = new Serializadorr(nombre);
            //serializar.Guardar(guardado);

            serializar.Cargar();
            for(int i = 0; i < 5; i++)
            {
                Console.WriteLine("{0}: {1}", i+1, estudiante[i].get());
            }

        }
    }

    [Serializable]
    public class Estudiantes
    {
        string matricula;
        string nombre;
        float calificacion;
        string estado;

        public void set(string matricula, string nombre, float calificacion)
        {
            this.matricula = matricula;
            this.nombre = nombre;
            this.calificacion = calificacion;
            if (calificacion >= 70) estado = "Aprovado";
            else estado = "Reprovado";
        }

        public (string matricula, string nombre, float calificacion, string estado) get()
        {
            return (matricula, nombre, calificacion, estado);
        }
    }

    [Serializable]
    public class ClaseGuardarr
    {
        Estudiantes[] objeto;

        public void set(Estudiantes[] objeto)
        {
            this.objeto = objeto;
        }

        public Estudiantes[] get()
        {
            return objeto;
        }
    }

    public class Serializadorr
    {
        string nombreFichero;

        public Serializadorr(string nombreFichero)
        {
            this.nombreFichero = nombreFichero;
        }

        public void Guardar(ClaseGuardarr objeto)
        {
            IFormatter formater = new BinaryFormatter();
            Stream stream = new FileStream(nombreFichero, 
                FileMode.Create, 
                FileAccess.Write, 
                FileShare.None);
            formater.Serialize(stream, objeto);
            stream.Close();
        }

        public ClaseGuardarr Cargar()
        {
            ClaseGuardarr objeto;
            IFormatter formater = new BinaryFormatter();
            Stream stream = new FileStream(nombreFichero, 
                FileMode.Open, 
                FileAccess.Read, 
                FileShare.Read);
            objeto = (ClaseGuardarr)formater.Deserialize(stream);
            stream.Close();
            return objeto;

        }
    }
}
