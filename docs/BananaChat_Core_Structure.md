# BananaChat.Core Project Structure

## Project Folder Structure

```
BananaChat.Core/
├── Entities/
│   ├── User.cs
│   ├── Chat.cs
│   ├── Message.cs
│   ├── ChatParticipant.cs
│   ├── Call.cs
│   ├── CallParticipant.cs
│   ├── Attachment.cs
│   ├── ChatType.cs (enum)
│   ├── MessageType.cs (enum)
│   ├── CallStatus.cs (enum)
│   └── BaseEntity.cs
│
├── Interfaces/
│   ├── IRepository.cs
│   ├── IUnitOfWork.cs
│   ├── Repositories/
│   │   ├── IUserRepository.cs
│   │   ├── IChatRepository.cs
│   │   ├── IMessageRepository.cs
│   │   ├── IChatParticipantRepository.cs
│   │   ├── ICallRepository.cs
│   │   ├── ICallParticipantRepository.cs
│   │   └── IAttachmentRepository.cs
│   ├── Services/
│   │   ├── IChatService.cs
│   │   ├── IMessageService.cs
│   │   ├── IUserService.cs
│   │   ├── ICallService.cs
│   │   └── INotificationService.cs
│   └── Common/
│       ├── IValidationService.cs
│       ├── IEncryptionService.cs
│       └── IAuditService.cs
│
├── DTOs/
│   ├── Auth/
│   │   ├── LoginRequest.cs
│   │   ├── RegisterRequest.cs
│   │   ├── AuthResponse.cs
│   │   └── RefreshTokenRequest.cs
│   ├── User/
│   │   ├── UserDto.cs
│   │   ├── UserProfileDto.cs
│   │   ├── UpdateUserProfileRequest.cs
│   │   └── UserStatusDto.cs
│   ├── Chat/
│   │   ├── CreateChatRequest.cs
│   │   ├── ChatDto.cs
│   │   ├── ChatDetailDto.cs
│   │   ├── UpdateChatRequest.cs
│   │   └── ChatListDto.cs
│   ├── Message/
│   │   ├── SendMessageRequest.cs
│   │   ├── MessageDto.cs
│   │   ├── MessageDetailDto.cs
│   │   ├── EditMessageRequest.cs
│   │   ├── DeleteMessageRequest.cs
│   │   └── MessageListDto.cs
│   ├── Call/
│   │   ├── InitiateCallRequest.cs
│   │   ├── CallDto.cs
│   │   ├── CallDetailDto.cs
│   │   ├── CallStatusUpdateRequest.cs
│   │   ├── CallParticipantDto.cs
│   │   └── CallListDto.cs
│   └── Common/
│       ├── PagedRequest.cs
│       ├── PagedResponse.cs
│       └── ApiResponse.cs
│
├── Enums/
│   ├── ChatType.cs
│   ├── MessageType.cs
│   ├── CallStatus.cs
│   ├── CallType.cs
│   ├── UserStatus.cs
│   └── MessageStatus.cs
│
├── Specifications/
│   ├── BaseSpecification.cs
│   ├── Specifications/
│   │   ├── ChatSpecifications.cs
│   │   ├── MessageSpecifications.cs
│   │   ├── UserSpecifications.cs
│   │   └── CallSpecifications.cs
│   └── ISpecification.cs
│
├── Services/
│   ├── Abstract/
│   │   ├── BaseService.cs
│   │   └── ValidationBase.cs
│   ├── ChatService.cs
│   ├── MessageService.cs
│   ├── UserService.cs
│   ├── CallService.cs
│   ├── NotificationService.cs
│   ├── EncryptionService.cs
│   └── ValidationService.cs
│
├── Exceptions/
│   ├── ApplicationException.cs
│   ├── NotFoundException.cs
│   ├── BadRequestException.cs
│   ├── UnauthorizedException.cs
│   ├── ForbiddenException.cs
│   └── ValidationException.cs
│
├── Constants/
│   ├── ErrorMessages.cs
│   ├── SuccessMessages.cs
│   ├── ValidationRules.cs
│   └── AppConstants.cs
│
├── Mapping/
│   └── MappingProfile.cs
│
├── Validators/
│   ├── CreateChatValidator.cs
│   ├── SendMessageValidator.cs
│   ├── UserValidator.cs
│   ├── InitiateCallValidator.cs
│   └── FluentValidationExtensions.cs
│
├── Extensions/
│   ├── StringExtensions.cs
│   ├── DateTimeExtensions.cs
│   ├── QueryableExtensions.cs
│   └── ValidationExtensions.cs
│
└── BananaChat.Core.csproj
```

