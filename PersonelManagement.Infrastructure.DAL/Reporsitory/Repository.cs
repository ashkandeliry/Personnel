using Azure;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.LogManagers;
using HRBoxLibrary.Helper.PageAble;
using HRBoxLibrary.Helper.Utilities;
using Microsoft.EntityFrameworkCore;
using PersonelManagement.Core.Model.Context;
using Service.Core.DataSource;
using System.Linq.Expressions;

namespace Service.Infrastructure.DAL.Repositories
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        protected readonly PersonnelDbv20Context dbContext;
        private readonly IRequestInfo _requestInfo;
        public DbSet<TEntity> Entities { get; }
        public virtual IQueryable<TEntity> Table => Entities;
        public virtual IQueryable<TEntity> TableNoTracking => Entities.AsNoTracking();

        public Repository(PersonnelDbv20Context dbContext, IRequestInfo requestInfo)
        {
            _requestInfo = requestInfo;
            this.dbContext = dbContext;
            Entities = dbContext.Set<TEntity>();
        }
        #region Async Method
        public virtual async Task<TEntity> GetByIdAsync(CancellationToken cancellationToken, params object[] ids)
        {
            return await Entities.FindAsync(ids, cancellationToken);

        }


        public TEntity AddEntity(TEntity entity, bool saveNow = true)
        {
            Assert.NotNull(entity, nameof(entity));
            Entities.Add(entity);
            if (saveNow)
                dbContext.SaveChanges();
            return entity;
        }

        public async Task<TEntity> AddEntityAsync(TEntity entity, CancellationToken cancellationToken, bool saveNow = true)
        {
            try
            {
                Assert.NotNull(entity, nameof(entity));
                await Entities.AddAsync(entity, cancellationToken).ConfigureAwait(false);

                if (saveNow)
                    await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

                return entity;
            }
            catch (Exception e)
            {
                await TextFilelogger.LogAsync(e);
                throw new Exception("error save data . please fix business and try again...");
            }
        }



        public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken, bool saveNow = true)
        {
            try
            {
                entity = (TEntity)new objectExtentoin(entity, _requestInfo).EntityUpdater(ModifiersActions.Add);
                Assert.NotNull(entity, nameof(entity));

                await Entities.AddAsync(entity, cancellationToken).ConfigureAwait(false);

                if (saveNow)
                    await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                await TextFilelogger.LogAsync(e);
                throw new Exception("error save data . please fix business and try again...");
            }
        }

        public virtual async Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken, bool saveNow = true)
        {
            try
            {
                Assert.NotNull(entities, nameof(entities));
                await Entities.AddRangeAsync(entities, cancellationToken).ConfigureAwait(false);
                if (saveNow)
                    await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                await TextFilelogger.LogAsync(e);
                throw new Exception("error save data . please fix business and try again...");
            }
        }

        public virtual async Task UpdateAsync(TEntity entity, CancellationToken cancellationToken, bool saveNow = true)
        {
            try
            {
                Assert.NotNull(entity, nameof(entity));
                Entities.Update(entity);
                if (saveNow)
                    await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception e)
            {
                await TextFilelogger.LogAsync(e);
                throw new Exception("error save data . please fix business and try again...");
            }
        }

        public virtual async Task UpdateRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken, bool saveNow = true)
        {
            try
            {
                Assert.NotNull(entities, nameof(entities));
                Entities.UpdateRange(entities);
                if (saveNow)
                    await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception e)
            {
                await TextFilelogger.LogAsync(e);
                throw new Exception("error save data . please fix business and try again...");
            }
        }

        public virtual async Task DeleteAsync(TEntity entity, CancellationToken cancellationToken, bool saveNow = true)
        {
            try
            {
                Assert.NotNull(entity, nameof(entity));
                Entities.Remove(entity);
                if (saveNow)
                    await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception e)
            {
                await TextFilelogger.LogAsync(e);
                throw new Exception("error save data . please fix business and try again...");
            }

        }

        public virtual async Task DeleteRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken, bool saveNow = true)
        {
            try
            {
                Assert.NotNull(entities, nameof(entities));
                Entities.RemoveRange(entities);
                if (saveNow)
                    await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception e)
            {
                await TextFilelogger.LogAsync(e);
                throw new Exception("error save data . please fix business and try again...");
            }

        }
        #endregion

        #region Sync Methods
        public virtual TEntity GetById(params object[] ids)
        {
            return Entities.Find(ids);
        }

        public virtual void Add(TEntity entity, bool saveNow = true)
        {

            Assert.NotNull(entity, nameof(entity));
            Entities.Add(entity);
            if (saveNow)
                dbContext.SaveChanges();
        }

        public virtual void AddRange(IEnumerable<TEntity> entities, bool saveNow = true)
        {
            Assert.NotNull(entities, nameof(entities));
            Entities.AddRange(entities);
            if (saveNow)
                dbContext.SaveChanges();
        }

        public virtual void Update(TEntity entity, bool saveNow = true)
        {
            Assert.NotNull(entity, nameof(entity));
            Entities.Update(entity);
            dbContext.SaveChanges();
        }

        public virtual void UpdateRange(IEnumerable<TEntity> entities, bool saveNow = true)
        {
            Assert.NotNull(entities, nameof(entities));
            Entities.UpdateRange(entities);
            if (saveNow)
                dbContext.SaveChanges();
        }

        public virtual void Delete(TEntity entity, bool saveNow = true)
        {
            Assert.NotNull(entity, nameof(entity));
            Entities.Remove(entity);
            if (saveNow)
                dbContext.SaveChanges();
        }

        public virtual void DeleteRange(IEnumerable<TEntity> entities, bool saveNow = true)
        {
            Assert.NotNull(entities, nameof(entities));
            Entities.RemoveRange(entities);
            if (saveNow)
                dbContext.SaveChanges();
        }

        public virtual async Task<TEntity?> GetByIdWithIncludesAsync(
CancellationToken cancellationToken,
object[] ids,
Func<IQueryable<TEntity>, IQueryable<TEntity>>? includeFunc = null)
        {
            IQueryable<TEntity> query = Entities;

            // Apply includes using the provided function
            if (includeFunc != null)
            {
                query = includeFunc(query);
            }

            // Get primary key metadata from EF Core
            var entityType = dbContext.Model.FindEntityType(typeof(TEntity));
            var keyProperties = entityType?.FindPrimaryKey()?.Properties;

            if (keyProperties == null || keyProperties.Count != ids.Length)
                throw new ArgumentException("The number of keys provided does not match the entity's primary key.");

            // Build expression dynamically: x => x.Key1 == id1 && x.Key2 == id2 ...
            var parameter = Expression.Parameter(typeof(TEntity), "x");
            Expression? predicate = null;

            for (int i = 0; i < ids.Length; i++)
            {
                var keyProp = keyProperties[i];
                var left = Expression.Property(parameter, keyProp.Name);
                var right = Expression.Constant(Convert.ChangeType(ids[i], left.Type));
                var equal = Expression.Equal(left, right);

                predicate = predicate == null ? equal : Expression.AndAlso(predicate, equal);
            }

            var lambda = Expression.Lambda<Func<TEntity, bool>>(predicate!, parameter);

            return await query.FirstOrDefaultAsync(lambda, cancellationToken);
        }


        public virtual async Task<TEntity?> GetByIdWithIncludesAsync(
    CancellationToken cancellationToken,
    object[] ids,
    params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = Entities;

            // Apply Includes
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            // Get primary key metadata from EF Core
            var entityType = dbContext.Model.FindEntityType(typeof(TEntity));
            var keyProperties = entityType?.FindPrimaryKey()?.Properties;

            if (keyProperties == null || keyProperties.Count != ids.Length)
                throw new ArgumentException("The number of keys provided does not match the entity's primary key.");

            // Build expression dynamically: x => x.Key1 == id1 && x.Key2 == id2 ...
            var parameter = Expression.Parameter(typeof(TEntity), "x");
            Expression? predicate = null;

            for (int i = 0; i < ids.Length; i++)
            {
                var keyProp = keyProperties[i];
                var left = Expression.Property(parameter, keyProp.Name);
                var right = Expression.Constant(Convert.ChangeType(ids[i], left.Type));
                var equal = Expression.Equal(left, right);

                predicate = predicate == null ? equal : Expression.AndAlso(predicate, equal);
            }

            var lambda = Expression.Lambda<Func<TEntity, bool>>(predicate!, parameter);

            return await query.FirstOrDefaultAsync(lambda, cancellationToken);
        }


        #endregion

        #region Attach & Detach
        public virtual void Detach(TEntity entity)
        {
            Assert.NotNull(entity, nameof(entity));
            var entry = dbContext.Entry(entity);
            if (entry != null)
                entry.State = EntityState.Detached;
        }

        public virtual void Attach(TEntity entity)
        {
            Assert.NotNull(entity, nameof(entity));
            if (dbContext.Entry(entity).State == EntityState.Detached)
                Entities.Attach(entity);
        }
        #endregion

        #region Explicit Loading
        public virtual async Task LoadCollectionAsync<TProperty>(TEntity entity, Expression<Func<TEntity, IEnumerable<TProperty>>> collectionProperty, CancellationToken cancellationToken)
            where TProperty : class
        {
            Attach(entity);

            var collection = dbContext.Entry(entity).Collection(collectionProperty);
            if (!collection.IsLoaded)
                await collection.LoadAsync(cancellationToken).ConfigureAwait(false);
        }

        public virtual void LoadCollection<TProperty>(TEntity entity, Expression<Func<TEntity, IEnumerable<TProperty>>> collectionProperty)
            where TProperty : class
        {
            Attach(entity);
            var collection = dbContext.Entry(entity).Collection(collectionProperty);
            if (!collection.IsLoaded)
                collection.Load();
        }

        public virtual async Task LoadReferenceAsync<TProperty>(TEntity entity, Expression<Func<TEntity, TProperty>> referenceProperty, CancellationToken cancellationToken)
            where TProperty : class
        {
            Attach(entity);
            var reference = dbContext.Entry(entity).Reference(referenceProperty);
            if (!reference.IsLoaded)
                await reference.LoadAsync(cancellationToken).ConfigureAwait(false);
        }

        public virtual void LoadReference<TProperty>(TEntity entity, Expression<Func<TEntity, TProperty>> referenceProperty)
            where TProperty : class
        {
            Attach(entity);
            var reference = dbContext.Entry(entity).Reference(referenceProperty);
            if (!reference.IsLoaded)
                reference.Load();
        }
        #endregion

        #region Get Paged
        public virtual PagedResult<TEntity> GetPaged(int page, int pageSize)
        {
            var _entitiesPaged = Entities.GetPaged(page, pageSize);
            return _entitiesPaged;
        }
        public virtual async Task<PagedResult<TEntity>> GetPagedAsync(int page, int pageSize, int total_count, CancellationToken cancellationToken)
        {

            return await Entities.GetPagedAsync(page, pageSize, total_count, cancellationToken);
        }

        public async Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken)
        {
            var entities = await Table.AsNoTracking().ToListAsync(cancellationToken);
            return entities;
        }

        public async Task<PagedResult<TEntity>> GetOrderedPagedAsync(int page, int pageSize, string orderby, CancellationToken cancellationToken)
        {
            return await Table.AsNoTracking().GetOrderedPagedAsync(page, pageSize, orderby, cancellationToken);
        }
        public PagedResult<TEntity> GetOrderedPaged(int page, int pageSize, string orderby, CancellationToken cancellationToken)
        {
            return Table.AsNoTracking().GetOrderedPaged(page, pageSize, orderby);
        }


        #endregion



        #region Hayabusa Builder
        public async Task<PagedResult<TEntity>> GetHayabusaAsync(CancellationToken cancellationToken,
            PageAbleModel pageAbleModel,
            Expression<Func<TEntity, bool>> condition,
            params Expression<Func<TEntity, object>>[] includes)
        {
            return await Table.AsNoTracking().GetNewPagedAsync(cancellationToken, pageAbleModel, condition, includes);
        }



        #endregion

    }
}
