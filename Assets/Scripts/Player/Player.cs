using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Transform shootTransform;
    [SerializeField] private GameObject bulletPrefab;
    
    private CharacterController playerController;
    
    private float moveSpeed = 5;
    private float shootSpeed = 50;
    private float rotationSpeed = 5;

    private void Start()
    {
        playerController = GetComponent<CharacterController>(); 
        
        GameInput.OnShoot += GameInputOnOnShoot;
    }

    private void GameInputOnOnShoot(object sender, EventArgs e)
    {
        Transform spawnedBullet = Instantiate(bulletPrefab, shootTransform.position, Quaternion.identity).transform;
        
        spawnedBullet.GetComponent<Rigidbody>().AddForce(transform.forward * moveSpeed, ForceMode.Impulse);
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    private void Update()
    {
        HandleRotation();
    }

    void HandleRotation()
    {
        Vector3 rawDir = (GameInput.Instance.GetMouseWorldPosition() - transform.position);
        Vector3 lookDir = new Vector3(rawDir.x,0,rawDir.z).normalized;
        Debug.DrawRay(transform.position, lookDir, Color.red);
        
        transform.forward = Vector3.Slerp(transform.forward, lookDir, rotationSpeed * Time.fixedDeltaTime);
    }
    
    void HandleMovement()
    {
        Vector3 moveDir = GameInput.Instance.GetInputVectorNormalized();

        playerController.Move(moveDir * (moveSpeed * Time.fixedDeltaTime));
    }
}
