using CV_site_API.Models;
using CV_site_API.services;
using Microsoft.Extensions.Caching.Memory;

namespace CV_site_API.CachedServices
{
    public class CachedService: IGitHubService
    {
        private readonly IGitHubService _gitHubService;
        private readonly IMemoryCache _memoryCache;

        private const string _userPortfolioKey = "userPortfolioKey";

        

        public CachedService(IGitHubService gitHubService, IMemoryCache memoryCache, IConfiguration configuration)
        {
            _gitHubService = gitHubService;
            _memoryCache = memoryCache;
        }

        public async Task<List<RepoInfo>> GetPortfolio()
        {
           if( _memoryCache.TryGetValue(_userPortfolioKey, out List<RepoInfo> cachedPortfolio))
                return cachedPortfolio;
            cachedPortfolio = await _gitHubService.GetPortfolio();
            var cacheOpt = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromSeconds(30)).SetSlidingExpiration(TimeSpan.FromSeconds(10));

            _memoryCache.Set(_userPortfolioKey, cachedPortfolio, cacheOpt);
            return cachedPortfolio;
        }

        public async Task<List<RepoInfo>> SearchRepositories(string? repoName, string? lang, string? userName)
        {
            return await _gitHubService.SearchRepositories(repoName, lang, userName);
        }
    }
   
}
