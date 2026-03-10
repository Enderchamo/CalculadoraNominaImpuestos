using System;
using NominaImpuesto.strategy;

namespace NominaImpuesto.models
{   
    public abstract class Empleado 
    {
        public string Nombre { get; protected set; }
        public string Apellido { get; protected set; }
        public int Salario { get; protected set; }

        public abstract string Tipo { get; }
        protected Empleado(string nombre, string apellido,int salario)
        {
            Nombre = nombre;
            Apellido = apellido;
            Salario = salario;
        }   
    }
}