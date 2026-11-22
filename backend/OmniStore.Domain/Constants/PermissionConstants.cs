using System;
using System.Collections.Generic;
using System.Text;

namespace OmniStore.Domain.Constants
{
    public static class PermissionCodes
    {
        public static class Users
        {
            public const string Read = "Users.Read";
            public const string Manage = "Users.Manage";
        }

        public static class Roles
        {
            public const string Read = "Roles.Read";
            public const string Manage = "Roles.Manage";
        }

        public static class Shops
        {
            public const string Browse = "Shops.Browse";
            public const string Create = "Shops.Create";
            public const string Approve = "Shops.Approve";
        }

        public static class CustomerProfiles
        {
            public const string Read = "CustomerProfiles.Read";
            public const string Update = "CustomerProfiles.Update";
        }

        public static class DeliveryPartnerProfiles
        {
            public const string Read = "DeliveryPartnerProfiles.Read";
            public const string Update = "DeliveryPartnerProfiles.Update";
        }

        public static IReadOnlyList<string> All { get; } =
        [
            Users.Read,
            Users.Manage,
            Roles.Read,
            Roles.Manage,
            Shops.Browse,
            Shops.Create,
            Shops.Approve,
            CustomerProfiles.Read,
            CustomerProfiles.Update,
            DeliveryPartnerProfiles.Read,
            DeliveryPartnerProfiles.Update
        ];
    }
}
