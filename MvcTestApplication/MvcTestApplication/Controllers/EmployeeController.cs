using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MvcTestApplication.Models;

namespace MvcTestApplication.Controllers
{
    public class EmployeeController : Controller
    {

        private EmployeeDAL emp = new EmployeeDAL();
        //
        // GET: /Employee/

        public ActionResult Index()
        {
            List<Employee> employees = emp.GetEmployees();
            return View(employees);
        }

        //
        // GET: /Employee/Details/5

        public ActionResult Details(int id)
        {
            string msg = "Not Found";
            Employee employee = emp.GetEmployeeById(id);
            if (employee == null)
            {
                return Content(msg);
            }
            return View(employee);

            
        }

        //
        // GET: /Employee/Create
        [HttpGet]
        public ActionResult Create()
        {
            // Pass an empty Employee model to the view
            return View(new Employee());
        }

        // POST: /Employee/Create
        [HttpPost]
        public ActionResult Create(Employee employee)
        {
            try
            {
                // Check if the model is valid
                if (ModelState.IsValid)
                {
                    // Call the DAL to insert the employee into the database
                    bool result = emp.AddEmployee(employee.Name, employee.Email, employee.Department, employee.Salary);
                    if (result)
                    {
                        // If insertion is successful, redirect to the Index page
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        // If insertion fails, add an error message to ModelState
                        ModelState.AddModelError("", "There was an error adding the employee.");
                    }
                }
                else
                {
                    // If model validation fails, add an error message
                    ModelState.AddModelError("", "Please fill in all fields correctly.");
                }

                // If there's any issue (either with validation or insertion), return the model back to the view
                return View(employee);
            }
            catch (Exception ex)
            {
                // Log the exception here if necessary
                ModelState.AddModelError("", "An unexpected error occurred: " + ex.Message);
                return View(employee);
            }
        }

        
        //
        // GET: /Employee/Edit/5
        [HttpGet]
        public ActionResult Edit(int id)
        {
            string mssg = "No Record";
            Employee employee = emp.GetEmployeeById(id);
            if (employee == null)
            {
                return Content(mssg);
            }
            return View(employee);
            
        }

        //
        // POST: /Employee/Edit/5

        [HttpPost]
        public ActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid) {

                // TODO: Add update logic here
                bool result = emp.UpdateEmployee(employee.EmpID, employee.Name, employee.Email, employee.Department, employee.Salary);
                if (result)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    // If insertion fails, add an error message to ModelState
                    ModelState.AddModelError("", "There was an error adding the employee.");
                }

                return View(employee);
            }

            return View(employee);
            
        }

        //
        // GET: /Employee/Delete/5
 
        public ActionResult Delete(int id)
        {
            string mssg = "No Record";
            Employee employee = emp.GetEmployeeById(id);
            if (employee == null)
            {
                return Content(mssg);
            }
            return View(employee);
        }

        //
        // POST: /Employee/Delete/5

        [HttpPost]
        [ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                // TODO: Add delete logic here
                bool result = emp.DeleteEmployee(id);
                if (result)
                {
                    return RedirectToAction("Index");
                }
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
