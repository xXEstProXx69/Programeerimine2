namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUnitOfWork
    {
        ICustomerRepository CustomerRepository { get; }
        IProjektRepository ProjektRepository { get; }
        ITaskRepository TaskRepository { get; }
        IWorkLogRepository WorkLogRepository { get; }

        void BeginTransaction();
        void Commit();
        void Rollback();
    }
}