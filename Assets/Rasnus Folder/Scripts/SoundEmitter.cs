using UnityEngine;

public static class SoundEmitter
{
    public static void MakeSound(Vector3 position, float radius)
    {
        Collider[] listeners = Physics.OverlapSphere(position, radius);
        foreach (var listener in listeners)
        {
            HearingEnemy enemy = listener.GetComponent<HearingEnemy>();
            if (enemy != null)
            {
                enemy.HeardSound(position);
            }
        }
    }
}
