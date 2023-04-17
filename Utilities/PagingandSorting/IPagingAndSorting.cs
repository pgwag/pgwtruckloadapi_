using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lkq.Utilities.PGWTruckload.PagingandSorting
{
    public interface IPagingAndSorting
    {
        SortOrder SortOrder { get; set; }

        string SortedColumn { get; set; }

        int PageNumber { get; set; }

        int PageSize { get; set; }


    }
}

