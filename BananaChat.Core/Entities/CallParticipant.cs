using System;

namespace BananaChat.Core.Entities;

/// <summary>
/// Represents a user's participation in a call.
/// Tracks when participants joined, left, their status, and role in the call.
/// Maintains individual participant state including acceptance, media status, and permissions.
/// </summary>
public class CallParticipant : BaseEntity
{
    #region Foreign Keys

    /// <summary>
    /// The ID of the call this participant is part of.
    /// </summary>
    public int CallId { get; set; }

    /// <summary>
    /// The ID of the user participating in this call.
    /// </summary>
    public int UserId { get; set; }

    #endregion

    #region Status Properties

    /// <summary>
    /// The current status of this participant in the call.
    /// Values: Initiated, Ringing, Connected, OnHold, Ended, Cancelled, Missed, Declined
    /// </summary>
    public CallStatus ParticipantStatus { get; set; }

    /// <summary>
    /// Indicates if the participant has accepted the call.
    /// False initially, becomes true when participant accepts.
    /// </summary>
    public bool HasAccepted { get; set; }

    /// <summary>
    /// Indicates if the participant declined the incoming call.
    /// True if the participant rejected the call invitation.
    /// </summary>
    public bool HasDeclined { get; set; }

    /// <summary>
    /// Reason for declining the call (if declined).
    /// Examples: "busy", "not interested", "no time"
    /// Optional field.
    /// </summary>
    public string? DeclineReason { get; set; }

    #endregion

    #region Timing Properties

    /// <summary>
    /// The date and time when the call was offered to this participant (UTC).
    /// For the initiator, same as call start time.
    /// For others, when they received the call notification.
    /// </summary>
    public DateTimeOffset InvitedOn { get; set; }

    /// <summary>
    /// The date and time when the participant accepted or joined the call (UTC).
    /// Null if the participant hasn't accepted yet.
    /// </summary>
    public DateTimeOffset? AcceptedOn { get; set; }

    /// <summary>
    /// The date and time when the participant actually joined the call (UTC).
    /// May differ from AcceptedOn due to connection delays.
    /// Null if the participant hasn't joined yet.
    /// </summary>
    public DateTimeOffset? JoinedOn { get; set; }

    /// <summary>
    /// The date and time when the participant left the call (UTC).
    /// Null if the participant is still in the call.
    /// </summary>
    public DateTimeOffset? LeftOn { get; set; }

    #endregion

    #region Duration & Metrics

    /// <summary>
    /// The duration the participant was in the call in seconds.
    /// Calculated as: (LeftOn - JoinedOn).TotalSeconds
    /// 0 if participant never joined or is still in the call.
    /// </summary>
    public int DurationSeconds { get; set; }

    /// <summary>
    /// The average network latency experienced by this participant in milliseconds.
    /// Useful for diagnosing call quality issues.
    /// </summary>
    public int? AverageLatencyMs { get; set; }

    /// <summary>
    /// The packet loss percentage during the call.
    /// 0-100, represents percentage of packets lost.
    /// </summary>
    public decimal? PacketLossPercentage { get; set; }

    /// <summary>
    /// The average jitter (variance in packet arrival time) in milliseconds.
    /// Higher jitter indicates less stable connection.
    /// </summary>
    public int? AverageJitterMs { get; set; }

    #endregion

    #region Media Properties

    /// <summary>
    /// Indicates if the participant has video enabled in the call.
    /// </summary>
    public bool IsVideoEnabled { get; set; }

    /// <summary>
    /// Indicates if the participant has audio enabled in the call.
    /// </summary>
    public bool IsAudioEnabled { get; set; }

    /// <summary>
    /// Indicates if the participant is sharing their screen.
    /// Used for screen sharing feature.
    /// </summary>
    public bool IsScreenSharing { get; set; }

    /// <summary>
    /// Indicates if the participant is on mute.
    /// </summary>
    public bool IsMuted { get; set; }

    #endregion

    #region Permission Properties

    /// <summary>
    /// Indicates if this participant is the call initiator.
    /// The initiator has certain controls over the call.
    /// </summary>
    public bool IsInitiator { get; set; }

    /// <summary>
    /// Indicates if this participant has recording permissions.
    /// Determines if they can start/stop call recording.
    /// </summary>
    public bool CanRecord { get; set; }

    /// <summary>
    /// Indicates if this participant can control call settings.
    /// Examples: muting others, ending call, etc.
    /// </summary>
    public bool CanManageCall { get; set; }

    #endregion

    #region Device Properties

    /// <summary>
    /// The participant's device type used for the call.
    /// Examples: "mobile", "desktop", "tablet", "web"
    /// Used for statistics and compatibility.
    /// </summary>
    public string? DeviceType { get; set; }

    /// <summary>
    /// The participant's operating system or browser information.
    /// Examples: "Windows 10", "iOS 15", "Chrome"
    /// Useful for debugging compatibility issues.
    /// </summary>
    public string? DeviceInfo { get; set; }

    #endregion
}
