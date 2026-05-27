using ParqueaderoCocorna.Domain.Entities;

namespace ParqueaderoCocorna.Observer
{
    // Patrón Observer - Interfaz para observadores
    public interface IObserver
    {
        /// <summary>
        /// Se ejecuta cuando hay cambios en un registro
        /// </summary>
        void Update(Registry registry);
    }
}