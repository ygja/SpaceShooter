using UnityEngine;

public class CameraController : MonoBehaviour
{

    [SerializeField] private GameObject FarBackgroundGO;
    [SerializeField] private GameObject MediumBackgroundGO;
    [SerializeField] private GameObject NearBackgroundGO;
    [SerializeField] private float speedScroll;

    private Renderer FarBackgroundR, MediumBackgroundR, NearBackgroundR;
    private float inicamX, difcamX;

    public Vector2 minCamPos, maxCamPos;
    public GameObject follow; 
    public float smoothMovement;

    private Vector2 velocity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      FarBackgroundR = FarBackgroundGO.GetComponent<Renderer>();
      MediumBackgroundR = MediumBackgroundGO.GetComponent<Renderer>();
      NearBackgroundR = NearBackgroundGO.GetComponent<Renderer>();
      inicamX = transform.position.x;


    }

    // Update is called once per frame
    void Update()
    {

        difcamX = inicamX - transform.position.x;
        Vector2 offsetFB = new Vector2(difcamX * speedScroll * -1, 0.0f);
        Vector2 offsetMB = new Vector2(difcamX * (speedScroll * 1.5f) * -1, 0.0f);
        Vector2 offsetNB = new Vector2(difcamX * (speedScroll * 1.5f) * -1, 0.0f);

        FarBackgroundR.material.mainTextureOffset = offsetFB;
        MediumBackgroundR.material.mainTextureOffset = offsetMB;
        NearBackgroundR.material.mainTextureOffset = offsetNB;
        
        float xPos = Mathf.SmoothDamp (transform.position.x, follow.transform.position.x, ref velocity.x,smoothMovement);
        float yPos = Mathf.SmoothDamp (transform.position.y, follow.transform.position.x, ref velocity.y,smoothMovement);

        transform.position = new Vector3 (
            Mathf.Clamp (xPos,minCamPos.x,maxCamPos.x),
            Mathf.Clamp (yPos,minCamPos.y,maxCamPos.y),
            transform.position.z
        );
    }
}
