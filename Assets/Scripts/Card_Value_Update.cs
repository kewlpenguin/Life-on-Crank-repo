using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
public class Card_Value_Update : MonoBehaviour
{
    //display values
    public string Damage;
    public int Block;
    public int Energy_cost; // set through the inspector
    public string Card_name;

    public GameObject Game_Controller;





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Assign_Components();
    }

    // Update is called once per frame
    void Update()
    {
        switch (Card_name)
        {
            case "Punch toggle":    // 4 will always be the description unless you dont use prefab, 5 is the energy gameobject and child #2 of it is the text component
                if (Game_Controller.GetComponent<Game_Manager_Script>().Punch_Bonus_Damage > 0 && Game_Controller.GetComponent<Game_Manager_Script>().Bonus_Damage_Independent > 0) //ifs are for if we have bonus damage or not
                { 
                    gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Deal " + Game_Controller.GetComponent<Game_Manager_Script>().Punch_Damage
                        + " + " + Game_Controller.GetComponent<Game_Manager_Script>().Punch_Bonus_Damage + " + " + Game_Controller.GetComponent<Game_Manager_Script>().Bonus_Damage_Independent + " Damage";

                    gameObject.transform.GetChild(5).transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = Energy_cost.ToString();
                }
                else if(Game_Controller.GetComponent<Game_Manager_Script>().Punch_Bonus_Damage > 0)
                {
                    gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Deal " + Game_Controller.GetComponent<Game_Manager_Script>().Punch_Damage
                      + " + " + Game_Controller.GetComponent<Game_Manager_Script>().Punch_Bonus_Damage + " Damage";

                    gameObject.transform.GetChild(5).transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = Energy_cost.ToString();
                }
                else
                {
                    gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Deal " + Game_Controller.GetComponent<Game_Manager_Script>().Punch_Damage + " Damage";

                    gameObject.transform.GetChild(5).transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = Energy_cost.ToString();
                }

                break;

            case "Block toggle":
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Block " + Block.ToString() + " incoming Physical Damage";

                gameObject.transform.GetChild(5).transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = Energy_cost.ToString();



                break;


        }





    }


    void Assign_Components()
    {
        Game_Controller = GameObject.Find("Game Manager");
        Card_name = gameObject.name;

    }








}
