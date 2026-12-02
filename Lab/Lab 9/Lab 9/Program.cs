
string color = "красный";

TrafficLight GetAction(string color)
{
    if (color == "красный") return TrafficLight.Stop;
    if (color == "жёлтый") return TrafficLight.Wait;
    if (color == "зеленый") return TrafficLight.Go;
    return TrafficLight.Unknown;
}

Console.WriteLine(GetAction(color));

enum TrafficLight
{
    Stop,   // 0
    Wait, // 1
    Go,    // 2
    Unknown, //3
}



/*
static void PrintMessage(OrderStatus status)
{
    switch (status)
    {
        case OrderStatus.New:
            Console.WriteLine("Заказ создан");
            break;
        case OrderStatus.Paid:
            Console.WriteLine("Заказ оплачен");
            break;
        case OrderStatus.Sent:
            Console.WriteLine("Заказ отправлен");
            break;
        case OrderStatus.Delivered:
            Console.WriteLine("Заказ доставлен");
            break;
    }
}

PrintMessage(OrderStatus.New);
PrintMessage(OrderStatus.Paid);
PrintMessage(OrderStatus.Sent);
PrintMessage(OrderStatus.Delivered);   

enum OrderStatus
{
    New,
    Paid,
    Sent,
    Delivered
}

*/


