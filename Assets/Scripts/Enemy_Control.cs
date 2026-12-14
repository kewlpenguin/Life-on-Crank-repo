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


    private void OnMouseDown() // add any new cards here for new functionality
    {
        Debug.Log("fuck you");

        if (Game_manager_reference.GetComponent<Game_Manager_Script>().Energy > 0)
        {
            if (Game_manager_reference.GetComponent<Game_Manager_Script>().Punch_toggle.GetComponent<Toggle>().isOn)
            {
                if (Game_manager_reference.GetComponent<Game_Manager_Script>().Spontaneous)
                {
                    Take_damage(Game_manager_reference.GetComponent<Game_Manager_Script>().Punch_Damage + Game_manager_reference.GetComponent<Game_Manager_Script>().Punch_Bonus_Damage + Game_manager_reference.GetComponent<Game_Manager_Script>().Bonus_Damage_Independent + Random.Range(-2,3));
                    Game_manager_reference.GetComponent<Game_Manager_Script>().Punch.Play();
                    if (Game_manager_reference.GetComponent<Game_Manager_Script>().Special) { Game_manager_reference.GetComponent<Game_Manager_Script>().Current_Mental_Block += 1; }
                    if (Game_manager_reference.GetComponent<Game_Manager_Script>().Get_rich_quick) { Game_manager_reference.GetComponent<Game_Manager_Script>().Financial += 1; }
                    if (Game_manager_reference.GetComponent<Game_Manager_Script>().Bully) { Game_manager_reference.GetComponent<Game_Manager_Script>().Bully_bonus_damage += 1; Game_manager_reference.GetComponent<Game_Manager_Script>().Punch_Bonus_Damage += 1; }
                    if (Game_manager_reference.GetComponent<Game_Manager_Script>().Manic) {  Game_manager_reference.GetComponent<Game_Manager_Script>().Energy_per_turn_spend_counter += 1; }
                }
                else
                {
                    Take_damage(Game_manager_reference.GetComponent<Game_Manager_Script>().Punch_Damage + Game_manager_reference.GetComponent<Game_Manager_Script>().Punch_Bonus_Damage + Game_manager_reference.GetComponent<Game_Manager_Script>().Bonus_Damage_Independent);
                    Game_manager_reference.GetComponent<Game_Manager_Script>().Punch.Play();
                    if (Game_manager_reference.GetComponent<Game_Manager_Script>().Special) { Game_manager_reference.GetComponent<Game_Manager_Script>().Current_Mental_Block += 1; }
                    if (Game_manager_reference.GetComponent<Game_Manager_Script>().Get_rich_quick) { Game_manager_reference.GetComponent<Game_Manager_Script>().Financial += 1; }
                    if (Game_manager_reference.GetComponent<Game_Manager_Script>().Manic) { Game_manager_reference.GetComponent<Game_Manager_Script>().Energy_per_turn_spend_counter += 1; }
                }

                Debug.Log(Game_manager_reference.GetComponent<Game_Manager_Script>().Punch_Damage);
                Game_manager_reference.GetComponent<Game_Manager_Script>().Energy -= Punch_toggle.GetComponent<Card_Value_Update>().Energy_cost;   // punch this enemy and subtract an energy from the player
            }
        }

        if (Game_manager_reference.GetComponent<Game_Manager_Script>().Energy > 0)
        {
            if (Game_manager_reference.GetComponent<Game_Manager_Script>().Block_toggle.GetComponent<Toggle>().isOn)
            {
                Game_manager_reference.GetComponent<Game_Manager_Script>().Current_Block += Block_toggle.GetComponent<Card_Value_Update>().Block;
                Game_manager_reference.GetComponent<Game_Manager_Script>().Energy -= Block_toggle.GetComponent<Card_Value_Update>().Energy_cost;   // punch this enemy and subtract an energy from the player
                if (Game_manager_reference.GetComponent<Game_Manager_Script>().Manic) { Game_manager_reference.GetComponent<Game_Manager_Script>().Energy_per_turn_spend_counter += 1; }
            }
        }

        if (Game_manager_reference.GetComponent<Game_Manager_Script>().Energy > Game_manager_reference.GetComponent<Game_Manager_Script>().It_is_what_it_is.GetComponent<Card_Value_Update>().Energy_cost)
        {
            if (Game_manager_reference.GetComponent<Game_Manager_Script>().It_is_what_it_is.GetComponent<Toggle>().isOn)
            {
                Game_manager_reference.GetComponent<Game_Manager_Script>().Current_Mental_Block += Game_manager_reference.GetComponent<Game_Manager_Script>().It_is_what_it_is.GetComponent<Card_Value_Update>().Block;
                Game_manager_reference.GetComponent<Game_Manager_Script>().Energy -= Game_manager_reference.GetComponent<Game_Manager_Script>().It_is_what_it_is.GetComponent<Card_Value_Update>().Energy_cost;   // punch this enemy and subtract an energy from the player
                if (Game_manager_reference.GetComponent<Game_Manager_Script>().Manic) { Game_manager_reference.GetComponent<Game_Manager_Script>().Energy_per_turn_spend_counter += Game_manager_reference.GetComponent<Game_Manager_Script>().It_is_what_it_is.GetComponent<Card_Value_Update>().Energy_cost; }
            }
        }
        // this format works for all actives, just change the reference name
        if (Game_manager_reference.GetComponent<Game_Manager_Script>().Energy > Game_manager_reference.GetComponent<Game_Manager_Script>().Hit_vape.GetComponent<Card_Value_Update>().Energy_cost)
        {
            if (Game_manager_reference.GetComponent<Game_Manager_Script>().Hit_vape.GetComponent<Toggle>().isOn)
            {
                Game_manager_reference.GetComponent<Game_Manager_Script>().Current_Block += Game_manager_reference.GetComponent<Game_Manager_Script>().Hit_vape.GetComponent<Card_Value_Update>().Block;
                Game_manager_reference.GetComponent<Game_Manager_Script>().Energy -= Game_manager_reference.GetComponent<Game_Manager_Script>().Hit_vape.GetComponent<Card_Value_Update>().Energy_cost;   // punch this enemy and subtract an energy from the player
                Game_manager_reference.GetComponent<Game_Manager_Script>().Hit_vape.GetComponent<Card_Value_Update>().Block += 1;
                if (Game_manager_reference.GetComponent<Game_Manager_Script>().Manic) { Game_manager_reference.GetComponent<Game_Manager_Script>().Energy_per_turn_spend_counter += 1; }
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


        switch(gameObject.name){  // use this for scaling enemies to avoid repetetive bs. also this system is just way better in gerneral lol
            case "Bee 1":
                Damage_type.Add(1);
                Damage_type.Add(0);

                Damage_value.Add(4);
                Damage_value.Add(0);
                break;

            case "Bee 3":
                Damage_type.Add(1);
                Damage_type.Add(0);

                Damage_value.Add(4);
                Damage_value.Add(0);
                break;

            case "Bee 2":
                Damage_type.Add(0);
                Damage_type.Add(1);

                Damage_value.Add(0);
                Damage_value.Add(5);
                break;

            case "Timeout":
                for (int i = 0; i < 100; i++)
                {
                    Damage_value.Add(i + 1);
                }
                break;

            case "The Goose":
                Damage_type.Add(0);
                Damage_type.Add(2);

                Damage_value.Add(0);
                Damage_value.Add(5);


                for (int i = 0; i < 100; i++)
                {
                    Damage_type.Add(0);
                    Damage_value.Add(0);

                    Damage_type.Add(1);
                    Damage_value.Add(10);

                }
                break;

            case "Bully1": // mixerd guy, mental light attack, does nothing, does medium attack 
                    Damage_type.Add(2);
                    Damage_type.Add(0);
                    Damage_type.Add(1);

                    Damage_value.Add(2);
                    Damage_value.Add(0);
                    Damage_value.Add(5);
                break;

            case "Bully2": // Money guy, attacks lightly, steals money then does nothing 
                    Damage_type.Add(1);
                    Damage_type.Add(3);
                    Damage_type.Add(0);

                    Damage_value.Add(3);
                    Damage_value.Add(4);
                    Damage_value.Add(0);


                break;

            case "Bully3": // glass cannon,  does nothing , attacks hard, does nothing, 
                    Damage_type.Add(0);
                    Damage_type.Add(1);
                    Damage_type.Add(0);

                    Damage_value.Add(0);
                    Damage_value.Add(8);
                    Damage_value.Add(0);
                break;

            case "Slavery": // gives money over time but drains mental and physical. its a ballance of how much you can afford to loose to save for college
                for (int i = 0; i < 100; i++)
                {
                    Damage_type.Add(3);
                    Damage_value.Add(-3);

                    Damage_type.Add(2);
                    Damage_value.Add(i);

                    Damage_type.Add(3);
                    Damage_value.Add(-3);

                    Damage_type.Add(1);
                    Damage_value.Add(9);

                }
                break;

            case "College": // drains money, mental and lasts for 4 cycles, this is a gattle for survival
                for (int i = 0; i < 4; i++)
                {
                    Damage_type.Add(3);
                    Damage_value.Add(8);

                    Damage_type.Add(0);
                    Damage_value.Add(0);

                    Damage_type.Add(2);
                    Damage_value.Add(1);

                    Damage_type.Add(0);
                    Damage_value.Add(0);

                    Damage_type.Add(2);
                    Damage_value.Add(1);
                }

                    Damage_type.Add(2);
                    Damage_value.Add(-20);

                for (int i = 0; i < 100; i++)
                {
                    Damage_type.Add(0);
                    Damage_value.Add(0);
                }
                    break;

            case "Taxes": // takes percent of money, also deals some mental, by this point you should have hella passives and at least something to help deal with mental
                for (int i = 0; i < 100; i++)
                {
                    Damage_type.Add(2);
                    Damage_value.Add(4);

                    Damage_type.Add(0);
                    Damage_value.Add(0);

                    Damage_type.Add(0);
                    Damage_value.Add(0);

                    Damage_type.Add(2);
                    Damage_value.Add(4);

                    Damage_type.Add(3);
                    Damage_value.Add(Game_manager_reference.GetComponent<Game_Manager_Script>().Financial /5);


                    Damage_type.Add(0);
                    Damage_value.Add(0);

                    Damage_type.Add(0);
                    Damage_value.Add(0);
                }
                break;

            case "Taxes2": // takes percent of money, also deals some mental, by this point you should have hella passives and at least something to help deal with mental
                for (int i = 0; i < 100; i++)
                {
                    Damage_type.Add(0);
                    Damage_value.Add(0);

                    Damage_type.Add(2);
                    Damage_value.Add(4);

                    Damage_type.Add(0);
                    Damage_value.Add(0);

                    Damage_type.Add(0);
                    Damage_value.Add(0);

                    Damage_type.Add(2);
                    Damage_value.Add(4);

                    Damage_type.Add(3);
                    Damage_value.Add(Game_manager_reference.GetComponent<Game_Manager_Script>().Financial / 5);

                    Damage_type.Add(0);
                    Damage_value.Add(0);

                    Damage_type.Add(0);
                    Damage_value.Add(0);
                }
                break;


            case "Depression": // extreme scaling mental damage. litereally a damage race. at each seventh turn take massive damage
                for (int i = 0; i < 100; i++)
                {
                    Damage_type.Add(2);
                    Damage_value.Add(i);

                  if(i%7 == 0 && i != 0)
                    {
                        Damage_type.Add(1);
                        Damage_value.Add(20);
                    }
                }
                break;

            case "Slavery plus": // same as before but now you also deal with office chud
                for (int i = 0; i < 100; i++)
                {
                    Damage_type.Add(3);
                    Damage_value.Add(-5);

                    Damage_type.Add(2);
                    Damage_value.Add(i);

                    Damage_type.Add(3);
                    Damage_value.Add(-5);

                    Damage_type.Add(1);
                    Damage_value.Add(9);

                }
                break;

            case "Office chud": // pieece of shit that does heavy mental damage that scales with time. killing him quick is huge
                for (int i = 0; i < 100; i++)
                {
                    Damage_type.Add(0);
                    Damage_value.Add(0);

                    Damage_type.Add(2);
                    Damage_value.Add(i + 2);

                    Damage_type.Add(0);
                    Damage_value.Add(0);
                }
                break;

            case "Ball and chain": // mental and financial tax. neither scale but she has a lot of health and will sap your shit before the boss

                Damage_type.Add(2);
                Damage_value.Add(-20);

                Damage_type.Add(0);
                Damage_value.Add(0);

                for (int i = 0; i < 100; i++)
                {
                    Damage_type.Add(3);
                    Damage_value.Add(5);

                    Damage_type.Add(2);
                    Damage_value.Add(-3 + i);
                }
                break;

            case "Child1": // jack of all children, medium health and a mix of intentions
                for (int i = 0; i < 100; i++)
                {
                    Damage_type.Add(3);
                    Damage_value.Add(4);

                    Damage_type.Add(2);
                    Damage_value.Add(4);

                    Damage_type.Add(1);
                    Damage_value.Add(4);

                    Damage_type.Add(0);
                    Damage_value.Add(0);
                }
                break;

            case "Child2": //the money man, takes more and more money scaling with time, should prolly be the second to top prio. also does some physical
                {
                    for (int i = 0; i < 100; i++)
                    {
                        Damage_type.Add(3);
                        Damage_value.Add(i);

                        Damage_type.Add(1);
                        Damage_value.Add(4);
                    }
                }
                break;

            case "Child3": // super rapist delux. does a shit ton of physical damage on the second turn and every other turn. top prio unless you have hella health
                for (int i = 0; i < 100; i++)
                {
                    Damage_type.Add(0);
                    Damage_value.Add(0);

                    Damage_type.Add(1);
                    Damage_value.Add(15);
                }
                break;

            case "Child4": // the screamer. very tanky and does scaling mental damage and thats it. no pauses in attacks
                for (int i = 0; i < 100; i++)
                {
                    Damage_type.Add(2);
                    Damage_value.Add(i);
                }
                break;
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


    public void Call_looksmax()
    {
        if(Health < Game_manager_reference.GetComponent<Game_Manager_Script>().Health)
        {
            Health -= 5;
        }
    }










    // the way the moves list will work is that we well looop through the damage type list and the damage value list no matter what the values are or if they don't line up. this will give us greater flexibility and less 
    // failure points






}
