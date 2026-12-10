using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class DiceUIAnimator : MonoBehaviour
{
    public static DiceUIAnimator Instance = null;

    public float AnimationDuration { get => _duration; set => _duration = value; }

    [SerializeField]
    private Sprite[] _spriteRenderers;
    [SerializeField]
    private GameObject[] _glowObjs_dice_1;
    [SerializeField]
    private GameObject[] _glowObjs_dice_2;
    [SerializeField]
    private Image _diceImage_1;
    [SerializeField]
    private Image _diceImage_2;

    [SerializeField]
    private float _intervalDuration;
    [SerializeField]
    private float _duration = 3f;
    [SerializeField]
    private float _countOfAnim;
    [SerializeField]
    private Color _glowColor;

    [SerializeField]
    private AnimationRoll _dice3DRoll;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

    }

    private void Start()
    {
       
    }

    public void AnimateUIDices(int dice_1, int dice_2)
    {
        print("animate");
        _dice3DRoll.CharAnimator.SetTrigger("RollDice");
        StartCoroutine(IE_AnimateSprites(_intervalDuration, dice_1, dice_2));         
    }

    private IEnumerator IE_AnimateSprites(float interval, int dice_1, int dice_2)
    {   
        int count = 0;
        float timeElapsed = 0.0f;
        for (int i = 0; i < _glowObjs_dice_1.Length; i++)
        {
            _glowObjs_dice_1[i].SetActive(false);
            _glowObjs_dice_2[i].SetActive(false);
            
        }

        foreach (Transform child in _glowObjs_dice_1[dice_1 - 1].transform)
        {
            child.GetComponent<Image>().color = Color.white;
        }

        foreach (Transform child in _glowObjs_dice_2[dice_2 - 1].transform)
        {
            child.GetComponent<Image>().color = Color.white;
        }


        while (timeElapsed < _duration)
        {         
            int randomSpriteIndex_1 = Random.Range(0, _spriteRenderers.Length);
            int randomSpriteIndex_2 = Random.Range(0, _spriteRenderers.Length);
            _diceImage_1.sprite = _spriteRenderers[randomSpriteIndex_1];
            _diceImage_2.sprite = _spriteRenderers[randomSpriteIndex_2];
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        _diceImage_1.sprite = _spriteRenderers[dice_1 - 1];
        _glowObjs_dice_1[dice_1 - 1].SetActive(true);
        foreach (Transform child in _glowObjs_dice_1[dice_1 - 1].transform)
        {
            child.GetComponent<Image>().DOColor(_glowColor, 1.5f).SetEase(Ease.InFlash)/*.SetLoops((int)_countOfAnim, LoopType.Yoyo)*/.OnComplete
                            (()=>
                            {
                                //child.GetComponent<Image>().color = Color.white;
                            }) ;
        }

        _diceImage_2.sprite = _spriteRenderers[dice_2 - 1];
        _glowObjs_dice_2[dice_2 - 1].SetActive(true);
        foreach (Transform child in _glowObjs_dice_2[dice_2 - 1].transform)
        {
            child.GetComponent<Image>().DOColor(_glowColor, 1.5f).SetEase(Ease.InFlash)/*.SetLoops((int)_countOfAnim, LoopType.Yoyo)*/.OnComplete
                            (() =>
                            {

                                _dice3DRoll.DiceAnimator.SetTrigger("ResetAnim");
                               
                                _dice3DRoll.DiceAnimator.gameObject.SetActive(false);
                                //child.GetComponent<Image>().color = Color.white;
                            });
        }     
    }
}
