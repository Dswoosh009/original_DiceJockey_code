using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using UnityEngine.SceneManagement;
public class AnimateWheel : MonoBehaviour
{
    [SerializeField]
    private AudioSource _spinAudioSrc;
    public bool IsAnimateComplete = false;
    [SerializeField]
    private Color _bigNumberColor;
    [SerializeField]
    private TextMeshProUGUI _bigNumberTmp;
    [SerializeField]
    private Transform _wheelTrans;
    [SerializeField]
    private List<Angles> _angles = new List<Angles>(new Angles[11]);
    //[SerializeField]
    //private List<float> _anglesList = new List<float>(new float[11]);

    [SerializeField]
    private Rigidbody2D _rigidbody2D;
    [SerializeField]
    private float _animSpeed;
    [SerializeField]
    private float _speedEndVal = 10f;
    public Text honumber;
    private void Awake()
    {
    }

    private void Start()
    {
        for (int i = 0; i < 11; i++)
        {
            float angle = (360 / 11) * i;
            _angles[i].Angle = angle;
        }

        // StartCoroutine(IE_SpinWheel(3f));
    }
    public void play_anim()
    {
        int spawnpicker = Random.Range(0, 10);
        honumber.text = "".ToString();
        WheelSpin(spawnpicker, honumber);
    }
    private IEnumerator IE_SpinWheel(float duration)
    {
        float timeElapsed = 0.0f;
        while(timeElapsed < duration)
        {
            timeElapsed += Time.deltaTime;
            _animSpeed = Mathf.Lerp(_animSpeed, _speedEndVal, timeElapsed * 100f);
            _wheelTrans.Rotate(new Vector3(0, 0, -1f) * timeElapsed * _animSpeed);
            yield return null;
        }
    }

    public void WheelSpin(int position, Text msgText)
    {
        if (SceneManager.GetActiveScene().name == "Main Menu Scene")
        {
            for (int i = 0; i < 11; i++)
            {
                float angle = (360 / 11) * i;
                _angles[i].Angle = angle;
                Transform numberToPop = _angles[position].NumberElement;

                numberToPop.DOScale(numberToPop.localScale, 0.5f).SetEase(Ease.OutElastic);
            }
            _spinAudioSrc.Play();
            msgText.text = "";
            Tween myTween = _wheelTrans.DORotate(new Vector3(0, 0, 360f), .5f, RotateMode.FastBeyond360).SetLoops(3, LoopType.Incremental).SetEase(Ease.Linear);
            myTween.OnComplete(() =>
            {
                _wheelTrans.DORotate(new Vector3(0, 0, _angles[position].Angle), 1f).OnComplete(() =>
                {
                    _spinAudioSrc.Stop();

                    Transform numberToPop = _angles[position].NumberElement;

                    numberToPop.DOScale(numberToPop.localScale * 1.5f, 0.5f).SetEase(Ease.OutElastic);

                    _bigNumberTmp.text = (position + 2).ToString();
                    _bigNumberTmp.DOColor(_bigNumberColor, 0.5f);
                    _bigNumberTmp.DOFade(1f, 0.5f).OnComplete(() =>
                    {
                        _bigNumberTmp.DOFade(0f, 1f);
                        _bigNumberTmp.transform.DOScale(80f, 1.5f);
                    });
                    _bigNumberTmp.transform.DOScale(_bigNumberTmp.transform.localScale * 20f, 0.5f);
                   // print("positionnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnn   " + _wheelTrans.GetChild(0).GetChild(position).GetChild(0).transform.GetComponent<TMP_Text>().text.ToString());
                    msgText.text = "Your Reward is " + _wheelTrans.GetChild(0).GetChild(position).GetChild(0).transform.GetComponent<TMP_Text>().text.ToString();
                    //msgText.text = "Your Reward is " + (position + 2);

                    PlayerPrefs.SetInt("wheel_pos", (position + 2));
                    PlayerPrefs.SetString("wheel_rotate", "yes");
                   
                }).SetRelative();

            });
         
        }
        else
        {
            _spinAudioSrc.Play();
            msgText.text = "";
            Tween myTween = _wheelTrans.DORotate(new Vector3(0, 0, 360f), .5f, RotateMode.FastBeyond360).SetLoops(3, LoopType.Incremental).SetEase(Ease.Linear);
            myTween.OnComplete(() =>
            {
                _wheelTrans.DORotate(new Vector3(0, 0, _angles[position].Angle), 1f).OnComplete(() =>
                {
                    _spinAudioSrc.Stop();

                    Transform numberToPop = _angles[position].NumberElement;

                    numberToPop.DOScale(numberToPop.localScale * 1.5f, 0.5f).SetEase(Ease.OutElastic);

                    _bigNumberTmp.text = (position + 2).ToString();
                    _bigNumberTmp.DOColor(_bigNumberColor, 0.5f);
                    _bigNumberTmp.DOFade(1f, 0.5f).OnComplete(() =>
                    {
                        _bigNumberTmp.DOFade(0f, 1f);
                        _bigNumberTmp.transform.DOScale(80f, 1.5f);
                    });
                    _bigNumberTmp.transform.DOScale(_bigNumberTmp.transform.localScale * 20f, 0.5f);

                    msgText.text = "Your Horse Number is " + (position + 2);
                }).SetRelative();

            });
        }
        
    }

    private void SelectedAngle()
    {
        float angle = Mathf.RoundToInt(Random.Range(1, 361));
    }


    [System.Serializable]
    public class Angles
    {
        public float Angle;
        public Transform NumberElement;
    }
}
