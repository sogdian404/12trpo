using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _12trpo.Data
{
    class Manager :ObservableObject
    {
        public static User _user = new User();
        public User User
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }
    }
}
