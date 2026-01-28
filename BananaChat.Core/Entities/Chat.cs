using System;

namespace BananaChat.Core.Entities;

/// <summary>
/// Represents a chat conversation in the BananaChat application.
/// Can be either a one-to-one chat between two users or a group chat with multiple participants.
/// Tracks basic chat information, type, activity, and archival status.
/// </summary>
public class Chat : BaseEntity
{
    #region Chat Properties

    /// <summary>
    /// The name of the chat.
    /// For one-to-one chats: typically the other user's name.
    /// For group chats: the group chat name set by the creator.
    /// Length: 1-100 characters.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Description or topic of the chat.
    /// Primarily used for group chats.
    /// Length: 0-500 characters.
    /// Optional field.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The ID of the chat's profile picture file.
    /// References a file stored in cloud storage or local server.
    /// For one-to-one chats: typically the other user's profile picture ID.
    /// For group chats: the group's profile picture ID.
    /// </summary>
    public int ChatPictureId { get; set; }

    #endregion

    #region Type & Status Properties

    /// <summary>
    /// The type of chat: OneToOne or Group.
    /// Determines the behavior and features available.
    /// </summary>
    public ChatType ChatType { get; set; }

    /// <summary>
    /// The date and time when the last message was sent in this chat (UTC).
    /// Used for sorting chats in the chat list (most recent first).
    /// Null if no messages have been sent yet.
    /// </summary>
    public DateTimeOffset? LastMessageOn { get; set; }

    /// <summary>
    /// The total number of messages in this chat.
    /// Used for optimization and statistics.
    /// </summary>
    public int MessageCount { get; set; }

    /// <summary>
    /// Indicates whether this chat is archived.
    /// Archived chats are hidden from the normal chat list but can be unarchived.
    /// Used for chat management without deletion.
    /// </summary>
    public bool IsArchived { get; set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the Chat class with default values.
    /// </summary>
    public Chat()
    {
        MessageCount = 0;
        IsArchived = false;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Archives the chat, hiding it from the normal chat list.
    /// </summary>
    public void Archive()
    {
        IsArchived = true;
    }

    /// <summary>
    /// Unarchives the chat, making it visible in the chat list again.
    /// </summary>
    public void Unarchive()
    {
        IsArchived = false;
    }

    /// <summary>
    /// Updates the last message timestamp to the current time.
    /// Called when a new message is added to the chat.
    /// </summary>
    public void UpdateLastMessageTime()
    {
        LastMessageOn = DateTimeOffset.UtcNow;
        MessageCount++;
    }

    /// <summary>
    /// Updates the chat's basic information.
    /// </summary>
    /// <param name="name">The new chat name.</param>
    /// <param name="description">The new chat description.</param>
    /// <param name="chatPictureId">The new profile picture ID.</param>
    public void UpdateChatInfo(string? name, string? description, int chatPictureId)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            Name = name;
        }

        if (description != null)
        {
            Description = description;
        }

        if (chatPictureId > 0)
        {
            ChatPictureId = chatPictureId;
        }
    }

    /// <summary>
    /// Checks if the chat is a one-to-one conversation.
    /// </summary>
    /// <returns>True if the chat is one-to-one, otherwise false.</returns>
    public bool IsOneToOne()
    {
        return ChatType == ChatType.OneToOne;
    }

    /// <summary>
    /// Checks if the chat is a group chat.
    /// </summary>
    /// <returns>True if the chat is a group, otherwise false.</returns>
    public bool IsGroup()
    {
        return ChatType == ChatType.Group;
    }

    #endregion
}
