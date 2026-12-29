using UnityEngine;

namespace SimpleTransistors
{
    public static class TransistorLed
    {
        public static void Apply(Vector3i pos, bool powered, bool on, Color onColor, Color offColor)
        {
            World world = GameManager.Instance != null ? GameManager.Instance.World : null;
            if (world == null || world.ChunkCache == null) return;

            BlockEntityData be = world.ChunkCache.GetBlockEntity(pos);
            if (be == null || be.transform == null || be.transform.gameObject == null) return;

            Renderer[] renderers = be.transform.gameObject.GetComponentsInChildren<Renderer>();
            if (renderers == null) return;

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].material != renderers[i].sharedMaterial)
                {
                    renderers[i].material = new Material(renderers[i].sharedMaterial);
                }
                renderers[i].material.SetColor("_EmissionColor",
                    powered ? (on ? onColor : offColor) : Color.black);
                renderers[i].sharedMaterial = renderers[i].material;
                renderers[i].material.EnableKeyword("_EMISSION");
            }
        }
    }
}