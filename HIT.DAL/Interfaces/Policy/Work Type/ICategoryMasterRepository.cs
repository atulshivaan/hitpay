using HIT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.Work_Type
{
    public interface ICategoryMasterRepository
    {
        Task<int> CreateCategoryAsync(CategoryMaster category);
    }
}
