using System;
using System.Collections.Generic;
using System.Text;

namespace CourseMaster.Domain.Entities
{
    public class Tag
    {
        public Guid Id { get; set; }

        public required string Title { get; set; }
    }
}
