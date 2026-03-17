# Lista de Exercícios

## Projeto

Desenvolvido durante o curso Fullstack da [Academia do Programador](https://www.academiadoprogramador.net) 2026

## Introdução

Implementação completa da Lista de Exercícios de Lógica de Programação incluindo input/output, estruturas de decisão e repetição.

## Exercícios

**Entrada, Processamento e Saída de Dados**

1. Crie um programa para calcular o volume de uma caixa retangular
2. Crie um programa para calcular o volume de um Cilindro
3. Crie um programa que calcule o consumo de combustível por quilômetro percorrido em uma viagem. O
   programa deve solicitar ao usuário: - A quilometragem inicial do veículo no início da viagem. - A quilometragem final ao término da viagem. - A quantidade de combustível consumida durante a viagem (em litros).
4. Crie um programa para converter a temperatura da escala Celsius para a escala Fahrenheit
5. Crie um programa para calcular o salário total de um vendedor. Deverá ser informado o salário base e o total de
   vendas. A comissão é calculada com um percentual (informado pelo usuário) sobre o total de vendas.
6. Crie um programa para calcular a média harmônica das notas de um Aluno
7. Crie um programa para calcular a média ponderada de duas provas realizadas por um aluno
8. Crie um programa para verificar se um número é primo.
9. A imobiliária Imóbilis vende apenas terrenos retangulares. Faça um algoritmo para ler as dimensões de um
   terreno e depois exibir a área do terreno.
10. A padaria Hotpão vende uma certa quantidade de pães franceses e uma quantidade de broas a cada dia. Cada
    pãozinho custa R$ 0,12 e a broa custa R$ 1,50. Ao final do dia, o dono quer saber quanto arrecadou com a
    venda dos pães e broas (juntos), e quanto deve guardar numa conta de poupança (10% do total arrecadado).
    Você foi contratado para fazer os cálculos para o dono. Com base nestes fatos, faça um algoritmo para ler as
    quantidades de pães e de broas, e depois calcular os dados solicitados.
11. Escreva um algoritmo para ler o nome e a idade de uma pessoa, e exibir quantos dias de vida ela possui.
    Considere sempre anos completos, e que um ano possui 365 dias. Ex: uma pessoa com 19 anos possui 6935 dias
    de vida; veja um exemplo de saída: MARIA, VOCÊ JÁ VIVEU 6935 DIAS.
12. Faça um algoritmo para ler o salário de um funcionário e aumentá-lo em 15%. Após o aumento, desconte 8% de
    impostos. Imprima o salário inicial, o salário com o aumento e o salário final.

**Estruturas de Decisão**

13. Faça um algoritmo que leia os valores A, B, C e imprima na tela se a soma de A + B é menor que C.
14. Escreva um algoritmo que leia três valores inteiros e diferentes e mostre-os em ordem decrescente.
15. O IMC – Índice de Massa Corporal é um critério da Organização Mundial de Saúde para dar uma indicação sobre
    a condição de peso de uma pessoa adulta. A fórmula é IMC = peso / (altura) ². Elabore um algoritmo que leia o
    peso e a altura de um adulto e mostre sua condição de acordo com a listagem abaixo:

        IMC em adultos:

        - Abaixo de 18,5: Abaixo do peso
        - Entre 18,5 e 25: Peso normal
        - Entre 25 e 30: Acima do peso
        - Acima de 30: Obeso

16. Faça um algoritmo para receber um número qualquer e informar na tela se é par ou ímpar.
17. Faça um algoritmo que leia dois valores inteiros A e B, se os valores forem iguais deverá se somar os dois, caso
    contrário multiplique A por B. Ao final de qualquer um dos cálculos deve-se atribuir o resultado para uma
    variável C e mostrar seu conteúdo na tela.

**Estruturas de Repetição**

18. Escrever um algoritmo que gera e escreve os números ímpares entre 100 e 200.
19. Desenvolver um algoritmo que efetue a soma de todos os números ímpares que são múltiplos de três e que se
    encontram no conjunto dos números de 1 até 500.
20. Escrever um algoritmo que leia um valor para uma variável N de 1 a 10 e calcule a tabuada de N. Mostre a
    tabuada na forma: - 0 x N = 0, - 1 x N = 1N, - 2 x N = 2N, - ... - 10 x N = 10N.
21. Escreva um algoritmo que leia um valor inicial A e imprima a sequência de valores do cálculo de A! e o seu
    resultado.
    a. Ex: 5! = 5 X 4 X 3 X 2 X 1 = 120
    b. Pesquise sobre “fatorial”
22. Escreva um programa que leia um número e imprima a sequência de Fibonacci até esse número.
23. Escreva um programa que imprima os números de 1 a 100 em ordem crescente, substituindo os números
    múltiplos de 3 pela palavra &quot;Fizz&quot; e os múltiplos de 5 pela palavra &quot;Buzz&quot;. Para números que são múltiplos de
    ambos, use &quot;FizzBuzz&quot;.

## Como utilizar o programa

1. Clone o repositório ou baixe o código comprimido em .zip.
2. Abra o emulador de terminal e navegue até a pasta raiz.
3. Utilize o comando abaixo para restaurar as dependências do projeto.

   ```
   dotnet restore
   ```

4. Em seguida compile e execute o projeto com o comando:

   ```
   dotnet run --project Exercicio[Número do Exercício].ConsoleApp
   ```

## Requisitos

- .NET SDK 10.0