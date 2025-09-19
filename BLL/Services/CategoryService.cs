using AutoMapper;
using BLL.DTO;
using DAL;
using DAL.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class CategoryService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg => {
                cfg.CreateMap<News, NewsDTO>().ReverseMap();
            });
            return new Mapper(config);
        }
        public static List<NewsDTO> GetAllCategory(int category) 
        {
            var data = DataAccessFactory.CategoryData().GetAllCategory(category);
            return GetMapper().Map<List<NewsDTO>>(data);
        }
        public static List<NewsDTO> GetDateCat(DateTime date, string name)
        {
            var data = DataAccessFactory.CategoryData().GetDateCat(date, name);
            return GetMapper().Map<List<NewsDTO>>(data);
        }
    }
}
