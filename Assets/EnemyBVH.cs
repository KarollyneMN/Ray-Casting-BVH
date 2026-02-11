using UnityEngine;
using System.Collections.Generic;

public class EnemyBVH : MonoBehaviour
{
    public BVHNode root;

    [Header("Configuração das Partes")]
    public List<GameObject> bodyParts;

    void Start()
    {
        BuildHierarchy();
    }

    void BuildHierarchy()
    {
        if (bodyParts == null || bodyParts.Count == 0) return;

        // Cria a raiz 
        root = new BVHNode(this.gameObject);

        // Cria os nos
        foreach (var part in bodyParts)
        {
            if (part != null)
            {
                BVHNode node = new BVHNode(part);
                root.children.Add(node);
            }
        }

        // Refina os volumes p raiz envolver os filhos
        root.RefineBounds();
    }

    public bool RaycastBVH(Ray ray, out RaycastHit hit)
    {
        hit = new RaycastHit();

        if (root == null || !root.bounds.IntersectRay(ray))
        {
            return false;
        }

        float closestHit = float.MaxValue;
        bool found = false;

        foreach (var child in root.children)
        {
            if (child.bounds.IntersectRay(ray))
            {
                if (child.meshCollider != null && child.meshCollider.Raycast(ray, out RaycastHit localHit, 1000f))
                {
                    if (localHit.distance < closestHit)
                    {
                        closestHit = localHit.distance;
                        hit = localHit;
                        found = true;
                    }
                }
            }
        }
        return found;
    }

    // Gizmos
    void OnDrawGizmos()
    {
        if (bodyParts == null || bodyParts.Count == 0) return;

        foreach (var part in bodyParts)
        {
            if (part != null)
            {
                // Pega o Renderer se o Collider falhar na visualizaçao
                Renderer r = part.GetComponent<Renderer>();
                Gizmos.color = Color.cyan;

                if (r != null)
                    Gizmos.DrawWireCube(r.bounds.center, r.bounds.size);
                else
                    Gizmos.DrawWireCube(part.transform.position, new Vector3(0.2f, 0.2f, 0.2f));
            }
        }

        // Desenha a Raiz (Verde)
        Gizmos.color = Color.green;
        Renderer mainRenderer = GetComponentInChildren<Renderer>();
        if (mainRenderer != null)
        {
            // Desenha caixa que pega o personagem inteiro
            Gizmos.DrawWireCube(transform.position + Vector3.up, new Vector3(1f, 2f, 1f));
        }
    }
}