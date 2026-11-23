using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using OmniStore.Application.Interfaces;
using OmniStore.Domain.Entities;
using OmniStore.Infrastructure.Interfaces;
namespace OmniStore.Infrastructure.Repository
{
    internal class CustomerProfilesRepository :RepositoryBase<CustomerProfiles> , ICustomerProfilesRepository
    {
        private OmniStoreDbContext _dbContext;
        public CustomerProfilesRepository(OmniStoreDbContext _dbContext):base(_dbContext)
        {
            this._dbContext = _dbContext;
        }
    }
}
