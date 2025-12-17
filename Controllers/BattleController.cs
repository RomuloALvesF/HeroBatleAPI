using Microsoft.AspNetCore.Mvc;
using HeroBattle.Api.Services;
namespace HeroBattle.Api.Controllers;


// Aqui estamos herdando de ControllerBase, que é uma classe nativa do ASP.NET Core
// que já possui recursos prontos para criação de controllers de API (respostas HTTP, rotas, etc.)
public class BattleController : ControllerBase
{
    // Aqui estamos declarando uma dependência do tipo BattleService.
    // O readonly garante que essa variável só receba valor uma vez,
    // normalmente no construtor, evitando que ela seja alterada depois.
    private readonly BattleService _battleService;

    // Aqui o BattleService é recebido via Injeção de Dependência.
    // O ASP.NET Core cria a instância automaticamente e passa para o construtor.
    public BattleController(BattleService battleService)
    {
        // Aqui estamos atribuindo a instância recebida ao campo privado.
        // Como é readonly, essa atribuição não poderá ser feita novamente.
        _battleService = battleService;
    }

    [HttpGet("/status")]
    public ActionResult statusBattle()
    {
        var status = _battleService.statusBattle();
        return Ok(status);
    }


}
