using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using RepositoryPattern_EF.Models;
using RepositoryPattern_EF.Database;
using RepositoryPattern_EF.Repositories;
using System.EnterpriseServices.Internal;
using System.Runtime.Remoting.Contexts;

namespace RepositoryPattern_EF.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        //private readonly StudentDbContext _dbContext;
        //public StudentRepository(StudentDbContext context) {
        //    _dbContext = context;
        //}
        StudentDbContext _dbContext = new StudentDbContext();

        public int CreateStudent(Students s)
        {
            _dbContext.Students.Add(s);
            return _dbContext.SaveChanges();
                
        }

        public int DeleteStudent(int id)
        {
            var std=_dbContext.Students.Find(id);
            if(std!=null)
            {
                _dbContext.Students.Remove(std);
                Console.WriteLine("Deleted");
                 
            }
            return _dbContext.SaveChanges();
        }

        public IEnumerable<Students> GetAll()=>_dbContext.Students.ToList();

        //public Students GetById(int id) => _dbContext.Students.Find(id);
        public Students GetById(int id)
        {
            return _dbContext.Students.FirstOrDefault(s => s.studentId == id);
        }

        //public int UpdateStudent(Students s)
        //{
        //    _dbContext.Entry(s).State = EntityState.Modified;
        //   return  _dbContext.SaveChanges();

        //}
        public int UpdateStudent(Students s)
        {
            var existing = _dbContext.Students.Find(s.studentId);
            if (existing == null)
            {
                throw new Exception("Student not found");
            }

            _dbContext.Entry(existing).CurrentValues.SetValues(s);
            return _dbContext.SaveChanges();
        }
    }
}