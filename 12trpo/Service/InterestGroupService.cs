using _12trpo.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12trpo.Service
{
    public class InterestGroupService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<InterestGroup> Groups { get; set; } = new();

        public void GetAll()
        {
            var groups = _db.InterestGroups.ToList();
            Groups.Clear();
            foreach (var group in groups)
            {
                Groups.Add(group);
            }
        }

        public void Add(InterestGroup group)
        {
            if (_db.InterestGroups.Any(g => g.Title == group.Title))
            {
                throw new Exception("Группа с таким названием уже существует!");
            }

            _db.InterestGroups.Add(group);
            _db.SaveChanges();
            Groups.Add(group);
        }

        public void Update(InterestGroup group)
        {
            _db.InterestGroups.Update(group);
            _db.SaveChanges();
        }

        public void Remove(InterestGroup group)
        {
            _db.InterestGroups.Remove(group);
            _db.SaveChanges();
            Groups.Remove(group);
        }
    }
}
