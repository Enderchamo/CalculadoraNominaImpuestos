using System;
using NominaImpuesto.strategy;

namespace NominaImpuestos.strategy
{
    public class ContextoEmpleado
    {
        readonly IEmpleado empleado;

        public ContextoEmpleado(IEmpleado empleado)
        {
            this.empleado = empleado;
        }

        public void SacarImpuestos()
        {
            empleado.CalcularImpuestos();
        }
    }
}