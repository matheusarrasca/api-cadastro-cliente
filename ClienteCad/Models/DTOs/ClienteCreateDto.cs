namespace ClienteCad.Models.DTOs
{
    public class ClienteCreateDto
    {
        public string CPF { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }
        public string Profissao { get; set; } = string.Empty;
    }
}
