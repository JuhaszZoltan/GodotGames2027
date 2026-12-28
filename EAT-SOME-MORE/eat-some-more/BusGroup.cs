/// <summary>Egyforma vendégek egy csoportja a buszon.</summary>
/// <param name="Guest">A vendégfajta azonosítója.</param>
/// <param name="Count">Ennyien vannak.</param>
/// <param name="Gap">Ennyi másodpercenként száll le egy.</param>
/// <param name="Start">Az első ennyi másodperc múlva száll le.</param>
public record BusGroup(string Guest, int Count, double Gap, double Start = 0);
