using System.Net.Sockets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class PhotoAnalysis : MonoBehaviour
{
    // Get References
    public XRSocketInteractor pictureSocket;
    public Picture selectedPicture;

    // Location References
    public Vector3 pictureAnalysisPos;
    public Vector3 pictureStartPos;

    // Timers
    public int animationTime = 2;

    // Analysis Points
    public bool isAnalysing = false;
    public bool completesAQuest;
    private float elapsedTime;

    // JerryAI + UI References
    public JerryAI jerry;
    public Image quest1;
    public Image quest2;
    public Image quest3;
    public TextMeshProUGUI photoBoxText;

    // Audio
    public AudioSource audio;
    public AudioClip enterAnalysis;
    public AudioClip exitAnalysis;
    public AudioClip correct;
    public AudioClip incorrect;
    public AudioClip photoTakeOut;

    // Data Log References
    public QuestLogs questlog;
    public bool firstSubmission = false;

    public GameObject worldBarrier;

    // Check PhotoInBox
    bool photoInBox = false;
    public float photoInBoxTime = 0;
    
    public void AnalysePhoto()
    {
        isAnalysing = true;
        completesAQuest = false;
        elapsedTime = 0;

        IXRSelectInteractable pictureInSocket = pictureSocket.GetOldestInteractableSelected();
        selectedPicture = pictureInSocket.transform.gameObject.GetComponent<Picture>();
        audio.PlayOneShot(enterAnalysis);
    }

    // Update is called once per frame
    void Update()
    {
        CheckPhotoInBox();

        if (isAnalysing)
        {
            //DataLogging
            if (!firstSubmission)
            {
                DataLogging.currentLog.timeToFirstSubmission = Time.realtimeSinceStartup - questlog.quest1StartTime;
                firstSubmission = true;
            }

            // Moves picture smoothly into the machine
            elapsedTime += Time.deltaTime;
            float percentageComplete = elapsedTime / animationTime;
            transform.localPosition = Vector3.Lerp(pictureStartPos, pictureAnalysisPos, percentageComplete);

            // Checks if the animation has been completed
            if (elapsedTime > 2)
            {
                isAnalysing = false;
                elapsedTime = 0;

                // Analyse
                if (selectedPicture.tags.Contains("Rio") & !jerry.quest1Complete)
                {
                    jerry.quest1Complete = true;
                    completesAQuest = true;
                    jerry.Quest1Complete();
                    quest1.sprite = Sprite.Create(selectedPicture.imageReference, new Rect(0.0f, 0.0f, selectedPicture.imageReference.width, selectedPicture.imageReference.height), new Vector2(0.5f, 0.5f), 100.0f);
                    audio.PlayOneShot(correct);
                    DataLogging.currentLog.timeToCompleteQuest1 = Time.realtimeSinceStartup - questlog.quest1StartTime;
                    photoBoxText.text = "Picture Accepted! Thank You";
                    Destroy(worldBarrier);
                }
                else if (selectedPicture.tags.Contains("Bird") & !jerry.quest2Complete & jerry.quest1Complete)
                {
                    jerry.quest2Complete = true;
                    completesAQuest = true;
                    jerry.Quest2Talk();
                    quest2.sprite = Sprite.Create(selectedPicture.imageReference, new Rect(0.0f, 0.0f, selectedPicture.imageReference.width, selectedPicture.imageReference.height), new Vector2(0.5f, 0.5f), 100.0f);
                    audio.PlayOneShot(correct);
                    DataLogging.currentLog.timeToCompleteQuest2 = Time.realtimeSinceStartup - questlog.quest2StartTime;
                    photoBoxText.text = "Picture Accepted! Thank You";
                }
                else if (selectedPicture.tags.Contains("Gecko") & !jerry.quest3Complete & jerry.quest2Complete)
                {
                    jerry.quest3Complete = true;
                    completesAQuest = true;
                    jerry.Quest3Talk();
                    quest3.sprite = Sprite.Create(selectedPicture.imageReference, new Rect(0.0f, 0.0f, selectedPicture.imageReference.width, selectedPicture.imageReference.height), new Vector2(0.5f, 0.5f), 100.0f);
                    audio.PlayOneShot(correct);
                    DataLogging.currentLog.timeToCompleteQuest3 = Time.realtimeSinceStartup - questlog.quest3StartTime;
                    photoBoxText.text = "Picture Accepted! Thank You";
                }
                else
                {
                    if (!jerry.quest1Complete)
                    {
                        photoBoxText.text = "Picture does not contain Rio";
                    }
                    else if (!jerry.quest2Complete)
                    {
                        photoBoxText.text = "Picture does not contain Bird";
                    }
                    else if (!jerry.quest3Complete)
                    {
                        photoBoxText.text = "Picture does not contain Gecko";
                    }
                    else
                    {
                        photoBoxText.text = "Appreciate the enthusiasm but not accepting anymore photos currently.";
                    }

                    audio.PlayOneShot(incorrect);
                    audio.PlayOneShot(exitAnalysis);
                }
            }
        }
        else
        {
            if (transform.localPosition != pictureStartPos)
            {
                // A condition to force start pos if lerp fails...
                if (elapsedTime > 2)
                {
                    elapsedTime = 0;
                    transform.localPosition = pictureStartPos;
                }
                else if (!completesAQuest)
                {
                    photoInBox = true;
                    elapsedTime += Time.deltaTime;
                    float percentageComplete = elapsedTime / animationTime;
                    transform.localPosition = Vector3.Lerp(pictureAnalysisPos, pictureStartPos, percentageComplete);
                }
                else
                {
                    Destroy(selectedPicture.gameObject);
                    transform.localPosition = pictureStartPos;
                }
            }
        }
    }

    void CheckPhotoInBox()
    {
        if (photoInBox)
        {
            IXRSelectInteractable pictureInSocket = pictureSocket.GetOldestInteractableSelected();

            if (pictureInSocket != null)
            {
                if (photoInBoxTime > 7)
                {
                    photoInBoxTime = 0;
                    audio.PlayOneShot(photoTakeOut);
                }
                else
                {
                    photoInBoxTime += Time.deltaTime;
                }

            }
            else
            {
                photoInBoxTime = 0;
                photoInBox = false;
            }
        }
    }
}
