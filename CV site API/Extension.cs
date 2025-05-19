using CV_site_API.Models;
using Microsoft.Extensions.DependencyInjection;


namespace CV_site_API.services
{
    public static class Extension
    {
        public static void AddGithubIntegration(this IServiceCollection services, Action<GithubIntegration> configureOption)
        {
            services.Configure(configureOption);
            services.AddScoped<IGitHubService, GitHubService>();
        }
    }
}
