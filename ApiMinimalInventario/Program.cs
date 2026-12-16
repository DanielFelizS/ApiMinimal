using ApiMinimalInventario.Contexts;
using ApiMinimalInventario.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<ApplicationDbContext>(opt => 
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

var message = builder.Configuration.GetValue<string>("mensaje");
app.MapGet("/mensaje", () => message);

app.MapPost("/people", async (Person person, ApplicationDbContext context) =>
{
    context.Add(person);
    await context.SaveChangesAsync();
    return TypedResults.Ok(person);

    //return CreatedAtRoute();
});

app.MapGet("/people", async (ApplicationDbContext context) =>
{
    //return context.People.ToListAsync();
    var people = await context.People.ToListAsync();
    return TypedResults.Ok(people);

});

app.MapGet("/people/{id:int}", async Task<Results<Ok<Person>, NotFound>> (int id, ApplicationDbContext context) =>
{
    var person = await context.People.FirstOrDefaultAsync(p => p.Id == id);
    //context.(person);
    //return person;
    return TypedResults.Ok(person);
});

app.MapPut("/people/{id:int}", async (int id, ApplicationDbContext context, Person people) =>
{
    var person = await context.People.FirstOrDefaultAsync(x => x.Id == id);

    var result = new Person
    {
        Id = people.Id,
        Name = people.Name
    };

    context.Update(result);
    context.SaveChangesAsync();

    return result;
});

app.MapDelete("/people/{id:int}", async (int id, ApplicationDbContext context) =>
{
    var person = await context.People.Where(p => p.Id == id).ExecuteDeleteAsync();

    //context.Remove(person);
    //context.SaveChangesAsync();

    return person;
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
