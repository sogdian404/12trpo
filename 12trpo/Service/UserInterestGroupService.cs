using _12trpo.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12trpo.Service
{
    public class UserInterestGroupService
    {
        private AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<UserInterestGroup> UserInterestGroups { get; set; } = new();
        public ObservableCollection<UserInterestGroup> Members { get; set; } = new();

        public void AddUserToGroup(int userId, int groupId, DateTime joinedAt, bool isModerator)
        {
            var userInterestGroup = new UserInterestGroup
            {
                UserId = userId,
                InterestGroupId = groupId,
                JoinedAt = joinedAt,
                IsModerator = isModerator
            };

            _db.UserInterestGroups.Add(userInterestGroup);
            _db.SaveChanges();
            GetGroupMembers(groupId);
        }

        public void GetGroupMembers(int groupId)
        {
            Members.Clear();
            var members = _db.UserInterestGroups
                .Include(uig => uig.User)
                .Where(uig => uig.InterestGroupId == groupId)
                .ToList();
            foreach (var member in members)
            {
                Members.Add(member);
            }
           }

        public void GetUserGroups(int userId)
        {
            var groups =
             _db.UserInterestGroups
                .Include(uig => uig.InterestGroup)
                .Where(uig => uig.UserId == userId)
                .ToList();

            foreach (var group in groups)
            {
                UserInterestGroups.Add(group);
            }
        }

        public void RemoveUserFromGroup(int userId, int groupId)
        {
            var record = _db.UserInterestGroups
                .FirstOrDefault(uig => uig.UserId == userId && uig.InterestGroupId == groupId);

            if (record != null)
            {
                _db.UserInterestGroups.Remove(record);
                _db.SaveChanges();
            }
        }
    }
}
