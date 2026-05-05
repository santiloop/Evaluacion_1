using Evaluacion_1.Back;

Console.WriteLine("Programación II - 2026 - Evaluación 1");


var persona = new Persona { Id = 1, DNI = "12345678", Nombre = "Diego Armando" };
var alumno = new Alumno { Id = 2, DNI = "87654321", Nombre = "Sasha Reale", materia = "Inglés" };
var empleado = new Empleado { Id = 3, DNI = "11223344", Nombre = "Carlos Tevez", CUIL = 20304050 };


persona.MostrarInformacion();
alumno.MostrarInformacion();
empleado.MostrarInformacion();
    