using UnityEngine;

public interface IProximityStreamable
{
    Bounds SpawnerBounds {get; }
    void SetStreamState(bool isPlayerInRange, Vector3 playerPosition);

    void UpdateProximityStreaming(Vector3 playerPosition);

    void ForceDespawnAll();
}
