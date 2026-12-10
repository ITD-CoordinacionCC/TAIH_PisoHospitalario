var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Estructura base del módulo Piso Hospitalario (PH). Los endpoints llegan en la parte 3.
app.MapGet("/", () => "Piso Hospitalario (PH) - puerto 5106");

app.Run();
