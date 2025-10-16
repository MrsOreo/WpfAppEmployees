using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppEmployees
{
    public class Employee
    {
        public string FullName { get; set; }     
        public DateTime DateOfBirth { get; set; } 
        public string INN { get; set; }           
        public string Passport { get; set; }     
        public string PhoneNumber { get; set; }  
        public string Gender { get; set; }       

        public Employee(string fullName, DateTime dateOfBirth, string inn, string passport, string phoneNumber, string gender)
        {
            FullName = fullName;
            DateOfBirth = dateOfBirth;
            INN = inn;
            Passport = passport;
            PhoneNumber = phoneNumber;
            Gender = gender;
        }

        public override string ToString()
        {
            return $"{FullName} ({Gender}, {DateOfBirth:dd.MM.yyyy}, {INN}, {Passport}, {PhoneNumber})";
        }
    }
}
