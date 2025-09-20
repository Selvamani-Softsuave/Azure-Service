using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzureServiceProject.Business.DTO
{
    public class FormRequest
    {
        public IFormFile file { get; set; }
    }
}
