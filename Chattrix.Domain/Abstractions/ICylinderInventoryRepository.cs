using Chattrix.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chattrix.Domain.Abstractions
{
    public interface ICylinderInventoryRepository
    {
        IEnumerable<CylinderInventory> GetAll();
        CylinderInventory GetById(int id);
        void Add(CylinderInventory inventory);
        void Update(CylinderInventory inventory);
        void Delete(int id);
    }
}
