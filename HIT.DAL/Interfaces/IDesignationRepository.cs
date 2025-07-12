using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models;
namespace HIT.DAL.Interfaces
{
    public interface IDesignationRepository
    {
        Task<int> CreateAsync(Designation designation);
        Task<bool> UpdateAsync(int id, Designation designation);
        Task<bool> DeleteAsync(int id);
        Task<Designation?> GetByIdAsync(int id);
        Task<List<Designation>> GetAllAsync();
        Task<int[]> BulkInsertAsync(List<Designation> designations);
        Task<Designation?> GetByTitleAsync(string title);
    }
}
