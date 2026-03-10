using  System;
using NominaImpuesto.models;
using NominaImpuesto.strategy;


namespace NominaImpuesto.stategy
{
    
    public class EmpleadoTiempoCompleto : Empleado, IEmpleado
    {
        
        public EmpleadoTiempoCompleto(string nombre, string apellido,int salario)

        :base(nombre,apellido,salario)
        {
        }   

        public override string Tipo => "Empleado de Tiempo completo";

        public float CalcularImpuestos()
        {
            
            return Salario * 0.25f;
            
        }
    } 
}