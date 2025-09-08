namespace RevisaoOrientacaoObjeto
{
    public class Animal
    {
        public string Nome { get; set; }
        public DateTime DDn { get; set; }
        public decimal Altura { get; set; }
        public decimal Peso { get; set; }
        public bool Ativo { get; set; }
        public string Genero { get; set; }
        public string Raca { get; set; }
        public string Tipo { get; set; }
        //void n consegue retornar valor
        public void SeComunicar()
        {
            Console.WriteLine("Animal se comunicando");
        }
    }
}
