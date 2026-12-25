using renjibackend.Data;
using renjibackend.Interfaces;



namespace renjibackend.Repositories
{
    public class Transaction : ITransaction
    {
        private readonly IrsdbContext _db;

        public Transaction(IrsdbContext db)
        {
            _db = db;
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken)
        {
            await _db.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken)
        {
            await _db.Database.CommitTransactionAsync(cancellationToken);
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken)
        {
            await _db.Database.RollbackTransactionAsync(cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
