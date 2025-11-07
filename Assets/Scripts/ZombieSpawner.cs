
using UnityEngine;
using System.Collections.Generic;

public class ZombieSpawner : MonoBehaviour
{
    public GridConfig config;
    public GameObject zombiePrefab;
    public int maxZombies = 4;

    List<Zombie> zombies = new List<Zombie>();
    public System.Action<Vector2Int> OnZombieEaten;

    public void ClearAll(){ foreach (var z in zombies) if (z) Destroy(z.gameObject); zombies.Clear(); }

    public bool IsOccupied(Vector2Int cell){ foreach (var z in zombies) if (z && z.cell == cell) return true; return false; }

    public Zombie SpawnAt(Vector2Int c)
    {
        var go = Instantiate(zombiePrefab, new Vector3(c.x, c.y, 0f), Quaternion.identity);
        var z = go.GetComponent<Zombie>(); z.SetCell(c); zombies.Add(z); return z;
    }

    public void EnsureZombies(HashSet<Vector2Int> forbidden)
    {
        int guard = 200;
        while (zombies.RemoveAll(z => z == null) >= 0 && zombies.Count < maxZombies && guard-- > 0)
        {
            var c = RandomFreeCell(forbidden);
            if (c.HasValue) SpawnAt(c.Value); else break;
        }
    }

    public Vector2Int? RandomFreeCell(HashSet<Vector2Int> forbidden)
    {
        for (int i=0;i<100;i++)
        {
            var c = new Vector2Int(Random.Range(0, config.width), Random.Range(0, config.height));
            if (!forbidden.Contains(c) && !IsOccupied(c)) return c;
        }
        return null;
    }

    public bool TryEatAt(Vector2Int cell)
    {
        for (int i=0;i<zombies.Count;i++)
        {
            var z = zombies[i];
            if (z && z.cell == cell){ Destroy(z.gameObject); zombies.RemoveAt(i); OnZombieEaten?.Invoke(cell); return true; }
        }
        return false;
    }
}
