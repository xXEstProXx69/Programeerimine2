namespace KooliProjekt.Application.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;

        public UnitOfWork(
            ApplicationDbContext dbContext,
            ICustomerRepository customerRepository,
            IProjektRepository projektRepository,
            ITaskRepository taskRepository,
            IWorkLogRepository workLogRepository)
        {
            _dbContext = dbContext;
            CustomerRepository = customerRepository;
            ProjektRepository = projektRepository;
            TaskRepository = taskRepository;
            WorkLogRepository = workLogRepository;
        }

        public ICustomerRepository CustomerRepository { get; }
        public IProjektRepository ProjektRepository { get; }
        public ITaskRepository TaskRepository { get; }
        public IWorkLogRepository WorkLogRepository { get; }

        public void BeginTransaction()
        {
            _dbContext.Database.BeginTransaction();
        }

        public void Commit()
        {
            _dbContext.SaveChanges();
            _dbContext.Database.CommitTransaction();
        }

        public void Rollback()
        {
            _dbContext.Database.RollbackTransaction();
        }
    }
}