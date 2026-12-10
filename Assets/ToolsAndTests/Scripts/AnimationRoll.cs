using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationRoll : MonoBehaviour
{
    public Animator DiceAnimator { get => _dicesAnimator; }   
    public Animator CharAnimator { get => _animator; }

    [SerializeField]
    private Transform _rightHand;
    [SerializeField]
    private Animator _dicesAnimator;
    private Vector3 _dicesRot = new Vector3(41.2476463f, 170.009171f, 0f);
    private Animator _animator;
    private Vector3 _startingPos;

    private void Start()
    {
        _animator = GetComponent<Animator>();
        _startingPos = _dicesAnimator.transform.localPosition;
    }

    public void OnRollAction()
    {
        _dicesAnimator.transform.SetParent(_rightHand);
        _dicesAnimator.transform.localPosition = _startingPos;        
    }

    public void OnDiceRoll()
    {
        _dicesAnimator.transform.SetParent(null);
        _dicesAnimator.gameObject.SetActive(true);
        _dicesAnimator.enabled = true;
        //_dicesAnimator.SetTrigger("RollDices");
        _dicesAnimator.Play("RollDices");
        _dicesAnimator.transform.eulerAngles = _dicesRot;
    }
}
