namespace SmartHomeSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SmartHomeController controller = new SmartHomeController();

            Light livingRoomLight = new Light { Name = "Лампа у вітальні" };
            AirConditioner bedroomAC = new AirConditioner { Name = "Кондиціонер у спальні" };
            CoffeeMachine kitchenCoffeeMachine = new CoffeeMachine { Name = "Кавомашина на кухні" };
            MotionSensor corridorSensor = new MotionSensor { Name = "Датчик руху у коридорі" };

            controller.AddDevice(livingRoomLight);
            controller.AddDevice(bedroomAC);
            controller.AddDevice(kitchenCoffeeMachine);
            controller.AddDevice(corridorSensor);

            controller.AddEnergyDevice(livingRoomLight);
            controller.AddEnergyDevice(bedroomAC);
            controller.AddEnergyDevice(kitchenCoffeeMachine);

            controller.TurnAllOn();
            Console.WriteLine();

            livingRoomLight.PrintStatus();
            bedroomAC.PrintStatus();
            kitchenCoffeeMachine.PrintStatus();
            corridorSensor.PrintStatus();

            controller.ShowEnergyReport(5);

            controller.TurnAllOff();
        }
    }
}