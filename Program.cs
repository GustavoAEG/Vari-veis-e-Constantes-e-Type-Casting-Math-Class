class Program
{
    static void Main(string[] args)
    {
        string nome = "João";
        int idade = 25;
        string cidade = "São Paulo";

        const string pais = "Brasil";

        Console.WriteLine($"Olá {nome}, você tem {idade} anos, mora em {cidade} e vive no país {pais}.");


        int numero1, numero2, soma;
        double media, potencia, raizQuadrada;

        Console.WriteLine("Informe dois numeros");
        numero1 = Convert.ToInt32(Console.ReadLine());
        numero2 = Convert.ToInt32(Console.ReadLine());

        soma = numero1 + numero2;
        media = soma / 2.0;
        potencia = Math.Pow(numero1, numero2);
        raizQuadrada = Math.Sqrt(numero1);

        Console.WriteLine($"A soma dos numeros é: {soma}");
        Console.WriteLine($"A média dos numeros é: {media}");
        Console.WriteLine($"{numero1} elevado a {numero2} é: {potencia}");
        Console.WriteLine($"A raiz quadrada de {numero1} é: {raizQuadrada:F2}");

    }
}