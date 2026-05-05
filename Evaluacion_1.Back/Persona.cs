using System.ComponentModel;

namespace Evaluacion_1.Back
{
    public class Persona
    {
        public int Id { get; set; }
        public string DNI { get; set; }
        public string Nombre { get; set; }

        public void MostrarInformacion()
        {
            Console.WriteLine(ToString());
        }

        public string ToString()
        {
            return $"Id: {Id}, DNI: {DNI}, Nombre: {Nombre}";
        }
    }

    public interface Ipersona
    {
        void MostrarInformacion();
    }

    public class Alumno : Persona, Ipersona
    {
        public string materia { get; set; }
        public void MostrarInformacion()
        {
           
            Console.WriteLine($"materia: {materia}");

        }

        
    }

    public class Empleado : Persona, Ipersona
    {
        public int CUIL { get; set; }
        public int Id { get; set; }
        public string Nombre { get; set; }

        public void MostrarInformacion()
        {
            Console.WriteLine($"Cuil de empleado: {CUIL}, Id: {Id}, Nombre: {Nombre}");
        }

        
    }
}
