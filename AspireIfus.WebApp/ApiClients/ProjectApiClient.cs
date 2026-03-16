using AspireIfus.WebApp.Models;

namespace AspireIfus.WebApp.ApiClients
{
    public class ProjectApiClient(HttpClient httpClient)
    {
        public async Task<List<ProjectDetails>> GetProjects()
        {
            var response = await httpClient.GetFromJsonAsync<List<ProjectDetails>>($"/projects");
            return response!;
        }

        public async Task<string?> SupportAgent(string query)
        {
            return await httpClient.GetFromJsonAsync<string>($"/projects/support/{query}");
        }

        public async Task<List<ProjectDetails>?> SearchProjects(string query, bool aiSearch)
        {
            if (aiSearch)
            {
                return await httpClient.GetFromJsonAsync<List<ProjectDetails>>($"/projects/aisearch/{query}");
            }
            else
            {
                return await httpClient.GetFromJsonAsync<List<ProjectDetails>>($"/projects/search/{query}");
            }
        }

    }
}
