using APBD.Domain.Entities.Equipment;
using APBD.Domain.Enums;
using APBD.Domain.Enums.User;
using APBD.Domain.Exception;
using APBD.Entities.User;

namespace APBD.System;

public class Service
{
    private List<Equipment> equipments = new List<Equipment>();
    private List<User> users = new List<User>();
    SystemLoan SystemLoan = new SystemLoan();
    public void createStudent(string name, string surname)
    {
        Student student = new Student(name, surname);
        users.Add(student);
    }

    public void createEmployee(string name, string surname)
    {
        Employee employee = new Employee(name, surname);    
        users.Add(employee);
    }
    

    public void createLaptop(String name)
    {
        Laptop eq = new Laptop(name);
        equipments.Add(eq);
    }

    public void createLaptop(String name, String serialNumber, String inventoryNumber)
    {
        Laptop eq = new Laptop(name, serialNumber, inventoryNumber);
        equipments.Add(eq);
    }

    public void createProjector(string name)
    {
        Projector eq = new Projector(name);
        equipments.Add(eq);
    }

    public void createProjector(String name, Resolution resolution, ProjectorTechnology projectorTechnology)
    {
        Projector eq = new Projector(name, resolution, projectorTechnology);
        equipments.Add(eq);
    }

    public void createCamera(string name, Resolution resolution, bool hasMicrophone)
    {
        Camera eq = new Camera(name, resolution, hasMicrophone);
        equipments.Add(eq);
    }

    public void createCamera(String name)
    {
        Camera eq = new Camera(name);
        equipments.Add(eq);
    }
    public void GetEquipments(){
        Console.WriteLine("---Equipments---");
        for (int i = 0; i < equipments.Count; i++)
        {
            Equipment eq = equipments[i];
            Console.WriteLine(eq.getObjectId() + " | " +
                              eq.getEquipmentType() + " | " + 
                              eq.getName() + " | " + 
                              eq.getStatus());
        }
    }

    public void GetAvailableEquipments()
    {
        Console.WriteLine("---AvailableEquipments---");
        for (int i = 0; i < equipments.Count; i++)
        {
            Equipment eq = equipments[i];
            if (eq.getStatus().Equals(Status.ready))
                Console.WriteLine(eq.getObjectId() + " | " +
                                  eq.getEquipmentType() + " | " + 
                                  eq.getName() + " | " + 
                                  eq.getStatus());
        }
        
    }

    public void loan(String studentName, String employeeName, int equipmentId, DateTime loanDate, int days)
    {
        var s = studentName.Split(' ');
        String sName = s[0];
        String sSurname = s[1];
        Student student = (Student) findUser(sName, sSurname, UserType.student);
        
        var e = employeeName.Split(' ');
        String eName = e[0];
        String eSurname = e[1];
        Employee employee = (Employee) findUser(eName, eSurname, UserType.employee);

        Equipment equipment = findEquipment(equipmentId);
        
        SystemLoan.Loan(student, employee, equipment, loanDate, days);
        Console.WriteLine(employeeName + " loaned " + studentName + " equipment " + equipmentId + "\n");
    }

    private Equipment findEquipment(int id)
    {
        foreach (Equipment e in equipments)
            if (e.getObjectId().Equals(id))
                return e;
        throw new EquipmentNotFoundException("Equipment " + id + " not found");
    }

    private User findUser(String name, String surname, UserType type)
    {
        foreach (User user in users)
        {
            if (user.getUserType().Equals(type) &&
                user.getName().Equals(name) &&
                user.getSurname().Equals(surname)){
                return user;
            }
        }
        throw new UserNotFoundException("User " + name + " " + surname + " not found");
    }

    public void returned(int i)
    {
        foreach (Equipment e in equipments)
            if (e.getObjectId().Equals(i))
            {
                SystemLoan.returned(e);
            }
    }

    public void disableEquipment(int id)
    {
        foreach (Equipment e in equipments)
        {
            if (e.getObjectId().Equals(id))
            {
                if (!e.getStatus().Equals(Status.borrowed))
                    e.SetobjectStatus(Status.disabled);
                else
                    throw new IllegalStatusChangeException();
            }
        }
    }

    public void enableEquipment(int id)
    {
        foreach (Equipment e in equipments)
            if (e.getObjectId().Equals(id))
                e.SetobjectStatus(Status.ready);
    }

    public void showLoans(string studentName)
    {
        var s = studentName.Split(' ');
        String sName = s[0];
        String sSurname = s[1];
        Student student = (Student) findUser(sName, sSurname, UserType.student);
        
        SystemLoan.loanRaport(student);
    }

    public void showExpiredLoans()
    {
        SystemLoan.showExpiredLoans();
    }

    public void showAllLoans()
    {
        SystemLoan.showAllLoans();
    }
}