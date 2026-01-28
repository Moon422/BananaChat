using System;

namespace BananaChat.Core.Entities;

/// <summary>
/// Represents a voice or video call in the BananaChat application.
/// Tracks call participants, duration, status, and history.
/// Supports both one-to-one and group calls with full lifecycle management.
/// </summary>
public class Call : BaseEntity
{
    #region Foreign Keys

    /// <summary>
    /// The ID of the chat in which the call took place.
    /// A call belongs to exactly one chat (one-to-one or group).
    /// </summary>
    public int ChatId { get; set; }

    /// <summary>
    /// The ID of the user who initiated the call.
    /// This user made the initial call request.
    /// </summary>
    public int InitiatedByUserId { get; set; }

    #endregion

    #region Call Properties

    /// <summary>
    /// The type of call: Audio or Video.
    /// Determines whether participants can use video or only audio.
    /// </summary>
    public CallType CallType { get; set; }

    /// <summary>
    /// The current status of the call.
    /// Values: Initiated, Ringing, Connected, OnHold, Ended, Cancelled, Missed, Declined
    /// </summary>
    public CallStatus Status { get; set; }

    #endregion

    #region Timing Properties

    /// <summary>
    /// The date and time when the call was initiated (UTC).
    /// Marks the beginning of the call lifecycle.
    /// </summary>
    public DateTimeOffset StartTime { get; set; }

    /// <summary>
    /// The date and time when the call ended (UTC).
    /// Null if the call is still active.
    /// </summary>
    public DateTimeOffset? EndTime { get; set; }

    /// <summary>
    /// The total duration of the call in seconds.
    /// Calculated as: (EndTime - StartTime).TotalSeconds
    /// 0 if the call is still active or was never connected.
    /// </summary>
    public int DurationSeconds { get; set; }

    #endregion
}
