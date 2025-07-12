using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces
{
    public interface IImportExportService<T>
    {
        Task<byte[]> ExportAsync();
        Task<List<T>> ImportAsync(Stream fileStream);
    }
}
