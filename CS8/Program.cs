using System;

namespace CS8
{
    class Program
    {
        static void Main(string[] args)
        {
            //Sesión 25
            
            int producto = 1;
            int i = 4;
            while (i >= 1)
            {
                producto *= i;
                i -= 1;
            }
            Console.WriteLine($"Producto: {producto}");

            //Recursividad: Cualidad de recursivo
            //Recursivo: Algo que se contiene a sí mismo un número indefinido de veces.
            //Función recursiva: Función únicamente que se contiene a sí misma.

            //Sintaxis: Función recursiva
            /*
            tipo_dato_devuelto identificador_función (parámetros)
            {
                caso base
                caso recursivo
            }
            */

            //Ejemplo 1: Función recursiva
            int Factorial(int n)
            {
                if (n == 0)
                {
                    return 1;
                }
                else
                {
                    return n * Factorial(n - 1);
                }
            }
            Console.WriteLine($"Factorial: {Factorial(4)}");

            // Sesión 26: Funciones recursivas
            int m = 8;
            // Definición
            int FuncionR(int m, int i)
            {
                //Bloque de instrucciones
                if (i == 1) //Caso base
                {
                    return 1;
                }
                else // Caso recursivo
                {
                    if (m % i == 0)
                    {
                        return 1 + FuncionR(m, i - 1);
                    }
                    else
                    {
                        return 0 + FuncionR(m, i - 1);
                    }
                }
            }

            //Invocación e impresión
            Console.WriteLine($"Devolución: {FuncionR(m, m)}");

            // Sesión 27: Invocaciones, devoluciones y evaluaciones
            int a = 8, b = 9;
            int FuncionS(int a, int b)
            {
                if (a == 0 && b == 0)
                {
                    return 0;
                }
                else
                {
                    if (a > 0)
                    {
                        return a + FuncionS(a - 1, b);
                    }
                    else
                    {
                        return b + FuncionS(a, b - 1);
                    }
                }
            }

            // Correcion Examen Parcial II
            int NúmeroPerfecto(int n, int p)
            {
                if (n - 1 == 1)
                {
                    return n - 1;
                }
                else
                {
                    if (p % (n - 1) == 0)
                    {
                        return (n - 1) + NúmeroPerfecto(n - 1, p);
                    }
                    else
                    {
                        return (n - n) + NúmeroPerfecto(n - 1, p);
                    }
                }
            }

            Console.WriteLine($"Número perfecto; {NúmeroPerfecto(28, 28)}");

            /*
            Invocaciones                  Devoluciones                  Evaluaciones

            NúmeroPerfecto(28, 28)        0 + NúmeroPerfecto(27, 28)    0 + 28 = 28
            NúmeroPerfecto(27, 28)        0 + NúmeroPerfecto(26, 28)    0 + 28 = 28
            NúmeroPerfecto(26, 28)        0 + NúmeroPerfecto(25, 28)    0 + 28 = 28
            NúmeroPerfecto(25, 28)        0 + NúmeroPerfecto(24, 28)    0 + 28 = 28
            NúmeroPerfecto(24, 28)        0 + NúmeroPerfecto(23, 28)    0 + 28 = 28
            NúmeroPerfecto(23, 28)        0 + NúmeroPerfecto(22, 28)    0 + 28 = 28
            NúmeroPerfecto(22, 28)        0 + NúmeroPerfecto(21, 28)    0 + 28 = 28
            NúmeroPerfecto(21, 28)        0 + NúmeroPerfecto(20, 28)    0 + 28 = 28
            NúmeroPerfecto(20, 28)        0 + NúmeroPerfecto(19, 28)    0 + 28 = 28
            NúmeroPerfecto(19, 28)        0 + NúmeroPerfecto(18, 28)    0 + 28 = 28
            NúmeroPerfecto(18, 28)        0 + NúmeroPerfecto(17, 28)    0 + 28 = 28
            NúmeroPerfecto(17, 28)        0 + NúmeroPerfecto(16, 28)    0 + 28 = 28
            NúmeroPerfecto(16, 28)        0 + NúmeroPerfecto(15, 28)    0 + 28 = 28
            NúmeroPerfecto(15, 28)        14 + NúmeroPerfecto(14, 28)  14 + 14 = 28
            NúmeroPerfecto(14, 28)        0 + NúmeroPerfecto(13, 28)    0 + 14 = 14
            NúmeroPerfecto(13, 28)        0 + NúmeroPerfecto(12, 28)    0 + 14 = 14
            NúmeroPerfecto(12, 28)        0 + NúmeroPerfecto(11, 28)    0 + 14 = 14
            NúmeroPerfecto(11, 28)        0 + NúmeroPerfecto(10, 28)    0 + 14 = 14
            NúmeroPerfecto(10, 28)        0 + NúmeroPerfecto(9, 28)     0 + 14 = 14
            NúmeroPerfecto(9, 28)         0 + NúmeroPerfecto(8, 28)     0 + 14 = 14
            NúmeroPerfecto(8, 28)         7 + NúmeroPerfecto(7, 28)     7 + 7 = 14
            NúmeroPerfecto(7, 28)         0 + NúmeroPerfecto(6, 28)     0 + 7 = 7
            NúmeroPerfecto(6, 28)         0 + NúmeroPerfecto(5, 28)     0 + 7 = 7
            NúmeroPerfecto(5, 28)         4 + NúmeroPerfecto(4, 28)     4 + 3 = 7
            NúmeroPerfecto(4, 28)         0 + NúmeroPerfecto(3, 28)     0 + 3 = 3
            NúmeroPerfecto(3, 28)         2 + NúmeroPerfecto(2, 28)     2 + 1 = 3
            NúmeroPerfecto(2, 28)         1                            1
            */
        }
    }
}