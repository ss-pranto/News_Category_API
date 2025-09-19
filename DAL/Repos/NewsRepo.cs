using DAL.EF;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class NewsRepo : INewsRepo
    {
        NewsCategoryEntities db;
        public NewsRepo()
        {
            db = new NewsCategoryEntities();
        }

        public bool Create(News news)
        {
            db.Newses.Add(news);
            return db.SaveChanges()>0;
        }

        public bool Delete(int id)
        {
            var data = db.Newses.Find(id);
            if (data == null) return false;
            db.Newses.Remove(data);
            return db.SaveChanges()>0;
        }

        public List<News> GetAll()
        {
            return db.Newses.ToList();
        }

        public List<News> GetDate(DateTime date)
        {
            return db.Newses.Where(s=> s.Date == date.Date).ToList();
        }

        public News GetId(int id)
        {
            return db.Newses.Find(id);
        }

        public bool Update(News news)
        {
            var existing = db.Newses.Find(news.Id);
            if (existing == null) return false;
            if(news.Date != null)
            {
                existing.Date = news.Date;
            }
            if (news.CId != 0)
            {
                existing.CId = news.CId;
            }

            // update fields
            existing.Title = news.Title;

            return db.SaveChanges() > 0;
        }
    }
}
