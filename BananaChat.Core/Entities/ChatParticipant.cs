using System;

namespace BananaChat.Core.Entities;

/// <summary>
/// Represents a user's participation in a chat.
/// This is a junction/join table entity that links users to chats and includes membership details.
/// Tracks roles, permissions, preferences, and read status for each chat participant.
/// </summary>
public class ChatParticipant : BaseEntity
{
    #region Foreign Keys

    /// <summary>
    /// The ID of the user participating in this chat.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// The ID of the chat this participant belongs to.
    /// </summary>
    public int ChatId { get; set; }

    #endregion

    #region Membership Properties

    /// <summary>
    /// The date and time when the user joined the chat (UTC).
    /// Used for chat history and member timeline.
    /// </summary>
    public DateTimeOffset JoinedOn { get; set; }

    /// <summary>
    /// The ID of the last message read by this participant.
    /// Used to track which message the participant has read up to.
    /// Null if the participant hasn't read any messages yet.
    /// </summary>
    public int? LastReadMessageId { get; set; }

    /// <summary>
    /// The date and time when the user read the last message (UTC).
    /// Used to calculate unread message count.
    /// Null if the user hasn't read any messages yet.
    /// </summary>
    public DateTimeOffset? LastReadMessageOn { get; set; }

    /// <summary>
    /// Indicates if the user has read all messages up to the current point.
    /// Transient property calculated from LastReadMessageOn.
    /// </summary>
    public bool HasReadAll { get; set; }

    #endregion

    #region Permission & Role Properties

    /// <summary>
    /// Indicates if the user is an administrator of the chat.
    /// Only applicable for group chats.
    /// Admins can: invite/remove users, delete messages, pin messages, modify chat settings.
    /// </summary>
    public bool IsAdmin { get; set; }

    /// <summary>
    /// Indicates if the user is the owner of the chat.
    /// Only one user per chat can be the owner.
    /// The owner can delete the entire chat and transfer ownership.
    /// </summary>
    public bool IsOwner { get; set; }

    #endregion

    #region Notification & Preference Properties

    /// <summary>
    /// Indicates if the user has muted notifications for this chat.
    /// Muted chats still appear in the chat list but won't trigger notifications.
    /// </summary>
    public bool IsMuted { get; set; }

    /// <summary>
    /// Indicates if the chat is pinned to the top of the user's chat list.
    /// User-specific preference.
    /// </summary>
    public bool IsPinned { get; set; }

    /// <summary>
    /// Indicates if this chat is marked as favorite/starred by the user.
    /// User-specific preference.
    /// </summary>
    public bool IsFavorite { get; set; }

    #endregion

    #region Activity Properties

    /// <summary>
    /// Indicates if the user has left the chat.
    /// Used for quick queries without checking LeftOn null value.
    /// </summary>
    public bool HasLeft { get; set; }

    /// <summary>
    /// The date and time when the user left the chat (UTC).
    /// Null if the user is still a member of the chat.
    /// </summary>
    public DateTimeOffset? LeftOn { get; set; }

    #endregion

}
