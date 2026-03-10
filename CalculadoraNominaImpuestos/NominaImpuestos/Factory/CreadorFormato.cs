using System;
using NominaImpuesto.stategy;
using NominaImpuesto.models;
using NominaImpuestos.strategy;
using NominaImpuesto.strategy;

namespace NominaImpuesto.factory{
    
    public class CreadorFormato{
        

        public static IFormatos ObtenerFormato(TipoFormato tipos, List<Empleado> empleados)
        {

            return tipos switch
            {

                TipoFormato.Json => new ExportacionJson( empleados),
                TipoFormato.Exel => new ExportacionExel(empleados),
                TipoFormato.Txt => new ExportacionTXT(empleados),
                _ => throw new ArgumentException("Tipo de formato no reconocido.")
            };
        }
    }
}
                