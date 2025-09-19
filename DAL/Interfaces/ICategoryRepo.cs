using DAL.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface ICategoryRepo
    {
        List<News> GetAllCategory(int category);
        List<News> GetDateCat(DateTime date, string name);
    }
}
