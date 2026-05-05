using Semester2class3.Data;
using Semester2class3.Data.Entities;
using Semester2class3.DTO.Request;
using Semester2class3.Implementation.Interface;


namespace Semester2class3.Implementation.Services
{
    public class ModuleService(AppDbContext dbContext) : IModuleInterface
    {
        public async Task<string> AddModulesAsync(ModuleCreateDTO moduleDto)
        {
            Module module = new Module
            {
                Title = moduleDto.Title,
                Credits = moduleDto.Credits,
                CourseId = moduleDto.CourseId
            };

            dbContext.Modules.Add(module);
            dbContext.SaveChanges();
            return $"Module {module.Title} added succesfully";

        }
    }
}
