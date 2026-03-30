using APBD.Domain.Enums.User;

namespace APBD.Entities.User;

public class Employee : User
{
    public Employee(string name, string surname) : base(name, surname)
    {
        this.setUserType(UserType.employee);
    }
}