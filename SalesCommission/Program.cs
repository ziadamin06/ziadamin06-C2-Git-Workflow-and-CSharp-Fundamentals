// ========== EMPLOYEE DATA ==========

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========

bool isValid = true;
string errorMessage = "";

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedProducts;
    decimal achievementPercentage = (netSales / monthlyTarget) * 100;
    
    // ========== REPORT ==========
    Console.WriteLine($"Employee: {employeeName}");
    Console.WriteLine($"Net Sales: {netSales}");
    Console.WriteLine($"Achievement Percentage: {achievementPercentage}%");
}
else 
{
    Console.WriteLine(errorMessage);
}