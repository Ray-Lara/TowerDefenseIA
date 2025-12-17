using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Transform target; // O Alvo que ela persegue
    public float speed = 10f; // Velocidade do tiro
    public int damage = 1;    // Dano

    // Função para a Torre "passar" o alvo para a bala
    public void Seek(Transform _target)
    {
        target = _target;
    }

    void Update()
    {
        // Se o alvo morreu ou sumiu antes da bala chegar, a bala se destrói
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        // Direção do tiro
        Vector3 dir = target.position - transform.position;
        float distanceThisFrame = speed * Time.deltaTime;

        // Se a distância for menor que o passo deste frame, acertou!
        if (dir.magnitude <= distanceThisFrame)
        {
            HitTarget();
            return;
        }

        // Move a bala
        transform.Translate(dir.normalized * distanceThisFrame, Space.World);
    }

    void HitTarget()
    {
        // 1. Tenta achar o script de vida no alvo
        EnemyHealth enemyHealth = target.GetComponent<EnemyHealth>();

        // 2. Se o inimigo tiver vida, causa dano
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage); // Aplica o dano (ex: 1)
        }
        else
        {
            // Se o inimigo não tiver script de vida (ex: bug), destrói direto
            Destroy(target.gameObject);
        }

        // 3. Destrói a bala (ela explode no impacto)
        Destroy(gameObject);
    }
}