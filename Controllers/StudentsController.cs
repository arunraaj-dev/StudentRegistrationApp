using Microsoft.AspNetCore.Mvc;
using Npgsql;
using NpgsqlTypes;
using StudentRegistrationApp.Models;

namespace StudentRegistrationApp.Controllers;

public class StudentsController : Controller
{
    private readonly NpgsqlDataSource _dataSource;

    public StudentsController(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewData["Students"] = await GetStudentsAsync();
        return View(new Student());
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        return PartialView("_StudentList", await GetStudentsAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var student = await GetStudentAsync(id);
        if (student is null)
        {
            return NotFound();
        }

        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Student student)
    {
        if (!ModelState.IsValid)
        {
            return View(student);
        }

        if (student.DateOfBirth is not DateTime dateOfBirth)
        {
            ModelState.AddModelError(nameof(Student.DateOfBirth), "Date of birth is required.");
            return View(student);
        }

        const string sql = @"
            CALL update_student(
                @student_id, @name, @mobile, @gender, @email, @address,
                @date_of_birth, @class_name, @father_name, @mother_name
            );";

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("student_id", student.StudentId);
        command.Parameters.AddWithValue("name", NpgsqlDbType.Varchar, student.Name);
        command.Parameters.AddWithValue("mobile", NpgsqlDbType.Varchar, student.Mobile);
        command.Parameters.AddWithValue("gender", NpgsqlDbType.Varchar, student.Gender);
        command.Parameters.AddWithValue("email", NpgsqlDbType.Varchar, student.Email);
        command.Parameters.AddWithValue("address", NpgsqlDbType.Text, (object?)student.Address ?? DBNull.Value);
        command.Parameters.AddWithValue("date_of_birth", NpgsqlDbType.Date, dateOfBirth.Date);
        command.Parameters.AddWithValue("class_name", NpgsqlDbType.Varchar, student.ClassName);
        command.Parameters.AddWithValue("father_name", NpgsqlDbType.Varchar, student.FatherName);
        command.Parameters.AddWithValue("mother_name", NpgsqlDbType.Varchar, student.MotherName);

        await command.ExecuteNonQueryAsync();

        TempData["SuccessMessage"] = "Student updated successfully.";
        return RedirectToAction(nameof(Create));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        const string sql = "CALL delete_student(@student_id);";

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("student_id", id);
        await command.ExecuteNonQueryAsync();

        TempData["SuccessMessage"] = "Student deleted successfully.";
        return RedirectToAction(nameof(Create));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (student.DateOfBirth is not DateTime dateOfBirth)
        {
            ModelState.AddModelError(nameof(Student.DateOfBirth), "Date of birth is required.");
            return ValidationProblem(ModelState);
        }

        const string sql = @"
            INSERT INTO students (
                name, mobile, gender, email, address, date_of_birth,
                class_name, father_name, mother_name
            )
            VALUES (
                @name, @mobile, @gender, @email, @address, @date_of_birth,
                @class_name, @father_name, @mother_name
            );";

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("name", NpgsqlDbType.Varchar, student.Name);
        command.Parameters.AddWithValue("mobile", NpgsqlDbType.Varchar, student.Mobile);
        command.Parameters.AddWithValue("gender", NpgsqlDbType.Varchar, student.Gender);
        command.Parameters.AddWithValue("email", NpgsqlDbType.Varchar, student.Email);
        command.Parameters.AddWithValue("address", NpgsqlDbType.Text, (object?)student.Address ?? DBNull.Value);
        command.Parameters.AddWithValue("date_of_birth", NpgsqlDbType.Date, dateOfBirth.Date);
        command.Parameters.AddWithValue("class_name", NpgsqlDbType.Varchar, student.ClassName);
        command.Parameters.AddWithValue("father_name", NpgsqlDbType.Varchar, student.FatherName);
        command.Parameters.AddWithValue("mother_name", NpgsqlDbType.Varchar, student.MotherName);

        await command.ExecuteNonQueryAsync();

        return Ok(new { message = "Student registered successfully." });
    }

    private async Task<List<Student>> GetStudentsAsync()
    {
        const string sql = @"
            SELECT student_id, name, mobile, gender, email, address,
                   date_of_birth, class_name, father_name, mother_name
            FROM students
            ORDER BY student_id DESC;";

        var students = new List<Student>();
        await using var command = _dataSource.CreateCommand(sql);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            students.Add(ReadStudent(reader));
        }

        return students;
    }

    private async Task<Student?> GetStudentAsync(int id)
    {
        const string sql = @"
            SELECT student_id, name, mobile, gender, email, address,
                   date_of_birth, class_name, father_name, mother_name
            FROM students
            WHERE student_id = @student_id;";

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("student_id", id);
        await using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? ReadStudent(reader) : null;
    }

    private static Student ReadStudent(NpgsqlDataReader reader)
    {
        return new Student
        {
            StudentId = reader.GetInt32(0),
            Name = reader.GetString(1),
            Mobile = reader.GetString(2),
            Gender = reader.GetString(3),
            Email = reader.GetString(4),
            Address = reader.IsDBNull(5) ? null : reader.GetString(5),
            DateOfBirth = reader.GetDateTime(6),
            ClassName = reader.GetString(7),
            FatherName = reader.GetString(8),
            MotherName = reader.GetString(9)
        };
    }
}