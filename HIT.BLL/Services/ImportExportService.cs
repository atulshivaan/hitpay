using HIT.BLL.Interfaces;
using HIT.Common.Helpers;
using HIT.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HIT.BLL.Services
{
    public class ImportExportService<T> : IImportExportService<T> where T : class, new()
    {
        private readonly IRepository<T> _repo;

        public ImportExportService(IRepository<T> repo)
        {
            _repo = repo;
        }

        public async Task<byte[]> ExportAsync()
        {
            var data = await _repo.GetAllAsync();
            return ExcelHelper.ExportToExcel(data);
        }

        public async Task<List<T>> ImportAsync(Stream fileStream)
        {
            var data = ExcelHelper.ImportFromExcel<T>(fileStream);

            foreach (var item in data)
                await _repo.CreateAsync(item); // or bulk insert if needed

            return data;
        }
    }
}
