using Game.Shared.Core.Enums;

namespace Game.Shared.Infrastructure.ECS.Components;

public struct PlayerInfoComponent
{
    public string Name;
    public VocationEnum Vocation;
    public GenderEnum Gender;
}