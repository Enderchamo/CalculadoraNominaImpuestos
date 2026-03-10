using System;

namespace Services
{
    public class ValidadorInt{
        
        public static int ValidarInt(string opcion)
        {
        
            int opcionvalida;

            
                while (!int.TryParse(opcion, out opcionvalida))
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

