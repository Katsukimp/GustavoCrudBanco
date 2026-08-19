using CrudBanco.Models.Globals;
using Microsoft.AspNetCore.Mvc;

namespace CrudBanco.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClienteController : ControllerBase
    {
        public ClienteController()
        {
            
        }

        [HttpPost]
        public IActionResult CadastrarCliente([FromBody] Cliente cliente)
        {
            if (cliente == null)
                return BadRequest();

            Globals.banco.CadastrarCliente(cliente);
            return Ok();
        }

        [HttpGet]
        public IActionResult ListarClientes()
        {
            return Ok(Globals.banco.Clientes);
        }

        [HttpPatch]
        public IActionResult AtualizarNome([FromBody] Cliente cliente)
        {
            if (cliente == null)
                return BadRequest();

            Globals.banco.Clientes.FirstOrDefault(x => x.Cpf == cliente.Cpf)?.AlterarNome(cliente.Nome);
            return Ok();
        }
    }
}
