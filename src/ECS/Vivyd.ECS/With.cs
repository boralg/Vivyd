namespace Vivyd.ECS;

public record With<T>() : 
    View(ViewEntities.TypeToBit<T>(), 0, false, 0, 0, false) where T : Component;

public record With<T1,T2>() :
    View(ViewEntities.TypeToBit<T1>() | ViewEntities.TypeToBit<T2>(),
        0, false, 0, 0, false) 
    where T1 : Component where T2 : Component;

public record With<T1, T2, T3>() : 
    View(ViewEntities.TypeToBit<T1>() | ViewEntities.TypeToBit<T2>() | ViewEntities.TypeToBit<T3>(),
        0, false, 0, 0, false) 
    where T1 : Component where T2 : Component where T3 : Component;

public record With<T1, T2, T3, T4>() : 
    View(ViewEntities.TypeToBit<T1>() | ViewEntities.TypeToBit<T2>() | ViewEntities.TypeToBit<T3>() | ViewEntities.TypeToBit<T4>(), 
        0, false, 0, 0, false) 
    where T1 : Component where T2 : Component where T3 : Component where T4 : Component;

public record With<T1, T2, T3, T4, T5>() :
    View(ViewEntities.TypeToBit<T1>() | ViewEntities.TypeToBit<T2>() | ViewEntities.TypeToBit<T3>() | ViewEntities.TypeToBit<T4>() | ViewEntities.TypeToBit<T5>(),
        0, false, 0, 0, false)
    where T1 : Component where T2 : Component where T3 : Component where T4 : Component where T5 : Component;