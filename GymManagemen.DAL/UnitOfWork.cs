using GymManagemen.DAL.Models;
using GymManagemen.DAL.Repositories.Classes;
using GymManagemen.DAL.Repositories.Interfaces;
using GymManagementSystemSolution.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagemen.DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDbContext context;
        private readonly ISessionRepository _sessionRepository;
        private readonly Dictionary<string, object> _repositories = [];

        public UnitOfWork(GymDbContext context, ISessionRepository sessionRepository)
        {
            this.context = context;
            _sessionRepository = sessionRepository;
        }

        public ISessionRepository sessionRepository => _sessionRepository;

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            //Generate Repository From Type TEntity
            //Check If TEntity Is Exists Or Not In Memory
            var typeName = typeof(TEntity).Name;
            if (_repositories.TryGetValue(typeName, out object? value))
                return value as IGenericRepository<TEntity>;
            var repo = new GenericRepository<TEntity>(context);
            _repositories.Add(typeName, repo);
            return repo;
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
    }
}
