using System;
using System.Collections.Generic;
using System.Text;

namespace Notatki.Model
{
    public class Note
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
