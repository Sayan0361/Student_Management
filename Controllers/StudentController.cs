using Student_Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Student_Management.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> students = new List<Student>();
        // GET: Student
        public ActionResult Index()
        {
            return View(students);
        }

        [HttpPost]
        public ActionResult Add(Student student)
        {
            // Model validation
            if (!ModelState.IsValid)
            {
                return View("Index", students);
            }

            // Unique Email
            if (students.Any(s => s.Email == student.Email))
            {
                ModelState.AddModelError("Email", "Email already exists");
                return View("Index", students);
            }

            // Unique Roll Number
            if (students.Any(s => s.Roll_No == student.Roll_No))
            {
                ModelState.AddModelError("Roll_No", "Roll Number already exists");
                return View("Index", students);
            }

            students.Add(student);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Delete(string rollNo)
        {
            var student = students.FirstOrDefault(s => s.Roll_No == rollNo);
            if (student != null)
            {
                students.Remove(student);
            }

            return RedirectToAction("Index");
        }

        // GET: Student/Edit/{rollNo}
        [HttpGet]
        public ActionResult Edit(string rollNo)
        {
            if (string.IsNullOrEmpty(rollNo))
            {
                return new HttpStatusCodeResult(400);
            }

            var student = students.FirstOrDefault(s => s.Roll_No == rollNo);
            if (student == null)
            {
                return HttpNotFound();
            }

            return View(student);
        }

        // POST: Student/Edit
        [HttpPost]
        public ActionResult Edit(Student model, string originalRollNo)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (string.IsNullOrEmpty(originalRollNo))
            {
                return new HttpStatusCodeResult(400);
            }

            var existing = students.FirstOrDefault(s => s.Roll_No == originalRollNo);
            if (existing == null)
            {
                return HttpNotFound();
            }

            // Unique Email (exclude current)
            if (students.Any(s => s.Email == model.Email && s.Roll_No != originalRollNo))
            {
                ModelState.AddModelError("Email", "Email already exists");
                return View(model);
            }

            // Unique Roll Number (exclude current)
            if (students.Any(s => s.Roll_No == model.Roll_No && s.Roll_No != originalRollNo))
            {
                ModelState.AddModelError("Roll_No", "Roll Number already exists");
                return View(model);
            }

            // Update fields
            existing.Name = model.Name;
            existing.Email = model.Email;
            existing.Roll_No = model.Roll_No;
            existing.Marks = model.Marks;

            return RedirectToAction("Index");
        }
    }
}
