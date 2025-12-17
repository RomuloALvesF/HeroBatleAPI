using Microsoft.AspNetCore.Mvc;
using HeroBattle.Api.Services;
namespace HeroBattle.Api.Controllers;


// Aqui estamos herdando de ControllerBase, que é uma classe nativa do ASP.NET Core
// que já possui recursos prontos para criação de controllers de API (respostas HTTP, rotas, etc.)
public class BattleController : ControllerBase
{

    private readonly BattleService _battleService;


    public BattleController(BattleService battleService)
    {

        _battleService = battleService;
    }

    [HttpGet("/status")]
    public ActionResult statusBattle() 
    {
        var status = _battleService.statusBattle();
        return Ok(status); 
    }

    [HttpPost("/atakHero")]
    public ActionResult atakHero()
    {
        var atakHero = _battleService.atakHero();
        return Ok(atakHero);
    }
    [HttpPost("/monsterAtak")]
    public ActionResult monsterAtak()
    {
        var atakMonster = _battleService.monsterAtak();
        return Ok(atakMonster);
    }

    [HttpPost("/reset")]
    public ActionResult resetBattle()
    {
        var resetBattle = _battleService.resetBattle();
        return Ok(resetBattle);
    }


}
