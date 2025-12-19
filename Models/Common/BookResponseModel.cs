using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Common
{
    public class BookResponseModel<T>
    {
        public bool IsSuccess { get; set; }
        public string StatusCode { get; set; }

        public string Message { get; set; }

        public T Data { get; set; }
    }
}
