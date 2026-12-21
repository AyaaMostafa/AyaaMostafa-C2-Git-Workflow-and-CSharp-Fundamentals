//#1
//decimal grossSales = 210000m;
//decimal returnedProducts = 6000m;
//decimal netSales= grossSales - returnedProducts;
//Console.WriteLine($"Net Sales: {netSales:N2} EGP");


string empName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSale = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

//Validation 

if (basicSalary < 0)
{
    Console.WriteLine("Basic Salary cannot be negative");
    return;
}
if (grossSale < 0)
{
    Console.WriteLine("Gross Sale cannot be negative");
    return;
}
if (returnedProducts < 0)
{
    Console.WriteLine("Returned Products cannot be negative");
    return;
}
if (monthlyTarget <= 0)
{
    Console.WriteLine("Monthly Target cannot be negative");
    return;
}

if (returnedProducts > grossSale)
{
    Console.WriteLine("Returned Products cannot be greater than Gross Sale");
    return;
}
//Calculate Net Sales
decimal netSales = grossSale - returnedProducts;
Console.WriteLine($"Net Sales: {netSales:N2} EGP");
