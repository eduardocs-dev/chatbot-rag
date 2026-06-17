using ChatBot.Service;
using ChatBot.Models;
using ChatBot.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient();

builder.Services.Configure<OllamaSettings>(
		builder.Configuration.GetSection("OllamaSettings"));

builder.Services.Configure<EmbeddingSettings>(
		builder.Configuration.GetSection("EmbeddingSettings"));

builder.Services.Configure<RagSettings>(
		builder.Configuration.GetSection("RagSettings"));

builder.Services.AddScoped<ChunkingService, DefaultChunkingService>();
builder.Services.AddScoped<SimilarityService, DefaultSimilarityService>();
builder.Services.AddScoped<IndexingService, DefaultIndexingService>();
builder.Services.AddScoped<EmbeddingService, DefaultEmbeddingService>();

builder.Services.AddSingleton<Documents>();
builder.Services.AddSingleton<DocumentRepository, DefaultDocumentRepository>();
builder.Services.AddSingleton<HistoryService, DefaultHistoryService>();
builder.Services.AddSingleton<FileService, DefaultFileService>();
builder.Services.AddScoped<ChatOrchestrator, DefaultChatOrchestrator>();
builder.Services.AddScoped<OllamaService, DefaultOllamaService>();
builder.Services.AddScoped<RagService, DefaultRagService>();
builder.Services.AddScoped<PromptBuilder, DefaultPromptBuilder>();
builder.Services.AddSingleton<HistoryRepository, DefaultHistoryRepository>();

builder.Services.AddControllers();

builder.Services.AddHttpClient();

var app = builder.Build();

if(app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();
app.Run();


