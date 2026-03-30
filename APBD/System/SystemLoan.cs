using APBD.Domain.Entities.Equipment;
using APBD.Domain.Enums;
using APBD.Domain.Exception;
using APBD.Entities.User;

namespace APBD.System;

public class SystemLoan
{
    private const int penalty = 5; //per day
    private Student student;
    private Employee employee;
    private Equipment equipment;
    private DateTime date;
    private int days;
    private static List<SystemLoan> loans = new List<SystemLoan>();
    public void Loan(Student student, Employee employee, Equipment equipment, DateTime startDate, int days)
    {
        checkStudentLoans(student);
        checkEmployeeLoans(employee);
        equipment.SetobjectStatus(Status.borrowed);
        this.student = student;
        this.employee = employee;
        this.equipment = equipment;
        date = startDate;
        this.days = days;
        loans.Add(this);
    }

    private static void checkEmployeeLoans(Employee employee)
    {
        int loansCount = 0;
        foreach (SystemLoan loan in loans)
            if (loan.getEmployee().Equals(employee))
                loansCount++;
        if (loansCount >= 5)
            throw new EmployeeLoanLimitReachedException("Employee limit reached: " + loansCount);
    }
    
    private static void checkStudentLoans(Student student)
    {
        int loansCount = 0;
        foreach (SystemLoan loan in loans)
            if (loan.getStudent().Equals(student))
                loansCount++;
        if (loansCount >= 2)
            throw new StudentLoanLimitReachedException("Students limit reached: " + loansCount);
    }

    public void returned(Equipment equipment)
    {
        bool finded = false;
        SystemLoan oldLoan = null;
        foreach (SystemLoan loan in loans)
        {
            if (loan.getEquipment().Equals(equipment))
            {
                int overtime = -1*(DateTime.Today - loan.getDate().AddDays(loan.getDays())).Days;
                if (overtime > 0 )
                {
                    Console.WriteLine(loan.getStudent().getName() + " " + loan.getStudent().getSurname() 
                                      + " didn't return on time. Penalty: " 
                                      + penalty*(loan.getDays()));
                }
                loan.getEquipment().SetobjectStatus(Status.ready);
                Console.WriteLine(equipment.getName() + " returned.");
                oldLoan = loan;
                finded  = true;
            }
        }
        loans.Remove(oldLoan);
        if (!finded)
            throw new EquipmentNotFoundException(equipment.getEquipmentType() + " not found");
    }

    private Student getStudent()
    {
        return student;
    }
    
    private Employee getEmployee(){
        return employee;}

    private Equipment getEquipment()
    {
        return equipment;
    }
    private int getDays(){
        return days;}
    private DateTime getDate(){
        return date;}

    public void loanRaport(Student student)
    {
        foreach (SystemLoan loan in loans)
            if (loan.getStudent().Equals(student))
            {
                Console.WriteLine(loan.getEquipment().getObjectId() + " | " +
                                  loan.getEquipment().getName() + " | " +
                                  loan.getDate() + " | " + 
                                  "days: " + loan.getDays());
            }
    }
}