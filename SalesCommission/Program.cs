//#1
//decimal grossSales = 210000m;
//decimal returnedProducts = 6000m;
//decimal netSales= grossSales - returnedProducts;
//Console.WriteLine($"Net Sales: {netSales:N2} EGP");


string empName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSale = -210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;


// Validation

if (basicSalary < 0)
{
    Console.WriteLine("Error: Basic salary cannot be negative.");
    return;
}

if (grossSale < 0)
{
    Console.WriteLine("Error: Gross sales cannot be negative.");
    return;
}

if (returnedProducts < 0)
{
    Console.WriteLine("Error: Returned products value cannot be negative.");
    return;
}

if (returnedProducts > grossSale)
{
    Console.WriteLine("Error: Returned products value cannot exceed gross sales.");
    return;
}

if (monthlyTarget <= 0)
{
    Console.WriteLine("Error: Monthly target must be greater than zero.");
    return;
}


//Calculate Net Sales
decimal netSales = grossSale - returnedProducts;
//Console.WriteLine($"Net Sales: {netSales:N2} EGP");


decimal targetAchievement = (netSales / monthlyTarget) * 100;

decimal commissionRate;
if (targetAchievement < 50)
    commissionRate = 0m;
else if (targetAchievement < 100)
    commissionRate = 0.02m;
else if (targetAchievement < 150)
    commissionRate = 0.05m;
else
    commissionRate = 0.08m;
 
decimal originalCommission = netSales * commissionRate;

//Console.WriteLine($"Target Achievement: {targetAchievement:N2}%");
//Console.WriteLine($"Commission Rate: {commissionRate:P0}");
//Console.WriteLine($"Original Commission: {originalCommission:N2} EGP");



decimal returnRate = 0m;


if (grossSale>0)
    returnRate = (returnedProducts / grossSale) * 100;

decimal commissionDeduction;
if (returnRate > 10)
{
    commissionDeduction = originalCommission * 0.50m;
}
else
{
    commissionDeduction = 0m;
}

decimal finalCommission = originalCommission - commissionDeduction;


decimal performanceBonus = 0m;

if (targetAchievement >= 150 && returnRate <= 5)
{
    performanceBonus = 2000m;
}
decimal finalCompensation = basicSalary + finalCommission + performanceBonus;

string performanceStatus;

if (targetAchievement >= 150)
    performanceStatus = "Outstanding";
else if (targetAchievement >= 100)
    performanceStatus = "Target Achieved";
else if (targetAchievement >= 50)
    performanceStatus = "Below Target";
else
    performanceStatus = "Needs Improvement";
//Console.WriteLine($"Return Rate: {returnRate:N2}%");
//Console.WriteLine($"Commission Deduction: {commissionDeduction:N2} EGP");
//Console.WriteLine($"Final Commission: {finalCommission:N2} EGP");

Console.WriteLine("==================================================");
Console.WriteLine("MONTHLY SALES COMPENSATION REPORT"); 
Console.WriteLine("==================================================");

Console.WriteLine($"Employee Name : {empName}");
Console.WriteLine($"Basic Salary  : {basicSalary:N2} EGP");

Console.WriteLine("--------------------------------------------------");

Console.WriteLine($"Gross Sales       : {grossSale:N2} EGP");
Console.WriteLine($"Returned Products : {returnedProducts:N2} EGP");
Console.WriteLine($"Net Sales         : {netSales:N2} EGP");
Console.WriteLine($"Monthly Target    : {monthlyTarget:N2} EGP");
Console.WriteLine($"Target Achievement: {targetAchievement:N2}%");
Console.WriteLine($"Return Rate       : {returnRate:N2}%");

Console.WriteLine("--------------------------------------------------");

Console.WriteLine($"Commission Rate      : {commissionRate:P0}");
Console.WriteLine($"Original Commission  : {originalCommission:N2} EGP");
Console.WriteLine($"Commission Deduction : {commissionDeduction:N2} EGP");
Console.WriteLine($"Final Commission     : {finalCommission:N2} EGP");
Console.WriteLine($"Performance Bonus : {performanceBonus:N2} EGP");
Console.WriteLine($"Final Compensation : {finalCompensation:N2} EGP");
Console.WriteLine($"Performance Status : {performanceStatus}");

Console.WriteLine("==================================================");