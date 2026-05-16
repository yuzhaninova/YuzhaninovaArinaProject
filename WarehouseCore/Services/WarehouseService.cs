using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseCore.Data;
using WarehouseCore.Models;

namespace WarehouseCore.Services
{
    public class WarehouseService
    {
        private readonly WarehouseStorage storage;

        public WarehouseService(WarehouseStorage storage)
        {
            this.storage = storage;
        }

        public IReadOnlyList<Warehouse> GetByOrganization(int organizationId)
        {
            return storage.Warehouses.Where(x => x.OrganizationId == organizationId).OrderBy(x => x.Name).ToList();
        }

        public Warehouse GetById(int id)
        {
            return storage.Warehouses.FirstOrDefault(x => x.Id == id);
        }

        public Warehouse Add(int organizationId, string name)
        {
            EnsureOrganizationExists(organizationId);
            var fixedName = NormalizeName(name);
            EnsureNameIsFree(organizationId, fixedName, 0);

            var warehouse = new Warehouse(storage.NextWarehouseId++, organizationId, fixedName);
            storage.Warehouses.Add(warehouse);
            return warehouse;
        }

        public Warehouse Update(int id, string name)
        {
            var warehouse = GetRequired(id);
            var fixedName = NormalizeName(name);
            EnsureNameIsFree(warehouse.OrganizationId, fixedName, id);
            warehouse.Name = fixedName;
            return warehouse;
        }

        public bool Delete(int id)
        {
            var warehouse = GetById(id);
            if (warehouse == null)
            {
                return false;
            }

            storage.Products.RemoveAll(x => x.WarehouseId == id);
            storage.Warehouses.Remove(warehouse);
            return true;
        }

        private Warehouse GetRequired(int id)
        {
            var warehouse = GetById(id);
            if (warehouse == null)
            {
                throw new InvalidOperationException("Склад не найден");
            }

            return warehouse;
        }

        private void EnsureOrganizationExists(int organizationId)
        {
            if (!storage.Organizations.Any(x => x.Id == organizationId))
            {
                throw new InvalidOperationException("Организация не найдена");
            }
        }

        private void EnsureNameIsFree(int organizationId, string name, int id)
        {
            if (storage.Warehouses.Any(x => x.Id != id && x.OrganizationId == organizationId && string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Склад с таким названием уже существует");
            }
        }

        private static string NormalizeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Введите наименование склада");
            }

            return name.Trim();
        }
    }
}
