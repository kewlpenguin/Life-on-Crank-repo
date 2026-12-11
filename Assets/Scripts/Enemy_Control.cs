using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
public class Enemy_Control : MonoBehaviour
{
    public int Health;

    public List<List<int>> Moves_list;

    public List<int> Damage_type; // 0 1  2 or 3 corresponding to each damage type 0 is doing nothing
    public List<int> Damage_value;

    public GameObject Game_manager_reference;
    public GameObject Punch_toggle;
    public GameObject Block_toggle;


    private void OnMouseDown()
    {
        Debug.Log("fuck you");

        if (Game_manager_reference.GetComponent<Game_Manager_Script>().Energy > 0)
        {
            if (Game_manager_reference.GetComponent<Game_Manager_Script>().Punch_selected)
            {
                Take_damage(Game_manager_reference.GetComponent<Game_Manager_Script>().Punch_Damage);
                Debug.Log(Game_manager_reference.GetComponent<Game_Manager_Script>().Punch_Damage);
                Game_manager_reference.GetComponent<Game_Manager_Script>().Energy -= Punch_toggle.GetComponent<Card_Value_Update>().Energy_cost;   // punch this enemy and subtract an energy from the player
            }
        }

        if (Game_manager_reference.GetComponent<Game_Manager_Script>().Energy > 0)
        {
            if (Game_manager_reference.GetComponent<Game_Manager_Script>().Block_selected)
            {
                Game_manager_reference.GetComponent<Game_Manager_Script>().Current_Block += Block_toggle.GetComponent<Card_Value_Update>().Block;
                Game_manager_reference.GetComponent<Game_Manager_Script>().Energy -= Block_toggle.GetComponent<Card_Value_Update>().Energy_cost;   // punch this enemy and subtract an energy from the player
            }
        }



    }






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Punch_toggle = GameObject.Find("Punch toggle");
        Block_toggle = GameObject.Find("Block toggle");
        Game_manager_reference = GameObject.Find("Game Manager");


        gameObject.transform.GetChild(1).GetComponent<Slider>().maxValue = Health;
        gameObject.transform.GetChild(1).GetComponent<Slider>().value = Health;



        if (gameObject.name == "Bee 1" || gameObject.name == "Bee 3") // constructors for the attack lists
        {
         
            Damage_type.Add(1);
            Damage_type.Add(0);

            Damage_value.Add(4);
            Damage_value.Add(0);
        }
        if (gameObject.name == "Bee 2") // constructors for the attack lists
        {
            Damage_type.Add(0);
            Damage_type.Add(1);

            Damage_value.Add(0);
            Damage_value.Add(5);
        }






    }


    // Update is called once per frame
    void Update()
    {
        gameObject.transform.GetChild(1).transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = Health.ToString();
        gameObject.transform.GetChild(1).GetComponent<Slider>().value = Health;


        if (Health <= 0)
        {
            Destroy(gameObject);
        }

    
    }


    void Take_damage(int Damage_value)
    {
        Health -= Damage_value;
    }













    // the way the moves list will work is that we well looop through the damage type list and the damage value list no matter what the values are or if they don't line up. this will give us greater flexibility and less 
    // failure points






}
