namespace BananaChat.Core.Entities;

/// <summary>
/// Enumeration for different types of chats in the BananaChat application.
/// </summary>
public enum ChatType
{
    /// <summary>
    /// One-to-one private chat between exactly two users.
    /// Value: 1
    /// </summary>
    OneToOne = 1,

    /// <summary>
    /// Group chat with multiple participants (2 or more).
    /// Value: 2
    /// </summary>
    Group = 2
}