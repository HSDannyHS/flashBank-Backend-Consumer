using FlashBank.Domain.DTO;
using FlashBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlashBank.Infrastructure.Context
{
    public class ContextDatabase : DbContext, IContextDatabase
    {
        public ContextDatabase(DbContextOptions<ContextDatabase> options) : base(options)
        {

        }
        public DbSet<Account> Account { get; set; }
        public DbSet<Transactions> Transactions { get; set; }
        public DbSet<TransactionDto> TransactionDtos { get ; set; }

        public DbContext GetInstance() => this;
        public override int SaveChanges()
        {

            return base.SaveChanges();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await base.SaveChangesAsync();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TransactionDto>().HasNoKey();
        }
    }
}
