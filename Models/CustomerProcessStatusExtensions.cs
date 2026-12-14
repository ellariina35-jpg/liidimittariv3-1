namespace liidimittari.Models;

public static class CustomerProcessStatusExtensions
{
    extension(CustomerProcessStatus status)
    {
        public bool IsTerminal() =>
            status is CustomerProcessStatus.SaleCompletedWon or CustomerProcessStatus.DeclinedLost;

        public bool CanTransitionTo(CustomerProcessStatus to)
        {
            if (status == to) return true;

            return status switch
            {
                CustomerProcessStatus.NotContacted => to is CustomerProcessStatus.Contacted,
                CustomerProcessStatus.Contacted => to is CustomerProcessStatus.DemoCompleted or CustomerProcessStatus.DeclinedLost,
                CustomerProcessStatus.DemoCompleted => to is CustomerProcessStatus.OfferMade or CustomerProcessStatus.DeclinedLost,
                CustomerProcessStatus.OfferMade => to is CustomerProcessStatus.WaitingCustomer or CustomerProcessStatus.DeclinedLost,
                CustomerProcessStatus.WaitingCustomer => to is CustomerProcessStatus.SaleCompletedWon or CustomerProcessStatus.DeclinedLost,
                CustomerProcessStatus.SaleCompletedWon => false,
                CustomerProcessStatus.DeclinedLost => false,
                _ => false
            };
        }
    }
}
