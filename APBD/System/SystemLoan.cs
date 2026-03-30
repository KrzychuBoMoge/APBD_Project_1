using APBD.Domain.Entities.Equipment;
using APBD.Domain.Enums;
using APBD.Domain.Exception;
using APBD.Entities.User;

namespace APBD.System;

public class SystemLoan
{
    private const int penalty = 5; //per day
    
    private static List<LoanData> loans = new List<LoanData>();
    private static List<LoanData> oldLoans = new List<LoanData>();
    public void Loan(Student student, Employee employee, Equipment equipment, DateTime startDate, int days)
    {
        checkStudentLoans(student);
        checkEmployeeLoans(employee);
        if (equipment.getStatus().Equals(Status.borrowed) || equipment.getStatus().Equals(Status.disabled))
            throw new EquipmentExcludedFromRental();
        equipment.SetobjectStatus(Status.borrowed);
        LoanData loanData = new LoanData();
        loanData.setStudent(student);
        loanData.setEmployee(employee);
        loanData.setEquipment(equipment);
        loanData.setStartDate(startDate);
        loanData.setDays(days);
        loans.Add(loanData);
    }

    private static void checkEmployeeLoans(Employee employee)
    {
        int loansCount = 0;
        foreach (LoanData loan in loans)
            if (loan.getEmployee().Equals(employee))
                loansCount++;
        if (loansCount >= 5)
            throw new EmployeeLoanLimitReachedException("Employee limit reached: " + loansCount);
    }
    
    private static void checkStudentLoans(Student student)
    {
        int loansCount = 0;
        foreach (LoanData loan in loans)
            if (loan.getStudent().Equals(student))
                loansCount++;
        if (loansCount >= 2)
            throw new StudentLoanLimitReachedException("Students limit reached: " + loansCount);
    }

    public void returned(Equipment equipment)
    {
        LoanData oldLoan = null;
        foreach (LoanData loan in loans)
        {
            if (loan.getEquipment().Equals(equipment))
            {
                oldLoan = loan;
                break;
            }
            
        }

        if (oldLoan == null)
            throw new EquipmentNotFoundException(equipment.getEquipmentType() + " not found");
        int overtime = -1*(DateTime.Today - oldLoan.getDate().AddDays(oldLoan.getDays())).Days;
        if (overtime > 0 )
        {
            Console.WriteLine(oldLoan.getStudent().getName() + " " + oldLoan.getStudent().getSurname() 
                              + " didn't return on time. Penalty: " 
                              + penalty*(oldLoan.getDays()));
        }
        oldLoan.getEquipment().SetobjectStatus(Status.ready);
        Console.WriteLine(equipment.getName() + " returned.");
        oldLoans.Add(oldLoan);
        loans.Remove(oldLoan);
            
    }

    

    public void loanRaport(Student student)
    {
        Console.WriteLine("---"+student.getName() + " " +  student.getSurname() + "---");
        foreach (LoanData loan in loans)
            if (loan.getStudent().Equals(student))
            {
                Console.WriteLine(loan);
            }
    }

    public void showExpiredLoans()
    {
        Console.WriteLine("---Expired Loans---");

        foreach (LoanData loan in loans)
            if ((DateTime.Today - loan.getDate().AddDays(loan.getDays())).Days > 0)
                Console.WriteLine(loan);
    }

    public void showAllLoans()
    {   Console.WriteLine("---Active Loans---");
        foreach (LoanData loan in loans)
            Console.WriteLine(loan);
        Console.WriteLine("---Old Loans---");
        foreach (LoanData loan in oldLoans)
            Console.WriteLine(loan);
    }
}