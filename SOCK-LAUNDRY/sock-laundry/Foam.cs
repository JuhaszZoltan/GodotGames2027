using Godot;

/// <summary>Néhány buborék a kimosott zokni helyén. Ha mind elpukkant, magától eltűnik.</summary>
public partial class Foam : CpuParticles2D
{
    public override void _Ready()
    {
        Finished += QueueFree;
        Emitting = true;
    }
}
