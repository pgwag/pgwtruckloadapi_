using Lkq.Data.PGWTruckload.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Lkq.Models.PGWTruckload.Specifications
{
    /// <summary>
    /// BaseSpecification class
    /// </summary>
    public abstract class BaseSpecification<T> : ISpecification<T>
    {
        /// <summary>
        /// BaseSpecification constructor
        /// </summary>
        protected BaseSpecification(Expression<Func<T, bool>> criteria)
        {
            Criteria = criteria;
        }

        /// <summary>
        /// BaseSpecification constructor
        /// </summary>
        protected BaseSpecification()
        {

        }

        /// <summary>
        /// Criteria property.
        /// </summary>
        public Expression<Func<T, bool>> Criteria { get; }

        /// <summary>
        /// Includes property.
        /// </summary>
        public List<Expression<Func<T, object>>> Includes { get; } = new List<Expression<Func<T, object>>>();

        /// <summary>
        /// IncludeStrings property.
        /// </summary>
        public List<string> IncludeStrings { get; } = new List<string>();

        /// <summary>
        /// OrderBy property.
        /// </summary>
        public Expression<Func<T, object>> OrderBy { get; private set; }

        /// <summary>
        /// OrderByDescending property.
        /// </summary>
        public Expression<Func<T, object>> OrderByDescending { get; private set; }

        /// <summary>
        /// GroupBy property.
        /// </summary>
        public Expression<Func<T, object>> GroupBy { get; private set; }

        /// <summary>
        /// Take property.
        /// </summary>
        public int Take { get; private set; }

        /// <summary>
        /// Skip property.
        /// </summary>
        public int Skip { get; private set; }

        /// <summary>
        /// IsPagingEnabled property.
        /// </summary>
        public bool IsPagingEnabled { get; private set; } = false;

        /// <summary>
        /// Include expression in the query
        /// </summary>
        protected virtual void AddInclude(Expression<Func<T, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }

        /// <summary>
        ///Include string in the query
        /// </summary>
        protected virtual void AddInclude(string includeString)
        {
            IncludeStrings.Add(includeString);
        }

        /// <summary>
        /// Apply Paging in the query
        /// </summary>
        protected virtual void ApplyPaging(int skip, int take)
        {
            Skip = skip;
            Take = take;
            IsPagingEnabled = true;
        }

        /// <summary>
        /// Apply Order by in the query
        /// </summary>
        protected virtual void ApplyOrderBy(Expression<Func<T, object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }

        /// <summary>
        /// Apply OrderByDescending in the query
        /// </summary>
        protected virtual void ApplyOrderByDescending(Expression<Func<T, object>> orderByDescendingExpression)
        {
            OrderByDescending = orderByDescendingExpression;
        }

        /// <summary>
        /// Apply Group by in the query
        /// </summary>
        protected virtual void ApplyGroupBy(Expression<Func<T, object>> groupByExpression)
        {
            GroupBy = groupByExpression;
        }
    }
}
