using CV_site_API.Models;
using Microsoft.Extensions.Options;
using Octokit;

namespace CV_site_API.services
{
   
    public interface IGitHubService
    {
        Task<List<RepoInfo>> GetPortfolio();
        Task<List<RepoInfo>> SearchRepositories(string? repoName, string? lang, string? userName);
    }
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly GithubIntegration _option;

        public GitHubService(IOptions<GithubIntegration>options)
        {
            _option = options.Value;
            _client = new GitHubClient(new ProductHeaderValue("my-github-app"))
            {
                Credentials = new Credentials(_option.Token, AuthenticationType.Bearer)
            };

        }
        
        


        public async Task<List<RepoInfo>> GetPortfolio()
        {
          
            var user = await _client.User.Current();

            var repos = await _client.Repository.GetAllForCurrent();

            var result = new List<RepoInfo>();

            foreach (var repo in repos)
            {
                var query = $"repo:{repo.Owner.Login}/{repo.Name} is:pr";
                var prResult = await _client.Search.SearchIssues(new SearchIssuesRequest(query));
                int prCount = prResult.TotalCount;

                var commits = await _client.Repository.Commit.GetAll(
                    repo.Owner.Login,
                    repo.Name,
                    new CommitRequest(),
                    new ApiOptions { PageSize = 1, PageCount = 1 } 
                );
                var lastCommit = commits.FirstOrDefault()?.Commit?.Message;

               
                result.Add(new RepoInfo
                {
                    Name = repo.Name,
                    Url = repo.HtmlUrl,
                    ProgramLang = repo.Language,
                    Stars = repo.StargazersCount,
                    PullRequests = prCount,
                    LastCommit = lastCommit
                });
            }

            return result;
        }





        public async Task<List<RepoInfo>> SearchRepositories(string? repoName, string? lang, string? userName)
            {
            if (String.IsNullOrWhiteSpace(repoName) && String.IsNullOrWhiteSpace(userName))
                return new List<RepoInfo>();
            
            var queryParts = new List<string>();


                if (!string.IsNullOrWhiteSpace(repoName))
                    queryParts.Add(repoName);

                if (!string.IsNullOrWhiteSpace(lang))
                    queryParts.Add($"language:{lang}");

                if (!string.IsNullOrWhiteSpace(userName))
                    queryParts.Add($"user:{userName}");

                var query = string.Join(" ", queryParts);


                var request = new SearchRepositoriesRequest(query);

                var searchResult = await _client.Search.SearchRepo(request);

                var result = new List<RepoInfo>();

                foreach (var repo in searchResult.Items)
                {
                    var query1 = $"repo:{repo.Owner.Login}/{repo.Name} is:pr";
                     var prResult = await _client.Search.SearchIssues(new SearchIssuesRequest(query1));
                    int prCount = prResult.TotalCount;

                     var commits = await _client.Repository.Commit.GetAll(
                    repo.Owner.Login,
                    repo.Name,
                    new CommitRequest(),
                    new ApiOptions { PageSize = 1, PageCount = 1 }
                );
                var lastCommit = commits.FirstOrDefault()?.Commit?.Message;


                result.Add(new RepoInfo
                {
                    Name = repo.Name,
                    Url = repo.HtmlUrl,
                    ProgramLang = repo.Language,
                    Stars = repo.StargazersCount,
                    PullRequests = prCount,
                    LastCommit = lastCommit
                });
            }

                return result;
            }


       


        }
   }



