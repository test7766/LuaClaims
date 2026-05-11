using LuaClaims.Model;
using LuaClaims.Model.DataModel;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Expressions;


namespace LuaClaims.Data.Repo
{
  public  class Repository<T> : IRepository<T> where T : class, IEntity, new()
    {
   

        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;
        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }


        private static readonly SemaphoreSlim _dbSemaphore = new SemaphoreSlim(1, 1);
        //public async Task<IEnumerable<T>> GetAllAsync()
        //{
        //    return await _dbSet.AsNoTracking().ToListAsync();
        //}
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            await _dbSemaphore.WaitAsync();
            try
            {

                return await _dbSet.AsNoTracking().ToListAsync();
            }
            finally
            {
                _dbSemaphore.Release();
            }
        }

        public async Task<IEnumerable<T>> GetAllLastDaysAsync(int days)
        {
            var cutOffDate = DateTime.Now.AddDays(-days);

            return await _dbSet
                .AsNoTracking()
                // Используем EF.Property, если T не реализует интерфейс, 
                // это позволяет обращаться к колонке по имени
                .Where(e => EF.Property<DateTime?>(e, "UpdateRecordDate") >= cutOffDate)
                .OrderBy(e => EF.Property<DateTime?>(e, "UpdateRecordDate"))
                .ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {

            return await _dbSet.FindAsync(id);
        }



        public async Task<IEnumerable<T>> GetArchive(DateTime? dateTimeStart, DateTime? dateTimeStop, int? rows = 0)
        {
            IQueryable<T> query = _dbSet.AsNoTracking();

            if (dateTimeStart.HasValue && dateTimeStop.HasValue)
            {
                // 1. Принудительно сбрасываем начало на 00:00:00.000
                DateTime start = dateTimeStart.Value.Date;

                // 2. Устанавливаем конец дня на 23:59:59.999
                // .Date берет 26.01.2026 00:00:00, AddDays(1) делает 27.01.2026 00:00:00,
                // а AddTicks(-1) откатывает на одну единицу назад к концу предыдущего дня.
                DateTime end = dateTimeStop.Value.Date.AddDays(1).AddTicks(-1);

                // Теперь запрос увидит записи со временем 09:58:19, так как они < 23:59:59
                query = query.Where(x => (x as Order).UpdateRecordDate >= start &&
                                         (x as Order).UpdateRecordDate <= end);
            }

            // Сортировка по убыванию даты обновления, чтобы последние измененные были первыми
            query = query.OrderBy(x => (x as Order).UpdateRecordDate);

            if (rows.HasValue && rows.Value > 0)
            {
                query = query.Take(rows.Value);
            }

            return await query.ToListAsync();
        }




        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }
        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await _dbSet.AddRangeAsync(entities);
        }

        public void Update(T entity)
        {
            //var entry = _context.Entry(entity);
            //if (entry.State == EntityState.Detached)
            //{
            //    _dbSet.Attach(entity);
            //}
            //entry.State = EntityState.Modified;
            // Проверяем, отслеживается ли уже объект с таким Id локально
            // Ищем, нет ли уже в памяти объекта с таким же Id
            var local = _context.Set<T>().Local.FirstOrDefault(entry => entry.ID == entity.ID);

            if (local != null)
            {
                // Отсоединяем «старый» объект, чтобы прикрепить «новый»
                _context.Entry(local).State = EntityState.Detached;
            }

            _context.Entry(entity).State = EntityState.Modified;
        }
        public void UpdateRange(IEnumerable<T> entities)
        {
            // Метод Update автоматически отслеживает сущности 
            // и помечает их как Modified
            foreach (var entity in entities)
            {
                DetachLocal(entity); // Освобождаем ID в памяти
            }
            _dbSet.UpdateRange(entities);
        }

        public void Delete(T entity)
        {
            //  для очистки памяти от дубликатов по ID
            DetachLocal(entity);

            _dbSet.Remove(entity);
        }

        //public async Task DeleteByIdAsync(int id)
        //{
        //    // 1. Пытаемся найти объект в локальном кэше текущего набора данных
        //    // DbSet<T>.Local просматривает только те объекты, которые уже загружены в память
        //    var entity = _context.Set<T>().Local.FirstOrDefault(e => e.Id == id);

        //    // 2. Если объекта нет в памяти, создаем "заглушку" (Stub)
        //    if (entity == null)
        //    {
        //        // Создаем новый экземпляр типа T и устанавливаем ему ID
        //        entity = new T { Id = id };

        //        // Attach переводит объект в состояние Unchanged и начинает его отслеживать
        //        _context.Set<T>().Attach(entity);
        //    }

        //    // 3. Помечаем объект как Deleted
        //    // При вызове SaveChanges EF сформирует запрос: DELETE FROM Table WHERE Id = @id
        //    _context.Set<T>().Remove(entity);
        //}



        public void DeleteRange(IEnumerable<T> entities)
        {
            // Метод RemoveRange помечает сущности как Deleted
            foreach (var entity in entities)
            {
                DetachLocal(entity); // Освобождаем ID в памяти
            }
            _dbSet.RemoveRange(entities);
        }


        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate);
        }




        //для BQ
        public async Task BulkInsertAsync(DataTable dataTable, string tableName)
        {
            // 1. Получаем существующее соединение из контекста EF
            var connection = _context.Database.GetDbConnection() as SqlConnection;

            // 2. Проверяем, открыто ли оно (после GetAllAsync оно может быть в пуле)
            if (connection.State != ConnectionState.Open)
            {
                await _context.Database.OpenConnectionAsync();
            }

            // 3. Используем конструктор SqlBulkCopy, который принимает существующее соединение
            // Это критично: мы НЕ используем строку подключения, а используем готовый объект
            using (var bulkCopy = new SqlBulkCopy(connection))
            {
                bulkCopy.DestinationTableName = tableName;
                bulkCopy.BatchSize = 1000;
                bulkCopy.BulkCopyTimeout = 60;

                foreach (DataColumn column in dataTable.Columns)
                {
                    bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
                }

                // 4. Выполняем вставку
                // Так как мы используем общее соединение, ошибка 'Login failed' исчезнет
                await Task.Run(() => bulkCopy.WriteToServer(dataTable));
            }
        }



        // Вспомогательный метод для поиска и отсоединения конфликтующих сущностей
        private void DetachLocal(T entity)
        {
            // Получаем значение первичного ключа (ID) текущей сущности
            var keyProperty = _context.Entry(entity).Metadata.FindPrimaryKey()
                                .Properties.FirstOrDefault();

            if (keyProperty == null) return;

            var keyValue = _context.Entry(entity).Property(keyProperty.Name).CurrentValue;

            // Ищем в локальном кэше контекста объект с таким же ID
            var localEntity = _dbSet.Local.FirstOrDefault(entry =>
                _context.Entry(entry).Property(keyProperty.Name).CurrentValue.Equals(keyValue));

            // Если нашли — принудительно отсоединяем его от трекера
            if (localEntity != null)
            {
                _context.Entry(localEntity).State = EntityState.Detached;
            }
        }

    }


    // Специфическая реализация Claim (пока использует Generic)
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context)
        {
        }
    }

    public class ColumnTemplateRepository : Repository<ColumnTemplate>, IColumnTemplateRepository
    {
        public ColumnTemplateRepository(AppDbContext context) : base(context)
        {
        }
    }

    public class MailSignRepository : Repository<Mailsign>, IMailSignRepository
    {
        public MailSignRepository(AppDbContext context) : base(context)
        {
        }
    }

    public class UserMailListRepository : Repository<UserMailList>, IUserMailListRepository
    {
        public UserMailListRepository(AppDbContext context) : base(context)
        {
        }
    }


}
