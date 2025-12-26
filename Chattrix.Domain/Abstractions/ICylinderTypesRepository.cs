using Chattrix.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chattrix.Domain.Abstractions
{
    public interface ICylinderTypesRepository
    {
        IEnumerable<CylinderType> GetAll();
        CylinderType GetById(int id);
        void Add(CylinderType type);
        void Update(CylinderType type);
        void Delete(int id);
    }
}
