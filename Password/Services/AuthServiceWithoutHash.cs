//using Password.DTOs;
//using Password.Models;
//using Password.Services.Interfaces;

//namespace Password.Services
//{
//    public class AuthServiceWithoutHash : IAuthService
//    {
//        List<User> users_list = new List<User>();
//        int id = 1;

//        public void Register(RegisterDto obj)
//        {
//            var user = new User
//            {
//                Id = id++,
//                Email = obj.Email,
//                Password = obj.Password
//            };
//            users_list.Add(user);
//            id++;
//        }

//        public List<User> GetAllUsers()
//        {
//            return users_list;
//        }
//    }
//}
