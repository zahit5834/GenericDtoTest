using GenericDtoTest.DataAccessLayer.Abstract;
using GenericDtoTest.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericDtoTest.DataAccessLayer.Concrete.Repositories
{
    public class ProjectRepository : GenericRepository<Project>, IProjectDal
    {
    }
}
