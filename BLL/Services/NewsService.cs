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
    public class NewsService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg => {
                cfg.CreateMap<News, NewsDTO>().ReverseMap();
            });
            return new Mapper(config);
        }
        public static List<NewsDTO> GetAll()
        {
            var data = DataAccessFactory.NewsData().GetAll();
            return GetMapper().Map<List<NewsDTO>>(data);
        }
        public static NewsDTO GetId(int id)
        {
            var data = DataAccessFactory.NewsData().GetId(id);
            return GetMapper().Map<NewsDTO>(data);
        }
        public static List<NewsDTO> GetDate(DateTime date)
        {
            var data = DataAccessFactory.NewsData().GetDate(date);
            return GetMapper().Map<List<NewsDTO>>(data);
        }
        public static bool Create(NewsDTO news)
        {
            var data = GetMapper().Map<News>(news);
            data.Date = DateTime.Now;
            return DataAccessFactory.NewsData().Create(data);
        }
        public static bool Update(NewsDTO dto)
        {
            var news = GetMapper().Map<News>(dto);
            return DataAccessFactory.NewsData().Update(news);
        }
        public static bool Delete(int id) 
        {
            return DataAccessFactory.NewsData().Delete(id);
        }
    }
}