---

## File Contents

### 1. Base Entity (Entities/BaseEntity.cs)

```csharp
using System;

namespace BananaChat.Core.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }

        protected BaseEntity()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            IsDeleted = false;
        }
    }
}
```

---

### 2. Enums

#### Enums/ChatType.cs
```csharp
namespace BananaChat.Core.Enums
{
    public enum ChatType
    {
        OneToOne = 1,
        Group = 2
    }
}
```

#### Enums/MessageType.cs
```csharp
namespace BananaChat.Core.Enums
{
    public enum MessageType
    {
        Text = 1,
        Image = 2,
        Video = 3,
        Audio = 4,
        File = 5,
        SystemMessage = 6
    }
}
```

#### Enums/CallStatus.cs
```csharp
namespace BananaChat.Core.Enums
{
    public enum CallStatus
    {
        Initiated = 1,
        Ringing = 2,
        Connected = 3,
        OnHold = 4,
        Ended = 5,
        Cancelled = 6,
        Missed = 7,
        Declined = 8
    }
}
```

#### Enums/CallType.cs
```csharp
namespace BananaChat.Core.Enums
{
    public enum CallType
    {
        Audio = 1,
        Video = 2
    }
}
```

#### Enums/UserStatus.cs
```csharp
namespace BananaChat.Core.Enums
{
    public enum UserStatus
    {
        Offline = 1,
        Online = 2,
        Away = 3,
        DoNotDisturb = 4
    }
}
```

#### Enums/MessageStatus.cs
```csharp
namespace BananaChat.Core.Enums
{
    public enum MessageStatus
    {
        Sending = 1,
        Sent = 2,
        Delivered = 3,
        Read = 4,
        Failed = 5
    }
}
```

---

### 3. Entities

#### Entities/User.cs
```csharp
using System;
using System.Collections.Generic;
using BananaChat.Core.Enums;

namespace BananaChat.Core.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string PasswordHash { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ProfilePictureUrl { get; set; }
        public string Bio { get; set; }
        public UserStatus Status { get; set; }
        public DateTime? LastSeenAt { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool IsPhoneVerified { get; set; }
        public bool IsOnline { get; set; }

        // Navigation properties
        public virtual ICollection<ChatParticipant> ChatParticipants { get; set; }
        public virtual ICollection<Message> Messages { get; set; }
        public virtual ICollection<CallParticipant> CallParticipants { get; set; }
    }
}
```

#### Entities/Chat.cs
```csharp
using System;
using System.Collections.Generic;
using BananaChat.Core.Enums;

namespace BananaChat.Core.Entities
{
    public class Chat : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ProfilePictureUrl { get; set; }
        public ChatType ChatType { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime? LastMessageAt { get; set; }

        // Navigation properties
        public virtual ICollection<ChatParticipant> ChatParticipants { get; set; }
        public virtual ICollection<Message> Messages { get; set; }
    }
}
```

#### Entities/ChatParticipant.cs
```csharp
using System;

namespace BananaChat.Core.Entities
{
    public class ChatParticipant : BaseEntity
    {
        public Guid ChatId { get; set; }
        public Guid UserId { get; set; }
        public DateTime JoinedAt { get; set; }
        public DateTime? LastReadMessageAt { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsMuted { get; set; }

        // Navigation properties
        public virtual Chat Chat { get; set; }
        public virtual User User { get; set; }
    }
}
```

