using System.Collections.Generic;
using UnityEngine;

public class BVHNode
{
    public Bounds bounds;
    public List<BVHNode> children = new List<BVHNode>();
    public GameObject partReference;
    public MeshCollider meshCollider;
   
    // Construtor pro no da BVH
    public BVHNode(GameObject obj)
    {
        partReference = obj;
        meshCollider = obj.GetComponent<MeshCollider>();

        // Inicializa os bounds
        if (meshCollider != null)
        {
            bounds = meshCollider.bounds;
        }
        else
        {
            bounds = new Bounds(obj.transform.position, Vector3.zero);
        }
    }

    // Calcula o volume total desse no, encapsulando todos os volumes dos seus filhos
    public void RefineBounds()
    {
        // Se no tem filhos, ele vai esticar a "caixa" p cobrir todos eles
        if (children != null && children.Count > 0)
        {
            foreach (var child in children)
            {
                // Primeiro pede pro filho se refinar (recursao)
                child.RefineBounds();

                // Expande o bound atual para incluir o bound do filho
                if (bounds.size == Vector3.zero)
                    bounds = child.bounds;
                else
                    bounds.Encapsulate(child.bounds);
            }
        }
    }
}