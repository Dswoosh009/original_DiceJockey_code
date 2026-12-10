using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DiceTweener : MonoBehaviour
{
    public static DiceTweener Instance = null;


    public float Duration { get => _durationOfRolling; }
    public float RotateDuration { get => _durationOfEachRotation; }

    [SerializeField]
    private AnimationRoll _dice3DRoll;
    [SerializeField]
    private ParticleSystem[] _diceBounceEffect;
    [SerializeField]
    private AudioSource _diceBounceAudio;
    [SerializeField]
    private AudioSource _diceBounceAudio_end;

    [SerializeField]
    private Transform _dice_1_transform;
    [SerializeField]
    private Transform _dice_2_transform;
    [SerializeField]
    private AnimationCurve _diceBounceCurve;
    [SerializeField]
    private float _durationOfBounce;
    [SerializeField]
    private float _durationOfEachRotation;
    [SerializeField]
    private float _durationOfRolling;

    [SerializeField]
    private Vector3[] _rotationDestinations;
    [SerializeField]
    private Vector3[] _offsetDiceRot;


    private Sequence _diceSequence;
    private Tween _dice_1_positionTween;
    private Tween _dice_2_positionTween;
    private Tween _dice_1_rotationTween;
    private Tween _dice_2_rotationTween;

    private Tween[] _dice_1_rotationTweens;
    private Tween[] _dice_2_rotationTweens;

    private int _numberOfEmission;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }


    public void AnimateDices3D(int dice1, int dice2)
    {
        //_dice3DRoll.CharAnimator.SetTrigger("RollDice");
        _diceSequence = DOTween.Sequence();

        StartCoroutine(IE_DelayedRotation(dice1, dice2));    
    }

    private IEnumerator IE_DelayedRotation(int dice1, int dice2)
    {
        float timeElapsed = 0.0f;
        int prevIndex_1 = 0;
        int prevIndex_2 = 0;
        _dice_1_positionTween = _dice_1_transform.DOLocalMoveY(0.025f, _durationOfBounce).SetEase(_diceBounceCurve).SetLoops(2, LoopType.Yoyo);
        _dice_2_positionTween = _dice_2_transform.DOLocalMoveY(0.025f, _durationOfBounce).SetEase(_diceBounceCurve).SetLoops(2, LoopType.Yoyo);

        _diceSequence.Insert(0, _dice_1_positionTween);
        _diceSequence.Join(_dice_2_positionTween);
        Tween _dice_1_posTween_2 = _dice_1_transform.DOLocalMoveY(0.02f, _durationOfBounce).SetEase(_diceBounceCurve).SetLoops(3, LoopType.Yoyo);
        Tween _dice_2_posTween_2 = _dice_2_transform.DOLocalMoveY(0.02f, _durationOfBounce).SetEase(_diceBounceCurve).SetLoops(3, LoopType.Yoyo);

        _diceSequence.Insert(_durationOfBounce * 2, _dice_1_posTween_2);
        _diceSequence.Join(_dice_2_posTween_2);
        _diceSequence.InsertCallback(_durationOfBounce * 2, PlayEffect);
        Tween _dice_1_posTween_3 = _dice_1_transform.DOLocalMoveY(0.015f, _durationOfBounce).SetEase(_diceBounceCurve).SetLoops(2, LoopType.Yoyo);
        Tween _dice_2_posTween_3 = _dice_2_transform.DOLocalMoveY(0.015f, _durationOfBounce).SetEase(_diceBounceCurve).SetLoops(2, LoopType.Yoyo);

        _diceSequence.Insert(_durationOfBounce * 4, _dice_1_posTween_3);
        _diceSequence.Join(_dice_2_posTween_3);
        _diceSequence.InsertCallback(_durationOfBounce * 4, PlayEffect_2);
        _diceSequence.InsertCallback(_durationOfBounce * 5.5f, _diceBounceAudio_end.Play);

        while (timeElapsed <= _durationOfRolling)
        {

            int index_1 = Random.Range(0, _rotationDestinations.Length);
            index_1 = index_1 == prevIndex_1 ? Random.Range(0, _rotationDestinations.Length) : index_1;
            int index_2 = Random.Range(0, _rotationDestinations.Length);
            index_2 = index_2 == prevIndex_2 ? Random.Range(0, _rotationDestinations.Length) : index_2;
            prevIndex_1 = index_1;
            prevIndex_2 = index_2;
       
            _dice_1_rotationTween = _dice_1_transform.DOLocalRotate(_rotationDestinations[index_1], _durationOfEachRotation).SetEase(Ease.Linear);
            _dice_2_rotationTween = _dice_2_transform.DOLocalRotate(_rotationDestinations[index_2], _durationOfEachRotation).SetEase(Ease.Linear);
            _diceSequence.Join(_dice_1_positionTween);
            _diceSequence.Join(_dice_2_positionTween);
            _diceSequence.Join(_dice_1_rotationTween);
            _diceSequence.Join(_dice_2_rotationTween);
            timeElapsed += Time.deltaTime + _durationOfEachRotation;
            yield return new WaitForSeconds(_durationOfEachRotation);
        }

        _diceSequence.Complete();
        //Vector3 dice_1_dest = new Vector3(0, _rotationDestinations[dice1 - 1].y, _rotationDestinations[dice1 - 1].z);
        //Vector3 dice_2_dest = new Vector3(0, _rotationDestinations[dice2 - 1].y, _rotationDestinations[dice2 - 1].z);
        _dice_1_transform.DOLocalRotate(_rotationDestinations[dice1 - 1], _durationOfEachRotation).SetEase(Ease.Linear).OnComplete(()=>
        { 

        });
        _dice_2_transform.DOLocalRotate(_rotationDestinations[dice2 - 1], _durationOfEachRotation).SetEase(Ease.Linear).OnComplete(() =>
        {

        });
    }

    private void PlayEffect()
    {
        _diceBounceEffect[0].Emit(80);
        _diceBounceEffect[1].Emit(80);
        _diceBounceAudio.Play();
    }

    private void PlayEffect_2()
    {
        _diceBounceEffect[0].Emit(40);
        _diceBounceEffect[1].Emit(40);
        _diceBounceAudio.Play();
    }
}
