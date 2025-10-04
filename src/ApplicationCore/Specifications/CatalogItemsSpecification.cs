using System;
using System.Linq;
using Ardalis.Specification;
using NEXStore.ApplicationCore.Entities;

namespace NEXStore.ApplicationCore.Specifications;

public class CatalogItemsSpecification : Specification<CatalogItem>
{
    public CatalogItemsSpecification(params int[] ids)
    {
        Query.Where(c => ids.Contains(c.Id));
    }
}
