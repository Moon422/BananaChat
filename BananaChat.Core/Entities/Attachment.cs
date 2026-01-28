using System;

namespace BananaChat.Core.Entities;

/// <summary>
/// Represents a file attachment in a message.
/// Handles images, videos, audio files, documents, and other file types.
/// Can be stored locally or on cloud storage (S3, Azure Blob, etc.).
/// Tracks file metadata, type information, and scanning status.
/// </summary>
public class Attachment : BaseEntity
{
    #region Foreign Keys

    /// <summary>
    /// The ID of the message this attachment belongs to.
    /// </summary>
    public int MessageId { get; set; }

    #endregion

    #region File Properties

    /// <summary>
    /// The original name of the file as uploaded.
    /// Length: 1-255 characters.
    /// Examples: "photo.jpg", "document.pdf", "video.mp4"
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// The URL where the file is stored.
    /// Can be a cloud storage URL (S3, Azure Blob) or local server URL.
    /// Examples: 
    /// - "https://s3.amazonaws.com/bucket/file.jpg"
    /// - "https://api.bananachat.com/files/abc123.pdf"
    /// </summary>
    public string FileUrl { get; set; } = string.Empty;

    /// <summary>
    /// The size of the file in bytes.
    /// Used for:
    /// - Displaying file size to users
    /// - Enforcing upload limits
    /// - Progress tracking
    /// </summary>
    public long FileSizeBytes { get; set; }

    /// <summary>
    /// The MIME type of the file.
    /// Determines how the file should be displayed or opened.
    /// Examples: "image/jpeg", "application/pdf", "video/mp4", "audio/mpeg"
    /// </summary>
    public string MimeType { get; set; } = string.Empty;

    #endregion

    #region Type & Metadata Properties

    /// <summary>
    /// The type of attachment: Image, Video, Audio, File, or other media type.
    /// Used to determine how the attachment is displayed in the UI.
    /// </summary>
    public MessageType AttachmentType { get; set; }

    /// <summary>
    /// For images: the width in pixels.
    /// For other types: null.
    /// Used to calculate aspect ratios and display dimensions.
    /// </summary>
    public int? ImageWidth { get; set; }

    /// <summary>
    /// For images: the height in pixels.
    /// For other types: null.
    /// Used to calculate aspect ratios and display dimensions.
    /// </summary>
    public int? ImageHeight { get; set; }

    /// <summary>
    /// For video/audio files: the duration in seconds.
    /// For other types: null.
    /// Used to display playback duration and for seeking.
    /// </summary>
    public int? DurationSeconds { get; set; }

    /// <summary>
    /// Custom metadata for the attachment as JSON string.
    /// Can store application-specific data.
    /// Example: {"thumbnail": "url", "compressed": true}
    /// </summary>
    public string Metadata { get; set; } = string.Empty;

    #endregion

    #region Security & Status Properties

    /// <summary>
    /// Indicates if the attachment has been scanned for viruses/malware.
    /// Important for security.
    /// </summary>
    public bool IsScanned { get; set; }

    /// <summary>
    /// Indicates if the file has been marked for deletion.
    /// Used for cleanup of unused/deleted attachments.
    /// </summary>
    public bool IsMarkedForDeletion { get; set; }

    /// <summary>
    /// The date when the file was scanned for viruses.
    /// Null if not scanned yet.
    /// </summary>
    public DateTimeOffset? ScannedOn { get; set; }

    #endregion
}