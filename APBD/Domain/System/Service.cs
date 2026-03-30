using APBD.Domain.Entities.Equipment;
using APBD.Domain.Enums;
using APBD.Entities.User;

namespace APBD.System;

public class Service
{
    List<Equipment> equipments;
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
        new Projector(name, resolution, projectorTechnology);
    }

    public void createCamera(string name, Resolution resolution, bool hasMicrophone)
    {
        new Camera(name, resolution, hasMicrophone);
    }

    public void createCamera(String name)
    {
        new Camera(name);
    }
    public List<Equipment> GetEquipments(){
        return equipments;
    }
}