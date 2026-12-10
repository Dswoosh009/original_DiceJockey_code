using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DiceAnimator : MonoBehaviour
{
    public static DiceAnimator Instance = null;
    [SerializeField]
    private Transform _dice_1;
    [SerializeField]
    private Transform _dice_2;

    [SerializeField]
    private Vector3[] _rotationDest = new Vector3[6];
    [SerializeField]
    private Vector3 _movementDest;
    [SerializeField]
    private Vector3 _scaleDest;
    [SerializeField]
    private ParticleSystem _smokeParticle;
    [SerializeField]
    private ParticleSystem _fireParticle;

    public int Dice_1_Roll;
    public int Dice_2_Roll;
    public int ShowDiceDuration;

    private Quaternion _startingRot;
    private Vector3 _startingPos;
    private Vector3 _startingScale;

    public bool IsAnimate = false;
    Vector3[] angleDiffs = new Vector3[6];
    private Vector3[] _angleDiff = new Vector3[6];
    private void Awake()
    {
        Instance = this;
        _startingPos = _dice_1.transform.localPosition;
        _startingRot = _dice_1.transform.localRotation;
        _startingScale = _dice_1.transform.localScale;
    }

    private void Start()
    {
         _angleDiff[0] = new Vector3(4.34f, 49.47f, 2.72f);
        _rotationDest[0] = new Vector3(48.4694672f, 251.83371f, 251.216339f);
        _rotationDest[1] = new Vector3(321.924866f, 285.042938f, 249.929489f);
        _rotationDest[2] = new Vector3(322.33725f, 285.37442f, 161.338394f);
        _rotationDest[3] = new Vector3(38.3812561f, 105.684113f, 18.8523865f);
        _rotationDest[4] = new Vector3(36.9166527f, 105.059387f, 110.098099f);
        _rotationDest[5] = new Vector3(314.076965f, 75.5009689f, 113.262657f);



 

    }

    private void Update()
    {
        //if (_dice_1_anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 1 && Dice_1_Roll > 0)
        //{
        //    if (IsAnimate)
        //    {
        //        AnimateDices();
        //        IsAnimate = false;
        //    }
        //}

    }

    public void ResetAnim()
    {
        _dice_1.transform.localRotation = _startingRot;
        _dice_1.transform.localPosition = _startingPos;
        _dice_1.transform.localScale = _startingScale;
        _dice_2.transform.localRotation = _startingRot;
        _dice_2.transform.localPosition = _startingPos;
        _dice_2.transform.localScale = _startingScale;
        //_dice_1_anim.enabled = true;
    }

    public void AnimateDices()
    {
        // Vector3(48.4694672,251.83371,251.216339)   roll 1
        // Vector3(321.924866,285.042938,249.929489)  roll 2
        // Vector3(322.33725,285.37442,161.338394)    roll 3
        // Vector3(38.3812561,105.684113,18.8523865)  roll 4
        // Vector3(36.9166527,105.059387,110.098099)  roll 5
        // Vector3(314.076965,75.5009689,113.262657)  roll 6



        Vector3 dice_2_rotOffset = new Vector3(15.1f, 13.5f, -10.95f);
        //_dice_1_anim.enabled = false;
        print("Animate");
        _smokeParticle.Emit(50);
        _fireParticle.Emit(15);
        _dice_1.transform.DOMove(Camera.main.transform.position - new Vector3(0.57f, 0.01f, -0.41f), 1f);
        _dice_2.transform.DOMove((Camera.main.transform.position - new Vector3(0.50f, 0.03f, -0.49f)), 1f);
        _dice_1.transform.DORotate(_rotationDest[Dice_1_Roll - 1], 1f);
        _dice_2.transform.DORotate(Camera.main.transform.eulerAngles - _angleDiff[0], 1f);
        _dice_1.transform.DOScale(_scaleDest, 1f).OnComplete(()=> 
        {   
            Debug.Log("Dice 1 " + (Camera.main.transform.position - _dice_1.transform.position));
            Debug.Log("Dice 2 " + (Camera.main.transform.position - _dice_2.transform.position));
            Debug.Log("Dice 2 r " + (Camera.main.transform.eulerAngles - _dice_2.transform.eulerAngles));
            Invoke("ResetAnim", 2f);
        });

        _dice_2.transform.DOScale(_scaleDest, 1f);
    }
}
