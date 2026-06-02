// See https://aka.ms/new-console-template for more information
// OK 1.Criar e Inicializar: Instancie uma lista de strings chamada catalogo e adicione três itens: "Hambúrguer Especial", "Batata Rústica" e "Refrigerante Artesanal".
// OK 2.Mostrar na Tela (Início): Use um laço foreach para listar esses três produtos no console.
// OK 3.Mudar a Lista (Inserir e Remover): * Adicione o item "Pizza Quatro Queijos" exatamente no início da lista (índice 0).
// OK 1. Remova o item "Refrigerante Artesanal" buscando diretamente pelo nome dele.
// OK 4.Buscar e Validar:
// ok 1. Verifique se "Batata Rústica" está na lista (retornando True ou False).
// ok 2. Descubra e mostre qual é a posição (índice) atual da "Pizza Quatro Queijos".
// 5.Mostrar na Tela (Final) e Contar: Use um laço for tradicional para exibir a lista atualizada com seus respectivos índices e, no fim, mostre
// o total de itens usando a propriedade Count.

using System.Collections.Generic;

List<string> catalogo = new List<string>();
catalogo.Add("Hambúrguer Especial");
catalogo.Add("Batata Rústica");
catalogo.Add("Refrigerante Artesanal");


Console.WriteLine("");
Console.WriteLine("\nVEJA NOSSÓ CATÁLOGO");

Console.WriteLine(new string('-',50));
foreach (string p in catalogo)
{
Console.WriteLine(p);
}   

Console.WriteLine("");
Console.WriteLine(new string('-',50));
Console.WriteLine("");

Console.WriteLine("digite o item a ser add:");
catalogo.Insert(0,Console.ReadLine()!);

Console.WriteLine("");
Console.WriteLine(new string('-',50));
Console.WriteLine("");

Console.WriteLine("digite o item a ser removido:");
catalogo.Remove(Console.ReadLine()!);
Console.WriteLine("");

foreach (string p in catalogo)
{
Console.WriteLine(p);
}   

Console.WriteLine("");
Console.WriteLine("DIGITE O NOME DO PRODUTO PARA VERIFICAR SE TEMOS");
bool existe = catalogo.Contains(Console.ReadLine()!);
Console.WriteLine(existe);

Console.WriteLine("");
Console.WriteLine(new string('-',50));
Console.WriteLine("");

Console.WriteLine("");
Console.WriteLine("digite o nome 'Pizza Quatro Queijos' para saber onde está o indice");
int posicao = catalogo.IndexOf(Console.ReadLine()!);
Console.WriteLine(posicao);

Console.WriteLine("");
Console.WriteLine(new string('-',50));
Console.WriteLine("");


for (int i = 0; i < catalogo.Count; i++)
{
int indice = catalogo.IndexOf(catalogo[i]);
Console.WriteLine($"posição {indice} {catalogo[i]}");
}