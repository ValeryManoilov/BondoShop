using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;

namespace BondoShop.Models;

public class Favourite : AuditedAggregateRoot<Guid>
{
    public Guid UserId { get; set; }
    public List<Product>? Products { get; set; }
    public virtual IdentityUser User { get; set; }
}