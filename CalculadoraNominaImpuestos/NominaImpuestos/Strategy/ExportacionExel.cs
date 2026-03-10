using System;
using System.IO;
using System.Collections.Generic;
using NominaImpuesto.models;
using NominaImpuestos.strategy;

namespace NominaImpuesto.strategy
{   
    public class ExportacionExel : IFormatos
    {
        
        private List<Empleado> empleados;

        public ExportacionExel(List<Empleado> empleados)
        {
            this.empleados = empleados;
        }

        public void GenerarFormato()
        {
            string ruta = "empleados.csv";

            using (StreamWriter writer = new StreamWriter(ruta))
            {
                writer.WriteLine("Nombre,Tipo empleado,Salario,Impuesto");

                foreach (var emp in empleados)
                {
                    float impuestos = 0;

                    if (emp is IEmpleado empleado)
                    {
                        impuestos = empleado.CalcularImpuestos();
                    }

                    writer.WriteLine($"{emp.Nombre} {emp.Apellido},{emp.Tipo},{emp.Salario},{impuestos}");
                }
            }
            
            Console.WriteLine("Exportado a Exel.");
        }
    }
}