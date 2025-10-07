using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;

namespace BondoShop.Models;

public class Product : FullAuditedAggregateRoot<Guid>
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required decimal Price { get; set; }
    public required Category Category { get; set; }
    public List<Order>? Orders { get; set; }
}