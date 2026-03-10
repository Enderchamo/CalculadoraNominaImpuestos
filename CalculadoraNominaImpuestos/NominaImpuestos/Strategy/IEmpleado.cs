using System;

namespace NominaImpuesto.strategy
{ 
    public interface IEmpleado
    {    
        string Nombre { get; }
        string Apellido { get; }
        int Salario { get; }
        public float CalcularImpuestos();
    }
}