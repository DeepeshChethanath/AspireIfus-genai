using AspireIfus_ApiService.Endpoints;
using AspireIfus_ApiService.Infrastructure;
using AspireIfus_ApiService.Services;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;
using AspireIfus_ApiService.Models;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var credential = new ApiKeyCredential(builder.Configuration["GitHubModels:Token"] ?? throw new InvalidOperationException("Missing configuration: GitHubModels:Token."));
var options = new OpenAIClientOptions()
{
    Endpoint = new Uri("https://models.github.ai/inference")
};

var openAiClient = new OpenAIClient(credential, options);

var chatClient =
    openAiClient.GetChatClient("openai/gpt-4o-mini").AsIChatClient(); 

var embeddingGenerator =
    openAiClient.GetEmbeddingClient("openai/text-embedding-3-small").AsIEmbeddingGenerator();

builder.Services.AddChatClient(chatClient);
builder.Services.AddEmbeddingGenerator(embeddingGenerator);

// Add Vector DB Search Operations
builder.AddQdrantClient("vectordb");
builder.Services.AddQdrantCollection<ulong, ProjectVector>("project-vectors");


// Add services to the container.
builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<ProjectAIService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapProjectEndpoints();

app.Run();

