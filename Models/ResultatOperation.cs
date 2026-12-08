namespace WebApplication1.Models
{
    /// <summary>
    /// Représente le résultat explicite d'une opération applicative.
    /// </summary>
    public class ResultatOperation
    {
        public bool Succes { get; }
        public string Message { get; }

        protected ResultatOperation(bool succes, string message)
        {
            Succes = succes;
            Message = message;
        }

        public static ResultatOperation Ok(string message = "") => new(true, message);
        public static ResultatOperation Echec(string message) => new(false, message);
    }

    public class ResultatOperation<T> : ResultatOperation
    {
        public T? Donnee { get; }

        private ResultatOperation(bool succes, string message, T? donnee)
            : base(succes, message)
        {
            Donnee = donnee;
        }

        public static ResultatOperation<T> Ok(T donnee, string message = "") => new(true, message, donnee);
        public static new ResultatOperation<T> Echec(string message) => new(false, message, default);
    }
}
