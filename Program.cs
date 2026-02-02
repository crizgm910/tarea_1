using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingrese el primer número:");
        int num1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo número:");
        int num2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Ingrese el tercer número:");
        int num3 = Convert.ToInt32(Console.ReadLine());

        int menor = Math.Min(Math.Min(num1, num2), num3);

        bool esPrimo = EsPrimo(menor);

        Console.WriteLine($"El menor de los tres números es: {menor}");

        if (esPrimo)
        {
            Console.WriteLine($"{menor} es un número primo.");
        }
        else
        {
            Console.WriteLine($"{menor} no es un número primo.");
        }
    }

    static bool EsPrimo(int numero)
    {
        if (numero <= 1)
        {
            return false;
        }
        for (int i = 2; i * i <= numero; i++)
        {
            if (numero % i == 0)
            {
                return false;
            }
        }
        return true;
    }
}