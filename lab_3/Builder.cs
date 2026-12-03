namespace lab_3;

public class Appointment
{
    public string ClientName { get; set; } = "";
    public string Procedure { get; set; } = "";
    public string Master { get; set; } = "";
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public string Comment { get; set; } = "";

    public void ShowAppointment()
    {
        Console.WriteLine("запись в салон Avocado:");
        Console.WriteLine("клиент: " + ClientName);
        Console.WriteLine("процедура: " + Procedure);
        Console.WriteLine("мастер: " + Master);
        Console.WriteLine("дата: " + Date);
        Console.WriteLine("время: " + Time);
        Console.WriteLine("комментарий: " + Comment);
    }
}


public class AppointmentBuilder
{
    private Appointment appointment = new Appointment();

    public AppointmentBuilder SetClientName(string name)
    {
        appointment.ClientName = name;
        return this;
    }

    public AppointmentBuilder SetProcedure(string procedure)
    {
        appointment.Procedure = procedure;
        return this;
    }

    public AppointmentBuilder SetMaster(string master)
    {
        appointment.Master = master;
        return this;
    }

    public AppointmentBuilder SetDate(string date)
    {
        appointment.Date = date;
        return this;
    }

    public AppointmentBuilder SetTime(string time)
    {
        appointment.Time = time;
        return this;
    }

    public AppointmentBuilder SetComment(string comment)
    {
        appointment.Comment = comment;
        return this;
    }

    public Appointment Build()
    {
        return appointment;
    }
}