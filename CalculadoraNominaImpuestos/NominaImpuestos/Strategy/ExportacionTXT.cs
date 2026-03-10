using System.IO;
using System.Collections.Generic;
using NominaImpuesto.models;
using System;
using NominaImpuestos.strategy;
using NominaImpuesto.strategy;

namespace NominaImpuesto.stategy
{
    public class ExportacionTXT : IFormatos
    {
        
        private List<Empleado> empleados;

        public ExportacionTXT(List<Empleado>empleados)
        {
            this.empleados= empleados;         
        }

        public void GenerarFormato() 
        {
            float impuestos = 0; 
            string ruta = "empleados.txt";

            using(StreamWriter writer = new StreamWriter(ruta))
            {
                writer.WriteLine("Nombre | Tipo empleado | Salario | Impuesto");

                foreach (var emp in empleados)
                {

                    if (emp is IEmpleado empleado)
                    {
                        impuestos = empleado.CalcularImpuestos();
                    }
                    
                    writer.WriteLine($"{emp.Nombre} {emp.Apellido} | {emp.Tipo} | {emp.Salario} | {impuestos}");
                }
            }
            Console.WriteLine("Archivo TXT generado.");
        }
        
    }
}
    



