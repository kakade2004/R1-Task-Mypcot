using R1_Task_Mypcot.Models;

namespace R1_Task_Mypcot.Featers.Interfaces
{
    public interface Istudent
    {
        Task<int> SaveData(Students students); 
        Task<int> UpdateStudent(Students students);
        Task<bool> Delete(int id);
        Task<List<Students>> GetAll(string Username);

        Task<Students> getById(int id);

    }
}
