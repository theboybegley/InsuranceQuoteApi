var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/quote", (int age, decimal vehicleValue, string postcode) =>
{
    var baseRate = 500m;
    var ageFactor = age < 25 ? 1.8m : age > 70 ? 1.4m : 1.0m;
    var valueFactor = vehicleValue / 10000m;
    var premium = baseRate * ageFactor * valueFactor;
    var risk = premium > 1000m ? "High" : premium > 500m ? "Medium" : "Low";

    return Results.Ok(new
    {
        Age = age,
        VehicleValue = vehicleValue,
        Postcode = postcode,
        AnnualPremium = Math.Round(premium, 2),
        RiskRating = risk
    });
});

app.Run();