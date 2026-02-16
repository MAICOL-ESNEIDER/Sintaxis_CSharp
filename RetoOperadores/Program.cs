// Declaración de variables
int width = 7;
int height = 5;

// Cálculo inicial
int area = width * height;
int perimeter = (2 * width) + (2 * height);

// Operadores de asignación compuesta
width += 3;   // Incrementa width en 3
height -= 2;  // Decrementa height en 2

// Recalcular con nuevas dimensiones
area = width * height;
perimeter = (2 * width) + (2 * height);

// Mostrar resultados finales
Console.WriteLine($"Width final: {width}");
Console.WriteLine($"Height final: {height}");
Console.WriteLine($"Área final: {area}");
Console.WriteLine($"Perímetro final: {perimeter}");
