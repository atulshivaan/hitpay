using HIT.DAL.Models.Policy.Work_Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.Work_Type
{
    public interface IWorkNatureMasterRepository
    {
        Task<int> CreateWorkNatureAsync(WorkNatureMaster workNature);
      
    }
}
