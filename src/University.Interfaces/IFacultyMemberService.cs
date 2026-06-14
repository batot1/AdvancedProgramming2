using University.Models;

namespace University.Interfaces;

public interface IFacultyMemberService
{
    void AddFacultyMember(
        string firstName,
        string lastName,
        string academicTitle,
        string department,
        string email,
        string phoneNumber,
        string officeRoom);

    void EditFacultyMember(
        FacultyMember facultyMember,
        string firstName,
        string lastName,
        string academicTitle,
        string department,
        string email,
        string phoneNumber,
        string officeRoom);

    void DeleteFacultyMember(long facultyMemberId);
}

