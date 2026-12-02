using ExpiraDa.Notifications.Domain.Notifications;
using ExpiraDa.Notifications.Application.Abstractions;
using MediatR;

namespace ExpiraDa.Notifications.Application.Settings;

/// <summary>Persists a unique browser endpoint and its latest encryption keys.</summary>
public sealed class SavePushSubscriptionCommandHandler(
    IBrowserPushSubscriptionRepository subscriptions,
    INotificationsUnitOfWork unitOfWork) : IRequestHandler<SavePushSubscriptionCommand>
{
    /// <inheritdoc />
    public async Task Handle(SavePushSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var current = await subscriptions.GetByEndpointAsync(request.Endpoint, cancellationToken);
        if (current is not null)
        {
            if (current.UserId != request.UserId) throw new PushSubscriptionAlreadyClaimedException();
            current.Refresh(request.P256dh, request.Auth);
        }
        else
        {
            await subscriptions.AddAsync(BrowserPushSubscription.Create(request.UserId, request.Endpoint, request.P256dh, request.Auth), cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
