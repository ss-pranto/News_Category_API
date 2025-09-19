using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace PresentLayer.Controllers
{
    [RoutePrefix("api/news")]
    public class CategoryController : ApiController
    {
        [HttpGet]
        [Route("category/{category}")]
        public HttpResponseMessage GetAll(int category)
        {
            var data = CategoryService.GetAllCategory(category);
            if (data == null)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, "News not found");
            }
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
        [HttpGet]
        [Route("date/{date}/category/{catName}")]
        public HttpResponseMessage GetDateCat(DateTime date, string catName)
        {
            var data = CategoryService.GetDateCat(date, catName);
            if (data == null)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, "News not found");
            }
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
