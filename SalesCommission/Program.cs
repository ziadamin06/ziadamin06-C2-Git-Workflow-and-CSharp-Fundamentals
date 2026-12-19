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
    decimal commissionrate = 0.05m;
    decimal commission = 0m;

    if (achievementPercentage >= 50 && achievementPercentage < 100)
    {
        commissionrate = 0.02m;
    }
    else if (achievementPercentage >= 100 && achievementPercentage < 150)
    {
        commissionrate = 0.05m;
    }
    else if (achievementPercentage >= 150)
    {
        commissionrate = 0.08m;
    }
    else
    {
        commissionrate = 0m;
    }

    commission = netSales * commissionrate;

    // ========== REPORT ==========
    
    Console.WriteLine($"Employee: {employeeName}");
    Console.WriteLine($"Net Sales: {netSales}");
    Console.WriteLine($"Achievement Percentage: {achievementPercentage}%");
    Console.WriteLine($"Commission Earned: {commission}");
}
else 
{
    Console.WriteLine(errorMessage);
}
