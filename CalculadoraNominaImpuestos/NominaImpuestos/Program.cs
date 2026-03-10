using System;

using NominaImpuesto.factory;

using NominaImpuesto.models;

using NominaImpuesto.strategy;
using NominaImpuestos.strategy;
using Services;





namespace NominaImpuesto

{

    class Program

    {
        static TipoEmpleado empleado;
        static TipoFormato formato;

        static void Main(string[] args)

        {
            List<Empleado> empleados = new List<Empleado>();


            bool salir = true;

            while (salir)
            {
                Console.Clear();
                Console.WriteLine("Seleccione el tipo de empleado:");
                Console.WriteLine("1. Empleado por contrato");
                Console.WriteLine("2. Empleado a tiempo completo");
                Console.WriteLine("3. Empleado a medio tiempo");
                Console.WriteLine("4. Salir");

                string opcion = Console.ReadLine();

                short Vopcion = ValidadorShort.ValidarShort(opcion);
    

                switch (Vopcion)
                {
                    case 1:
                    empleado = TipoEmpleado.EmpleadoPorContrato;
                    break;

                    case 2:
                    empleado = TipoEmpleado.EmpleadoTiempoCompleto;
                    break;


                    case 3:
                    empleado = TipoEmpleado.EmpleadoPorMedioTiempo;
                    break;

                    case 4:
                    salir = false;
                    continue;

                    default:
                        Console.WriteLine("Opción no válida");
                        Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        continue;
                }

                Console.WriteLine("Ingrese el nombre del empleado:");
                string nombre = Console.ReadLine();

                Console.WriteLine("Ingrese el apellido del empleado:");
                string apellido = Console.ReadLine();

                Console.WriteLine("Ingrese el salario del empleado:");
                string salario = Console.ReadLine();
                int Vsalaro = ValidadorInt.ValidarInt(salario);


                IEmpleado empleadocreado = CreadorEmpleados.ObtenerEmpleado(empleado, nombre, apellido, Vsalaro);
                Console.WriteLine($"Empleado: {empleadocreado.Nombre} {empleadocreado.Apellido}, Salario: {empleadocreado.Salario}, Impuesto: {empleadocreado.CalcularImpuestos()}");     
                Console.WriteLine("--------------------------");

                empleados.Add((Empleado)empleadocreado);
                Console.WriteLine("Empleado agregado exitosamente");
                Console.WriteLine("--------------------------");

                Console.WriteLine("¿Desea agregar otro empleado? (s/n)");
                string respuesta = Console.ReadLine();
                if (respuesta.ToLower() != "s")
                {
                    salir = false;
                }
                continue;
            }

            Console.Clear();
            Console.WriteLine("Desea exportar la información de los empleados? (s/n)");
            string respuestaExportacion = Console.ReadLine();
            if (respuestaExportacion.ToLower() != "s")
            {
                Console.WriteLine("Programa finalizado sin exportar datos.");
                Environment.Exit(0);
            }
            
            Console.WriteLine("Seleccione el formato de exportación:");
            Console.WriteLine("1. Exportar a Excel");
            Console.WriteLine("2. Exportar a Json");
            Console.WriteLine("3. Exportar a Txt");
            string opcion0 = Console.ReadLine();
            short Vopcion0 = ValidadorShort.ValidarShort(opcion0);


            switch (Vopcion0)
                {
                    case 1:
                    formato = TipoFormato.Exel;
                    break;

                    case 2:
                    formato = TipoFormato.Json;
                    break;


                    case 3:
                    formato = TipoFormato.Txt;
                    break;

                    default:
                        formato = TipoFormato.Exel;
                        Console.WriteLine("Exel por defecto");
                        break;
                }

            IFormatos formatoExportacion = CreadorFormato.ObtenerFormato(formato,empleados);

            formatoExportacion.GenerarFormato();
            




        }
    }
}