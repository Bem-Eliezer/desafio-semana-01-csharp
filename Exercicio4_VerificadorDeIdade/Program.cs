using System.Globalization;

class Program
{
    static void Main()
    {
        int idade = 0;


        Console.Write("INSIRA A SUA IDADE: \n\n");
        
        idade = int.Parse(Console.ReadLine());

        String resultado = idade >= 18 ? "Maior de idade" : "Menor de idade";

        Console.WriteLine(resultado);



    }
}