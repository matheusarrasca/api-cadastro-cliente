using ClienteCad.Models;
using ClienteCad.Models.DTOs;
using ClienteCad.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClienteCad.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        public ClienteController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }
        [HttpGet] public async Task<IActionResult> GetAll()
        {
            var cliente = await _clienteService.ListarClienteslientesAsync();

            var clientesDto = cliente.Select(c => new ClienteDto
            {
                Id = c.Id,
                Nome = c.Nome
            }).ToList();

            return Ok(clientesDto);
        }
        [HttpGet("{id}")] public async Task<IActionResult> GetById(int id)
        {
            var cliente = await _clienteService.ClientePorId(id);
            if (cliente == null)
                return NotFound("ID de cliente não encontrado");

            var clienteDto = new ClienteDto
            {
                Id = cliente.Id,
                Nome = cliente.Nome
            };

            return Ok(clienteDto);
        }
        [HttpPost] public async Task<IActionResult> CreatedCliente([FromBody] ClienteCreateDto clienteDto)
        {
            var novoCadastro = await _clienteService.CadastrarCliente(clienteDto);
            var novoClienteDto = new ClienteDto
            {
                Id = novoCadastro.Id,
                Nome = novoCadastro.Nome
            };
            return CreatedAtAction(nameof(GetById), new { id = novoClienteDto.Id }, novoClienteDto);
        }
        [HttpPut("{id}")] public async Task<IActionResult> UpdateById(int id, [FromBody] ClienteUpdateDto clienteDto)
        {
            var atualizado = await _clienteService.AtualizarCliente(id, clienteDto);
            if (atualizado == null)
                return BadRequest("Cadastro não encontrado");

            if (atualizado == null)
                return NotFound();

            return Ok("Cadastro atualizado");
        }
        [HttpDelete("{id}")] public async Task<IActionResult> DeleteById(int id)
        {
            var deletado = await _clienteService.ExcluirCadastro(id);
            if (!deletado)
                return NotFound("Error");

            return NoContent();
        }
    }
}