#### Entities/Message.cs
```csharp
using System;
using System.Collections.Generic;
using BananaChat.Core.Enums;

namespace BananaChat.Core.Entities
{
    public class Message : BaseEntity
    {
        public Guid ChatId { get; set; }
        public Guid UserId { get; set; }
        public string Content { get; set; }
        public MessageType MessageType { get; set; }
        public MessageStatus Status { get; set; }
        public Guid? ReplyToMessageId { get; set; }
        public bool IsEdited { get; set; }
        public DateTime? EditedAt { get; set; }
        public bool IsPinned { get; set; }

        // Navigation properties
        public virtual Chat Chat { get; set; }
        public virtual User User { get; set; }
        public virtual Message ReplyToMessage { get; set; }
        public virtual ICollection<Attachment> Attachments { get; set; }
        public virtual ICollection<Message> Replies { get; set; }
    }
}
```

#### Entities/Attachment.cs
```csharp
using System;
using BananaChat.Core.Enums;

namespace BananaChat.Core.Entities
{
    public class Attachment : BaseEntity
    {
        public Guid MessageId { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public long FileSizeBytes { get; set; }
        public string MimeType { get; set; }
        public MessageType AttachmentType { get; set; }

        // Navigation properties
        public virtual Message Message { get; set; }
    }
}
```

#### Entities/Call.cs
```csharp
using System;
using System.Collections.Generic;
using BananaChat.Core.Enums;

namespace BananaChat.Core.Entities
{
    public class Call : BaseEntity
    {
        public Guid ChatId { get; set; }
        public CallType CallType { get; set; }
        public CallStatus Status { get; set; }
        public Guid InitiatedByUserId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int DurationSeconds { get; set; }

        // Navigation properties
        public virtual Chat Chat { get; set; }
        public virtual ICollection<CallParticipant> CallParticipants { get; set; }
    }
}
```

#### Entities/CallParticipant.cs
```csharp
using System;
using BananaChat.Core.Enums;

namespace BananaChat.Core.Entities
{
    public class CallParticipant : BaseEntity
    {
        public Guid CallId { get; set; }
        public Guid UserId { get; set; }
        public DateTime JoinedAt { get; set; }
        public DateTime? LeftAt { get; set; }
        public CallStatus ParticipantStatus { get; set; }

        // Navigation properties
        public virtual Call Call { get; set; }
        public virtual User User { get; set; }
    }
}
```

---

### 4. Interfaces

#### Interfaces/IRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using BananaChat.Core.Entities;

namespace BananaChat.Core.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<T> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        Task<int> CountAsync(Expression<Func<T, bool>> predicate = null);
        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task DeleteRangeAsync(IEnumerable<T> entities);
        IQueryable<T> AsQueryable();
    }
}
```

#### Interfaces/IUnitOfWork.cs
```csharp
using System;
using System.Threading.Tasks;
using BananaChat.Core.Entities;
using BananaChat.Core.Interfaces.Repositories;

namespace BananaChat.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IChatRepository Chats { get; }
        IMessageRepository Messages { get; }
        IChatParticipantRepository ChatParticipants { get; }
        ICallRepository Calls { get; }
        ICallParticipantRepository CallParticipants { get; }
        IAttachmentRepository Attachments { get; }

        Task<int> SaveChangesAsync();
        Task<bool> BeginTransactionAsync();
        Task<bool> CommitTransactionAsync();
        Task<bool> RollbackTransactionAsync();
    }
}
```

#### Interfaces/Repositories/IUserRepository.cs
```csharp
using System;
using System.Threading.Tasks;
using BananaChat.Core.Entities;

namespace BananaChat.Core.Interfaces.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
        Task<User> GetByUsernameAsync(string username);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> UsernameExistsAsync(string username);
    }
}
```

#### Interfaces/Repositories/IChatRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BananaChat.Core.Entities;

namespace BananaChat.Core.Interfaces.Repositories
{
    public interface IChatRepository : IRepository<Chat>
    {
        Task<Chat> GetChatWithParticipantsAsync(Guid chatId);
        Task<Chat> GetOneToOneChatAsync(Guid userId1, Guid userId2);
        Task<IEnumerable<Chat>> GetUserChatsAsync(Guid userId);
        Task<IEnumerable<Chat>> GetUserChatsWithMessagesAsync(Guid userId, int pageNumber, int pageSize);
    }
}
```

#### Interfaces/Repositories/IMessageRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BananaChat.Core.Entities;

