using  System;
using NominaImpuesto.models;


namespace NominaImpuesto.strategy
{
    
    public class EmpleadoPorMedioTiempo: Empleado, IEmpleado
    {
        public EmpleadoPorMedioTiempo(string nombre, string apellido,int salario)

        :base(nombre,apellido,salario)
        {
        }   

        public override string Tipo => "Empleado por medio tiempo";
        public float CalcularImpuestos()
        {
            
            return Salario * 0.10f;
            
        }
    } 
}