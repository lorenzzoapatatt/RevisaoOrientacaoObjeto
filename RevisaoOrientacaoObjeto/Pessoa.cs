namespace RevisaoOrientacaoObjeto
{
    public class Pessoa : Animal
    {
        //construtor de Pessoa
        public Pessoa(string nome)
        {
            Nome = nome;
        }
        public string Nome { get; private set; }
        public string Sobrenome { get; set; }
        public string Cpf { get; set; }
        public string Rg { get; set; }
        public void AtualizarNome(string nome)
        {
            if (!string.IsNullOrEmpty(nome) && nome.Length>= 3)
            {
                Nome = nome;
            }
        }
    }
}
