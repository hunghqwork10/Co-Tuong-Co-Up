using Co_Tuong_Co_Up.Server;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5002");
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy.AllowAnyOrigin()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

var games = new ConcurrentDictionary<string, XiangqiGame>();

app.MapGet("/", () => Results.Ok(new { status = "ok" }));

app.MapPost("/api/games", () =>
{
    var game = new XiangqiGame();
    var id = Guid.NewGuid().ToString();
    games[id] = game;
    return Results.Ok(new { gameId = id, state = game.GetState() });
});

app.MapGet("/api/games/{id}/state", (string id) =>
{
    if (!games.TryGetValue(id, out var game))
        return Results.NotFound();
    return Results.Ok(game.GetState());
});

app.MapPost("/api/games/{id}/select", (string id, [FromBody] SelectRequest req) =>
{
    if (!games.TryGetValue(id, out var game))
        return Results.NotFound();
    var valid = game.GetValidMoves(req.PieceId);
    return Results.Ok(new ValidMovesResponse { ValidMoves = valid });
});

app.MapPost("/api/games/{id}/move", (string id, [FromBody] MoveRequest req) =>
{
    if (!games.TryGetValue(id, out var game))
        return Results.NotFound();
    if (!game.TryMove(req.PieceId, req.TargetFile, req.TargetRank))
        return Results.BadRequest(new { error = "Invalid move" });
    return Results.Ok(game.GetState());
});

app.MapPost("/api/games/{id}/reset", (string id) =>
{
    if (!games.TryGetValue(id, out var game))
        return Results.NotFound();
    game.Reset();
    return Results.Ok(game.GetState());
});

app.Run();
