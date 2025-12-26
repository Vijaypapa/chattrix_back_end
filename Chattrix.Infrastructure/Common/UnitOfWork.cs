using Chattrix.Domain.Abstractions;
using Chattrix.Infrastructure;
using Chattrix.Infrastructure.DbContext;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TLAB.Domain;
using TLAB.Infrastructure.Repositories;


namespace TLAB.Infrastructure.Common
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ChattrixDbContext _context;
        private Dictionary<Type, object> _repositories;

        public UnitOfWork(ChattrixDbContext context)
        {
            _context = context;
            _repositories = new Dictionary<Type, object>();
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public Task<int> SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }

        public IBaseRepository<TEntity> GetRepository<TEntity>() where TEntity : class
        {
            if (_repositories.ContainsKey(typeof(TEntity)))
            {
                return (IBaseRepository<TEntity>)_repositories[typeof(TEntity)];
            }

            var repository = new BaseRepository<TEntity>(_context);
            _repositories.Add(typeof(TEntity), repository);
            return repository;
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
