using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models;

namespace HIT.DAL.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<int> CreateAsync(Department dept);
        Task<bool> UpdateAsync(int id, Department dept);
        Task<bool> DeleteAsync(int id);
        Task<Department?> GetByIdAsync(int id);
        Task<List<Department>> GetAllAsync();
        Task<int[]> BulkInsertAsync(List<Department> departments);
        Task<Department?> GetByNameAsync(string name);


    }
}
