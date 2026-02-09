// Revisao

//atividade 1 - revisao

// using System.Diagnostics.Contracts;

// Console.WriteLine("digite o nome da primeira pessoa");
// string nome1 = Console.ReadLine();

// Console.WriteLine("digite a idade da primeira pessoa");
// int idd1 = int.Parse(Console.ReadLine());

// Console.WriteLine("digite o nome da segunda pessoa");
// string nome2 = Console.ReadLine();

// Console.WriteLine("digite a idade da primeira pessoa");
// int idd2 = int.Parse(Console.ReadLine());

// if (idd1 > idd2)
// {
//     Console.WriteLine($"A mais velha é {nome1}");
// }
// else if (idd2 > idd1)
// {
//     Console.WriteLine($"A pessoa mais velha é {nome2}");
// }

// --------------------------------------------------------------------

//atividade 2 - revisao

// using System.Diagnostics.CodeAnalysis;
// using System.Net.Mail;

// Console.WriteLine("digite seu usuario ");
// string u = Console.ReadLine();

// Console.WriteLine("digite sua senha");
// string s = Console.ReadLine();

// int cont = 0;

// if (u == "admin" && s == "1234")
// {
//     Console.WriteLine("usuario logado");
// }
// else
// {
//     Console.WriteLine("tente novamente!");

//     while (u != "admin" || s != "1234")
//     {
//         cont++;
//         Console.WriteLine("usuario ou senha invalidos, tente novamente");
//         s = Console.ReadLine();
//         u = Console.ReadLine();

//         if (cont == 3)
//         {
//             break;
//         }
//         if (cont == 3)
//         {
//             Console.WriteLine("usuario bloqueado");
//         }
//         else
//         {
//             Console.WriteLine("usuario logado");
//         }
//     }
//     Console.WriteLine("usuario logado");
// }

// --------------------------------------------------------------------

// Questoes 

// 1. Entrada, Processamento e Saída

// a. 

// Console.WriteLine("digite o primeiro numero a ser calculado");
// double n1 = double.Parse(Console.ReadLine());

// Console.WriteLine("digite o segundo numero a ser calculado");
// double n2 = double.Parse(Console.ReadLine());

// double soma = n1 + n2;
// double subtracao = n1 - n2;
// double multiplicacao = n1 * n2;
// double divisao = n1 / n2;

// Console.WriteLine($" Soma: {soma} \n Subtracao: {subtracao} \n Multiplicacao: {multiplicacao} \n Divisao: {divisao}");


// --------------------------------------------------------------------

// b. 

// Console.WriteLine("digite um numero");
// int num = int.Parse(Console.ReadLine());

// double dobro = num * num;
// double triplo = num * 3;

// Console.WriteLine($" Dobro: {dobro} \n Triplo: {triplo}");

// --------------------------------------------------------------------

// c.

// Console.WriteLine("digite seu nome");
// string nome = Console.ReadLine();

// Console.WriteLine($" seja bem vindo {nome}");

// --------------------------------------------------------------------

// d. 

// Console.WriteLine("Digite sua idade: ");
// int idd = int.Parse(Console.ReadLine());

// int dezAnos = idd + 10;

// Console.WriteLine($"Sua idade daqui dez anos é {dezAnos}");

// --------------------------------------------------------------------

// 2. Estruturas Condicionais (if / else)

// a. 

// Console.WriteLine("digite um numero e verifique se é par ou ímpar");
// double num = double.Parse(Console.ReadLine());

// if ( num % 2 == 0)
// {
//     Console.WriteLine("seu numero é par");
// }
// else
// {
//     Console.WriteLine("seu numero é impar");
// }

// --------------------------------------------------------------------

// b. 

// Console.WriteLine("digite o primeiro numero");
// double n1 = double.Parse(Console.ReadLine());

// Console.WriteLine("digite o segundo numero");
// double n2 = double.Parse(Console.ReadLine());

// if (n1 > n2)
// {
//     Console.WriteLine($"maior numero é o primeiro ({n1})");
// }
// else if (n2 > n1)
// {
//     Console.WriteLine($"maior numero é o segundo ({n2})");
// }
// else
// {
//     Console.WriteLine($"numeros iguais");
// }

// --------------------------------------------------------------------

// c. 

// Console.WriteLine("digite sua nota escolar final: ");
// double notaFinal = double.Parse(Console.ReadLine());

// if (notaFinal > 6)
// {
//     Console.WriteLine("aprovado");
// }
// else if (notaFinal == 5)
// {
//     Console.WriteLine("recuperacao");
// }
// else if (notaFinal < 6)
// {
//     Console.WriteLine("reprovado");
// }

// --------------------------------------------------------------------

// d. 

// Console.WriteLine("digite sua idade");
// int idd = int.Parse(Console.ReadLine());

