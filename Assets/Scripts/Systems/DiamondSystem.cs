using System;
using System.Collections.Generic;
using Framework.Messaging;
using Game.Diamond;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Tilemaps;

namespace Game.Systems
{
    public class DiamondSystem : IMessageHandler<DiamondCollected>, IDisposable
    {
        private const float SurfaceOffset = 0.22f; // half sprite height: 14px / 32ppu / 2

        private readonly ObjectPool<DiamondActor> _pool;
        private readonly Dictionary<int, DiamondActor> _active = new();
        private readonly SpawnPoint[] _spawnPoints;
        private readonly IDisposable _subscription;

        public DiamondSystem(
            Tilemap spawnTilemap,
            DiamondActor prefab,
            Transform poolParent,
            CompositeCollider2D platformCollider,
            Messages messages,
            int poolSize = 20)
        {
            _spawnPoints = CollectSpawnPoints(spawnTilemap, platformCollider);

            spawnTilemap.gameObject.SetActive(false);

            var publisher = messages.GetPublisher<DiamondCollected>();
            _pool = new ObjectPool<DiamondActor>(
                createFunc: () =>
                {
                    var instance = UnityEngine.Object.Instantiate(prefab, poolParent);
                    instance.Init(publisher);
                    return instance;
                },
                actionOnRelease: actor => actor.gameObject.SetActive(false),
                actionOnDestroy: actor => UnityEngine.Object.Destroy(actor.gameObject),
                defaultCapacity: poolSize,
                maxSize: poolSize
            );

            _subscription = messages.GetSubscriber<DiamondCollected>().Subscribe(this);

            SpawnInitial(poolSize);
        }

        public void Handle(DiamondCollected message)
        {
            if (_active.Remove(message.SpawnPointIndex, out var actor))
                _pool.Release(actor);

            int freeIndex = GetRandomFreeIndex();
            if (freeIndex >= 0)
                SpawnAt(freeIndex);
        }

        public void Dispose()
        {
            _subscription?.Dispose();
            _pool.Dispose();
        }

        private static SpawnPoint[] CollectSpawnPoints(Tilemap tilemap, CompositeCollider2D platformCollider)
        {
            var list = new List<SpawnPoint>();

            BoundsInt bounds = tilemap.cellBounds;
            foreach (Vector3Int cellPos in bounds.allPositionsWithin)
            {
                if (tilemap.GetTile(cellPos) == null) continue;

                Vector3 cellCenter = tilemap.GetCellCenterWorld(cellPos);
                Vector2 closest = platformCollider.ClosestPoint(cellCenter);
                Vector2 normal = ((Vector2)cellCenter - closest).normalized;

                float angle = Mathf.Atan2(normal.x, normal.y) * Mathf.Rad2Deg;

                list.Add(new SpawnPoint
                {
                    Position = closest + normal * SurfaceOffset,
                    Rotation = Quaternion.Euler(0, 0, -angle)
                });
            }

            return list.ToArray();
        }

        private void SpawnInitial(int count)
        {
            int total = _spawnPoints.Length;
            var indices = new int[total];
            for (int i = 0; i < total; i++)
                indices[i] = i;

            for (int i = total - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (indices[i], indices[j]) = (indices[j], indices[i]);
            }

            int spawnCount = Mathf.Min(count, total);
            for (int i = 0; i < spawnCount; i++)
                SpawnAt(indices[i]);
        }

        private void SpawnAt(int spawnIndex)
        {
            var actor = _pool.Get();
            _active[spawnIndex] = actor;
            var sp = _spawnPoints[spawnIndex];
            actor.Activate(sp.Position, sp.Rotation, spawnIndex);
        }

        private int GetRandomFreeIndex()
        {
            int freeCount = _spawnPoints.Length - _active.Count;
            if (freeCount <= 0) return -1;

            int pick = UnityEngine.Random.Range(0, freeCount);
            for (int i = 0; i < _spawnPoints.Length; i++)
            {
                if (_active.ContainsKey(i)) continue;
                if (pick == 0) return i;
                pick--;
            }

            return -1;
        }

        private struct SpawnPoint
        {
            public Vector2 Position;
            public Quaternion Rotation;
        }
    }
}
