using Microsoft.Extensions.Logging;

namespace OrderManagement.Api.Handlers;

/// <summary>
/// Handles the SendFulfillmentNotification message cascaded by FulfillOrderHandler.
/// In a real system this would send an email, push notification, or call an external API.
/// Wolverine retries this automatically on failure — the event stream write already committed,
/// so retrying here cannot produce duplicate orders.
/// </summary>
public static class FulfillmentNotificationHandler
{
    public static void Handle(SendFulfillmentNotification notification, ILogger logger)
    {
        // Replace with real notification logic (email, SMS, push, etc.)
        logger.LogInformation(
            "Fulfillment notification for order {OrderId}: tracking {TrackingNumber} — customer {CustomerId}",
            notification.OrderId,
            notification.TrackingNumber,
            notification.CustomerId);
    }
}
