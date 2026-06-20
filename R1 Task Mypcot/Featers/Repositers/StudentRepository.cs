using Microsoft.EntityFrameworkCore;
using R1_Task_Mypcot.Featers.Interfaces;
using R1_Task_Mypcot.Models;

namespace R1_Task_Mypcot.Featers.Repositers
{
    public class StudentRepository:Istudent
    {
        private readonly AppDbContext _db;
        public StudentRepository(AppDbContext appDbContext)
        {
            _db = appDbContext;
        }

        public async Task<int> SaveData(Students students)
        {
            try
            {
                students.created_at = DateTime.Now;
                    students.updated_at=students.updated_at;
                _db.Students.Add(students);
                var id = await _db.SaveChangesAsync();
                if (id != null) { return id; }


                return 0;

            }
            catch (Exception)
            {

                throw;
            }
        }


        public async Task<int> UpdateStudent(Students students)
        {
            try
            {
                var result = await _db.Students.FindAsync(students.Id);

                if (result != null)
                {
                    result.Name = students.Name;
                    result.Email = students.Email;
                    result.Phone = students.Phone;
                    result.Age = students.Age;
                    result.Address=students.Address;
                    result.Gender=students.Gender;
                    result.Image=students.Image;
                    result.UpdatedByUser = students.UpdatedByUser;
                    result.updated_at = DateTime.Now;

                    _db.Students.Update(result);

                    var resp = await _db.SaveChangesAsync();

                    return resp;
                }

                return 0;



            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                var result = await _db.Students.FindAsync(id);

                _db.Students.Remove(result);
                var resp = await _db.SaveChangesAsync();   
                if(resp > 0)
                {
                    return true; 
                }
                return resp < 0;

            }
            catch (Exception)
            {

                throw;
            }


        }

        public async Task<List<Students>> GetAll(string userName)
        {
            try
            {
                var result = await _db.Students
                    .Where(x => x.CreatedByUser == userName)
                    .ToListAsync();

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Students> getById(int id)
        {
            try
            {
                var result = await _db.Students.FindAsync(id);
                if (result != null)
                {
                    return result;
                }
                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
