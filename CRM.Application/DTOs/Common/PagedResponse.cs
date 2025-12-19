using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CRM.Application.DTOs.Common
{
    public class PagedResponse<T>: ApiResponse<IEnumerable<T>>
    {
        public List<T> Data { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        //public int Page { get; set; }
        //public int PageSize { get; set; }
        //public int TotalCount { get; set; }
        //public int TotalPages { get; set; }

        //public PagedResponse(IEnumerable<T> data, int page, int pageSize, int totalCount)
        //{
        //    Success = true;
        //    Data = data;
        //    Page = page;
        //    PageSize = pageSize;
        //    TotalCount = totalCount;
        //    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
    }
    }
