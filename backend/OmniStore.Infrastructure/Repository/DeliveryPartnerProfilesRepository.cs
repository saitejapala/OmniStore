using OmniStore.Application.Interfaces;
using OmniStore.Domain.Entities;
using OmniStore.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OmniStore.Infrastructure.Repository
{
    internal class DeliveryPartnerProfilesRepository: RepositoryBase<DeliveryPartnerProfiles>, IDeliveryPartnerProfilesRepository
    {
        private OmniStoreDbContext _dbContext;

        public DeliveryPartnerProfilesRepository(OmniStoreDbContext _dbContext):base(_dbContext)
        {
            this._dbContext = _dbContext;
        }
    }
}
