using Game.Shared.Infrastructure.Math;

namespace Game.Shared.Infrastructure.ECS.Components;

/// <summary>
/// Armazena a posição LÓGICA da entidade no grid (em coordenadas de tile).
/// Esta é a fonte da verdade no servidor.
/// </summary>
public struct GridPositionComponent { public GridVector Value; }