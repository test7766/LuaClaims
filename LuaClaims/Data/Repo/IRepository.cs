using LuaClaims.Model.DataModel;
using System.Data;
using System.Linq.Expressions;

namespace LuaClaims.Data.Repo
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> GetAllLastDaysAsync(int days);

        Task<IEnumerable<T>> GetArchive(DateTime? dateTimeStart, DateTime? dateTimeStop, int? rows);


        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        void Update(T entity);
        void UpdateRange(IEnumerable<T> entities);
        void Delete(T entity);
        //Task DeleteByIdAsync(int id); // 
        void DeleteRange(IEnumerable<T> entities);
        Task SaveAsync();

        Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

        Task BulkInsertAsync(DataTable dataTable, string tableName);

    }

    public interface IOrderRepository : IRepository<Order>{ }
    public interface IColumnTemplateRepository : IRepository<ColumnTemplate> {}
    public interface IMailSignRepository : IRepository<Mailsign>{}
    public interface IUserMailListRepository : IRepository<UserMailList> { }

}
