using Ardalis.Specification;
using Domain.Entities;

namespace Application.Specifications
{
    public class RegionByExternalIdSpecification:Specification<Region>
    {
        public RegionByExternalIdSpecification(int externalId)
        {
            Query.Where(x=>x.ExternalId== externalId);
        }
    }
}
