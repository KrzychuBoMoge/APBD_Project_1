using APBD.Domain.Entities.Equipment;
using APBD.Domain.Enums;
using APBD.Domain.Exception;
using APBD.Entities.User;

namespace APBD.System;

public class SystemLoan
{
    private Student student;
    private Employee employee;
    private Equipment equipment;
    private int days;
    private static LinkedList<SystemLoan> loans = new LinkedList<SystemLoan>();
    public void Loan(Student student, Employee employee, Equipment equipment, DateTime startDate, int days)
    {
        checkStudentLoans(student);
        checkEmployeeLoans(employee);
        equipment.SetobjectStatus(Status.borrowed);
        this.days = days;
    }

    private static void checkEmployeeLoans(Employee employee)
    {
        int loansCount = 0;
        foreach (SystemLoan loan in loans)
            if (loan.getEmployee().Equals(employee))
                loansCount++;
        if (loansCount > 5)
            throw new EmployeeLoanLimitReachedException("Employee limit reached: " + loansCount);
    }
    
    private static void checkStudentLoans(Student student)
    {
        int loansCount = 0;
        foreach (SystemLoan loan in loans)
            if (loan.getStudent().Equals(student))
                loansCount++;
        if (loansCount > 2)
            throw new StudentLoanLimitReachedException("Students limit reached: " + loansCount);
    }

    public void Return(Student student, Equipment equipment)
    {
        
    }

    private Student getStudent()
    {
        return student;
    }
    
    private Employee getEmployee(){
        return employee;}
    
}