using BLL.DTO;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace PresentLayer.Controllers
{
    public class NewsController : ApiController
    {
        [RoutePrefix("api/news")]
        public class StudentController : ApiController
        {
            [HttpGet]
            [Route("all")]
            public HttpResponseMessage GetAll()
            {
                var data = NewsService.GetAll();
                if (data == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "News not found");
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            [HttpGet]
            [Route("{id}")]
            public HttpResponseMessage GetId(int id)   // accept id parameter
            {
                var data = NewsService.GetId(id);
                if (data == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "News not found");
                }
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            [HttpGet]
            [Route("date/{date}")]
            public HttpResponseMessage GetDate(DateTime date)   // accept id parameter
            {
                var data = NewsService.GetDate(date);
                if (data == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No news found for this date");
                }

                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            [HttpPost]
            [Route("create")]
            public HttpResponseMessage Create(NewsDTO news)   // accept id parameter
            {
                var data = NewsService.Create(news);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            [HttpPut]
            [Route("{id}")]
            public HttpResponseMessage Update(int id, NewsDTO dto)
            {
                dto.Id = id;
                var success = NewsService.Update(dto);
                if (!success) return Request.CreateResponse(HttpStatusCode.NotFound, "News not found");
                return Request.CreateResponse(HttpStatusCode.OK, success);
            }
            [HttpDelete]
            [Route("delete/{id}")]
            public HttpResponseMessage Delete(int id) 
            { 
                var delete = NewsService.Delete(id);
                if (!delete) return Request.CreateResponse(HttpStatusCode.NotFound, "News not found");
                return Request.CreateResponse(HttpStatusCode.OK, delete);
            }
        }
    }
}
