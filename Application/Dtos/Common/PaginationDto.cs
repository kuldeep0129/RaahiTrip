using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Common
{
    public sealed  class PaginationDto
    {
        public int CurrentPage { get;  }

        public int PageSize { get;  }

        public long TotalRecords { get;  }
        public long TotalPages { get; }

        public bool HasPreviousPage { get;  }

        public bool HasNextPage { get; }

        public PaginationDto(int currentPage, int pageSize, long totalRecords)
        {
            if(currentPage < 1)
                throw new ArgumentOutOfRangeException(nameof(currentPage));
            if(pageSize <1 || pageSize >100)
                throw new ArgumentOutOfRangeException(nameof(pageSize));
            if (totalRecords < 0)
                throw new ArgumentOutOfRangeException(nameof(totalRecords));
            CurrentPage = currentPage;
            PageSize = pageSize;
            TotalRecords = totalRecords;
            TotalPages = totalRecords == 0 ?0 : (totalRecords / pageSize) + (totalRecords % pageSize == 0 ? 0 : 1);
            HasPreviousPage = currentPage > 1 && currentPage <= TotalPages;
            HasNextPage = currentPage < TotalPages;
        }

 
    }
}
