using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows.Input;
using University.Data;
using University.Interfaces;
using University.Models;

namespace University.ViewModels;

public class FacultyMembersViewModel : ViewModelBase
{
    private readonly UniversityContext _context;
    private readonly IFacultyMemberService _facultyMemberService;

    public ObservableCollection<FacultyMember> FacultyMembers { get; set; }

    private FacultyMember? _selectedFacultyMember;
    public FacultyMember? SelectedFacultyMember
    {
        get { return _selectedFacultyMember; }
        set
        {
            _selectedFacultyMember = value;
            OnPropertyChanged(nameof(SelectedFacultyMember));
        }
    }

    private string _firstName = string.Empty;
    public string FirstName
    {
        get { return _firstName; }
        set { _firstName = value; OnPropertyChanged(nameof(FirstName)); }
    }

    private string _lastName = string.Empty;
    public string LastName
    {
        get { return _lastName; }
        set { _lastName = value; OnPropertyChanged(nameof(LastName)); }
    }

    private string _academicTitle = string.Empty;
    public string AcademicTitle
    {
        get { return _academicTitle; }
        set { _academicTitle = value; OnPropertyChanged(nameof(AcademicTitle)); }
    }

    private string _department = string.Empty;
    public string Department
    {
        get { return _department; }
        set { _department = value; OnPropertyChanged(nameof(Department)); }
    }

    private string _email = string.Empty;
    public string Email
    {
        get { return _email; }
        set { _email = value; OnPropertyChanged(nameof(Email)); }
    }

    private string _phoneNumber = string.Empty;
    public string PhoneNumber
    {
        get { return _phoneNumber; }
        set { _phoneNumber = value; OnPropertyChanged(nameof(PhoneNumber)); }
    }

    private string _officeRoom = string.Empty;
    public string OfficeRoom
    {
        get { return _officeRoom; }
        set { _officeRoom = value; OnPropertyChanged(nameof(OfficeRoom)); }
    }

    private string _response = string.Empty;
    public string Response
    {
        get { return _response; }
        set { _response = value; OnPropertyChanged(nameof(Response)); }
    }

    public ICommand Add { get; }
    public ICommand LoadSelected { get; }
    public ICommand SaveSelected { get; }
    public ICommand DeleteSelected { get; }
    public ICommand Clear { get; }

    public FacultyMembersViewModel(
        UniversityContext context,
        IFacultyMemberService facultyMemberService)
    {
        _context = context;
        _facultyMemberService = facultyMemberService;

        _context.Database.EnsureCreated();
        _context.FacultyMembers.Load();
        FacultyMembers = _context.FacultyMembers.Local.ToObservableCollection();

        Add = new RelayCommand(AddFacultyMember);
        LoadSelected = new RelayCommand(LoadSelectedFacultyMember);
        SaveSelected = new RelayCommand(SaveSelectedFacultyMember);
        DeleteSelected = new RelayCommand(DeleteSelectedFacultyMember);
        Clear = new RelayCommand(ClearForm);
    }

    private void AddFacultyMember()
    {
        _facultyMemberService.AddFacultyMember(
            FirstName,
            LastName,
            AcademicTitle,
            Department,
            Email,
            PhoneNumber,
            OfficeRoom);

        ClearForm();
        Response = "Faculty member added";
    }

    private void LoadSelectedFacultyMember()
    {
        if (SelectedFacultyMember is null)
        {
            Response = "Select faculty member first";
            return;
        }

        FirstName = SelectedFacultyMember.FirstName;
        LastName = SelectedFacultyMember.LastName;
        AcademicTitle = SelectedFacultyMember.AcademicTitle;
        Department = SelectedFacultyMember.Department;
        Email = SelectedFacultyMember.Email;
        PhoneNumber = SelectedFacultyMember.PhoneNumber;
        OfficeRoom = SelectedFacultyMember.OfficeRoom;
        Response = "Faculty member loaded";
    }

    private void SaveSelectedFacultyMember()
    {
        if (SelectedFacultyMember is null)
        {
            Response = "Select faculty member first";
            return;
        }

        _facultyMemberService.EditFacultyMember(
            SelectedFacultyMember,
            FirstName,
            LastName,
            AcademicTitle,
            Department,
            Email,
            PhoneNumber,
            OfficeRoom);

        Response = "Faculty member updated";
    }

    private void DeleteSelectedFacultyMember()
    {
        if (SelectedFacultyMember is null)
        {
            Response = "Select faculty member first";
            return;
        }

        _facultyMemberService.DeleteFacultyMember(SelectedFacultyMember.FacultyMemberId);
        ClearForm();
        Response = "Faculty member deleted";
    }

    private void ClearForm()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        AcademicTitle = string.Empty;
        Department = string.Empty;
        Email = string.Empty;
        PhoneNumber = string.Empty;
        OfficeRoom = string.Empty;
        SelectedFacultyMember = null;
    }
}

