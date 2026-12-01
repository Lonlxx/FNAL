using UnityEngine;

public class GlitchAnimation_World : MonoBehaviour {
    public SpriteRenderer glitchImage;
    public Sprite[] frames;
    public float frameRate = 0.05f;
    public AudioSource sfx;

    private int currentFrame = 0;
    private float timer = 0f;
    public bool isPlaying = false;

    private bool soundPlayed = false;

    void Awake() {
        if(glitchImage == null)
            glitchImage = GetComponent<SpriteRenderer>();

        gameObject.SetActive(false);
    }

    void Update() {
        if(!isPlaying || frames.Length == 0)
            return;

        if(!soundPlayed) {
            if(sfx != null)
                sfx.Play();

            soundPlayed = true;
        }

        timer += Time.deltaTime;

        if(timer >= frameRate) {
            timer = 0f;
            currentFrame++;

            if(currentFrame >= frames.Length) {
                isPlaying = false;
                soundPlayed = false;
                gameObject.SetActive(false);
                return;
            }

            glitchImage.sprite = frames[currentFrame];
        }
    }

    public void StartGlitch() {
        if(frames.Length == 0)
            return;

        gameObject.SetActive(true);
        isPlaying = true;
        timer = 0f;
        currentFrame = 0;
        soundPlayed = false;

        glitchImage.sprite = frames[currentFrame];
    }
}