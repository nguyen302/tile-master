using UnityEngine;
using System.Collections.Generic;

public class Board : MonoBehaviour
{
    public GameObject tilePrefab;
    public ItemData[] availableItems;
    public Transform[] layerParents;

    [Header("Layout Settings")]
    public Vector2 tileSize = new Vector2(0.6f, 0.6f);
    public Vector3[] layerOffsets;

    private List<ItemData> itemPool = new List<ItemData>();

    void Start()
    {
        if (layerOffsets.Length != layerParents.Length)
            Debug.LogError("layerOffsets phải có cùng số phần tử với layerParents");

        CreateTestLevel();
    }

    // Tạo pool item đảm bảo số lượng mỗi loại là bội số 3
    void GenerateItemPool(int totalTiles)
    {
        itemPool.Clear();

        // Đảm bảo totalTiles là bội số 3
        int adjustedTotal = Mathf.CeilToInt(totalTiles / 3f) * 3;

        // Số lượng mỗi loại item (chia đều, mỗi loại tối thiểu 3)
        int typesCount = availableItems.Length;
        int setsPerType = adjustedTotal / (typesCount * 3);
        if (setsPerType < 1) setsPerType = 1;

        foreach (ItemData item in availableItems)
        {
            for (int i = 0; i < setsPerType * 3; i++)
                itemPool.Add(item);
        }

        // Nếu pool vẫn thiếu so với adjustedTotal, thêm bộ 3 ngẫu nhiên
        while (itemPool.Count < adjustedTotal)
        {
            ItemData randomItem = availableItems[Random.Range(0, availableItems.Length)];
            itemPool.Add(randomItem);
            itemPool.Add(randomItem);
            itemPool.Add(randomItem);
        }

        // Shuffle pool
        for (int i = itemPool.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (itemPool[i], itemPool[j]) = (itemPool[j], itemPool[i]);
        }
    }

    void CreateTestLevel()
    {
        foreach (Transform parent in layerParents)
        {
            foreach (Transform child in parent)
                Destroy(child.gameObject);
        }

        int totalTiles = 3 * 3 + 2 * 2 + 1 * 1;
        GenerateItemPool(totalTiles);

        List<Tile> layer0Tiles = CreateLayer(0, 3, 3, layerOffsets[0]);
        List<Tile> layer1Tiles = CreateLayer(1, 2, 2, layerOffsets[1]);
        List<Tile> layer2Tiles = CreateLayer(2, 1, 1, layerOffsets[2]);

        SetBlockingForLayer(layer0Tiles, layer1Tiles, 1);
        SetBlockingForLayer(layer1Tiles, layer2Tiles, 2);

        foreach (Tile t in layer2Tiles)
            t.UnlockTile();
    }

    List<Tile> CreateLayer(int layerIndex, int width, int height, Vector3 offset)
    {
        List<Tile> tiles = new List<Tile>();
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = new Vector3(x * tileSize.x, y * tileSize.y, 0) + offset;
                GameObject tileObj = Instantiate(tilePrefab, pos, Quaternion.identity, layerParents[layerIndex]);
                tileObj.GetComponent<BoxCollider2D>().size = tileSize * 0.22f;
                Tile tile = tileObj.GetComponent<Tile>();

                ItemData item = itemPool[0];
                itemPool.RemoveAt(0);

                int sortingOrder = layerIndex * 10;
                tile.Setup(item, sortingOrder);
                tile.layerIndex = layerIndex;

                tiles.Add(tile);
            }
        }
        return tiles;
    }

    void SetBlockingForLayer(List<Tile> upperTiles, List<Tile> lowerTiles, int upperLayer)
    {
        foreach (Tile upper in upperTiles)
        {
            List<Tile> blockers = new List<Tile>();
            Vector3 upperPos = upper.transform.position;
            foreach (Tile lower in lowerTiles)
            {
                Vector3 lowerPos = lower.transform.position;
                if (Mathf.Abs(upperPos.x - lowerPos.x) < tileSize.x * 0.55f &&
                    Mathf.Abs(upperPos.y - lowerPos.y) < tileSize.y * 0.55f)
                {
                    blockers.Add(lower);
                }
            }
            upper.SetBlockingTiles(blockers);
        }
    }

    public int GetRemainingTileCount()
    {
        int count = 0;
        foreach (Transform parent in layerParents)
            count += parent.childCount;
        return count;
    }
}
