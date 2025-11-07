namespace Test_Repository_UnitOfWork.Repository
{
    public interface IUnitOfItem:IDisposable
    {
        IRepoItem RepoItem { get; }

        void Save();

    }
}
