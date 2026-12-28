/// <summary>Mit tud egy nagymama egy adott szinten.</summary>
/// <param name="Price">Ennyi dicséretbe kerül.</param>
/// <param name="Range">Ilyen messzire ér el.</param>
/// <param name="Wait">Ennyi másodperc telik el két adag között.</param>
/// <param name="Portion">Ennyi falat egy adag.</param>
/// <param name="Splash">Ekkora körben jut belőle másnak is.</param>
/// <param name="Slowdown">Ennyivel lassítja a vendégeket: 0.4 = 40 százalék.</param>
public record GrandmaLevel(
    int Price, float Range, double Wait, int Portion = 0, float Splash = 0, float Slowdown = 0);
