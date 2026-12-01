namespace Library.Domain.Common;

public interface IEntity<TEntity, TEntityProps, TCreationProps, TReconstitutionProps>
    where TEntity : Entity, IEntity<TEntity, TEntityProps, TCreationProps, TReconstitutionProps>
    where TEntityProps : IEntityProps
    where TCreationProps : IEntityCreationProps
    where TReconstitutionProps : IEntityReconstitutionProps
{
    static abstract TEntity Create(TCreationProps props);
    static abstract TEntity Reconstitute(TReconstitutionProps props);
}
