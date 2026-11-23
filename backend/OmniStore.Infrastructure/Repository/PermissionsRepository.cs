using OmniStore.Application.Interfaces;
using OmniStore.Domain.Entities;
using OmniStore.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OmniStore.Infrastructure.Repository
{
    internal class PermissionsRepository : RepositoryBase<Permissions>, IPermissionsRepository
    {
        private OmniStoreDbContext _dbContext;
        public PermissionsRepository(OmniStoreDbContext _dbContext):base(_dbContext)
        {
            this._dbContext = _dbContext;
        }
    }
}
