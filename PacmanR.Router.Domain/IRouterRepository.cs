using System;
using System.Linq.Expressions;

namespace PacmanR.Router.Domain;

public interface IRouterRepository
{
    Task<Router> GetAsync(string name);
    Task<IEnumerable<Router>> GetAsync(Expression<Func<Router, bool>> predicate);
    Task<IEnumerable<Router>> GetAsync();
    Task AddAsync(Router record);
    Task UpdateAsync(Router record);
    Task DeleteAsync(Router record);
    Task DeleteAsync(string name);
}
