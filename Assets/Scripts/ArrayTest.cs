using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.InputSystem;

public class ArrayTest : MonoBehaviour
{
    public int currentWeaponIndex = 0;
    [SerializeField]
    private string[] weapons = new string[3];
    public Transform[] spawnPoints;
    private InputAction weaponChangeInput;
    [SerializeField] private GameObject cube;
    [SerializeField]
    private List<GameObject> cubes = new List<GameObject>();

    public int width = 10;
    public int height = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        //for(int i = 0;  i < enemies.Length; i++)
        //{
        //    Destroy(enemies[i]);
        //}
        foreach(GameObject enemy in enemies )
        {
            Destroy(enemy);
        }

        weaponChangeInput = InputSystem.actions.FindAction("ChangeWeapon");
        //= { "Sword", "Gun", "Shotgun", "Rocket Launcher" };
        weapons[0] = "Sword";
        weapons[1] = "Gun";
        weapons[2] = "Gun2";
         //Debug.Log(weapons[1]);
        //weapons[0] = "Knife";
        //Debug.Log(weapons[0]);
        int randomNumber = Random.Range(0, weapons.Length);
        Debug.Log(weapons[randomNumber]);

        int sum = 0;
        for (int i = 1; i <= 6; i+=2)
        {
            Debug.Log(i);
            sum += i;
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                cubes.Add(Instantiate(cube, new Vector3(x * 2, y * 2, 0), Quaternion.identity));
            }
        }

        

        for (int i = 0; i < weapons.Length; i++)
        {
            Debug.Log(weapons[i]);
        }


        Debug.Log(sum);
    }

    // Update is called once per frame
    void Update()
    {
        float scrollDirection = weaponChangeInput.ReadValue<float>();
        if (scrollDirection > 0)
        {
            //currentWeaponIndex++;
            currentWeaponIndex = (currentWeaponIndex +1) % weapons.Length;
        }
        else if (scrollDirection < 0)
        {
            currentWeaponIndex--;
            if(currentWeaponIndex < 0)
            {
                currentWeaponIndex = weapons.Length - 1;
            }
        }
    }
}
