using Ardalis.Specification;
using Domain.Entities;

namespace Application.Specifications
{
    public class ActiveRegionsSpecification:Specification<Region>
    {
        public ActiveRegionsSpecification()
        {
            Query.Where(r => r.State == 1);
        }
    }
}
