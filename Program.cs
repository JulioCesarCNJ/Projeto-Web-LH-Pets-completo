using Projeto_Web_Lh_Pets_versao_1;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseStaticFiles();

app.MapGet("/index", (HttpContext contexto)=> {
	contexto.Response.Redirect("index.html", false);
});

app.MapGet("/", () => "Projeto Web – LH Pets versão 1");

// Instancia a classe Banco para acessar os dados
Banco dba = new Banco();
app.MapGet("/listaClientes", (HttpContext contexto) =>{
	contexto.Response.WriteAsync(dba.GetListaString());
});

app.Run();
