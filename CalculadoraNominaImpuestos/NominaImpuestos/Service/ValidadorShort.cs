using System;

namespace Services
{
    public class ValidadorShort{
        
            public static short ValidarShort(string opcion)
        {
            // Variable donde se almacenará el número convertido
            short opcionvalida;

            
                while (!short.TryParse(opcion, out opcionvalida))
                {
                    
                    Console.WriteLine("Entrada invalida");

                
                    Console.WriteLine("--------------------------");

                
                    Console.WriteLine("Ingrese una opcion valida"); 
                    Console.WriteLine();

                
                    opcion = Console.ReadLine();
                }
        
                return opcionvalida;
 
        }

    }
}

