using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SoundManager1 : MonoBehaviour
{
    public static SoundManager1 instance;
    public AudioSource audioSource;
    public AudioClip[] song;
    public int Playsong;

   public Slider volumeSlider;
    // Start is called before the first frame update
   
    private void Awake()
    {
        volumeSlider.value = 1;
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }


        Playsong = PlayerPrefs.GetInt("PlayedSong");
         //audioSource = GameObject.Find("AudioSource").GetComponent<AudioSource>() ;
         DontDestroyOnLoad(this.gameObject);

    }
    void Start()
    {

 //       if (Playsong == 0)
 //       {
 //           audioSource.clip = song[0];
 //           audioSource.Play();
 //       }
 //       else if (Playsong == 1)
 //       {
 //           audioSource.clip = song[1];
 //           audioSource.Play();
 //       }
 //       else if (Playsong == 2)
 //       {
 //           audioSource.clip = song[2];
 //           audioSource.Play();
 //       }
 //       else if (Playsong == 3)
 //       {
 //           audioSource.clip = song[3];
 //           audioSource.Play();

 //       }
 //       else if (Playsong == 4)
 //       {
 //           audioSource.clip = song[4];
 //           audioSource.Play();
 //       }
 //       else if (Playsong == 5)
 //       {
 //           audioSource.clip = song[5];
 //           audioSource.Play();
 //       }
 //       else if (Playsong == 6)
 //       {
 //           audioSource.clip = song[6];
 //           audioSource.Play();
 //       }
 //       else if (Playsong == 7)
 //       {
 //           audioSource.clip = song[7];
 //           audioSource.Play();
 //       }
	//else if (Playsong == 8)
 //       {
 //           audioSource.clip = song[8];
 //           audioSource.Play();
 //       }
	//else if (Playsong == 9)
 //       {
 //           audioSource.clip = song[9];
 //           audioSource.Play();
 //       }
	//else if (Playsong == 10)
 //       {
 //           audioSource.clip = song[10];
 //           audioSource.Play();
 //       }
	//else if (Playsong == 11)
 //       {
 //           audioSource.clip = song[11];
 //           audioSource.Play();
 //       }
	//else if (Playsong == 12)
 //       {
 //           audioSource.clip = song[12];
 //           audioSource.Play();
 //       }
	//else if (Playsong == 13)
 //       {
 //           audioSource.clip = song[13];
 //           audioSource.Play();
 //       }
	//else if (Playsong == 14)
 //       {
 //           audioSource.clip = song[14];
 //           audioSource.Play();
 //       }
	//else if (Playsong == 15)
 //       {
 //           audioSource.clip = song[15];
 //           audioSource.Play();
 //       }
	//else if (Playsong == 16)
 //       {
 //           audioSource.clip = song[16];
 //           audioSource.Play();
 //       }
	//else if (Playsong == 17)
 //       {
 //           audioSource.clip = song[17];
 //           audioSource.Play();
 //       }
	//else if (Playsong == 18)
 //       {
 //           audioSource.clip = song[18];
 //           audioSource.Play();
 //       }
	//else if (Playsong == 19)
 //       {
 //           audioSource.clip = song[19];
 //           audioSource.Play();
 //       }
	//else if (Playsong == 20)
 //       {
 //           audioSource.clip = song[20];
 //           audioSource.Play();
 //       }
	//else if (Playsong == 21)
 //       {
 //           audioSource.clip = song[21];
 //           audioSource.Play();
 //       }
    }



    // Update is called once per frame
    void Update()
    {
        if (AudioManager.Instance==null|| volumeSlider==null) return;
       this.gameObject.GetComponent<AudioSource>().volume = volumeSlider.value;
        //Debug.Log(PlayerPrefs.GetInt("PlayedSong"));
        if (!audioSource.isPlaying)
        {
            if (Playsong == 0)
            {
                audioSource.clip = song[1];
                audioSource.Play();
                Playsong = 1;
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
            else if (Playsong == 1)
            {
                Playsong = 2;
                audioSource.clip = song[2];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
            else if (Playsong == 2)
            {
                Playsong = 3;
                audioSource.clip = song[3];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
            else if (Playsong == 3)
            {
                Playsong = 4;
                audioSource.clip = song[4];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
            else if (Playsong == 4)
            {
                Playsong = 5;
                audioSource.clip = song[5];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	    else if (Playsong == 5)
            {
                Playsong = 6;
                audioSource.clip = song[6];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
            else if (Playsong == 6)
            {
                Playsong = 7;
                audioSource.clip = song[7];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	    else if (Playsong == 7)
            {
                Playsong = 8;
                audioSource.clip = song[8];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	    else if (Playsong == 8)
            {
                Playsong = 9;
                audioSource.clip = song[9];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	    else if (Playsong == 9)
            {
                Playsong = 10;
                audioSource.clip = song[10];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	    else if (Playsong == 10)
            {
                Playsong = 11;
                audioSource.clip = song[11];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	    else if (Playsong == 11)
            {
                Playsong = 12;
                audioSource.clip = song[12];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	    else if (Playsong == 12)
            {
                Playsong = 13;
                audioSource.clip = song[13];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	    else if (Playsong == 13)
            {
                Playsong = 14;
                audioSource.clip = song[14];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	     else if (Playsong == 14)
            {
                Playsong = 15;
                audioSource.clip = song[15];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	     else if (Playsong == 15)
            {
                Playsong = 16;
                audioSource.clip = song[16];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	     else if (Playsong == 16)
            {
                Playsong = 17;
                audioSource.clip = song[17];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	     else if (Playsong == 17)
            {
                Playsong = 18;
                audioSource.clip = song[18];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	     else if (Playsong == 18)
            {
                Playsong = 19;
                audioSource.clip = song[19];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	    else if (Playsong == 19)
            {
                Playsong = 20;
                audioSource.clip = song[20];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	    else if (Playsong == 20)
            {
                Playsong = 21;
                audioSource.clip = song[21];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }
	    else if (Playsong == 21)
            {
                Playsong = 0;
                audioSource.clip = song[0];
                audioSource.Play();
                PlayerPrefs.SetInt("PlayedSong", Playsong);
            }

        }

    }

    public void ChangeMusic()
    {
        if (Playsong == 0)
        {
            audioSource.clip = song[1];
            audioSource.Play();
            Playsong = 1;
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
        else if (Playsong == 1)
        {
            Playsong = 2;
            audioSource.clip = song[2];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
        else if (Playsong == 2)
        {
            Playsong = 3;
            audioSource.clip = song[3];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
        else if (Playsong == 3)
        {
            Playsong = 4;
            audioSource.clip = song[4];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
        else if (Playsong == 4)
        {
            Playsong = 5;
            audioSource.clip = song[5];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 5)
        {
            Playsong = 6;
            audioSource.clip = song[6];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 6)
        {
            Playsong = 7;
            audioSource.clip = song[7];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 7)
        {
            Playsong = 8;
            audioSource.clip = song[8];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 8)
        {
            Playsong = 9;
            audioSource.clip = song[9];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 9)
        {
            Playsong = 10;
            audioSource.clip = song[10];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 10)
        {
            Playsong = 11;
            audioSource.clip = song[11];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 11)
        {
            Playsong = 12;
            audioSource.clip = song[12];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 12)
        {
            Playsong = 13;
            audioSource.clip = song[13];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 13)
        {
            Playsong = 14;
            audioSource.clip = song[14];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 14)
        {
            Playsong = 15;
            audioSource.clip = song[15];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 15)
        {
            Playsong = 16;
            audioSource.clip = song[16];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 16)
        {
            Playsong = 17;
            audioSource.clip = song[17];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 17)
        {
            Playsong = 18;
            audioSource.clip = song[18];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 18)
        {
            Playsong = 19;
            audioSource.clip = song[19];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 19)
        {
            Playsong = 20;
            audioSource.clip = song[20];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 20)
        {
            Playsong = 21;
            audioSource.clip = song[21];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	else if (Playsong == 21)
        {
            Playsong = 0;
            audioSource.clip = song[0];
            audioSource.Play();
            PlayerPrefs.SetInt("PlayedSong", Playsong);
        }
	
    }


}
