using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _12trpo.Data
{
    public class UserProfile : ObservableObject
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }
        private string avatarUrl = "D:\\UCHEBNIE\\isomatov_h\\trpo-sp\\TRPO\\12trpo\\12trpo\\media\\userpic.png";
        public string AvatarUrl
        {
            get => avatarUrl;
            set => SetProperty(ref avatarUrl, value);
        }
        private string _phone = "";
        public string Phone
        {
            get => _phone;
            set => SetProperty(ref _phone, value);
        }
        private DateTime birthday = DateTime.Now.AddYears(-18);
        public DateTime Birthday
        {
            get => birthday;
            set => SetProperty(ref birthday, value);
        }
        private string _bio = "";
        public string Bio
        {
            get => _bio;
            set => SetProperty(ref _bio, value);
        }
        private User _user;
        public User User
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }
    }
}
