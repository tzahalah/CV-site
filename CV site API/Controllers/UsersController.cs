using CV_site_API.Models;
using CV_site_API.services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CV_site_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;
        public UsersController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }
    
        [HttpGet]
        public async Task<List<RepoInfo>> Get()  //get portfolio
        { 

            return await _gitHubService.GetPortfolio();
        }


        [HttpGet("search")]
        public async Task<List<RepoInfo>> GetByQery([FromQuery] string? repoName, [FromQuery] string? programLang, [FromQuery] string? userName)
        {
            return await _gitHubService.SearchRepositories(repoName, programLang, userName);
        }

        
    }
}
