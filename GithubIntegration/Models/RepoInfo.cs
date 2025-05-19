namespace CV_site_API.Models
{
    public class RepoInfo
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public string ProgramLang { get; set; }
        public string LastCommit { get; set; }
        public int Stars { get; set; }
        public int PullRequests { get; set; }

    }
   
}
