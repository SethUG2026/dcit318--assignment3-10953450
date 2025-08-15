using System;

namespace Question1_FinanceApp.Models
{
    public record Transaction(int Id, DateTime Date, decimal Amount, string Category);
}
