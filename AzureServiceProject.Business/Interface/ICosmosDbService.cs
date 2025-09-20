using AzureServiceProject.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzureServiceProject.Business.Interface
{
    public interface ICosmosDbService
    {
        //Task<Employee> AddEmployeeAsync(Employee employee);
        Task<List<CosmosStudent>> GetStudentsAsync();
        Task AddStudentAsync();
    }
}
