
using Chattrix.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chattrix.Domain.Abstractions
{
    public interface IAssetTypeRepository
    {
        IEnumerable<AssetType> GetAll();
        AssetType? GetById(int id);
        AssetType Add(AssetType assetType);
        AssetType Update(AssetType assetType);
        bool Delete(int id);
    }
}
