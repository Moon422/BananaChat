using System;

namespace BananaChat.Core.Entities;

/// <summary>
/// Represents a message sent in a chat conversation.
/// Supports text, images, videos, audio, files, and system messages.
/// Tracks message content, status, editing history, and metadata.
/// </summary>
public class Message : BaseEntity
{
    #region Foreign Keys

    /// <summary>
    /// The ID of the chat participant who sent this message.
    /// References the ChatParticipant entity to establish the sender context.
    /// </summary>
    public int ChatParticipant { get; set; }

    /// <summary>
    /// The ID of the message this message is replying to.
    /// Null if this is not a reply.
    /// Enables conversation threading and reply chains.
    /// </summary>
    public int? ReplyToMessageId { get; set; }

    /// <summary>
    /// The ID of the call associated with this message (if message type is Call).
    /// Null if this message is not a call message.
    /// Links to the Call entity when a call is initiated or occurs in the chat.
    /// </summary>
    public int? CallId { get; set; }

    #endregion

    #region Content Properties

    /// <summary>
    /// The text content of the message.
    /// For text messages: the full message body.
    /// For other types: can contain captions or descriptions.
    /// For call messages: may contain call summary or notes.
    /// Length: 0-5000 characters.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// The type of message: Text, Image, Video, Audio, File, SystemMessage, or Call.
    /// Determines how the message is displayed and handled by the client.
    /// </summary>
    public MessageType MessageType { get; set; }

    #endregion

    #region Status & Delivery Properties

    /// <summary>
    /// The current delivery/read status of the message.
    /// Values: Sending, Sent, Delivered, Read, Failed.
    /// Used to show message delivery status to the sender.
    /// For call messages: typically moves to Sent/Delivered/Read as other participants view the call.
    /// </summary>
    public MessageStatus Status { get; set; }

    /// <summary>
    /// The date and time when the message was sent to the server (UTC).
    /// Represents the server timestamp for the message.
    /// For call messages: the timestamp when the call was initiated.
    /// </summary>
    public DateTimeOffset SentOn { get; set; }

    #endregion

    #region Edit Properties

    /// <summary>
    /// Indicates if the message has been edited after being sent.
    /// Note: Call messages are typically not editable.
    /// </summary>
    public bool IsEdited { get; set; }

    /// <summary>
    /// The date and time when the message was last edited (UTC).
    /// Null if the message has never been edited.
    /// Call messages will typically remain null.
    /// </summary>
    public DateTimeOffset? EditedOn { get; set; }

    #endregion
}
