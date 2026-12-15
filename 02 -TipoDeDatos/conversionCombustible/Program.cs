int capacidadEntera = 45;

// 1. Conversion implicita de int a decimal
decimal capacidadDecimal = capacidadEntera;

// 2. Conversion explicita o casting.
decimal galonesExactos = 19.99m;
int galonesAproximados = (int)galonesExactos;

Console.WriteLine($"Capacidad en decimal: {capacidadDecimal}");
Console.WriteLine($"Galones Enteros (sin decimales): {galonesAproximados}");
