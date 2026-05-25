
using GENAI.Plugins;
using Microsoft.SemanticKernel;

namespace GENAI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.


            builder.Services.AddKernel();

            // Note: gpt-4o-mini supports vision, which is necessary to read images

            builder.Services.AddOpenAIChatCompletion
                ("gpt-4o-mini", apiKey: builder.Configuration["OpenAI:ApiKey"], serviceId: "openApi");

            builder.Services.AddMemoryCache();
            builder.Services.AddSingleton<History.ManageHistory>();

            // Register the RepairPlugin as a Singleton
            builder.Services.AddSingleton<RepairPlugin>();


            //new Service
            builder.Services.AddOpenAITextEmbeddingGeneration("text-embedding-3-small", apiKey: builder.Configuration["OpenAI:ApiKey"], serviceId: "openaiembedding");

            builder.Services.AddQdrantVectorStore(host: "e459a0cc-f3bf-480d-91ed-c1dfe029001f.us-west-1-0.aws.cloud.qdrant.io",
               port: 6334,

               apiKey: "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJhY2Nlc3MiOiJtIiwic3ViamVjdCI6ImFwaS1rZXk6NThjYmJlMjUtYThjNS00ODU0LTgwN2UtYzZkOTIxNzJkMWUwIn0.uBKF1-5JUrmjqI7b_Y2SP-wRibQdBHlnxaQmyXfn00o"
            );

            



            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            













            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();
            app.UseCors();

            app.Run();
        }
    }
}
