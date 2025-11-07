using Test_Repository_UnitOfWork.Data;

namespace Test_Repository_UnitOfWork.Repository
{
    public class MockUnitOfItem : IUnitOfItem
    {
        public MockUnitOfItem(AppDbContext context)
        {
            _context = context;
            RepoItem = new MockItem(_context);
        }
        private readonly AppDbContext _context;


        public IRepoItem RepoItem { get; private set; }

        public void Dispose()
        {
           _context.Dispose();
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
