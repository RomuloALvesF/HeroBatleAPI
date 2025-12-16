using HeroBattle.Api.Model;
using Microsoft.AspNetCore.Mvc;
namespace HeroBattle.Api.Services;

public class BatalhaService
{
    // Criamos instâncias de HeroModel e MonsterModel para usar dentro do service
    // O get e set permitem acessar e modificar essas propriedades.
    public HeroModel heroModel { get; set; } = new HeroModel();
    public MonsterModel monsterModel { get; set; } = new MonsterModel();


    public string atakHero()
    {
        int atakMonster = new Random().Next(1,11);
        heroModel.heroLife -= atakMonster;
        return $"Hero was {atakMonster} now he has {heroModel.heroLife} ";
    }

    public string monsterAtak()
    {
        int atakHero = new Random().Next(1,11);
        monsterModel.MonsterLife -= atakHero;
        return $"Hera was {atakHero} now he has {monsterModel.MonsterLife}";
    }

    


}
