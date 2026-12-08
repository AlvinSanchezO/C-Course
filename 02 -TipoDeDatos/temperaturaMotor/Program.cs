//Declarar variables    
Console.Write("Ingrese la temperatura de su motor en grados fahrenheit: ");
decimal temperaturaMotor = Convert.ToDecimal(Console.ReadLine());

//Establecer formula matematica para determinar el estado del motor
decimal temperaturaCelsius = (temperaturaMotor - 32) * 5 / 9;

//Mostrar el resultado de la conversion de temperatura
Console.WriteLine($"Temperatura en grados Celsius: {temperaturaCelsius}");