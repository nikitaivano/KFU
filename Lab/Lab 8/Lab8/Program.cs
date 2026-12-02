//0

//public decimal CalculateOrder(User user, List<OrderItem> items, bool hasDiscount)
//{
//    decimal total = 0;
//
//    if (user != null && user.IsActive && items != null)
//    {
//        for (int i = 0; i < items.Count; i++)
//        {
//            total += items[i].Price * items[i].Qty;
//        }
//
//        if (hasDiscount)
//        {
//            total = total * 0.9m;
//        }
//    }
//    return total;
//}


//1

//public string GetStatus(int code)
//{
//    if (code == 1)
//        return "active";
//
//    if (code == 2)
//        return "blocked";
//
//    return "unknown";
//}


//2

//public bool CanEdit(string role)
//{
//    bool isAdmin = role == "admin";
//    bool isEditor = role == "editor";
//
//    return isAdmin || isEditor;
//}



//5

//public decimal GetDiscount(User user)
//{
//    if (user == null)
//    {
//        return 0m;
//    }
//
//    if (!user.IsActive)
//    {
//        return 0m;
//    }
//
//    if (user.OrdersCount <= 5)
//    {
//        return 0m;
//    }
//
//    return 0.1m;
//}


//6

/*
public void CreateUser(User user)
{
    _db.Insert(user);
}

public void UpdateUser(User user)
{
    _db.Update(user);
}

*/


//7

/*

bool isAdmin = user.Role == "admin";
bool isNotBlocked = !user.IsBlocked;
bool hasProSubscription = user.Subscription == "pro";
bool hasActiveTrial = user.TrialDaysLeft > 0;

bool hasAccess = hasProSubscription || hasActiveTrial;

if (isAdmin && isNotBlocked && hasAccess)
{
    ShowDashboard();
}

*/


//8

/*
 
public class BankAccount
{
    public decimal Balance { get; private set; }

    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= Balance)
        {
            Balance -= amount;
        }
    }
}
/*


//9

/*

public class UserService
{
    public User Register(User user)
    {
        if (user.Email == null)
        {
            throw new Exception("Не указан email");
        }

        SaveUser(user);
        SendWelcome(user);

        return user;
    }

    private void SaveUser(User user)
    {
        Db.Insert(user);
    }

    private void SendWelcome(User user)
    {
        Mailer.Send(user.Email, "Welcome");
    }
}

/*

//10


/*

public interface IWorker
{
    void Work();
}

public class Robot : IWorker
{
    public void Work()
    {
    }
}

*/