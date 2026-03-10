using System;
using NominaImpuestos.strategy;
using System.Text.Json;
using NominaImpuesto.models;


namespace NominaImpuesto.strategy{
public class ExportacionJson : IFormatos
    {
        
        private List<Empleado> empleados;

        public ExportacionJson( List<Empleado> empleados)
        {
            this.empleados = empleados;
        }

        public void GenerarFormato()
        {
            string ruta = "empleados.json";

            string json= JsonSerializer.Serialize(empleados);

            File.WriteAllText(ruta,json);

            Console.WriteLine("Archivo JSON generado.");

        }
    }
}