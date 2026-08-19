using CrudBanco.Models.Globals;
using Microsoft.AspNetCore.Mvc;

namespace CrudBanco.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ContaController : ControllerBase
    {
        public ContaController()
        {
            
        }


        [HttpPost("CriarContaCorrente")]
        public IActionResult AbrirContaCorrente([FromBody] ContaCorrente conta, [FromHeader] string cpf)
        {
            if (conta is null)
                return BadRequest();

            var cliente = Globals.banco.BuscarCliente(cpf);

            if (cliente is null)
                return NotFound("Cliente não encontrado");

            cliente.AdicionarConta(conta);
            return Ok("Conta corrente aberta com sucesso");
        }

        [HttpPost("CriarContaPoupanca")]
        public IActionResult AbrirContaPoupanca([FromBody] ContaPoupanca conta, [FromHeader] string cpf)
        {
            if (conta is null)
                return BadRequest();

            var cliente = Globals.banco.BuscarCliente(cpf);

            if (cliente is null)
                return NotFound("Cliente não encontrado");

            cliente.AdicionarConta(conta);
            return Ok("Conta poupança aberta com sucesso");
        }

        [HttpPost("Depositar")]
        public IActionResult Depositar([FromHeader] string cpf, [FromHeader] int numeroConta, [FromBody] decimal valor)
        {
            if (string.IsNullOrEmpty(cpf) || valor <= 0)
                return BadRequest();

            var cliente = Globals.banco.BuscarCliente(cpf);
            if (cliente is null)
                return NotFound("Cliente não encontrado");

            var conta = cliente.BuscarConta(numeroConta);
            if (conta is null)
                return NotFound("Conta não encontrada");

            conta.Depositar(valor);
            return Ok("Depósito realizado com sucesso");
        }

        [HttpPost("Sacar")]
        public IActionResult Sacar([FromHeader] string cpf, [FromHeader] int numeroConta, [FromBody] decimal valor)
        {
            try
            {
                if (string.IsNullOrEmpty(cpf) || valor <= 0)
                    return BadRequest();

                var cliente = Globals.banco.BuscarCliente(cpf);
                if (cliente is null)
                    return NotFound("Cliente não encontrado");

                var conta = cliente.BuscarConta(numeroConta);
                if (conta is null)
                    return NotFound("Conta não encontrada");

                conta.Sacar(valor);
                return Ok("Saque realizado com sucesso");
            }
            catch (SaldoInsuficienteException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("ConsultarSaldo")]
        public IActionResult ConsultarSaldo([FromHeader] int numeroConta) 
        {
            var conta = Globals.banco.BuscarConta(numeroConta);

            if (conta is null)
                return NotFound("Conta não encontrada");

            return Ok(conta.Saldo);
        }

        [HttpGet("ListarContas")]
        public IActionResult ListarContas([FromHeader] string cpf)
        {
            var cliente = Globals.banco.BuscarCliente(cpf);
            if (cliente is null)
                return NotFound("Cliente não encontrado");

            return Ok(cliente.Contas);
        }
    }
}
