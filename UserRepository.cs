using System;
using System.Collections.Generic;
using System.IO;
using UserApplication.Models;


    namespace UserApplication.Data
    {
        public class UserRepository
        {
            private readonly string filePath = "C:\\Users\\srini\\OneDrive\\Desktop\\dotnet\\UserApplication\\users.txt";

            public List<User> GetAllUsers()
            {
                var users = new List<User>();
                if (!File.Exists(filePath)) return users;

                foreach (var line in File.ReadAllLines(filePath))
                {
                    if (!string.IsNullOrWhiteSpace(line))
                        users.Add(User.FromString(line));
                }
                return users;
            }

            public void AddUser(User user)
            {
                File.AppendAllText(filePath, user + Environment.NewLine);
            }

            public void UpdateUser(User updatedUser)
            {
                var users = GetAllUsers();
                for (int i = 0; i < users.Count; i++)
                {
                    if (users[i].Email.Equals(updatedUser.Email, StringComparison.OrdinalIgnoreCase))
                        users[i] = updatedUser;
                }
                File.WriteAllLines(filePath, users.ConvertAll(u => u.ToString()));
            }
        }
    }


