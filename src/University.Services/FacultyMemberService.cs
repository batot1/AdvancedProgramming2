using Microsoft.EntityFrameworkCore;
using System;
using University.Data;
using University.Interfaces;
using University.Models;

namespace University.Services;

public class FacultyMemberService : IFacultyMemberService
{
    private readonly UniversityContext _context;
    private readonly IDialogService _dialogService;

    public FacultyMemberService(
        UniversityContext context,
        IDialogService dialogService)
    {
        _context = context;
        _dialogService = dialogService;
    }

    public void AddFacultyMember(
        string firstName,
        string lastName,
        string academicTitle,
        string department,
        string email,
        string phoneNumber,
        string officeRoom)
    {
        FacultyMember facultyMember = new FacultyMember
        {
            FirstName = firstName,
            LastName = lastName,
            AcademicTitle = academicTitle,
            Department = department,
            Email = email,
            PhoneNumber = phoneNumber,
            OfficeRoom = officeRoom
        };

        _context.FacultyMembers.Add(facultyMember);

        var result = _context.SaveChanges();

        if (result != 1)
        {
            throw new Exception("Failed to add faculty member to the database");
        }
    }

    public void EditFacultyMember(
        FacultyMember facultyMember,
        string firstName,
        string lastName,
        string academicTitle,
        string department,
        string email,
        string phoneNumber,
        string officeRoom)
    {
        if (facultyMember is null)
        {
            return;
        }

        facultyMember.FirstName = firstName;
        facultyMember.LastName = lastName;
        facultyMember.AcademicTitle = academicTitle;
        facultyMember.Department = department;
        facultyMember.Email = email;
        facultyMember.PhoneNumber = phoneNumber;
        facultyMember.OfficeRoom = officeRoom;

        _context.Entry(facultyMember).State = EntityState.Modified;

        var result = _context.SaveChanges();

        if (result != 1)
        {
            throw new Exception("Failed to edit faculty member in the database");
        }
    }

    public void DeleteFacultyMember(long facultyMemberId)
    {
        FacultyMember facultyMember = _context.FacultyMembers.Find(facultyMemberId);

        if (facultyMember is null)
        {
            return;
        }

        bool? dialogResult = _dialogService.Show(facultyMember.FirstName + " " + facultyMember.LastName);

        if (dialogResult == false)
        {
            return;
        }

        _context.FacultyMembers.Remove(facultyMember);

        var result = _context.SaveChanges();

        if (result != 1)
        {
            throw new Exception("Failed to remove faculty member from the database");
        }
    }
}

