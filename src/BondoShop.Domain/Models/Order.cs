using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;

namespace BondoShop.Models;

public class Order : AuditedAggregateRoot<Guid>
{
    public Guid UserId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public virtual IdentityUser User { get; set; }
    public List<Product>? Products { get; set; }
}