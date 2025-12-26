using Chattrix.Domain.Entities;
using Chattrix.Domain.Models.ResponseModel;
using System.Collections.Generic;

namespace Chattrix.Domain.Abstractions
{
    public interface IAssetRepository
    {
        IEnumerable<AssetsResponseModel> GetAll();
        AssetsResponseModel? GetById(int id);
        Asset Add(Asset asset);
        Asset? Update(Asset asset);
        bool Delete(int id);
    }
}
