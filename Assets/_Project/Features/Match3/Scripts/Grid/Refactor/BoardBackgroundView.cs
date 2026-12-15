using UnityEngine;

public sealed class BoardBackgroundView : MonoBehaviour
{
    [SerializeField] private GameObject _bgTilePrefab;
    [SerializeField] private Transform _bgParent;

    public void Build(Board board, BoardLayout layout)
    {
        if (_bgParent != null)
        {
            foreach (Transform child in _bgParent)
                Destroy(child.gameObject);
        }

        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                if (!IsActive(board, x, y)) continue;

                // Adapte "layout.ToWorld" et "layout.Spacing" selon les noms exacts de ta classe BoardLayout
                Vector3 pos = layout.ToWorld(new Coord(x, y));
                pos.z = 1f;

                GameObject bg = Instantiate(_bgTilePrefab, pos, Quaternion.identity, _bgParent);
                bg.transform.localScale = new Vector3(layout.Spacing, layout.Spacing, 1f);

                if (!bg.TryGetComponent(out BackgroundTile tile)) continue;

                tile.UpdateVisual(
                    up: IsActive(board, x, y + 1),
                    down: IsActive(board, x, y - 1),
                    left: IsActive(board, x - 1, y),
                    right: IsActive(board, x + 1, y),
                    tl: IsActive(board, x - 1, y + 1),
                    tr: IsActive(board, x + 1, y + 1),
                    bl: IsActive(board, x - 1, y - 1),
                    br: IsActive(board, x + 1, y - 1)
                );
            }
        }
    }

    private bool IsActive(Board board, int x, int y)
    {
        // Sécurité si board.IsActive ne gère pas les sorties de grille
        if (x < 0 || x >= board.Width || y < 0 || y >= board.Height)
            return false;

        return board.IsActive(new Coord(x, y)); // Ou board.IsActive(x, y) selon ta signature
    }
}