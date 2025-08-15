using Question1_FinanceApp.Models;

namespace Question1_FinanceApp.Processors
{
    public interface ITransactionProcessor
    {
        void Process(Transaction transaction);
    }
}
