using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Aqua.Fac.Gateway.SharedKernel.Models
{
    public class ResultMsg
    {
        /// <summary>
        /// HTTP status code
        /// </summary>
        public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;
        /// <summary>
        /// A short, readable summary of the problem type
        /// Can carry different information based on different http status codes
        /// </summary>
        public string Title { get; set; } = "Succeeded";
        /// <summary>
        /// Carrying url address
        /// </summary>
        public string? Url { get; set; } = string.Empty;

        public string TraceId { get; set; } = string.Empty;
        /// <summary>
        /// A readable description specific to this problem.
        /// </summary>
        public Dictionary<string, string>? Detail { get; set; }
    }

    public class ResultMsg<T> : ResultMsg
    {
        public T? Data { get; set; }

        public ResultMsg(T data)
        {
            Data = data;
        }

        public ResultMsg()
        {

        }
    }
}
