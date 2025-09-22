namespace ClienteCad.Models.DTOs
{
    public class ClienteUpdateDto
    {
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }
        public string Profissao { get; set; } = string.Empty;
    }
}
