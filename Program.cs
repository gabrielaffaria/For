//Atividade 1:
/*
## Atv1 - Contagem crescente

Crie um programa que mostre os números de `1` até `20` usando `for`. 
(proíbido o uso de foreach ou qualquer outro tipo, é permitido somente o uso de for)

for (int i = 1; i <= 20; i++)
{
    Console.WriteLine(i);
}

*/


//Atividade 2:
/*Atv2 - Contagem decrescente
Crie um programa que mostre os números de `20` até `1` usando `for`. (proíbido o uso de foreach ou qualquer outro tipo, é permitido somente o uso de for)
    
for (int i = 20; i >= 1; i--)
{
    Console.WriteLine(i);
}
*/


//Atividade 3:
/*Atv3 — Números pares

Crie um programa que mostre os números pares de `2` até 
`20` usando `for`. (proíbido o uso de foreach ou qualquer outro tipo, é permitido somente o uso de for)

Exemplo de saída:
2
4
6
8
10
12
14
16
18
20

        for (int i = 2; i <= 20; i += 2)
{
    Console.WriteLine(i);
}
*/


//Atividade 4:
/*Atv4 - Tabuada
Crie um programa que peça um número ao usuário e mostre a tabuada desse número de `1` até 
`10`. (proíbido o uso de foreach ou qualquer outro tipo, é permitido somente o uso de for)


Console.Write("Digite um número para ver a tabuada: ");
int numero = int.Parse(Console.ReadLine()!);  
for (int i = 1; i <= 10; i++)
 {
    int resultado = numero * i;
    Console.WriteLine($"{numero} x {i} = {resultado}");
 }
 */


 //Atividade 5:
 /*Atv5 - Comparação entre estruturas

Escolha uma das atividades anteriores e resolva de duas formas:

- Uma usando `for`;
- Outra usando `while`.

Depois, escreva uma breve explicação dizendo qual das duas formas ficou mais organizada.

for (int i = 2; i <= 20; i += 2)
{
    Console.WriteLine(i);
}
int i = 2;
while (i <= 20)
{
    Console.WriteLine(i);
    i += 2;
}
*/