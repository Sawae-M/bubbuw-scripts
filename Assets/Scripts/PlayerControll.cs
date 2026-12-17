using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerControll : MonoBehaviour
{
    [Header("移動設定")]
    public float moveSpeed = 5f;
    public float turnSpeed = 10f;

    public GameObject uiImage;
    [SerializeField] private float waitTime = 2.0f;

    private Rigidbody rb;
    private float moveInput;
    private float turnInput;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = Input.GetAxis("Vertical");
        turnInput = Input.GetAxis("Horizontal");
    }
    private void FixedUpdate()
    {
        ApplyMovement();

        transform.Rotate(Vector3.up * turnInput * turnSpeed * Time.fixedDeltaTime);
    }
    void ApplyMovement()
    {
        Vector3 movement = transform.forward * moveInput *moveSpeed;
        rb.linearVelocity = new Vector3(movement.x, rb.linearVelocity.y, movement.z);
        // y方向は重力などを保持するため、現在の速度をそのまま使う
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            uiImage.SetActive(true);
            SceneManager.LoadScene("BadEndScene");
        }
    }
    private void OnTrrigerEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            SceneManager.LoadScene("BadEndScene");
        }
    }
}
