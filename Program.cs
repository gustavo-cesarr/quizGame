
/*Dictionary<string, List<double>> alunos = new Dictionary<string, List<double>> {
    { "Gustavo", new List<double> {10.6, 7.5, 9.7}}
};
List<double> notasAluno = alunos["Gustavo"];

double soma = 0;

foreach (double nota in notasAluno)
{
    soma += nota;
}
double media = soma/notasAluno.Count;
Console.WriteLine($"A média de nota do aluno {alunos.Keys.ElementAt(0)} é igual a {media:.2f}");*/

/*<string, int> estoque = new Dictionary<string, int>
{
    {"Shampoo", 5 },
    {"Condicionador", 6 }
};

foreach(var item in estoque.Keys)
{
    Console.WriteLine(item);
}
Console.WriteLine("Digite o nome do produto que você deseja visualizar o estoque: ");
string option  = Console.ReadLine()!;
if (estoque.ContainsKey(option))
{
    Console.WriteLine($"Estoque: {estoque[option]}");
} else {Console.WriteLine("Produto não encontrado."); }*/


Dictionary<string, string> quiz = new Dictionary<string, string>();
quiz.Add("Quem descobriu o Brasil? ", "Pedro");
quiz.Add("Campeão da copa de 2026? ", "Espanha");
Console.WriteLine("Bem vindo ao jogo de perguntas e respostas.");
Console.WriteLine("Selecione uma das perguntas a seguir: \n");
for (int i = 0; i < quiz.Count; i++)
{
    Console.WriteLine($"{i+1}ª pergunta: {quiz.Keys.ElementAt(i)}");
}

Console.Write("\nDigite apenas o número: ");

do
{
    if (int.TryParse(Console.ReadLine(), out int option))
    {
        string perguntaEscolhida = quiz.Keys.ElementAt(option-1);
        Console.WriteLine(perguntaEscolhida);
        Console.Write("Digite a resposta: ");
        string resposta = Console.ReadLine()!;
        if (resposta == quiz[perguntaEscolhida])
        {
            Console.WriteLine("Parabéns, você acertou!");
        }
        else
        {
            Console.WriteLine($"Resposta incorreta. A verdadeira resposta é {quiz[perguntaEscolhida]}");
            Console.WriteLine("Deseja tentar novamente? (Sim ou Não)");
            if (string.TryParse(Console.ReadLine(), out string continuar));
        }
        break;
    }
    else
    {
        Console.WriteLine("Pergunta inválida. Digite exatamente o número da pergunta e tente novamente");
    }
} while (true);

