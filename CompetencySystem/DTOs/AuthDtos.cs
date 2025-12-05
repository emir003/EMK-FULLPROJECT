namespace CompetencySystem.DTOs
{
    // DTO для авторизации (логин)
    public class LoginRequest
    {
        public string Login { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    public class LoginResponse
    {
        public string Token { get; set; } = null!;
        public string Role { get; set; } = null!;
    }
    // DTO для создания пользователя (используется администратором)
    public class CreateUserRequest
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime BirthDate { get; set; }
        public string Position { get; set; } = null!;
        public string Login { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = "User"; // по умолчанию обычный пользователь
    }

    // DTO для передачи информации о пользователе (ответ API)
    public class UserDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime BirthDate { get; set; }
        public string Position { get; set; } = null!;
        public string Login { get; set; } = null!;
        public string Role { get; set; } = null!;
    }

    // DTO для обновления пользователя (используется администратором)
    public class UpdateUserRequest
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime BirthDate { get; set; }
        public string Position { get; set; } = null!;
        public string Login { get; set; } = null!;
        public string? Password { get; set; } // необязательный, если пароль не меняем
        public string Role { get; set; } = "User";
    }
}