// if (idd < 18)
// {
//     Console.WriteLine("menor de idade");
// }
// else if (idd > 18)
// {
//     Console.WriteLine("adulta");
// }
// else if (idd > 60)
// {
//     Console.WriteLine("idosa");
// }

// --------------------------------------------------------------------

// e. 

// Console.WriteLine("digite um numero e veja se é positivo, negativo ou zero");
// double num = double.Parse(Console.ReadLine());

// if (num > 0)
// {
//     Console.WriteLine("positivo");
// }
// else if (num < 0)
// {
//     Console.WriteLine("negativo");
// }
// else if (num == 0)
// {
//     Console.WriteLine("zero");
// }

// --------------------------------------------------------------------

// 3. Estruturas de Repetição (for / while)

// a.

// for (int i = 1; i < 11; i++)
// {
//     Console.WriteLine(i);
// }

// --------------------------------------------------------------------

// b. 

// for (int i = 1; i < 51; i++)
// {
//     if(i % 2 == 0)
//     {
//         Console.WriteLine($"par: \n {i}");
//     }
// }

// --------------------------------------------------------------------

// c. 

// Console.WriteLine("digite um numero e veja sua tabuada");
// int tab = int.Parse(Console.ReadLine());

// for (int i = 0; i <= 10; i++)
// {
//     Console.WriteLine($"{tab} * {i} = {tab * i}");
// }

// --------------------------------------------------------------------

// d.

// using System.Globalization;
// using System.Runtime.InteropServices;

// double n = -10000000000;
// double num = 0;
// double soma = 0;

// while (n != 0)
// {
//     Console.WriteLine("digite numero - 0 para mostrar soma de todos numeros digitados");
//     num = double.Parse(Console.ReadLine());
//     if (num != 0)
//     {
//         soma += num;
//     }
//     else
//     {
//         break;
//     }
// }

// Console.WriteLine($"a soma dos numeros é {soma}");

// --------------------------------------------------------------------

// e.

// int p = 0;

// for (int i = 1; i <= 5; i++)
// {
//     Console.WriteLine($"digite o {i}º numero");
//     int n = int.Parse(Console.ReadLine());

//     if(n > 0)
//     {
//         p++;
//     }
// }

// Console.WriteLine($"Quantidade de positivos: {p}");

// --------------------------------------------------------------------

// 4. Estrutura de Decisão Múltipla (switch / case)

//a. 

// Console.WriteLine("digite o primeiro numero");
// double n1 = double.Parse(Console.ReadLine());

// Console.WriteLine("digite o segundo numero");
// double n2 = double.Parse(Console.ReadLine());

// Console.WriteLine("MENU: \n1.Somar \n2.Subtrair \n3.Multiplicar \n4.Dividir");
// int opcao = int.Parse(Console.ReadLine());

// switch (opcao)
// {
//     case 1:
//         double soma = n1 + n2;
//         Console.WriteLine($"a soma dos numeros é {soma}");
//         break;

//     case 2:
//         double subtracao = n1 - n2;
//         Console.WriteLine($"a subtracao dos numeros é {subtracao}");
//         break;

//     case 3:
//         double multiplicacao = n1 * n2;
//         Console.WriteLine($"a subtracao dos numeros é {multiplicacao}");
//         break;

//     case 4:
//         double divisao = n1 / n2;
//         Console.WriteLine($"a subtracao dos numeros é {divisao}");
//         break;

//     default:
//         Console.WriteLine("opcapo invalida");
//         break;

// }

// --------------------------------------------------------------------

// b.

// Console.WriteLine("digite um numero de 1 ate 7 e descubra qual é o dia da semana");
// int n = int.Parse(Console.ReadLine());

// Console.WriteLine("MENU: \n1 \n2 \n3 \n4 \n5 \n6 \n7");
// int escolha = int.Parse(Console.ReadLine());

// switch (escolha)
// {
//     case 1: 
//     Console.WriteLine("Domingo");
//     break;

//  case 2: 
//     Console.WriteLine("Segunda-feira");
//     break;

//      case 3: 
//     Console.WriteLine("Terca-feira");
//     break;

//      case 4: 
//     Console.WriteLine("Quarta-feira");
//     break;

//      case 5: 
//     Console.WriteLine("Quinta-feira");
//     break;

//      case 6: 
//     Console.WriteLine("Sexta-feira");
//     break;

//  case 7: 
//     Console.WriteLine("Sábado");
//     break;

//     default:
//     Console.WriteLine("opcao invalida");
//     break;

// }

// --------------------------------------------------------------------

// c.

Console.WriteLine("digite o codigo da categoria do produto");
int escolha = int.Parse(Console.ReadLine());

switch (escolha)
{
    case 1:
        Console.WriteLine("1–Alimento");
        break;

    case 2:
        Console.WriteLine(" 2–Bebida");
        break;

    case 3:
        Console.WriteLine("3–Limpeza");
        break;

    default:
            Console.WriteLine("opcao invalida");
            break;

}