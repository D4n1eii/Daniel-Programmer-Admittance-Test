using NerdMonkeysPrototype.Generated;
using NerdMonkeysPrototype.Sound;
using NerdMonkeysPrototype.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace NerdMonkeysPrototype.Scenes
{
    [RequireComponent(typeof(FadeUtility))]
    public abstract class SceneController : MonoBehaviour
    {
        #region Protected Fields
        protected SoundController _soundController;


        #endregion

        #region Private Fields
        protected FadeUtility _fadeUtility;

        #endregion

        #region Messages
        public virtual void Start()
        {
            _soundController = SoundController.FindSoundController();
            if (!_soundController)
            {
                Debug.Log("Sound Controller not found.");
            }
            _fadeUtility = GetComponent<FadeUtility>();
            if (!_fadeUtility)
            {
                Debug.Log("Fade Utility not found.");
            }
            _fadeUtility.FadeIn();
        }
        #endregion

        #region Messages    



    
        public virtual void LoadScene(string name)
        { 
            SceneManager.LoadSceneAsync(name);
        }
        #endregion


    }
}