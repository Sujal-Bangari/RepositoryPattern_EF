using RepositoryPattern_EF.Models;
using RepositoryPattern_EF.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace RepositoryPattern_EF.Controllers
{
    public class StudentsController : Controller
    {
        //private readonly IStudentRepository _repo;
        //public StudentsController() { }
        //public StudentsController(IStudentRepository repo)
        //{
        //    _repo = repo;
        //}

        IStudentRepository _repo = new StudentRepository();
        // GET: Students
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetStudents()
        {
            var st = _repo.GetAll();
            return View(st);
            
        }

        //[HttpGet]
        //public ActionResult Search()
        //{
        //    return View();
        //}

        //[HttpPost]
        //public ActionResult Search(int? id)
        //{
        //    if (id == null)
        //    {
        //        // Handle missing id gracefully
        //        return View("Search");
        //    }

        //    var stud = _repo.GetById(id.Value);
        //    return RedirectToAction("GetStudentDetails");
        //}
        public ActionResult GetStudentDetails()
        {
            return View();
        }
        [HttpPost]
        public ActionResult GetStudentDetails(int id) 
        {
            var std = _repo.GetById(id);
            return Content("Name: "+std.name+" "+"Age: "+std.age + " " + "Email: " + std.email);
        }

        [HttpGet]
        public ActionResult AddStudent()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddStudent(Students s) 
        {
            if (ModelState.IsValid)
            {
                _repo.CreateStudent(s);
                return RedirectToAction("GetStudents");
            }
            return View(s);

        }
        public ActionResult UpdateStudent(int id)
        {
            var student =_repo.GetById(id);
            return View(student);
        }

        [HttpPost]
        public ActionResult UpdateStudent(Students s)
        {
            if (ModelState.IsValid)
            {
                _repo.UpdateStudent(s);  
                return RedirectToAction("GetStudents");
       
            }
            return View(s);
        }

        public ActionResult DeleteStudent()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DeleteStudent(int id)
        {
            if (ModelState.IsValid)
            {
                _repo.DeleteStudent(id);
                return RedirectToAction("GetStudents");
            }
            return View();
        }
    }
}