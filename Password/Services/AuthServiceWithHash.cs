using Konscious.Security.Cryptography;
using Password.DTOs;
using Password.Models;
using Password.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace Password.Services
{
    public class AuthServiceWithHash : IAuthService
    {
        List<User> users_list = new List<User>
        {
            new User
            {
                Id = 1,
                Email = "hethr@gmail.com",
                Password = null,
                PasswordHash = "c8578adf166e6e22e6ac9549bc8466579b347afee0f816a77566c55ccbc51c04",
                PasswordSalt = "V8yGau1ncx8G2njbxWKbv04m2jh3PZ"
            },
            new User
            {
                Id = 2,
                Email = "frejhte@gmail.com",
                Password = null,
                PasswordHash = "708a44a6f17a6baa0bdf840d79f7c7c968ed7a58d330b8f63faca83ac1179e6b",
                PasswordSalt = "T3TIiU2LcWTOk4enEVvIxthpFg0admIqre1YtAAvR5LYH6dLexu"
            }
        };
        int id = 1;
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        public void Register(RegisterDto obj)
        {
            Random random = new Random();
            var salt = Return_random_salt(random.Next(chars.Length));
            var user = new User
            {
                Id = id++,
                Email = obj.Email,
                Password = obj.Password,
                PasswordHash = Encoder_aes(obj.Password),
                PasswordSalt = salt
            };
            users_list.Add(user);
            id++;
        }

        public List<User> GetAllUsers()
        {
            return users_list;
        }

        public User Login(LoginDto obj)
        {
            var user = users_list.FirstOrDefault(u_tmp => u_tmp.Email.Equals(obj.Email));
            return user;
        }

        private string Return_hash_password(string pass)
        {
            using (SHA256 hasher = SHA256.Create())
            {
                byte[] bytes = hasher.ComputeHash(System.Text.Encoding.UTF8.GetBytes(pass));
                StringBuilder builder = new StringBuilder();
                foreach(var elem in bytes)
                {
                    builder.Append(elem.ToString("x2"));
                }
                return builder.ToString();
            }
        }
        //-----------------------------------Own hash--------------------------------
        private string Return_hash_Mine(string pass, string salt)
        {
            string full_password = pass + salt;
            string new_pass = Convert.ToBase64String(Encoding.UTF8.GetBytes(full_password)); 

            byte[] saltBytes = Encoding.UTF8.GetBytes(salt);

            byte[] passBytes = Encoding.UTF8.GetBytes(new_pass);

            var argon2 = new Argon2id(passBytes)
            {
                Salt = saltBytes,
                DegreeOfParallelism = 8,
                Iterations = 4,
                MemorySize = 1024 * 64
            };
            byte[] hashy_pass = argon2.GetBytes(32);

            using var hasher = new Rfc2898DeriveBytes(hashy_pass, saltBytes, 1000, HashAlgorithmName.SHA256);

            byte[] hash = hasher.GetBytes(32);

            return Convert.ToBase64String(hash);
        }
        //--------------------------------------------------------------------------------------
        private string Return_hash_argon2(string pass, string salt)
        {
            byte[] saltBytes = Encoding.UTF8.GetBytes(salt);

            byte[] passBytes = Encoding.UTF8.GetBytes(pass);

            var argon2 = new Argon2id(passBytes)
            {
                Salt = saltBytes,
                DegreeOfParallelism = 8,
                Iterations = 4,
                MemorySize = 1024 * 64
            };
            byte[] hash = argon2.GetBytes(32);

            return Convert.ToBase64String(hash);
        }

        private string Return_hash_pbkd2(string pass, string salt)
        {
            byte[] saltBytes = Encoding.UTF8.GetBytes(salt);

            byte[] passBytes = Encoding.UTF8.GetBytes(pass);

            using var hasher = new Rfc2898DeriveBytes(pass, saltBytes, 1000, HashAlgorithmName.SHA256);

            byte[] hash = hasher.GetBytes(32);

            return Convert.ToBase64String(hash);
        }

        private bool Verify_password(string pass, string salt, string savedPass)
        {
            string tmp_hash = Return_hash_pbkd2(pass, salt);
            return tmp_hash == savedPass;
        }

        private bool Verify_pass_sha256(string pass, string savedPass)
        {
            string tmp_hash = Return_hash_password(pass);
            return tmp_hash == savedPass;
        }

        private string Return_random_salt(int count_of_nums)
        {
            
            var line = new StringBuilder();

            for (int i = 0;  i < count_of_nums; i++)
            {
                line.Append(chars[new Random().Next(chars.Length)]);
            }
            return line.ToString();
        }

        private string Encoder_aes(string line)
        {
            using Aes aes = Aes.Create();

            aes.GenerateKey();
            aes.GenerateIV();

            byte[] encrypted;
            using var ms = new MemoryStream();
            using var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);
            using (var sw = new StreamWriter(cs))
            {
                sw.Write(line);
                sw.Close();
                encrypted = ms.ToArray();
            };
            return Convert.ToBase64String(encrypted);
        }

        private string Decoder_aes(string encryptedLine, byte[] key, byte[] iv)
        {
            using Aes aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            byte[] encryptedBytes = Convert.FromBase64String(encryptedLine);
            string decrypted;
            using var ms = new MemoryStream(encryptedBytes);
            using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using (var sr = new StreamReader(cs))
            {
                decrypted = sr.ReadToEnd();
            }
            return decrypted;
        }
    }
}
