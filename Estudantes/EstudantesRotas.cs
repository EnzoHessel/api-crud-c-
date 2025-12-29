using ApiCrud.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiCrud.Estudantes;

public static class EstudantesRotas
{
    public static void AddRotasEstudasntes(this WebApplication app)
    {
        var rotasEstudantes = app.MapGroup("estudantes");

        rotasEstudantes.MapPost("", async (AddEstudanteRequest request, AppDbContext context, CancellationToken ct) =>
        {
            var novoEstudante = new Estudante(request.Nome);
            var jaExiste = await context.Estudantes.AnyAsync(estudante => estudante.Nome == request.Nome, ct);

            if (jaExiste)
                return Results.Conflict("ja existe!");

            await context.Estudantes.AddAsync(novoEstudante, ct);
            await context.SaveChangesAsync(ct);

            var estudanteRetorno = new EstudanteDto(novoEstudante.Id, novoEstudante.Nome);

            return Results.Ok(estudanteRetorno);
        });

        rotasEstudantes.MapGet("", async ( AppDbContext context, CancellationToken ct) =>
        {
            var estudantes = await context
            .Estudantes
            .Where(estudante => estudante.Ativo)
            .Select(estudante => new EstudanteDto(estudante.Id, estudante.Nome))
            .ToListAsync(ct);

            return estudantes;
        });

        rotasEstudantes.MapPut("{id:guid}", async (Guid id, UpdateEstudanteRequest request,AppDbContext context, CancellationToken ct) =>
        {
            var estudante = await context.Estudantes
            .SingleOrDefaultAsync(estudante => estudante.Id == id, ct);

            if (estudante == null)
                return Results.NotFound();

            estudante.AtualizarNome(request.Nome);

            await context.SaveChangesAsync(ct);


            return Results.Ok(new EstudanteDto(estudante.Id, estudante.Nome));
        });

        rotasEstudantes.MapDelete("{id}", async (Guid id, AppDbContext context , CancellationToken ct) =>
        {
            var estudante = await context.Estudantes.SingleOrDefaultAsync(estudante => estudante.Id == id, ct);

            if (estudante == null)
                return Results.NotFound();

            estudante.Desativar();
            await context.SaveChangesAsync(ct);
            return Results.Ok();
        });
    }
}