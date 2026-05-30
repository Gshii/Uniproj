using DbWebApplication.Dto;
using DbWebApplication.Models;
using DbWebApplication.ViewModels;

namespace DbWebApplication.Interfaces;

public interface IStudentRepository
{
    Task<List<StudentModel>> GetAllAsync();
    Task<StudentModel?> GetByIdAsync(int id);
    Task CreateAsync(StudentModel student);
    Task UpdateAsync(StudentModel student);
    Task DeleteAsync(int id);
    Task<StudentModel?> GetByAppUserIdAsync(int appUserId);
    Task<List<SubjectWithGradesDto>> GetSubjectsWithLabGradesAsync(int studentId);
    Task<List<SessionSubjectWithGradesDto>> GetSessionSubjectsWithGradesAsync(int studentId);
    Task<StudentStatiscticViewModel> GetStudentStat(int studentId);

}