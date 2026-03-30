using APBD.Domain.Enums.User;

namespace APBD.Entities.User;

public abstract class User
{
    private static int ID = 0;
    private int objectId;
    private string name;
    private string surname;
    private UserType userType;

    public User(String name, String surname)
    {
        this.name = name;
        this.surname = surname;
        objectId = getID();
    }

    private int getID()
    {
        return ID++;
    }

    protected void setUserType(UserType userType)
    {
        this.userType = userType;
    }
}