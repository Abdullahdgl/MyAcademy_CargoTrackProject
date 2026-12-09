using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.DataAccess.Repositories.Cities
{
	public class CityRepository: GenericRepository<City>, ICityRepository
	{
		public CityRepository(AppDbContext context) : base(context)
		{
				
		}
	}
}
