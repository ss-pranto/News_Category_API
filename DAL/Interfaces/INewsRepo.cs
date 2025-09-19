using DAL.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface INewsRepo
    {
        List<News> GetAll();
        News GetId(int id);
        List<News> GetDate(DateTime date);
        bool Create(News news);
        bool Update(News news);
        bool Delete(int id);
    }
}
