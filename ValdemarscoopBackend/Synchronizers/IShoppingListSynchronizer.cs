namespace ValdemarscoopBackend.Synchronizers;

public interface IShoppingListSynchronizer
{
    Task SynchronizeShoppingListWithApp(List<Item> shoppingList);
}

public record Item(string Name, int Units, UnitType UnitType);

public enum UnitType
{
    G,
    Kg,
    Ml,
    Cl,
    Dl,
    L,
    Stk,
    Ds
}