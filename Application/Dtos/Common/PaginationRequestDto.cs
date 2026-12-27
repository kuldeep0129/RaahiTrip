using Domain.Common.ConstrantEnums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Common
{
    public  class PaginationRequestDto
    {
        [Range(1, int.MaxValue)]
        public int Page { get; init; } = 1;
        public EntityStatusType? Type { get; set; } = EntityStatusType.Active;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
    }
}
