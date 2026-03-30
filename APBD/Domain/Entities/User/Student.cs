using APBD.Domain.Enums.User;

namespace APBD.Entities.User;

public class Student : User
{
    public Student(string name, string surname) : base(name, surname)
    {
        this.setUserType(UserType.student);
    }
}