namespace BananaChat.Core.Interfaces.Repositories
{
    public interface IMessageRepository : IRepository<Message>
    {
        Task<IEnumerable<Message>> GetChatMessagesAsync(Guid chatId, int pageNumber, int pageSize);
        Task<Message> GetMessageWithAttachmentsAsync(Guid messageId);
        Task<IEnumerable<Message>> GetUserMessagesAsync(Guid userId);
        Task<int> GetUnreadMessageCountAsync(Guid chatId, Guid userId);
    }
}
```

#### Interfaces/Repositories/IChatParticipantRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BananaChat.Core.Entities;

namespace BananaChat.Core.Interfaces.Repositories
{
    public interface IChatParticipantRepository : IRepository<ChatParticipant>
    {
        Task<ChatParticipant> GetParticipantAsync(Guid chatId, Guid userId);
        Task<IEnumerable<ChatParticipant>> GetChatParticipantsAsync(Guid chatId);
        Task<bool> IsUserInChatAsync(Guid chatId, Guid userId);
    }
}
```

#### Interfaces/Repositories/ICallRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BananaChat.Core.Entities;

namespace BananaChat.Core.Interfaces.Repositories
{
    public interface ICallRepository : IRepository<Call>
    {
        Task<Call> GetCallWithParticipantsAsync(Guid callId);
        Task<IEnumerable<Call>> GetUserCallsAsync(Guid userId);
        Task<IEnumerable<Call>> GetChatCallsAsync(Guid chatId);
    }
}
```

#### Interfaces/Repositories/ICallParticipantRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BananaChat.Core.Entities;

namespace BananaChat.Core.Interfaces.Repositories
{
    public interface ICallParticipantRepository : IRepository<CallParticipant>
    {
        Task<IEnumerable<CallParticipant>> GetCallParticipantsAsync(Guid callId);
        Task<CallParticipant> GetParticipantAsync(Guid callId, Guid userId);
    }
}
```

#### Interfaces/Repositories/IAttachmentRepository.cs
```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BananaChat.Core.Entities;

namespace BananaChat.Core.Interfaces.Repositories
{
    public interface IAttachmentRepository : IRepository<Attachment>
    {
        Task<IEnumerable<Attachment>> GetMessageAttachmentsAsync(Guid messageId);
    }
}
```

---

### 5. DTOs

#### DTOs/Auth/AuthResponse.cs
```csharp
using System;

namespace BananaChat.Core.DTOs.Auth
{
    public class AuthResponse
    {
        public Guid UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime ExpiresIn { get; set; }
    }
}
```

#### DTOs/User/UserDto.cs
```csharp
using System;
using BananaChat.Core.Enums;

namespace BananaChat.Core.DTOs.User
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ProfilePictureUrl { get; set; }
        public string Bio { get; set; }
        public UserStatus Status { get; set; }
        public DateTime? LastSeenAt { get; set; }
        public bool IsOnline { get; set; }
    }
}
```

#### DTOs/Chat/ChatDto.cs
```csharp
using System;
using BananaChat.Core.Enums;

namespace BananaChat.Core.DTOs.Chat
{
    public class ChatDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ProfilePictureUrl { get; set; }
        public ChatType ChatType { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public string LastMessage { get; set; }
        public int UnreadCount { get; set; }
    }
}
```

#### DTOs/Message/MessageDto.cs
```csharp
using System;
using System.Collections.Generic;
using BananaChat.Core.Enums;

namespace BananaChat.Core.DTOs.Message
{
    public class MessageDto
    {
        public Guid Id { get; set; }
        public Guid ChatId { get; set; }
        public Guid UserId { get; set; }
        public string Username { get; set; }
        public string UserProfilePictureUrl { get; set; }
        public string Content { get; set; }
        public MessageType MessageType { get; set; }
        public MessageStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsEdited { get; set; }
        public bool IsPinned { get; set; }
        public List<AttachmentDto> Attachments { get; set; }
    }
}
```

#### DTOs/Message/AttachmentDto.cs
```csharp
using System;
using BananaChat.Core.Enums;

namespace BananaChat.Core.DTOs.Message
{
    public class AttachmentDto
    {
        public Guid Id { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public long FileSizeBytes { get; set; }
        public string MimeType { get; set; }
        public MessageType AttachmentType { get; set; }
    }
}
```

