using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class EventExample : MonoBehaviour {

    public GameObject AudioBeat;
    public Text energy;
    public Text kick;
    public Text snare;
    public Text hithat;

    public GameObject genergy;
    public GameObject gkick;
    public GameObject gsnare;
    public GameObject ghithat;

    public Material matOn;
    public Material matOff;

    public void MyCallbackEventHandler(BeatDetection.EventInfo eventInfo)
    {
        switch(eventInfo.messageInfo)
        {
            case BeatDetection.EventType.Energy:
                StartCoroutine(showText(energy, genergy));
                break;
            case BeatDetection.EventType.HitHat:
                StartCoroutine(showText(hithat, ghithat));
                break;
            case BeatDetection.EventType.Kick:
                StartCoroutine(showText(kick, gkick));
                break;
            case BeatDetection.EventType.Snare:
                StartCoroutine(showText(snare, gsnare));
                break;
        }
    }

    private IEnumerator showText(Text texto, GameObject objeto)
    {
        if (texto != null)
        {
            texto.enabled = true;
        }

        if (objeto != null)
        {
            Renderer renderer = objeto.GetComponent<Renderer>();
            if (renderer != null && matOn != null)
            {
                renderer.material = matOn;
            }
        }

        yield return new WaitForSeconds(0.05f * 3);

        if (texto != null)
        {
            texto.enabled = false;
        }

        if (objeto != null)
        {
            Renderer renderer = objeto.GetComponent<Renderer>();
            if (renderer != null && matOff != null)
            {
                renderer.material = matOff;
            }
        }

        yield break;
    }

    // Use this for initialization
    void Start () {
        //Register the beat callback function
        AudioBeat.GetComponent<BeatDetection>().CallBackFunction = MyCallbackEventHandler;
    }

}
