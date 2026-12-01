using AutoMapper;
using ShipBuilding.Entities;
using ShipBuilding.Repositories.Interfaces;

namespace ShipBuilding.Web.Infrastructure.Mapping
{
    /// <summary>
    /// Знаходить пов'язаний запис за назвою, обраною у формі
    /// (без урахування регістру та зайвих пробілів). Порожня назва — null.
    /// </summary>
    public abstract class ByNameResolver<TEntity>
        : IMemberValueResolver<object, object, string?, TEntity?>
        where TEntity : class
    {
        protected abstract IEnumerable<TEntity> GetAll();

        protected abstract string? GetName(TEntity entity);

        public TEntity? Resolve(object source, object destination, string? name,
            TEntity? destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            name = name.Trim();
            return GetAll().FirstOrDefault(e =>
                string.Equals(GetName(e), name, StringComparison.OrdinalIgnoreCase));
        }
    }

    public class ShipyardByNameResolver(IUnitOfWork unitOfWork) : ByNameResolver<Shipyard>
    {
        protected override IEnumerable<Shipyard> GetAll() => unitOfWork.ShipyardsRepository.GetAll();
        protected override string? GetName(Shipyard entity) => entity.Name;
    }

    public class TypeOfShipByNameResolver(IUnitOfWork unitOfWork) : ByNameResolver<TypeOfShip>
    {
        protected override IEnumerable<TypeOfShip> GetAll() => unitOfWork.TypeOfShipsRepository.GetAll();
        protected override string? GetName(TypeOfShip entity) => entity.Name;
    }

    public class ShipProjectByNameResolver(IUnitOfWork unitOfWork) : ByNameResolver<ShipProject>
    {
        protected override IEnumerable<ShipProject> GetAll() => unitOfWork.ShipProjectsRepository.GetAll();
        protected override string? GetName(ShipProject entity) => entity.Name;
    }
}
