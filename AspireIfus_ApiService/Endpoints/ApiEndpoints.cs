using AspireIfus_ApiService.Infrastructure;
using AspireIfus_ApiService.Models;
using AspireIfus_ApiService.Services;

namespace AspireIfus_ApiService.Endpoints
{
    public static class ApiEndpoints
    {
        public static void MapProjectEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/projects");

            // GET all
            group.MapGet("/", async (DapperContext service) =>
            {
                var products = await service.GetProjectsAsync();
                return Results.Ok(products);
            })
            .WithName("GetAllProjects")
            .Produces<List<ProjectDetails>>(StatusCodes.Status200OK);

            //GET projects by id
            group.MapGet("/{id}", async (int id, DapperContext service) =>
            {
                var project = await service.GetProjectByIdAsync(id);
                if (project is null) return Results.NotFound();

                return Results.Ok(project);
            })
            .WithName("GetProjectsById")
            .Produces<ProjectDetails>(StatusCodes.Status200OK);

            //Search projects
            group.MapGet("/search/{query}", async (string query, DapperContext service) =>
            {
                var project = await service.SearchProjects(query);
                if (project is null) return Results.NotFound();

                return Results.Ok(project);
            })
            .WithName("SearchProjects")
            .Produces<ProjectDetails>(StatusCodes.Status200OK);

            // Support Chat
            group.MapGet("/support/{query}", async (string query, ProjectAIService service) =>
            {
                var response = await service.SupportAsync(query);

                return Results.Ok(response);
            })
            .WithName("Support")
            .Produces(StatusCodes.Status200OK);

            // AI Semantic Search
            group.MapGet("/aisearch/{query}", async (string query, ProjectAIService service) =>
            {
                var projects = await service.SearchProjectsAsync(query);

                return Results.Ok(projects);
            })
            .WithName("AISearchProjects")
            .Produces<List<ProjectDetails>>(StatusCodes.Status200OK);
        }
    }
}
