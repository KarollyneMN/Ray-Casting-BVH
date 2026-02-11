using UnityEngine;
using System.Diagnostics; 
using System.Collections.Generic;

public class Shooter : MonoBehaviour
{
    [Header("Configurações de Tiro")]
    public float maxDistance = 1000f;
    public LayerMask enemyLayer; 

    void Update()
    {
        // Dispara quando clica com mouse
        if (Input.GetMouseButtonDown(0))
        {
            ExecuteShot();
        }
    }

    void ExecuteShot()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Stopwatch sw = new Stopwatch();

        // TESTE SEM BVH
        sw.Start();
        bool hitSimple = Physics.Raycast(ray, out RaycastHit hitInfoSimple, maxDistance, enemyLayer);
        sw.Stop();
        long ticksSimple = sw.ElapsedTicks;

        // TESTE COM BVH 
        sw.Restart();
        bool hitBVH = false;
        RaycastHit hitInfoBVH = new RaycastHit();

        // Acha os inimigos que tem BVH
        EnemyBVH[] allEnemies = Object.FindObjectsByType<EnemyBVH>(FindObjectsSortMode.None);

        float closestDistance = float.MaxValue;

        foreach (var enemy in allEnemies)
        {
            // Metodo RaycastBVH testa o Bound global e se atingir, testa as meshes internas
            if (enemy.RaycastBVH(ray, out RaycastHit tempHit))
            {
                if (tempHit.distance < closestDistance)
                {
                    closestDistance = tempHit.distance;
                    hitInfoBVH = tempHit;
                    hitBVH = true;
                }
            }
        }
        sw.Stop();
        long ticksBVH = sw.ElapsedTicks;

        // Log de Performance 
        UnityEngine.Debug.Log($"<color=cyan><b>[RELATÓRIO DE TIRO]</b></color>");
        UnityEngine.Debug.Log($"Tempo SEM BVH: {ticksSimple} ticks");
        UnityEngine.Debug.Log($"Tempo COM BVH: {ticksBVH} ticks");
        UnityEngine.Debug.Log($"Eficiência: {CalculateEfficiency(ticksSimple, ticksBVH)}");

        // Feedback Visual
        if (hitBVH)
        {
            UnityEngine.Debug.DrawLine(ray.origin, hitInfoBVH.point, Color.red, 2f);
            UnityEngine.Debug.Log($"<color=green>Acertou: {hitInfoBVH.collider.gameObject.name}</color>");
        }
        else
        {
            UnityEngine.Debug.DrawLine(ray.origin, ray.origin + ray.direction * 50, Color.white, 1f);
        }
    }

    string CalculateEfficiency(long simple, long bvh)
    {
        if (bvh == 0) return "N/A";
        float diff = ((float)simple - bvh) / simple * 100;
        return diff > 0 ? $"{diff:F2}% mais rápido" : $"{Mathf.Abs(diff):F2}% mais lento";
    }
}