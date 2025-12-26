using Chattrix.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chattrix.Domain.Abstractions
{
    public interface ICylinderMovementsRepository
    {
        IEnumerable<CylinderMovement> GetAll();
        CylinderMovement GetById(int id);
        void Add(CylinderMovement movement);
        void Update(CylinderMovement movement);
        void Delete(int id);
    }
}
