namespace BananaChat.Core.Entities;

/// <summary>
/// Enumeration for the delivery and read status of messages.
/// Represents the progression of a message from sender to recipient(s).
/// </summary>
public enum MessageStatus
{
    /// <summary>
    /// The message is currently being sent to the server.
    /// Value: 1
    /// Initial state - the client is uploading the message.
    /// UI typically shows a "sending" indicator (often an hourglass or spinner).
    /// </summary>
    Sending = 1,

    /// <summary>
    /// The message has been successfully received and stored by the server.
    /// Value: 2
    /// The server has persisted the message to the database.
    /// UI typically shows a single checkmark.
    /// May still need to be delivered to recipients' clients.
    /// </summary>
    Sent = 2,

    /// <summary>
    /// The message has been delivered to the recipient's client/device.
    /// Value: 3
    /// The recipient's app has downloaded/received the message.
    /// This does NOT mean the recipient has read it.
    /// UI typically shows double checkmarks.
    /// </summary>
    Delivered = 3,

    /// <summary>
    /// The message has been read by the recipient.
    /// Value: 4
    /// The recipient has opened and viewed the message.
    /// This is the final successful state.
    /// For group chats: indicates at least one recipient has read it.
    /// UI typically shows checkmarks in blue or another color.
    /// </summary>
    Read = 4,

    /// <summary>
    /// The message failed to send.
    /// Value: 5
    /// An error occurred during sending/delivery.
    /// Possible causes: network error, server error, validation failure, etc.
    /// User can typically retry sending.
    /// UI typically shows a red X or error indicator.
    /// </summary>
    Failed = 5
}
