using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Lkq.Utilities.PGWTruckload.Paging
{
    public class PagedList<T> : List<T>
    {
        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }
        public int PageSize { get; private set; }
        public int TotalCount { get; private set; }
        public bool HasPrevious => CurrentPage > 1;
        public bool HasNext => CurrentPage < TotalPages;
        public PagedList(List<T> items, int count, int pageNumber, int pageSize)
        {
            TotalCount = count;
            PageSize = pageSize;
            CurrentPage = pageNumber;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            AddRange(items);
        }
        public static PagedList<T> ToPagedList<TType>(IEnumerable<T> source, int pageNumber, int pageSize
            , SortingOrderEnum orderby, Expression<Func<T, TType>> orderByColumn) where TType : class
        {
            var count = source.Count();
            pageNumber = pageNumber == 0 ? 1 : pageNumber;
            pageSize = pageSize == 0 ? 20 : pageSize;

            var items = SortingOrderEnum.Asc == orderby
            ? source.AsQueryable().OrderBy(orderByColumn).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList()
            : source.AsQueryable().OrderByDescending(orderByColumn).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            return new PagedList<T>(items, count, pageNumber, pageSize);
        }

        public static PagedList<T> ToPagedList(IEnumerable<T> source, int pageNumber, int pageSize)
        {
            var count = source.Count();
            pageNumber = pageNumber == 0 ? 1 : pageNumber;
            pageSize = pageSize == 0 ? 20 : pageSize;

            var items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            return new PagedList<T>(items, count, pageNumber, pageSize);
        }

        public static PagedList<T> ToSortedList<TType>(IEnumerable<T> source
            , SortingOrderEnum orderby, Expression<Func<T, TType>> orderByColumn) where TType : class
        {
            var count = source.Count();

            var items = SortingOrderEnum.Asc == orderby
            ? source.AsQueryable().OrderBy(orderByColumn).ToList()
            : source.AsQueryable().OrderByDescending(orderByColumn).ToList();

            return new PagedList<T>(items, count, 1, 1);
        }
    }
}
