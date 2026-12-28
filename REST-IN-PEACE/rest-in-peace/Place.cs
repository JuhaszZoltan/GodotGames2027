/// <summary>Egy pont a temető térképén.</summary>
/// <param name="Id">Erre hivatkoznak a többi pontból.</param>
/// <param name="Hour">Ennyi óra van, mire odaérsz.</param>
/// <param name="Kind">Mi van ott.</param>
/// <param name="Next">Innen ezekre a pontokra lehet továbbmenni.</param>
public record Place(int Id, int Hour, PlaceKind Kind, int[] Next);
