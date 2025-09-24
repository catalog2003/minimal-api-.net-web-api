using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

var Items = new List<Item>();
var nextid = 1;
app.MapGet("/items", () => Items);

app.MapGet("/items/{id}", (int id) =>
    {
    Item? Found = null;
    foreach (var i in Items)
    {
        if(i.Id == id)
        {
            Found = i;
            break;
        }
    }
    return Found is not null? Results.Ok(Found) : Results.NotFound();
    });

app.MapPost("/items", (Item item) => { 
          item.Id = nextid++;
          Items.Add(item);
          return Results.Created($"/items/{item.Id}", item);
              });

app.MapPut("/items/{id}", (int id, Item updatedItem) =>
{
    Item? found = null;
    foreach (var i in Items)
    {
        if (i.Id == id)
        {
            found = i;
            break;
        }
    }

    if (found == null) return Results.NotFound();

    found.Name = updatedItem.Name;
    return Results.Ok(found);
});

app.MapDelete("/items/{id}", (int id) =>
{
    Item? found = null;
    foreach (var i in Items)
    {
        if (i.Id == id)
        {
            found = i;
            break;
        }
    }
    if (found == null) return Results.NotFound();

    {
        Items.Remove(found);
        return Results.NoContent();
    }



});

app.Run();
record Item
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}





