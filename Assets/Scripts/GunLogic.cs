using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GunLogic : MonoBehaviour
{
    public Camera mainCamera;
    public Transform attackPoint;
    public Transform targetPoint;
    [SerializeField] private LayerMask hitMask;
    [SerializeField] private GameObject bulletPrefab;

    [Header("UI")]
    [SerializeField] private InteractionPromptUI reloadUI;
    [SerializeField] private InteractionPromptUI interactionUI;

    public Image[] bulletImages;

    [Header("Shooting")]
    public int damage;
    public int magazineSize;
    public int bulletsPerTap;
    [SerializeField] private float missDistance = 25f;
    public float timeBetweenShots, reloadTime, timeBetweenShooting;
    public bool allowButtonHold;
    int bulletsLeft, bulletsShot;
    bool shooting, readyToShoot, reloading;
    

    [Header("FX")]
    public ParticleSystem[] muzzleFlash;
    public TrailRenderer tracerEffect;

    private void Awake()
    {
        GameData.initPlayerData();

        mainCamera = Camera.main;
        //bulletsLeft = magazineSize;
        readyToShoot = true;

        magazineSize = GameData.magazineSize;
        bulletsLeft = GameData.bulletsLeft;
    }

    private void Update()
    {   
        if(!PauseMenu.isPaused && !EndLevel.LevelComplete)
            GetMyInput();
        
        DisplayAmmo();
    }

    public void setMagazineSize(int size)
    {
        magazineSize = size;
    }

    private void DisplayAmmo()
    {
        GameData.magazineSize = magazineSize;
        GameData.bulletsLeft = bulletsLeft;

        if (bulletsLeft <= 0)
        {
            if (!reloadUI.isDisplayed && !interactionUI.isDisplayed)
            {
                reloadUI.SetUp("Reload");
            }
            else if (reloadUI.isDisplayed && interactionUI.isDisplayed)
            {
                reloadUI.Close();
            }
        }
        else
        {
            if (reloadUI.isDisplayed)
            {
                reloadUI.Close();
            }
        }
       
        for (int i = 0; i < bulletImages.Length; i++)
        {
            if(i < bulletsLeft)
            {
                bulletImages[i].CrossFadeAlpha(1, 0.01f, false);
            }
            else
            {
                bulletImages[i].CrossFadeAlpha(0, 0.01f, false);
            }
        }

        
    }

    private void GetMyInput()
    {
        
        if (allowButtonHold) shooting = Input.GetKey(KeyCode.Mouse0);
        else shooting = Input.GetKeyDown(KeyCode.Mouse0);

        if (Input.GetKeyDown(KeyCode.R) && bulletsLeft < magazineSize && !reloading)
            Reload();

        //Shooting
        if (readyToShoot && shooting && !reloading && bulletsLeft > 0)
        {
            bulletsShot = bulletsPerTap;
            Shoot();
        }
        if(readyToShoot && shooting && !reloading && bulletsLeft <= 0)
        {
            ShootEmpty();
        }
    }
    
    private void ShootEmpty()
    {
        FindObjectOfType<AudioManager>().Play("Empty");
        readyToShoot = false;
        Invoke("ResetShot", timeBetweenShooting);
    }
    
   
    private void Shoot()
    {
        readyToShoot = false;

        //Debug.Log("Shooting");
        //RayCast
        foreach (var particle in muzzleFlash)
        {
            particle.Emit(1);
        }
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        Vector3 target;

        if (Physics.Raycast(ray, out hit, maxDistance: 300f, hitMask))
        {
            target = hit.point;
            target.y = targetPoint.position.y;
        }
        else
        {
            target = ray.GetPoint(missDistance);
            target.y = targetPoint.position.y;
        }
        //target = targetPoint.position;
        Debug.DrawLine(attackPoint.position, target, Color.red, 1.0f);
        
        var tracer = Instantiate(tracerEffect, attackPoint.position, Quaternion.identity);
        tracer.AddPosition(attackPoint.position);
        //tracer.transform.position = target;

        Vector3 direction = target - attackPoint.position;
        direction = direction.normalized;

        GameObject currentBullet = Instantiate(bulletPrefab, attackPoint.position, Quaternion.identity);
        currentBullet.transform.forward = direction;
        currentBullet.GetComponent<Rigidbody>().AddForce(15*direction, ForceMode.Impulse);
        tracer.transform.SetParent(currentBullet.transform);

        FindObjectOfType<AudioManager>().Play("Shot");

        bulletsLeft--;
        bulletsShot--;
        //Debug.Log(bulletsLeft);
        Invoke("ResetShot", timeBetweenShooting);

        if (bulletsShot > 0 && bulletsLeft > 0)
            Invoke("Shoot", timeBetweenShots);
    
    }

    private void ResetShot()
    {
        readyToShoot = true;
    }
    
    private void Reload()
    {
        if (reloadUI.isDisplayed)
        {
            reloadUI.Close();
        }

        reloading = true;
        FindObjectOfType<AudioManager>().Play("Reload");
        Invoke("FinishReload", reloadTime);
    }

    private void FinishReload()
    {
        bulletsLeft = magazineSize;
        reloading = false;
    }

}

