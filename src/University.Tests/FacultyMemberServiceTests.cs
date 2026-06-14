using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Linq;
using University.Data;
using University.Interfaces;
using University.Models;
using University.Services;

namespace University.Tests;

[TestClass]
public class FacultyMemberServiceTests
{
    private static UniversityContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<UniversityContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new UniversityContext(options);
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        return context;
    }

    [TestMethod]
    public void AddFacultyMember_ShouldAddFacultyMemberToDatabase()
    {
        using UniversityContext context = CreateContext();

        var dialogService = new Mock<IDialogService>();
        var facultyMemberService = new FacultyMemberService(context, dialogService.Object);

        facultyMemberService.AddFacultyMember(
            "Jan",
            "Kowalski",
            "PhD",
            "Computer Science",
            "jan.kowalski@example.com",
            "600100100",
            "A101");

        FacultyMember facultyMember = context.FacultyMembers
            .Single(fm => fm.Email == "jan.kowalski@example.com");

        Assert.AreEqual("Jan", facultyMember.FirstName);
        Assert.AreEqual("Kowalski", facultyMember.LastName);
        Assert.AreEqual("PhD", facultyMember.AcademicTitle);
        Assert.AreEqual("Computer Science", facultyMember.Department);
        Assert.AreEqual("jan.kowalski@example.com", facultyMember.Email);
        Assert.AreEqual("600100100", facultyMember.PhoneNumber);
        Assert.AreEqual("A101", facultyMember.OfficeRoom);
    }

    [TestMethod]
    public void EditFacultyMember_ShouldUpdateFacultyMemberInDatabase()
    {
        using UniversityContext context = CreateContext();

        var dialogService = new Mock<IDialogService>();
        var facultyMemberService = new FacultyMemberService(context, dialogService.Object);

        var facultyMember = new FacultyMember
        {
            FirstName = "Old",
            LastName = "Name",
            AcademicTitle = "MSc",
            Department = "Old Department",
            Email = "old@example.com",
            PhoneNumber = "111",
            OfficeRoom = "OldRoom"
        };

        context.FacultyMembers.Add(facultyMember);
        context.SaveChanges();

        facultyMemberService.EditFacultyMember(
            facultyMember,
            "Anna",
            "Nowak",
            "Professor",
            "Mathematics",
            "anna.nowak@example.com",
            "222",
            "B202");

        FacultyMember updatedFacultyMember = context.FacultyMembers
            .Single(fm => fm.FacultyMemberId == facultyMember.FacultyMemberId);

        Assert.AreEqual("Anna", updatedFacultyMember.FirstName);
        Assert.AreEqual("Nowak", updatedFacultyMember.LastName);
        Assert.AreEqual("Professor", updatedFacultyMember.AcademicTitle);
        Assert.AreEqual("Mathematics", updatedFacultyMember.Department);
        Assert.AreEqual("anna.nowak@example.com", updatedFacultyMember.Email);
        Assert.AreEqual("222", updatedFacultyMember.PhoneNumber);
        Assert.AreEqual("B202", updatedFacultyMember.OfficeRoom);
    }

    [TestMethod]
    public void DeleteFacultyMember_ShouldRemoveFacultyMemberFromDatabase()
    {
        using UniversityContext context = CreateContext();

        var dialogService = new Mock<IDialogService>();
        dialogService.Setup(ds => ds.Show(It.IsAny<string>())).Returns(true);

        var facultyMemberService = new FacultyMemberService(context, dialogService.Object);

        var facultyMember = new FacultyMember
        {
            FirstName = "Delete",
            LastName = "Me",
            AcademicTitle = "PhD",
            Department = "Physics",
            Email = "delete.me@example.com",
            PhoneNumber = "333",
            OfficeRoom = "C303"
        };

        context.FacultyMembers.Add(facultyMember);
        context.SaveChanges();

        facultyMemberService.DeleteFacultyMember(facultyMember.FacultyMemberId);

        bool exists = context.FacultyMembers
            .Any(fm => fm.FacultyMemberId == facultyMember.FacultyMemberId);

        Assert.IsFalse(exists);
    }

    [TestMethod]
    public void DeleteFacultyMember_ShouldNotRemoveFacultyMemberIfDialogCancelled()
    {
        using UniversityContext context = CreateContext();

        var dialogService = new Mock<IDialogService>();
        dialogService.Setup(ds => ds.Show(It.IsAny<string>())).Returns(false);

        var facultyMemberService = new FacultyMemberService(context, dialogService.Object);

        var facultyMember = new FacultyMember
        {
            FirstName = "Keep",
            LastName = "Me",
            AcademicTitle = "PhD",
            Department = "Biology",
            Email = "keep.me@example.com",
            PhoneNumber = "444",
            OfficeRoom = "D404"
        };

        context.FacultyMembers.Add(facultyMember);
        context.SaveChanges();

        facultyMemberService.DeleteFacultyMember(facultyMember.FacultyMemberId);

        bool exists = context.FacultyMembers
            .Any(fm => fm.FacultyMemberId == facultyMember.FacultyMemberId);

        Assert.IsTrue(exists);
    }
}

