using APBD.Domain.Enums;
using APBD.System;

Service service = new Service();

service.createEmployee("Adam", "Nowak");
service.createEmployee("Dawid", "Nowak");

service.createStudent("Jakub", "Jakubiak");
service.createStudent("Adam", "Jakubiak");
service.createStudent("Dawid", "Jakubiak");

service.createLaptop("Dell");
service.createLaptop("Lenovo", "7dkkem329", "LAP001");
service.createProjector("Sony");
service.createProjector("Sony", Resolution._4K, ProjectorTechnology.LCOS);
service.createCamera("Microsoft");
service.createCamera("Microsoft", Resolution._4K, true);

service.GetEquipments();

service.loan("Jakub Jakubiak", 
    "Adam Nowak", 
    0, 
    DateTime.Today, 
    5);

service.GetAvailableEquipments();

service.returned(0);

service.GetAvailableEquipments();

service.loan("Adam Jakubiak", 
    "Adam Nowak", 
    0, 
    new DateTime(2026,3,25), 
    5);

service.returned(0);

service.disableEquipment(0);

service.enableEquipment(0);

service.loan("Adam Jakubiak", 
    "Adam Nowak", 
    0, 
    new DateTime(2026,3,25), 
    5);

service.showLoans("Adam Jakubiak");

service.loan("Jakub Jakubiak", 
    "Adam Nowak", 
    1, 
    DateTime.Today, 
    5);

service.showExpiredLoans();

service.showAllLoans();

service.returned(0);
service.returned(1);
service.showAllLoans();
