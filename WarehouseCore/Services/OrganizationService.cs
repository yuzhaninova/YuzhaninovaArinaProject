using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseCore.Data;
using WarehouseCore.Models;

namespace WarehouseCore.Services
{
    public class OrganizationService
    {
        private readonly WarehouseStorage storage;

        public OrganizationService(WarehouseStorage storage)
        {
            this.storage = storage;
        }

        public IReadOnlyList<Organization> GetAll()
        {
            return storage.Organizations.OrderBy(x => x.Name).ToList();
        }

        public Organization GetById(int id)
        {
            return storage.Organizations.FirstOrDefault(x => x.Id == id);
        }

        public Organization Add(string name)
        {
            var fixedName = NormalizeName(name);
            EnsureNameIsFree(fixedName, 0);

            var organization = new Organization(storage.NextOrganizationId++, fixedName);
            storage.Organizations.Add(organization);
            return organization;
        }

        public Organization Update(int id, string name)
        {
            var organization = GetRequired(id);
            var fixedName = NormalizeName(name);
            EnsureNameIsFree(fixedName, id);
            organization.Name = fixedName;
            return organization;
        }

        public bool Delete(int id)
        {
            var organization = GetById(id);
            if (organization == null)
            {
                return false;
            }

            var warehouseIds = storage.Warehouses.Where(x => x.OrganizationId == id).Select(x => x.Id).ToList();
            storage.Products.RemoveAll(x => warehouseIds.Contains(x.WarehouseId));
            storage.Warehouses.RemoveAll(x => x.OrganizationId == id);
            storage.Organizations.Remove(organization);
            return true;
        }

        private Organization GetRequired(int id)
        {
            var organization = GetById(id);
            if (organization == null)
            {
                throw new InvalidOperationException("Организация не найдена");
            }

            return organization;
        }

        private void EnsureNameIsFree(string name, int id)
        {
            if (storage.Organizations.Any(x => x.Id != id && string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Организация с таким названием уже существует");
            }
        }

        private static string NormalizeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Введите наименование организации");
            }

            return name.Trim();
        }
    }
}
