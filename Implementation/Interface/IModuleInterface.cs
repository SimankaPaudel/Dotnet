using Semester2class3.DTO.Request;

namespace Semester2class3.Implementation.Interface
{
    public interface IModuleInterface
    {
        public Task<string> AddModulesAsync(ModuleCreateDTO moduleDto);
       
    }
}
