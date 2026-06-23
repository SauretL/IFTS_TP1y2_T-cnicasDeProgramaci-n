namespace Operadores
{
    class Program
    {
        public static void Main(string[] args)
        {
            int var1 = 10;
            int var2 = 100;
            bool var3 = true;
            bool var4 = false;
            int varResultado = 0;

            Console.WriteLine("Operadores aritméticos");
            Console.WriteLine();

            Console.WriteLine("var1 = {0}", var1);
            Console.WriteLine("var2 = {0}", var2);
            Console.WriteLine();

            Console.WriteLine("var1 + var2 = {0}", var1 + var2);
            Console.WriteLine("var1 - var2 = {0}", var1 - var2);
            Console.WriteLine("var1 * var2 = {0}", var1 * var2);
            Console.WriteLine("var1 / var2 = {0}", var1 / var2);
            Console.WriteLine("var1 % var2 = {0}", var1 % var2); //Resto de la división

            Console.WriteLine();

            //Incremento
            var1 = var1 + 1;
            Console.WriteLine("var1 = var1 + 1 = {0}", var1);

            var1++;
            //Equivale a la expresión anterior
            Console.WriteLine("var1++ = {0}", var1);

            var1 += 10; //Equivale a var1 = var1 + 10;
            Console.WriteLine("var1 += 10 = {0}", var1);

            Console.WriteLine();

            varResultado = var1++; //asigna var1 a varResultado y luego se incrementa var1
            Console.WriteLine("varResultado = var1++ ; varResultado = {0}", varResultado);

            varResultado = ++var1; //se incrementa var1 en 1 y se asigna a varResultado
            Console.WriteLine("varResultado = ++var1 ; varResultado = {0}", varResultado);

            Console.WriteLine();
            Console.Write("Pulse una tecla para continuar...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Operadores relacionales");
            Console.WriteLine();

            var1 = 20;
            var2 = 10; //Asigne otros valores a las variables

            Console.WriteLine("var1 = {0}", var1);
            Console.WriteLine("var2 = {0}", var2);
            Console.WriteLine();

            Console.WriteLine("var1 == var2 = {0}", var1 == var2);
            Console.WriteLine("var1 != var2 = {0}", var1 != var2);
            Console.WriteLine("var1 < var2 = {0}", var1 < var2);
            Console.WriteLine("var1 > var2 = {0}", var1 > var2);
            Console.WriteLine("var1 <= var2 = {0}", var1 <= var2);
            Console.WriteLine("var1 >= var2 = {0}", var1 >= var2);

            Console.WriteLine();

            Console.Write("Pulse una tecla para continuar...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Operadores lógicos");
            Console.WriteLine();

            Console.WriteLine("var3 = {0}", var3);
            Console.WriteLine("var4 = {0}", var4);
            Console.WriteLine();

            Console.WriteLine("var3 & var4 = {0}", var3 & var4);   //AND lógico
            Console.WriteLine("var3 && var4 = {0}", var3 && var4); //Short circuit

            Console.WriteLine();

            Console.WriteLine("var3 | var4 = {0}", var3 | var4);   //OR lógico
            Console.WriteLine("var3 || var4 = {0}", var3 || var4); //Short circuit

            Console.WriteLine();
        }
    }
}