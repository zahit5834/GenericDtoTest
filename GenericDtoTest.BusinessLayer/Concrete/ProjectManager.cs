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
    public class ProjectManager : GenericManager<Project>, IProjectService
    {
        IProjectDal _projectDal;
        public ProjectManager(IProjectDal projectDal) : base(projectDal)
        {
            _projectDal = projectDal;
        }
    }
}
