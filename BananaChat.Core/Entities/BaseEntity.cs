using System;

namespace BananaChat.Core.Entities;

public abstract class BaseEntity
{
    public int Id { get; set; }
}

public interface ICreationAuditedEntity
{
    public DateTimeOffset CreatedOn { get; set; }
}

public interface IModificationAuditedEntity
{
    public DateTimeOffset? ModifiedOn { get; set; }
}

public interface ISoftDeletedEntity
{
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedOn { get; set; }
}
