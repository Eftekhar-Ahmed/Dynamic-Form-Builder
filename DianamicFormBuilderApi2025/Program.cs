
using ApiClassService;
using DianamicFormBuilderApi2025;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Text;
using System.Xml.Linq;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddRequestTimeouts();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "JwtBearer";
    options.DefaultChallengeScheme = "JwtBearer";
}).AddJwtBearer("JwtBearer", jwtoptions =>
{
    jwtoptions.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidIssuer = ApiConst.Issuer,
        ValidAudience = ApiConst.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ApiConst.key)),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true
    };
});
builder.Services.AddAuthorization();
var app = builder.Build();

//Configure start 
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.UseRequestTimeouts();

app.MapPost("/api/Jwt", async (JwtTokenUser model) =>
{
    return Results.Created("abc", await new ApiConst().CreateToken(model));
}).AllowAnonymous();


app.MapPost("/api/dbAsyncRequest", async ([FromBody] Object _Obj1) =>
{
    try
    {
        var base64EncodedBytes = System.Convert.FromBase64String(_Obj1.ToString());
        var utfStr1 = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        var pap1 = JsonConvert.DeserializeObject<ApiAccParms>(utfStr1.ToString());

        var ds1 = await new ApiDataService(pap1a: pap1).GetDataSetAsync();
        string JsonDs1 = JsonConvert.SerializeObject(ds1, Newtonsoft.Json.Formatting.Indented);
        JsonDs1 = ApiUtility.StrCompress(JsonDs1);
        return Results.Ok(JsonDs1);
    }
    catch (global::System.Exception ex)
    {
        return Results.NotFound();
    }
}).RequireAuthorization().WithRequestTimeout(TimeSpan.FromMinutes(10));// new TimeSpan(0,10,0)); // .AllowAnonymous();
app.Run();

