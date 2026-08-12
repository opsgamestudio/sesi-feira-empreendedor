using System.Collections.Generic;
using UnityEngine;

namespace CargaMental {
    public enum SFXType {
        Button,
        Spawn,
        Drop,
        End
    }

    public class AudioManager : MonoBehaviour {

        [SerializeField] private AudioSource _audioSource;
        [SerializeField] List<AudioClip> _buttonClickSfx;
        [SerializeField] List<AudioClip> _tileSpawnSfx;
        [SerializeField] List<AudioClip> _tileDropSfx;
        [SerializeField] List<AudioClip> _endGameSfx;

        public static AudioManager Instance;

        void Start() {
            if ( Instance == null )
                Instance = this;
            else
                Destroy(gameObject);
        }

        public void PlayButtonClick() {
            PlaySfx(SFXType.Button);
        }

        public void PlaySfx(SFXType type) {

            AudioClip clip;
            switch ( type ) {
                case SFXType.Button:
                    clip = _buttonClickSfx[Random.Range(0, _buttonClickSfx.Count)];
                    break;
                case SFXType.Spawn:
                    clip = _tileSpawnSfx[Random.Range(0, _tileSpawnSfx.Count)];
                    break;
                case SFXType.Drop:
                    clip = _tileDropSfx[Random.Range(0, _tileDropSfx.Count)];
                    break;
                case SFXType.End:
                    clip = _endGameSfx[Random.Range(0, _endGameSfx.Count)];
                    break;
                default:
                    clip = _buttonClickSfx[Random.Range(0, _buttonClickSfx.Count)];
                    break;
            }

            _audioSource.PlayOneShot(clip);

        }
    }
}
