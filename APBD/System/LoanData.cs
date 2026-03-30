using APBD.Domain.Entities.Equipment;
using APBD.Entities.User;

namespace APBD.System;

public class LoanData
{
    protected Student student;
    protected Employee employee;
    protected Equipment equipment;
    protected DateTime date;
    protected int days;
    

    public void setStudent(Student student)
    {
        this.student = student;
    }

    public void setEmployee(Employee employee)
    {
        this.employee = employee;
    }

    public void setEquipment(Equipment equipment)
    {
        this.equipment = equipment;
    }

    public void setStartDate(DateTime date)
    {
        this.date = date;
    }

    public void setDays(int days)
    {
        this.days = days;
    }
    
    public Student getStudent()
    {
        return student;
    }
    
    public Employee getEmployee(){
        return employee;}

    public Equipment getEquipment()
    {
        return equipment;
    }
    public int getDays(){
        return days;}
    public DateTime getDate(){
        return date;}
    override public string ToString()
    {
        return getEquipment().getObjectId() + " | " +
               getEquipment().getName() + " | " +
               getStudent().getName() + " | " +
               getStudent().getSurname() + " | " +
               getDate() + " | " +
               "days: " + getDays();
    }
}