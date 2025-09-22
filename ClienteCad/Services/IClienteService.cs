using ClienteCad.Models;
using ClienteCad.Models.DTOs;

namespace ClienteCad.Services
{
    public interface IClienteService
    {
        Task<List<Cliente>> ListarClienteslientesAsync();
        Task<Cliente?> ClientePorId(int id);
        Task<Cliente> CadastrarCliente(ClienteCreateDto clienteDto);
        Task<Cliente?> AtualizarCliente(int id, ClienteUpdateDto clienteDto);
        Task<bool> ExcluirCadastro(int id);

    }
}
