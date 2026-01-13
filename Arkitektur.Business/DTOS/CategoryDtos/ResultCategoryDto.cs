using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.DTOS.CategoryDtos
{
    public class ResultCategoryDto
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public IList<ResultCategoryDto> Projects { get; set; }
    }
}
