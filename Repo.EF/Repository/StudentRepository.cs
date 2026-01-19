using System;
using System.Collections.Generic;
using System.Linq;
using Repo.EF.Models;
using Repo.EF.Database;

namespace Repo.EF.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly StudentDbContext _context = new StudentDbContext(); // tightly coupled

        int IStudentRepository.CreateStudent(Students student)
        {
            _context.students.Add(student);
            return _context.SaveChanges(); // returns number of rows affected
        }
        int IStudentRepository.DeleteStudent(int id)
        {
            var student = _context.students.Find(id);
            if (student != null)
            {
                _context.students.Remove(student);
                return _context.SaveChanges();
            }
            return 0; // nothing deleted
        }
        IEnumerable<Students> IStudentRepository.GetAll()
        {
            return _context.students.ToList();
        }
        Students IStudentRepository.GetById(int id)
        {
            return _context.students.Find(id);
        }
        void IStudentRepository.UpdateStudents(Students student)
        {
            var existing = _context.students.Find(student.studentId);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(student);
                _context.SaveChanges();
            }
        }
    }
}
