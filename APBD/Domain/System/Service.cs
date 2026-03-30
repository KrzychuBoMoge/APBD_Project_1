using APBD.Domain.Entities.Equipment;
using APBD.Domain.Enums;
using APBD.Entities.User;

namespace APBD.System;

public class Service
{
    public void createStudent(string name, string surname)
    {
        new Student(name, surname);    
    }

    public void createEmployee(string name, string surname)
    {
        new Employee(name, surname);    
    }
    

    public void createLaptop(String name)
    {
        new Laptop(name);
    }

    public void createLaptop(String name, String serialNumber, String inventoryNumber)
    {
        new Laptop(name, serialNumber, inventoryNumber);
    }

    public void createProjector(string name)
    {
        new Projectior(name);
    }

    public void createProjector(String name, Resolution resolution, ProjectorTechnology projectorTechnology)
    {
        new Projectior(name, resolution, projectorTechnology);
    }

    public void createCamera(string name, Resolution resolution, bool hasMicrophone)
    {
        new Camera(name, resolution, hasMicrophone);
    }

    public void createCamera(String name)
    {
        new Camera(name);
    }
}