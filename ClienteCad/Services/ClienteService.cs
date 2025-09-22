using ClienteCad.Data;
using ClienteCad.Models;
using ClienteCad.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ClienteCad.Services
{
    public class ClienteService : IClienteService
    {
        private readonly AppDbContext _context;

        public ClienteService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Cliente>> ListarClienteslientesAsync()
        {
            return await _context.clientes.ToListAsync();
        }
        public async Task<Cliente?> ClientePorId(int id)
        {
            return await _context.clientes.FindAsync(id);
        }
        public async Task<Cliente> CadastrarCliente(ClienteCreateDto clienteDto)
        {
            if (string.IsNullOrEmpty(clienteDto.Nome))
                throw new Exception("Cliente invalido");

            var cliente = new Cliente
            {
                Nome = clienteDto.Nome,
                CPF = clienteDto.CPF,
                Idade = clienteDto.Idade,
                Profissao = clienteDto.Profissao
            };

            _context.Add(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }
        public async Task<Cliente?> AtualizarCliente(int id, ClienteUpdateDto clienteDto)
        {
            var clienteCadastrado = await _context.clientes.FindAsync(id);
            if (clienteCadastrado == null)
                return null;

            clienteCadastrado.Nome = clienteDto.Nome;
            clienteCadastrado.Idade = clienteDto.Idade;
            clienteCadastrado.Profissao = clienteDto.Profissao;

            await _context.SaveChangesAsync();

            return clienteCadastrado;
        }
        public async Task<bool> ExcluirCadastro(int id)
        {
            var cliente = await _context.clientes.FindAsync(id);
            if (cliente == null)
                return false;
            _context.Remove(cliente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
