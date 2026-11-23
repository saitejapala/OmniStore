using OmniStore.Application.Interfaces;
using OmniStore.Infrastructure.Interfaces;
using OmniStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OmniStore.Infrastructure.Repository
{
    internal class RolesRepository : RepositoryBase<Roles>, IRolesRepository
    {
        private OmniStoreDbContext _dbContext;
        public RolesRepository(OmniStoreDbContext _dbContext) : base(_dbContext)
        {
            this._dbContext = _dbContext;
        }
    }
}
