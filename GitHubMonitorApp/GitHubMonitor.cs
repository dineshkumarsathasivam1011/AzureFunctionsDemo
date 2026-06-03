using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace GitHubMonitorApp
{
    public class GitHubMonitor
    {
        private readonly ILogger _logger;

        public GitHubMonitor(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<GitHubMonitor>();
        }
        /// <summary>
        /// This is azure demo function.
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [Function("GitHubMonitor")]
        public HttpResponseData Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequestData req)
        {
            _logger.LogInformation("Our GitHub Monitor processed an action");

            string name = req.Query["name"];

            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "text/plain; charset=utf-8");

            response.WriteString("Welcome to Azure Functions!");

            return response;
        }

        //After successful function got triggered,  copy the details from the monitord into here then edit --> paste special --> json as classes and add the rootobect class newly added for the deserialzation.this model will provide more details add to your dashboard. 
    }
}
