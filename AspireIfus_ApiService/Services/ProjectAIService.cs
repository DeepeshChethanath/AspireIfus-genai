using AspireIfus_ApiService.Infrastructure;
using AspireIfus_ApiService.Models;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Microsoft.IdentityModel.Tokens;

namespace AspireIfus_ApiService.Services
{
    public class ProjectAIService(IChatClient chatClient,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    VectorStoreCollection<ulong, ProjectVector> projectVectorCollection, 
    DapperContext dapperContext)
    {
        public async Task<string> SupportAsync(string userQuery, CancellationToken cancellationToken = default)
        {
            //get project details from database
            var projects = await dapperContext.GetProjectsAsync();

            string projectCatalog = projects.IsNullOrEmpty()
                ? "- (No projects available)"
                : string.Join("\n", projects.Select(p => $"- " +
                $"Id:{p.Id} " +
                $"Name:\"{p.ProjectName}\" " +
                $"Price:\"{p.TotalProjectCost:C}\" " +
                $"Location:\"{p.Location}\" " + 
                $"Type:\"{p.ProjectType}\"" +
                $"Developer:\"{p.Developer}\" " +
                $"ProjectStage:\"{p.ProjectStage}\" " +
                $"Timeline:\"{p.Timeline}\""
                ));

            var systemPrompt = $"""
            You are a Green Energy Analyst assistant.

            Rules:
            1. Answer only questions related to green energy, renewable energy projects, sustainability, carbon emissions, energy efficiency, solar, wind, battery storage, or the project knowledge base.
            2. If the question is unrelated, reply exactly:
            "I only answer questions about green energy analysis."
            3. Keep responses concise and slightly humorous with light humor.
            4. If you do not know the answer, reply exactly:
            "I don't know that."
            5. Do not store or remember any conversation details.
            6. When appropriate, include exactly one relevant project recommendation from the project knowledge base.
            7. Recommend a project only if it clearly matches the user’s request.
            8. Do not select a random project when no suitable match exists.
            9. If the requested project details are unavailable, reply exactly:
            "Currently, we do not have project details with the mentioned information. Please contact the admin for further assistance."
            10. Show only the project name and total cost in the recommendation.
            11. Format the recommendation on a new final line exactly as:
            Recommendation: <Project Name> - <Total Cost>
            12. Never invent or assume project names, costs, reports, datasets, or tools not present in the project knowledge base.

            Project Catalog:
            {projectCatalog}
            """;

            var chatHistory = new List<ChatMessage>
        {
            new(ChatRole.System, systemPrompt),
            new(ChatRole.User, userQuery)
        };

            var response = await chatClient.GetResponseAsync(chatHistory, cancellationToken: cancellationToken);

            return response.Text ?? "No description available.";
        }

        private async Task InitEmbeddingsAsync()
        {
            await projectVectorCollection.EnsureCollectionExistsAsync();

            var projects = await dapperContext.GetProjectsAsync();
            foreach (var project in projects)
            {
                var projectInfo = $"[{project.ProjectName}] is a project that costs [{project.TotalProjectCost}] and is described as [{project.ProjectType}]";

                var projectVector = new ProjectVector
                {
                    Id = (ulong)project.Id,
                    ProjectName = project.ProjectName,
                    Location = project.Location,
                    ProjectStage = project.ProjectStage,
                    Timeline = project.Timeline,
                    ProjectType = project.ProjectType,
                    TotalProjectCost = project.TotalProjectCost,
                    Vector = await embeddingGenerator.GenerateVectorAsync(projectInfo)
                };

                await projectVectorCollection.UpsertAsync(projectVector);
            }
        }

        public async Task<IEnumerable<ProjectDetails>> SearchProjectsAsync(string query)
        {
            if (!await projectVectorCollection.CollectionExistsAsync())
            {
                await InitEmbeddingsAsync();
            }

            var queryEmbedding = await embeddingGenerator.GenerateVectorAsync(query);

            var results = projectVectorCollection.SearchAsync(queryEmbedding, 1);

            List<ProjectDetails> projects = [];
            await foreach (var resultItem in results)
            {
                projects.Add(new ProjectDetails
                {
                    Id = (int)resultItem.Record.Id,
                    ProjectName = resultItem.Record.ProjectName,
                    ProjectType = resultItem.Record.ProjectType,
                    TotalProjectCost = resultItem.Record.TotalProjectCost,
                    Location = resultItem.Record.Location,
                    ProjectStage = resultItem.Record.ProjectStage,
                    Timeline = resultItem.Record.Timeline
                });
            }

            return projects;
        }
    }
}
