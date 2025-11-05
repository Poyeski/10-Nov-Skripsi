using UnityEngine;

public class TimelineAnimationTrigger : MonoBehaviour
{
    [Header("🎬 Target Animator")]
    public Animator animator;

    [Header("🎯 Arah Gerakan (pilih di Inspector)")]
    public WalkDirection walkDirection = WalkDirection.Right;

    [Header("⚙️ Nama Parameter Animator")]
    public string paramIsWalking = "isWalking";
    public string paramInputX = "InputX";
    public string paramInputY = "InputY";
    public string paramLastInputX = "LastInputX";
    public string paramLastInputY = "LastInputY";

    // Enum untuk dropdown arah
    public enum WalkDirection
    {
        Up,
        Down,
        Left,
        Right
    }

    // Fungsi dipanggil dari Timeline Signal
    public void PlayWalkAnimation()
    {
        if (animator == null)
        {
            Debug.LogWarning("Animator belum diassign di TimelineAnimationTrigger!");
            return;
        }

        // Sebelum jalan → set IdleDown dulu
        SetIdleDown();

        // Aktifkan animasi jalan
        animator.SetBool(paramIsWalking, true);

        // Tentukan arah berdasarkan pilihan
        Vector2 dir = Vector2.zero;
        switch (walkDirection)
        {
            case WalkDirection.Up: dir = Vector2.up; break;
            case WalkDirection.Down: dir = Vector2.down; break;
            case WalkDirection.Left: dir = Vector2.left; break;
            case WalkDirection.Right: dir = Vector2.right; break;
        }

        animator.SetFloat(paramInputX, dir.x);
        animator.SetFloat(paramInputY, dir.y);

        // Simpan juga arah terakhir
        animator.SetFloat(paramLastInputX, dir.x);
        animator.SetFloat(paramLastInputY, dir.y);

        Debug.Log($"[TimelineAnimationTrigger] PlayWalkAnimation → {walkDirection}");
    }

    // Fungsi untuk menghentikan animasi jalan
    public void StopWalkAnimation()
    {
        if (animator == null)
        {
            Debug.LogWarning("Animator belum diassign di TimelineAnimationTrigger!");
            return;
        }

        animator.SetBool(paramIsWalking, false);

        // Setelah berhenti, kembali ke IdleDown
        SetIdleDown();

        Debug.Log("[TimelineAnimationTrigger] StopWalkAnimation() → IdleDown");
    }

    // Helper untuk menyetel arah IdleDown
    private void SetIdleDown()
    {
        animator.SetFloat(paramLastInputX, 0f);
        animator.SetFloat(paramLastInputY, -1f);
    }
}
