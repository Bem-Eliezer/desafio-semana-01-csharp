class Program()
{
    static void Main()
    {


        double numero1;
        double numero2;


        Console.Write("INSIRA OS NUMEROS: \n\n");

        numero1 = double.Parse(Console.ReadLine());
        numero2 = double.Parse(Console.ReadLine());

        Console.Write("\n\n ESCOLHA O TIPO DE OPERAÇÃO QUE DESEJA FAZER: \n\n");
        Console.WriteLine("1 - Soma");
        Console.WriteLine("2 - Subtração");
        Console.WriteLine("3 - Multiplicação");
        Console.WriteLine("4 - Divisão");

        int opcao = int.Parse(Console.ReadLine());

        double resultado = 0;

        switch (opcao)
        {
            case 1:
                resultado = numero1 + numero2;
                Console.WriteLine($" {numero1} + {numero2} = {resultado}");
                break;

            case 2:
                resultado = numero1 - numero2;
                Console.WriteLine($"{numero1} - {numero2} =  {resultado}");
                break;

            case 3:
                resultado = numero1 * numero2;
                Console.WriteLine($" {numero1} * {numero2} =  {resultado}");
                break;

            case 4:
                resultado = numero1 / numero2;
                Console.WriteLine($"{numero1} / {numero2} =  {resultado}");
                break;
        }
    }
}
