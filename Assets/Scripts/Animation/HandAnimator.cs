using UnityEngine;

public class HandAnimator : MonoBehaviour
{
    [SerializeField] Animator _animator;

    void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        EventsManager.Instance.gameEvents.OnInputfieldTextChanged += AnimateHand;
    }

    void OnDisable()
    {
        EventsManager.Instance.gameEvents.OnInputfieldTextChanged -= AnimateHand;
    }

    void OnDestroy()
    {
        EventsManager.Instance.gameEvents.OnInputfieldTextChanged -= AnimateHand;
    }

    void AnimateHand(string text)
    {
        if (_animator.GetCurrentAnimatorStateInfo(0).IsName("Typing")) return;
        _animator.SetTrigger("Typing");
    }
}
