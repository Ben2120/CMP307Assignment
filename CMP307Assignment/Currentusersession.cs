//all libraries required for programme
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMP307Assignment
{
    public static class Currentusersession
    {
        //Makes sure the application knows which employee is logged in
        public static int? EmployeeID { get; private set; }

        //Makes sure the application knows which department the employee is in
        public static string DepartmentName { get; private set; }

        public static bool IsLoggedIn
        {
            get { return EmployeeID.HasValue; }
        }

        //This is important because it checks whether employee is an admin or not. All IT employees are admins.
        public static bool Checkforadmin
        {
            get
            {
                return IsLoggedIn && string.Equals(DepartmentName, "Information Technology", StringComparison.OrdinalIgnoreCase);
            }
        }

        //This ensures that the employee's details are stored.
        public static void Login(int employeeID, string department)
        {
            EmployeeID = employeeID;
            DepartmentName = department;
        }

        //This removes the employee's details when logging out
        public static void Logout()
        {
            EmployeeID = null;
            DepartmentName = null;
        }
    }
}
