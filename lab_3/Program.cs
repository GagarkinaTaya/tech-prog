using lab_3;

SalonSettings firstSettings = SalonSettings.GetInstance();
SalonSettings secondSettings = SalonSettings.GetInstance();

Console.WriteLine(firstSettings.SalonName);
Console.WriteLine(firstSettings.OpeningTime);

Console.WriteLine(ReferenceEquals(firstSettings, secondSettings));

// SalonSettings thirdSettings = new SalonSettings();

Console.WriteLine();




ManicureFactory manicureFactory = new ManicureFactory();
PedicureFactory pedicureFactory = new PedicureFactory();

manicureFactory.ShowProcedure();
pedicureFactory.ShowProcedure();

Console.WriteLine();




NailCareFactory classicFactory = new ClassicManicureFactory();

NailPolish classicPolish = classicFactory.CreatePolish();
NailDrying classicDrying = classicFactory.CreateDrying();

classicPolish.Use();
classicDrying.Dry();

NailCareFactory gelFactory = new GelManicureFactory();

NailPolish gelPolish = gelFactory.CreatePolish();
NailDrying gelDrying = gelFactory.CreateDrying();

gelPolish.Use();
gelDrying.Dry();

Console.WriteLine();




Appointment appointment = new AppointmentBuilder()
    .SetClientName("Тая")
    .SetProcedure("маникюр")
    .SetMaster("Вика")
    .SetDate("4.12.2026")
    .SetTime("12:30")
    .SetComment("френч")
    .Build();

appointment.ShowAppointment();