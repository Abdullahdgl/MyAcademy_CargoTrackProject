using CargoTrack.DataAccess.Context;
using CargoTrack.Entity.Entities.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.DataAccess.Repositories.GenericRepositories
{
	public class GenericRepository<T> : IRepository<T> where T : BaseEntity
	{
		private readonly AppDbContext _context;

		public GenericRepository(AppDbContext context)
		{
			_context = context;
		}




		public async Task<List<T>> GetAllAsync()
		{
			return await _context.Set<T>().Where(x => !x.IsDeleted).ToListAsync();
		}


		public async Task<T?> GetByIdAsync(Guid id)
		{
			return await _context.Set<T>().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
		}



		public  async Task CreateAsync(T entity)
		{
			entity.Id = Guid.NewGuid();
			entity.CreatedDate = DateTime.UtcNow;
			await _context.Set<T>().AddAsync(entity);
			await _context.SaveChangesAsync();
		}

		public async Task UpdateAsync(T entity)
		{

			entity.UpdatedDate = DateTime.UtcNow;
			_context.Set<T>().Update(entity);
			await _context.SaveChangesAsync();


		}


		public async Task SoftDeleteAsync(T entity)
		{
			entity.IsDeleted = true;
			entity.UpdatedDate = DateTime.UtcNow;
			_context.Set<T>().Update(entity);
			await _context.SaveChangesAsync();

		}

		
	}
}
