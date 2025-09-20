using AutoMapper;
using AzureServiceProject.Business.DTO;
using AzureServiceProject.Business.Interface;
using AzureServiceProject.Common.CommonExternalAPI;
using AzureServiceProject.Data.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzureServiceProject.Business.Services
{
    public class CosmosDbService : ICosmosDbService
    {
        private readonly IConfiguration _configuration;
        
        private readonly ContainerResponse _container;
        private readonly CosmosDbConfig _dbConfig;
        private readonly StudentApiConfig _studentUrl;
        private readonly IMapper _mapper;

        public CosmosDbService(CosmosClient client, IOptions<CosmosDbConfig> config, IOptions<StudentApiConfig> studentUrl, IMapper mapper)
        {
             _dbConfig = config.Value;
            _studentUrl = studentUrl.Value;
            _mapper = mapper;
            var database = client.CreateDatabaseIfNotExistsAsync(_dbConfig.DatabaseName).GetAwaiter().GetResult();
            _container = database.Database.CreateContainerIfNotExistsAsync(_dbConfig.ContainerName, _dbConfig.PartitionKeyPath).GetAwaiter().GetResult();
        }

        public async Task<List<CosmosStudent>> GetStudentsAsync()
        {
            var iterator =  _container.Container.GetItemLinqQueryable<CosmosStudent>().ToFeedIterator();
                             

            List<CosmosStudent> results = new();

            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync();
                results.AddRange(response);
            }

            return results;
        }
        public async Task AddStudentAsync()
        {
            
            string baseUrl = _studentUrl.BaseUrl;
            string endpoint = _studentUrl.GetStudentsEndpoint;
            var response = await ApiRequestHandler.CallApiAsync(baseUrl + endpoint, System.Net.Http.HttpMethod.Get);
            var students = new List<CosmosStudent>();
            if (response.StatusMsg == "SUCCESS")
            {
                var deserializeObj = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Student>>(response.Response);
                students = _mapper.Map<List<CosmosStudent>>(deserializeObj);
            }
            //var task = await _container.Container.CreateItemAsync(student, new PartitionKey(student.FirstName));
            var tasks = students.Select(student =>
                   _container.Container.UpsertItemAsync(student, new PartitionKey(student.FirstName))
               );
            var result = await Task.WhenAll(tasks);
            
        }
    }
}
