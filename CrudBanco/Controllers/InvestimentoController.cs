using CrudBanco.Models.Globals;
using Microsoft.AspNetCore.Mvc;

namespace CrudBanco.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InvestimentoController : ControllerBase
    {
        public InvestimentoController()
        {
            
        }

        [HttpPost("criarCDB")]
        public IActionResult crirCDB([FromHeader] string cpf, [FromHeader] int numeroConta, [FromBody] Cdb cdb)
        {
            if(string.IsNullOrEmpty(cpf) || cdb is null)
                return BadRequest();

            var cliente = Globals.banco.BuscarCliente(cpf);

            if (cliente is null)
                return NotFound("Cliente não encontrado");

            var existeInvestimento = cliente.BuscarInvestimento(cdb.Codigo);
            if (existeInvestimento is not null)
                return Conflict("Investimento já existe");

            cliente.AdicionarInvestimento(cdb);
            cliente.BuscarConta(numeroConta)?.Debitar(cdb.ValorAplicado);
            return Ok("CDB criado com sucesso para o cliente");
        }

        [HttpPost("criarTesouroDireto")]
        public IActionResult criarTesouroDireto([FromHeader] string cpf, [FromHeader] int numeroConta, [FromBody] TesouroDireto tesouroDireto)
        {
            if (string.IsNullOrEmpty(cpf) || tesouroDireto is null)
                return BadRequest();

            var cliente = Globals.banco.BuscarCliente(cpf);

            if (cliente is null)
                return NotFound("Cliente não encontrado");

            var existeInvestimento = cliente.BuscarInvestimento(tesouroDireto.Codigo);
            if (existeInvestimento is not null)
                return Conflict("Investimento já existe");

            cliente.AdicionarInvestimento(tesouroDireto);
            cliente.BuscarConta(numeroConta)?.Debitar(tesouroDireto.ValorAplicado);
            return Ok("Tesouro Direto criado com sucesso para o cliente");
        }

        [HttpPost("aplicarRendimento")]
        public IActionResult AplicarRendimento([FromHeader] string cpf, [FromHeader] int numeroConta, [FromHeader] int numeroInvestimento)
        {
            if (string.IsNullOrEmpty(cpf))
                return BadRequest();

            var cliente = Globals.banco.BuscarCliente(cpf);
            if (cliente is null)
                return NotFound("Cliente não encontrado");

            var conta = cliente.BuscarConta(numeroConta);
            if (conta is null)
                return NotFound("Conta não encontrada");

            var investimento = cliente.BuscarInvestimento(numeroInvestimento);
            investimento?.AplicarRendimento();
            return Ok("Rendimento aplicado com sucesso");
        }

        [HttpPost("resgatarInvestimento")]
        public IActionResult ResgatarInvestimento([FromHeader] string cpf, [FromHeader] int numeroConta, [FromHeader] int numeroInvestimento, [FromHeader] decimal valor)
        {
            if(string.IsNullOrEmpty(cpf) || valor <= 0)
                return BadRequest();

            var cliente = Globals.banco.BuscarCliente(cpf);
            if (cliente is null)
                return NotFound("Cliente não encontrado");

            var conta = cliente.BuscarConta(numeroConta);
            if (conta is null)
                return NotFound("Conta não encontrada");

            var investimento = cliente.BuscarInvestimento(numeroInvestimento);
            if (investimento is null)
                return NotFound("Investimento não encontrado");

            if (investimento.ValorAplicado < valor)
                return BadRequest("Valor a ser resgatado é maior que o valor aplicado no investimento");

            var resgatavel = investimento as IResgatavel;
            resgatavel?.Resgatar(valor);
            conta.Depositar(valor);
            return Ok("Resgate realizado com sucesso");
        }

        [HttpGet("listarInvestimento")]
        public IActionResult ListarInvestimentos([FromHeader] string cpf)
        {
            var cliente = Globals.banco.BuscarCliente(cpf);
            if (cliente is null)
                return NotFound("Cliente não encontrado");

            return Ok(cliente.Investimentos);
        }

        [HttpDelete("removerInvestimento")]
        public IActionResult RemoverInvestimento([FromHeader] string cpf, [FromHeader] int numeroInvestimento)
        {
            var cliente = Globals.banco.BuscarCliente(cpf);
            if (cliente is null)
                return NotFound("Cliente não encontrado");

            var investimento = cliente.BuscarInvestimento(numeroInvestimento);
            if (investimento is null)
                return NotFound("Investimento não encontrado");

            cliente.RemoverInvestimento(numeroInvestimento);
            return Ok("Investimento removido com sucesso");
        }
    }
}