#### DTOs/Call/CallDto.cs
```csharp
using System;
using System.Collections.Generic;
using BananaChat.Core.Enums;

namespace BananaChat.Core.DTOs.Call
{
    public class CallDto
    {
        public Guid Id { get; set; }
        public Guid ChatId { get; set; }
        public CallType CallType { get; set; }
        public CallStatus Status { get; set; }
        public Guid InitiatedByUserId { get; set; }
        public string InitiatedByUsername { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int DurationSeconds { get; set; }
        public List<CallParticipantDto> CallParticipants { get; set; }
    }
}
```

#### DTOs/Common/PagedResponse.cs
```csharp
using System.Collections.Generic;

namespace BananaChat.Core.DTOs.Common
{
    public class PagedResponse<T>
    {
        public List<T> Data { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public bool HasPreviousPage { get; set; }
        public bool HasNextPage { get; set; }
    }
}
```

---

### 6. Services Example Structure

#### Services/Abstract/BaseService.cs
```csharp
using System;
using BananaChat.Core.Interfaces;

namespace BananaChat.Core.Services.Abstract
{
    public abstract class BaseService
    {
        protected readonly IUnitOfWork _unitOfWork;

        protected BaseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }
    }
}
```

---

### 7. Exceptions

#### Exceptions/ApplicationException.cs
```csharp
using System;

namespace BananaChat.Core.Exceptions
{
    public class ApplicationException : Exception
    {
        public ApplicationException(string message) : base(message) { }
        public ApplicationException(string message, Exception innerException) 
            : base(message, innerException) { }
    }
}
```

#### Exceptions/NotFoundException.cs
```csharp
using System;

namespace BananaChat.Core.Exceptions
{
    public class NotFoundException : ApplicationException
    {
        public NotFoundException(string message) : base(message) { }
    }
}
```

---

### 8. Constants

#### Constants/ErrorMessages.cs
```csharp
namespace BananaChat.Core.Constants
{
    public static class ErrorMessages
    {
        // User
        public const string UserNotFound = "User not found.";
        public const string UserAlreadyExists = "User already exists.";
        public const string InvalidCredentials = "Invalid username or password.";
        
        // Chat
        public const string ChatNotFound = "Chat not found.";
        public const string NotChatParticipant = "User is not a participant of this chat.";
        public const string CannotCreateChatWithSelf = "Cannot create a chat with yourself.";
        
        // Message
        public const string MessageNotFound = "Message not found.";
        public const string CannotEditOthersMessage = "You cannot edit another user's message.";
        
        // Call
        public const string CallNotFound = "Call not found.";
        public const string CallAlreadyActive = "A call is already active in this chat.";
        
        // General
        public const string Unauthorized = "Unauthorized access.";
        public const string ValidationFailed = "Validation failed.";
    }
}
```

---

## Domain Architecture Overview

### Core Responsibilities by Entity

**User Domain**
- Authentication & Authorization
- Profile Management
- Status Management
- User Search & Discovery

**Chat Domain**
- Chat Creation (1-to-1 & Group)
- Participant Management
- Chat Settings
- Chat Archiving

**Message Domain**
- Message Sending & Storage
- Message Editing & Deletion
- Message Status Tracking
- File Attachments
- Message Search

**Call Domain**
- Call Initiation & Termination
- Call Type Management (Audio/Video)
- Call Duration Tracking
- Call History
- Participant Management

**Common Cross-Domain Features**
- Notifications
- Validation
- Encryption (for sensitive data)
- Audit Logging

---

## Key Design Decisions

1. **Soft Delete**: All entities have `IsDeleted` flag for audit purposes
2. **Timestamps**: All entities track `CreatedAt`, `UpdatedAt`
3. **GUID for IDs**: Better for distributed systems and security
4. **Specification Pattern**: For complex queries (future implementation)
5. **Repository Pattern**: Abstraction over data access
6. **Unit of Work**: Transaction management
7. **DTOs**: Separation between entities and API contracts
8. **Enum-based Status**: Better type safety than strings

---

## Usage in Application Layer

The Core project dependencies will be referenced in:
- **Application/Services**: Business logic using repositories
- **API/Controllers**: Using services and mapping DTOs
- **Infrastructure/Repositories**: Implementing IRepository interfaces
- **Infrastructure/Persistence**: DbContext mapping entities