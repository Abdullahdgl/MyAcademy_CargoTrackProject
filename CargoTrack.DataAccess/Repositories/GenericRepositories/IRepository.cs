using CargoTrack.Entity.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.DataAccess.Repositories.GenericRepositories
{
	public interface IRepository<T> where T : BaseEntity
	{
		Task<List<T>> GetAllAsync();
		Task<T?> GetByIdAsync(Guid id);
		Task CreateAsync(T entity);
		Task UpdateAsync(T entity);
		Task SoftDeleteAsync(T entity);

	}
}
