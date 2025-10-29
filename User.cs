namespace UserApplication.Models
{
    public class User
    {
        public string Name { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string EncryptedPassword { get; set; }

        public User(string name, string username, string email, string encryptedPassword)
        {
            Name = name;
            Username = username;
            Email = email;
            EncryptedPassword = encryptedPassword;
        }

        public override string ToString()
        {
            return $"{Name}|{Username}|{Email}|{EncryptedPassword}";
        }

        public static User FromString(string line)
        {
            var parts = line.Split('|');
            return new User(parts[0], parts[1], parts[2], parts[3]);
        }
    }
}
