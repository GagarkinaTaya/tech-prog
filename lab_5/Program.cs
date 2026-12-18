using lab_5;

DanceSchedule student = new ScheduleProxy(false);

Console.WriteLine("ученик без абонемента:");
student.ShowSchedule();

Console.WriteLine();

DanceSchedule member = new ScheduleProxy(true);

Console.WriteLine("ученик с абонементом:");
member.ShowSchedule();

Console.WriteLine();


ExternalPaymentService externalService = new ExternalPaymentService();

IPayment payment = new PaymentAdapter(externalService);

payment.Pay(7200);

Console.WriteLine();


DanceStyle afro = new Afro(new GroupTraining());
afro.StartTraining();

DanceStyle contemporary = new Contemporary(new IndividualTraining());
contemporary.StartTraining();

DanceStyle hipHop = new HipHop(new GroupTraining());
hipHop.StartTraining();

DanceStyle vogue = new Vogue(new IndividualTraining());
vogue.StartTraining();

DanceStyle heels = new Heels(new GroupTraining());
heels.StartTraining();