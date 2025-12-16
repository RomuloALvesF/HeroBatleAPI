using HeroBattle.Api.Services;
//Cria o “construtor” da aplicação é onde você configura tudo que a aplicação precisa antes de iniciar.
var builder = WebApplication.CreateBuilder(args);


//Adiciona os controllers ao projeto (as classes que vão receber requisições HTTP).
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi


//o ASP.NET Core vai criar um único objeto de BattleService e o mesmo objeto será usado por toda a aplicação
builder.Services.AddSingleton<BatalhaService>();

//Constrói a aplicação real, com tudo configurado.
var app = builder.Build();

// Configure the HTTP request pipeline.
//Só ativa documentação OpenAPI quando estiver no modo Desenvolvimento.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//Adiciona o middleware (software intermediário) de autorização, caso seus controllers tenham
app.UseAuthorization();

//Faz os controllers “entrarem no mapa” da aplicação — sem isso, nada funciona.
app.MapControllers();

//Inicia o servidor.
app.Run();
