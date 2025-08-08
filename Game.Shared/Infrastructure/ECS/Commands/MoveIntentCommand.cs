using Game.Shared.Infrastructure.Math;

namespace Game.Shared.Infrastructure.ECS.Commands;

/// <summary>
/// Comando do cliente para o servidor com a intenção de mover em uma direção.
/// </summary>
public struct MoveIntentCommand { public GridVector Direction; }