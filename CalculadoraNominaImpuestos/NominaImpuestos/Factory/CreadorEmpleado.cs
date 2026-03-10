using System;
using NominaImpuesto.stategy;
using NominaImpuesto.models;
using NominaImpuesto.strategy;

namespace NominaImpuesto.factory{
    
    public class CreadorEmpleados
    {
        

        public static IEmpleado ObtenerEmpleado(TipoEmpleado tipos ,string nombre, string apellido, int sueldo)
        {

            return tipos switch
            {

                TipoEmpleado.EmpleadoPorContrato => new EmpleadoPorContrato(nombre,  apellido, sueldo), 
                TipoEmpleado.EmpleadoTiempoCompleto => new EmpleadoPorContrato(nombre,  apellido, sueldo), 
                TipoEmpleado.EmpleadoPorMedioTiempo => new EmpleadoPorContrato(nombre,  apellido, sueldo), 
                _ => throw new ArgumentException("Tipo de empleado no reconocido.")

            };
        }
    }
}