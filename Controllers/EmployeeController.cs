using DemoTasks.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace DemoTasks.Controllers
{
    public class EmployeeController : Controller
    {
        private EmployeeDBContext db = new EmployeeDBContext();

        // GET: Employee
        [HttpGet]
        public ActionResult Register()
        {
            ViewBag.Message = TempData["Message"];
            return View();
        }


        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(EmpRegistration emp)
        {
            if (!ModelState.IsValid)
                return View(emp);

            using (EmployeeDBContext db = new EmployeeDBContext())
            {
                if (db.Employees.Any(x => x.Email == emp.Email))
                {
                    ModelState.AddModelError("Email", "Email already exists");
                    return View(emp);
                }

                emp.Password = null;
                emp.IsPasswordSet = false;

                db.Employees.Add(emp);
                db.SaveChanges();

                SendCreatePasswordEmail(emp.Email, emp.EmpId);
            }


            TempData["Message"] = "Registration successful. Check email to create password.";


            return RedirectToAction("Register");
        }

        //Email
        private void SendCreatePasswordEmail(string email, int empId)
        {
            // Generate base URL dynamically
            string baseUrl = $"{Request.Url.Scheme}://{Request.Url.Authority}";

            string link = baseUrl + Url.Action(
                "CreatePassword",
                "Employee",
                new { id = empId }
            );

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("Your Email Id");
            mail.To.Add(email);
            mail.Subject = "Create Your Password";
            mail.Body = $"Click here to create password: <a href='{link}'>Create Password</a>";
            mail.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(
                "Your Email Id",
                "Your App password"
            );
            smtp.EnableSsl = true;

            smtp.Send(mail);
        }


        //Create Password GET
        [HttpGet]

        public ActionResult CreatePassword(int id)
        {
            using (EmployeeDBContext db = new EmployeeDBContext())
            {
                var emp = db.Employees.Find(id);

                if (emp == null || emp.IsPasswordSet)
                    return HttpNotFound();

                return View(new Createpassword
                {
                    EmpId = id
                });
            }
        }

        //POST
        [HttpPost]
        public ActionResult CreatePassword(Createpassword model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (EmployeeDBContext db = new EmployeeDBContext())
            {
                var emp = db.Employees.Find(model.EmpId);

                if (emp == null || emp.IsPasswordSet)
                    return HttpNotFound();

                emp.Password = model.Password;
                emp.IsPasswordSet = true;

                db.SaveChanges();
            }

            return RedirectToAction("Login", "Employee");
        }



        //LOGIN GET
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        // POST Employee/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Login model)
        {
            if (!ModelState.IsValid)
            {
                model.Password = string.Empty;
                return View(model);
            }

            var emp = db.Employees.FirstOrDefault(x => x.Email == model.Email);

            if (emp == null || !emp.IsPasswordSet)
            {
                ModelState.AddModelError("", "Invalid Email or Password");
                model.Password = string.Empty;
                return View(model);
            }

            // Plain password check
            if (emp.Password != model.Password)
            {
                ModelState.AddModelError("", "Invalid Email or Password");
                model.Password = string.Empty;
                return View(model);
            }

            Session["EmpId"] = emp.EmpId;
            Session["EmpName"] = emp.Fullname;

            model.Password = string.Empty;
            return RedirectToAction("HomePage", "Employee");
        }

        //HomePage 

        [HttpGet]
        public ActionResult HomePage()
        {
            // Check if user is logged in
            if (Session["EmpId"] == null)
            {
                return RedirectToAction("Login");
            }

            int empId = (int)Session["EmpId"];
            var emp = db.Employees.Find(empId);

            if (emp == null)
                return HttpNotFound();

            return View(emp);
        }

        // FORGOT PASSWORD

        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(string email)
        {
            var emp = db.Employees.FirstOrDefault(x => x.Email == email);

            if (emp == null)
            {
                ViewBag.Message = "Email not found";
                return View();
            }

            emp.ResetToken = Guid.NewGuid().ToString();
            emp.ResetTokenExpiry = DateTime.Now.AddMinutes(30);
            db.SaveChanges();

            string baseUrl = $"{Request.Url.Scheme}://{Request.Url.Authority}";
            string link = baseUrl + Url.Action(
                "ResetPassword",
                "Employee",
                new { token = emp.ResetToken }
            );

            SendResetPasswordEmail(emp.Email, link);

            ViewBag.Message = "Reset password link sent to your email";
            return View();
        }

        //  SEND EMAIL 

        private void SendResetPasswordEmail(string email, string link)
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("Your Email id");
            mail.To.Add(email);
            mail.Subject = "Reset Password";
            mail.Body = $"Click here to reset password: <a href='{link}'>Reset Password</a>";
            mail.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(
                "Your Email Id",
                "Your App Password"
            );
            smtp.EnableSsl = true;
            smtp.Send(mail);
        }

        //  RESET PASSWORD 

        [HttpGet]
        public ActionResult ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
                return Content("Token missing");

            var emp = db.Employees.FirstOrDefault(x =>
                x.ResetToken == token &&
                x.ResetTokenExpiry > DateTime.Now
            );

            if (emp == null)
                return Content("Invalid or expired token");

            return View(new ResetPasswordModel
            {
                Email = emp.Email,
                Token = token
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetPassword(ResetPasswordModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var emp = db.Employees.FirstOrDefault(x =>
                x.ResetToken == model.Token &&
                x.ResetTokenExpiry > DateTime.Now
            );

            if (emp == null)
                return Content("Invalid or expired token");

            emp.Password = model.Password;
            emp.ResetToken = null;
            emp.ResetTokenExpiry = null;
            emp.IsPasswordSet = true;

            db.SaveChanges();

            return RedirectToAction("Login");
        }

        //LOGOUT
        [HttpGet]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return View(); 
        }


    }
}
