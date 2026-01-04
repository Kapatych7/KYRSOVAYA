using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.Events
{
    // Событие: Пользователь зарегистрирован
    public record UserRegisteredEvent
    {
        public Guid UserId { get; init; }
        public string Email { get; init; } = string.Empty;
        public string Role { get; init; } = string.Empty;
        public DateTime RegisteredAt { get; init; }
    }

    // Событие: Пользователь вошел в систему
    public record UserLoggedInEvent
    {
        public Guid UserId { get; init; }
        public DateTime LoggedInAt { get; init; }
        public string? UserAgent { get; init; }
    }
}
