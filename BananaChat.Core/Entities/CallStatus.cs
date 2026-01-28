namespace BananaChat.Core.Entities;

/// <summary>
/// Enumeration for different states of a call throughout its lifecycle.
/// Represents the call's status at any given time.
/// </summary>
public enum CallStatus
{
    /// <summary>
    /// The call has been initiated but not yet ringing.
    /// Value: 1
    /// Initial state when a user starts making a call.
    /// Typically very short-lived, transitions to Ringing immediately.
    /// </summary>
    Initiated = 1,

    /// <summary>
    /// The call is ringing for the recipient(s).
    /// Value: 2
    /// The call has been sent out but not yet answered.
    /// Remains in this state until accepted, declined, or timeout occurs.
    /// </summary>
    Ringing = 2,

    /// <summary>
    /// At least one participant has accepted the call and connection is established.
    /// Value: 3
    /// The call is active and participants can communicate.
    /// This is the main operational state of the call.
    /// </summary>
    Connected = 3,

    /// <summary>
    /// The call is temporarily paused/held.
    /// Value: 4
    /// One or more participants have put the call on hold.
    /// Can transition back to Connected or Ended.
    /// </summary>
    OnHold = 4,

    /// <summary>
    /// The call has been successfully completed.
    /// Value: 5
    /// Terminal state - the call was connected and then properly ended.
    /// Duration and statistics are recorded.
    /// </summary>
    Ended = 5,

    /// <summary>
    /// The call was cancelled by the initiator before anyone answered.
    /// Value: 6
    /// Terminal state - the initiator hung up during ringing.
    /// Duration is typically 0 or very short.
    /// </summary>
    Cancelled = 6,

    /// <summary>
    /// The call timed out - no one answered within the timeout period.
    /// Value: 7
    /// Terminal state - the call went unanswered.
    /// Duration is typically 0 as no one actually joined.
    /// </summary>
    Missed = 7,

    /// <summary>
    /// The call was explicitly declined/rejected by the recipient.
    /// Value: 8
    /// Terminal state - recipient actively rejected the call.
    /// Reason for decline may be recorded.
    /// </summary>
    Declined = 8
}
