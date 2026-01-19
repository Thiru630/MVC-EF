using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repo.EF.Models;


namespace Repo.EF.Repository
{
    public interface IStudentRepository
    {
        IEnumerable<Students> GetAll();
        Students GetById(int id);
        int CreateStudent(Students s);
        void UpdateStudents(Students s);
        int DeleteStudent(int id);
    }
}
