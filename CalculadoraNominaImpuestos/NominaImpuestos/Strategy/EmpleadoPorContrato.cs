using  System;
using NominaImpuesto.models;


namespace NominaImpuesto.strategy
{
    
    public class EmpleadoPorContrato: Empleado, IEmpleado
    {
        public EmpleadoPorContrato(string nombre, string apellido,int salario)

        :base(nombre,apellido,salario)
        {
        }

        public override string Tipo => "Empleado por contrato";
        public float CalcularImpuestos()
        {
            
            return Salario * 0.15f;
            
        }
    } 
}