using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Models.UpdateBookModel
{
    public class UpdateBookRequesModel
    {
        [Required]
        public string BookId { get;  set; }
        public string? BookName { get;  set; }
        public string? Author { get;  set; }
        public string? Title { get;  set; }
        public string? Description { get;  set; }
    }
}
