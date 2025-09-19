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
    internal class CategoryRepo : ICategoryRepo
    {
        NewsCategoryEntities db;
        public CategoryRepo() 
        {
            db = new NewsCategoryEntities();
        }
        public List<News> GetAllCategory(int category)
        {
            return db.Newses.Where(s=> s.CId == category).ToList();
        }
        public List<News> GetDateCat(DateTime date, string name)
        {
            return db.Newses.Include(n => n.Category).Where(s => s.Category.Name == name && DbFunctions.TruncateTime(s.Date) == date).ToList();
        }
    }
}
