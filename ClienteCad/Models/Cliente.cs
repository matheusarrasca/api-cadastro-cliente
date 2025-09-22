namespace ClienteCad.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string CPF { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }
        public string Profissao { get; set; } = string.Empty;
    }
}
