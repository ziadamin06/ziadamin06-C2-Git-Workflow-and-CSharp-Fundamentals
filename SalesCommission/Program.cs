// ========== EMPLOYEE DATA ==========

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========

bool isValid = true;
string errorMessage = "";

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}

if (isValid)
{
    // ========== CALCULATIONS ==========

    decimal netSales = grossSales - returnedProducts;
    decimal achievementPercentage = (netSales / monthlyTarget) * 100;
    decimal commissionrate = 0.05m;
    decimal commission = 0m;
    decimal returnrate = 0m;
    decimal commissionDeduction = 0m;
    decimal finalCommission = 0m;
    decimal bonus = 0m;
    decimal finalcompensation = 0m;

    if (grossSales == 0)
    {
        returnrate = 0m;
    }
    else
    {
        returnrate = (returnedProducts / grossSales) * 100;
    }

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

    if (returnrate > 10)
    {
        commissionDeduction = commission * 0.5m;
    }
    else
    {
        commissionDeduction = 0m;
    }

    finalCommission = commission - commissionDeduction;

    if (achievementPercentage >= 150 && returnrate <= 5)
    {
        bonus = 2000m;
    }
    else
    {
        bonus = 0m;
    }

    finalcompensation = basicSalary + finalCommission + bonus;

    // ========== REPORT ==========

    Console.WriteLine("==================================================");
    Console.WriteLine("       MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine($"Employee Name                 : {employeeName}");
    Console.WriteLine($"Basic Salary                  : {basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Gross Sales                     : {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products               : {returnedProducts:N2} EGP");
    Console.WriteLine($"Net Sales                       : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target                  : {monthlyTarget:N2} EGP");
    Console.WriteLine($"Target Achievement              : {achievementPercentage:N2}%");
    Console.WriteLine($"Return Rate                     : {returnrate:N2}%");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Commission Rate                 : {commissionrate:P0}");
    Console.WriteLine($"Original Commission             : {commission:N2} EGP");
    Console.WriteLine($"Commission Deduction            : {commissionDeduction:N2} EGP");
    Console.WriteLine($"Final Commission                : {finalCommission:N2} EGP");
    Console.WriteLine($"Bonus                           : {bonus:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Final Compensation              : {finalcompensation:N2} EGP");

    string performanceStatus;

    if (achievementPercentage >= 150)
    {
        performanceStatus = "Outstanding";
    }
    else if (achievementPercentage >= 100)
    {
        performanceStatus = "Target Achieved";
    }
    else if (achievementPercentage >= 50)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    Console.WriteLine($"Performance Status              : {performanceStatus}");
    Console.WriteLine("==================================================");
}
else
{
    Console.WriteLine(errorMessage);
}