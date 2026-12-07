using System;

class Exercicio10
{
    static void Main()
    {
        string encerrar = "N";

        do
        {
            Console.Write("\nDigite o código do operário (C): ");
            string c = Console.ReadLine();
            Console.Write("Digite o número de horas trabalhadas (N): ");
            int n = int.Parse(Console.ReadLine());

            double salarioTotal, salarioExcedente = 0;
            int horasExcedentes = 0;

            if (n > 50)
            {
                horasExcedentes = n - 50;
                salarioExcedente = horasExcedentes * 20.00;
                salarioTotal = (50 * 10.00) + salarioExcedente;
            }
            else
            {
                salarioTotal = n * 10.00;
            }

            Console.WriteLine($"Operário Código: {c}");
            Console.WriteLine($"Salário Excedente: R$ {salarioExcedente:F2}");
            Console.WriteLine($"Salário Total: R$ {salarioTotal:F2}");

            Console.Write("\nDeseja encerrar o programa? (S/N): ");
            encerrar = Console.ReadLine().ToUpper();

        } while (encerrar != "S");
    }
}
