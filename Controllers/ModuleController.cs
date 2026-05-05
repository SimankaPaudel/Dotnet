using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Semester2class3.Data;
using Semester2class3.Data.Entities;
using Semester2class3.DTO.Request;
using Semester2class3.Implementation.Interface;
using System.Runtime.CompilerServices;

namespace Semester2class3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModuleController(IModuleInterface moduleService) : ControllerBase
    {
        
        [HttpPost]
        public async Task<IActionResult> AddModules(ModuleCreateDTO moduleDtO)
        {
           var response = await moduleService.AddModulesAsync(moduleDtO);
            return Ok(response);

        }
    }
}
