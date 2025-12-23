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
    public class HeroManager : GenericManager<Hero>, IHeroService
    {
        IHeroDal _heroDal;
        public HeroManager(IHeroDal heroDal) : base(heroDal)
        {
            _heroDal = heroDal;
        }
    }
}
