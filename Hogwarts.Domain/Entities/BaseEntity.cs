using System;

namespace Hogwarts.Domain.Entities
{
    /// <summary>
    /// Personagem de Hogwarts. A casa (house) é o id da casa na Potter API.
    /// </summary>
    public abstract class BaseEntity
    {
        public Guid id { get; set; }
    }
}
