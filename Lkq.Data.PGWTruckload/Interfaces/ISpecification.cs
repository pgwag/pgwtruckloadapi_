using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Lkq.Data.PGWTruckload.Interfaces
{
    /// <summary>
    /// specification interface - abstract the direct connection to the data so anyone can implement their own data
    /// </summary>
    public interface ISpecification<T>
    {
        /// <summary>
        /// Criteria property.
        /// </summary>
        Expression<Func<T, bool>> Criteria { get; }

        /// <summary>
        /// Includes property.
        /// </summary>
        List<Expression<Func<T, object>>> Includes { get; }

        /// <summary>
        /// IncludeStrings property.
        /// </summary>
        List<string> IncludeStrings { get; }

        /// <summary>
        /// OrderBy property.
        /// </summary>
        Expression<Func<T, object>> OrderBy { get; }

        /// <summary>
        /// OrderBy property.
        /// </summary>
        Expression<Func<T, object>> OrderByDescending { get; }

        /// <summary>
        /// GroupBy property.
        /// </summary>
        Expression<Func<T, object>> GroupBy { get; }

        /// <summary>
        /// Take property.
        /// </summary>
        int Take { get; }

        /// <summary>
        /// Skip property.
        /// </summary>
        int Skip { get; }

        /// <summary>
        /// IsPagingEnabled property.
        /// </summary>
        bool IsPagingEnabled { get; }
    }
}
