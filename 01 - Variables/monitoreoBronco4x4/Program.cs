//Asignacion de variables para monitoreo de un Ford Bronco II 1987 4X4
string modelo = "Ford Bronco II 1987 4X4";
int odometro = 145000;
decimal tanqueGasolina = 15.5m;
bool traccion4x4 = true;
var estadoGeneral = "Excelente";

odometro += 500; // Incrementa el odómetro en 500 millas
tanqueGasolina -= 5.0m; // Disminuye el nivel de gasolina en 5 galones
traccion4x4 = false; // Cambia el estado de tracción a 2WD
estadoGeneral = "Bueno"; // Actualiza el estado general del vehículo

// Muestra la información actualizada del vehículo
Console.WriteLine("Modelo: " + modelo);
Console.WriteLine("Odómetro: " + odometro);
Console.WriteLine("Tanque de Gasolina: " + tanqueGasolina);
Console.WriteLine("Tracción 4x4: " + traccion4x4);
Console.WriteLine("Estado General: " + estadoGeneral);