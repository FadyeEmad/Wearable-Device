using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core;
using Talabat.Core.Specifications;

namespace Talabat.Repository
{
    public static class SpecificationEvalutor<T> where T : BaseEntity
    {
        public static IQueryable<T> GetQuery (IQueryable <T> InputQuery , ISpecifications<T> Spct)
        {
            var Query = InputQuery;
            if(Spct.Crieteria is not null)
            {
                Query = Query.Where(Spct.Crieteria);
            }
            Query = Spct.Includes.Aggregate(Query, (CurrentQuery, IncludeExpression) =>
           CurrentQuery.Include(IncludeExpression));

            return Query;
        }
    }
}
