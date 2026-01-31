// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Entity that spawns zombies.
/// </summary>
public partial class TfZombieSpawner : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_zombie_spawner";

    /// <summary>
    /// Skeleton life time in seconds. 0 means skeletons will stay alive until they're dead.
    /// </summary>
    public float ZombieLifetime { get; set; } = 0f;

    /// <summary>
    /// Number of skeletons this point can have active in the world.
    /// </summary>
    public int MaxZombies { get; set; } = 1;

    /// <summary>
    /// If Yes, keep spawning skeletons to have skeleton count in the world. If no, only spawn skeletons up to skeleton count.
    /// </summary>
    public InfiniteZombies InfiniteZombies { get; set; } = InfiniteZombies.NO;

    /// <summary>
    /// Type of skeleton.
    /// </summary>
    public ZombieType ZombieType { get; set; } = ZombieType.NORMAL;

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new TfZombieSpawner</summary>
    public TfZombieSpawner() { }

    /// <summary>Creates a new TfZombieSpawner at the specified position</summary>
    public TfZombieSpawner(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new TfZombieSpawner at the specified position with team</summary>
    public TfZombieSpawner(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "zombie_lifetime", ZombieLifetime, 0f);
        WriteProperty(sb, indent, "max_zombies", MaxZombies, 1);
        WriteProperty(sb, indent, "infinite_zombies", InfiniteZombies, InfiniteZombies.NO);
        WriteProperty(sb, indent, "zombie_type", ZombieType, ZombieType.NORMAL);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
