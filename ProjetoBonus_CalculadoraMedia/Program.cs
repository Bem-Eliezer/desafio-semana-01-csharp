class Program
{
    static void Main()
    {
        int nota1 = 0;
        int nota2 = 0;
        int nota3 = 0;

        Console.Write("VAMOS CALCULAR SUA MÉDIA DE NOTA ESCOLAR \n\n");

        Console.Write("INSIRA SUA PRIMEIRA NOTA: \n\n");
        nota1 = int.Parse(Console.ReadLine());

        Console.Write("INSIRA SUA SEGUNDA NOTA: \n\n");
        nota2 = int.Parse(Console.ReadLine());

        Console.Write("INSIRA SUA TERCEIRA NOTA: \n\n");
        nota3 = int.Parse(Console.ReadLine());

        int media = (nota1 + nota2 + nota3) / 3;

        Console.Write($" A SUA PRIMERA NOTA FOI: {nota1} \n");
        Console.Write($" A SUA PRIMERA NOTA FOI: {nota2} \n");
        Console.Write($" A SUA PRIMERA NOTA FOI: {nota3} \n");
        Console.Write($" O RESULTADO DA SUA MEDIA É : {media} \n");

    }
}
