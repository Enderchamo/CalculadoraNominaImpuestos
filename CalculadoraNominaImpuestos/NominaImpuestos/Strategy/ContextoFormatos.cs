using System;
using NominaImpuesto.strategy;


namespace NominaImpuestos.strategy
{
    
    public class ContextoFormato
    {

        readonly IFormatos formato;

        public ContextoFormato(IFormatos formatos)
        {
            this.formato = formatos;
        }

        public void GenerarFormato()
        {
            formato.GenerarFormato();
        }
    }
}