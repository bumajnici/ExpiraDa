using MediatR;

namespace ExpiraDa.Shared.Kernel.Domain;

/// <summary>Represents a fact that has occurred within a domain model.</summary>
public interface IDomainEvent : INotification { }
