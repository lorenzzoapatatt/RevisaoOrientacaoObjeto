using RevisaoOrientacaoObjeto;
var pessoa = new Pessoa("heatinger");
Console.WriteLine("Bem Vindo! " + pessoa.Nome);

pessoa.Ativo = true;

pessoa.AtualizarNome("helena");
Console.WriteLine("Agora voce é " + pessoa.Nome);

var cachorro = new Cachorro();
cachorro.Nome = "rex";
Console.WriteLine("O nome do cachorro é " + cachorro.Nome);

var animal = new Animal();
animal.SeComunicar();


