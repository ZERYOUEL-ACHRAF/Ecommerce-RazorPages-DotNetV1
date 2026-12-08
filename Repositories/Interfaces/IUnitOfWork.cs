namespace WebApplication1.Repositories.Interfaces
{
    /// <summary>
    /// Abstraction d'unité de travail pour garantir l'atomicité des opérations multi-agrégats.
    /// Larman (Pure Fabrication) + SOLID (DIP).
    /// </summary>
    public interface IUnitOfWork
    {
        Task ExecuterDansTransactionAsync(Func<Task> action);
    }
}
