using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericDtoTest.EntityLayer.Entities
{
    public class Gallery
    {
        public int GalleryId { get; set; }
        public string URL { get; set; }
        public ICollection<Project> Projects { get; set; }
        public ICollection<Hero> Heroes { get; set; }
    }
}
