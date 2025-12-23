using GenericDtoTest.BusinessLayer.Abstract;
using GenericDtoTest.DataAccessLayer.Abstract;
using GenericDtoTest.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericDtoTest.BusinessLayer.Concrete
{
    public class GalleryManager : GenericManager<Gallery>, IGalleryService
    {
        IGalleryDal _galleryDal;
        public GalleryManager(IGalleryDal galleryDal) : base(galleryDal)
        {
            _galleryDal = galleryDal;
        }
    }
}
