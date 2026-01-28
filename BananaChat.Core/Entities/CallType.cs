namespace BananaChat.Core.Entities;

/// <summary>
/// Enumeration for different types of calls that can be initiated in BananaChat.
/// Determines the media capabilities and features available during the call.
/// </summary>
public enum CallType
{
    /// <summary>
    /// Audio-only call (voice call without video).
    /// Value: 1
    /// Participants can communicate via voice/audio only.
    /// Lower bandwidth requirement than video calls.
    /// Useful for quick conversations, accessibility, or low-bandwidth scenarios.
    /// Features: Voice communication, mute, speaker phone, recording (optional).
    /// </summary>
    Audio = 1,

    /// <summary>
    /// Video call (audio + video).
    /// Value: 2
    /// Participants can communicate via both voice and video.
    /// Higher bandwidth requirement than audio-only calls.
    /// Participants can enable/disable video while in call.
    /// Features: Voice + video communication, video toggle, mute, screen sharing (optional), recording (optional).
    /// </summary>
    Video = 2
}
