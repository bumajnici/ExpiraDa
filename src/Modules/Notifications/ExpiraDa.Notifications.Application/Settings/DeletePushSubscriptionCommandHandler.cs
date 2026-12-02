using ExpiraDa.Notifications.Domain.Notifications;
using ExpiraDa.Notifications.Application.Abstractions;
using MediatR;

namespace ExpiraDa.Notifications.Application.Settings;

/// <summary>Deletes a user's browser subscription if it exists.</summary>
public sealed class DeletePushSubscriptionCommandHandler(
    IBrowserPushSubscriptionRepository subscriptions,
    INotificationsUnitOfWork unitOfWork) : IRequestHandler<DeletePushSubscriptionCommand>
{
    /// <inheritdoc />
    public async Task Handle(DeletePushSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = await subscriptions.GetByEndpointAsync(request.Endpoint, cancellationToken);
        if (subscription is null || subscription.UserId != request.UserId) return;
        subscriptions.Remove(subscription);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
