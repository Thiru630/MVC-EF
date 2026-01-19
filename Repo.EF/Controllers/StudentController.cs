using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Repo.EF.Repository;
using Repo.EF.Models; // make sure you include your Students model

namespace Repo.EF.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepository studentRepository = new StudentRepository();

        [HttpGet]
        public ActionResult GetAllStudents()
        {
            var students = studentRepository.GetAll();
            return View(students);
        }

        [HttpGet]
        public ActionResult CreateStudent()
        {
            return View(); // returns an empty form
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateStudent(Students student)
        {
            if (ModelState.IsValid)
            {
                studentRepository.CreateStudent(student);
                return RedirectToAction("GetAllStudents"); // redirect after successful creation
            }
            return View(student); // redisplay form with validation errors
        }

        [HttpGet]
        public ActionResult GetById(int id)
        {
            var student = studentRepository.GetById(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student); // pass student to the view
        }
                
        [HttpGet]
        public ActionResult UpdateStudent(int id)
        {
            var student = studentRepository.GetById(id);
            return View(student);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStudent(Students student)
        {
            if (ModelState.IsValid)
            {
                studentRepository.UpdateStudents(student);
                return RedirectToAction("GetAllStudents");
            }
            return View(student); // redisplay form with validation errors
        }
        [HttpGet]
        public ActionResult DeleteStudent(int id)
        {
            var student = studentRepository.GetById(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student); // confirmation page
        }
        [HttpPost, ActionName("DeleteStudent")]
      
        public ActionResult DeleteConfirmed(int id)
        {
            studentRepository.DeleteStudent(id);
            return RedirectToAction("GetAllStudents");
        }
    }
}