using UnityEngine;

public class CharacterSoundController : MonoBehaviour
{
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private AudioClip jumpSound;
    [SerializeField]
    private AudioClip attackSound;
    [SerializeField]
    private AudioClip damageSound;
    [SerializeField]
    private AudioClip deathSound;
    [SerializeField]
    private AudioClip moveSound;
    [SerializeField]
    private AudioClip arrowHitSound;
    [SerializeField]
    private AudioClip fireArrowSound;
    public void PlayJumpSound()
    {
        if (audioSource != null && jumpSound != null)
        {
            audioSource.PlayOneShot(jumpSound);
        }
    }
    public void PlayAttackSound()
    {
        if (audioSource != null && attackSound != null)
        {
            audioSource.PlayOneShot(attackSound);
        }
    }
    public void PlayDamageSound()
    {
        if (audioSource != null && damageSound != null)
        {
            audioSource.PlayOneShot(damageSound);
        }
    }
    public void PlayDeathSound()
    {
        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }
    }
    public void PlayMoveSound()
    {
        if (audioSource != null && moveSound != null)
        {
            audioSource.PlayOneShot(moveSound);
        }
    }
    public void PlayArrowHitSound()
    {
        if (audioSource != null && arrowHitSound != null)
        {
            audioSource.PlayOneShot(arrowHitSound);
        }
    }
    public void PlayFireArrowSound()
    {
        if (audioSource != null && fireArrowSound != null)
        {
            audioSource.PlayOneShot(fireArrowSound);
        }
    }
}

