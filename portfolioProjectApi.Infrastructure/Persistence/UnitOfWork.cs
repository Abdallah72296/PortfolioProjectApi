using portfolioProjectApi.Infrastructure.Persistence;
using PortfolioprojectApi.Core.UnitOfWork;
using PortfolioprojectApi.Infrastructure.Implementation;
using PortfolioprojectApi.Services.Abstract;

namespace PortfolioprojectApi.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        // Dictionary لتخزين الـ Repositories عشان ما نعملش أكثر من مرة
        private readonly Dictionary<Type, object> _repositories = new Dictionary<Type, object>();

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T);
            if (!_repositories.ContainsKey(type))
            {
                var repo = new GenericRepository<T>(_context);
                _repositories.Add(type, repo);
            }
            return (IGenericRepository<T>)_repositories[type];
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}

