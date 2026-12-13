using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
public class Card_Value_Update : MonoBehaviour
{
    //display values
    public bool Is_active_card; // as in an ability you use in combat
    public bool Is_passive_card;
    public bool Is_Choice; // as apposed to the behavior that should happen if it is a toggle and already in your hotbar
    public bool Was_choosen;

    public string Damage;
    public int Block; // set in inspector or in text assignment switch, determines how much block to give you when used on enemy
    public int Energy_cost; // set through the inspector
    public string Card_name; // this is for switch input, if you would like to actually set the card name then see the switch statement

    public GameObject Game_Controller;

    public GameObject Passive_slot_clone;
    public GameObject Display_clone;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Assign_Components();
 
    }

    // Update is called once per frame
    void Update()
    {
        //important, gameobject name must be identical to the switch case
        //format = 
        //
        //the three names of each passive object that corresponds to the same card, we do not do this for active cards
        //
        //
        //gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text =       this is the card name that you want to display
        //  gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text =      this is the description
        // gameObject.transform.GetChild(5).transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = Energy_cost.ToString();     this sets the energy cost text, not default because some energy costs change and shit
        //




        switch (Card_name) // for changing text on cards as values change and for just setting descriptions. so we dont have to go through each card 1 by 1
        {
            case "Punch toggle": 
                Punch_text();
                break;

            case "Block toggle":
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Block " + Block.ToString() + " incoming Physical Damage";

                gameObject.transform.GetChild(5).transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = Energy_cost.ToString();
                break;

            case "Homeless card": //Become Homeless: While below 10 financial gain a 2 financial shield per turn
            case "Homeless Slot":
            case "Homeless Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Become Homeless";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "While below 10 financial gain a 2 financial shield per turn";
                break;

            case "Emotional scarring card": //If you take mental damage during your turn, gain 2 mental shield
            case "Emotional scarring Slot":
            case "Emotional scarring Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Learn Emotional Scarring";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "If you take mental damage during your turn, gain 2 mental shield";
                break;

            case "Caffeine addiction card": //Start each combat with 2 more energy, Lose 2 financial per combat
            case "Caffeine addiction Slot":
            case "Caffeine addiction Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Become Caffeine addict";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Start each combat with 2 more energy, Lose 2 financial per combat";
                break;

            case "Learn karate card": //Double all bonus punch damage
            case "Learn karate Slot":
            case "Learn karate Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Learn Karate";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Double all bonus punch damage";
                break;

            case "Gooning addiction card": //Start fights with 1 less energy and heal 4 mental, cranking hog yields double mental    side note this does count as an addiction
            case "Gooning addiction Slot":
            case "Gooning addiction Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Become Gooning addict";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Start fights with 1 less energy and heal 4 mental, cranking hog yields double mental";

                break;

            case "Capitalist card": //Whenever you gain money, gain 1 mental
            case "Capitalist Slot":
            case "Capitalist Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Become a capitalist";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Whenever you gain money, gain 1 mental";

                break;

            case "Ambulance chaser card": //Whenever you take more than 8 damage from a physical attack, gain 8 dollars
            case "Ambulance chaser Slot":
            case "Ambulance chaser Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Become Ambulance chaser";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Whenever you take more than 8 damage from a physical attack, gain 8 dollars";

                break;

            case "Copium addict card": //The first time you would fall below 1 mental, gain 20. 
            case "Copium addict Slot":
            case "Copium addict Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Become Copium addict";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "The first time you would fall below 1 mental, gain 20. ";
                break;

            case "Homeless emporer card": //Deal 2 more damage with anything except your punch
            case "Homeless emporer Slot":
            case "Homeless emporer Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Become Homeless emporer";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "While below 10 financial gain a 2 financial shield per turn";
                break;


            case "Eat breakfast card": //Start combats with 1 extra energy
            case "Eat breakfast Slot":
            case "Eat breakfast Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Eat Breakfast";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Start combats with 1 extra energy";
                break;

            case "Travel card": //Instantly gain 15 mental and lose 5 money
            case "Travel Slot":
            case "Travel Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Travel";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Instantly gain 15 mental and lose 5 money";
                break;

            case "Eat Taco Bell card": //instantly gain 15 mental, lose 1 hp per fight
            case "Eat Taco Bell Slot":
            case "Eat Taco Bell Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Eat Taco Bell";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Instantly gain 15 mental, lose 1 hp per fight";
                break;

            case "Get bbl card": // punches deal 2 bonus damage for each 10 hp you have currently
            case "Get bbl Slot":
            case "Get bbl Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Get a BBL";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Punches deal 2 bonus damage for each 10 hp you currently have";
                break;

            case "Looksmax card": //if your hp is higher than the enemies, mog them to death (deal 5 damage per turn)
            case "Looksmax Slot":
            case "Looksmax Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Looksmax";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "If your hp is higher than the enemies, mog them to death (deal 5 damage per turn)";
                break;

            case "Sleep in card": //-1 energy every turn, gain 5 bonus damage on all attacks
            case "Sleep in Slot":
            case "Sleep in Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Sleep In";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "-1 energy every turn, gain 5 bonus damage on all attacks";
                break;

            case "Clean your house card": //-20 mental, gain mental equal to the turn number every turn
            case "Clean your house Slot":
            case "Clean your house Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Clean Your House";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "-20 mental, gain mental equal to the turn number every turn";
                break;

            case "Alchohol addiction card": // Your mental can go to -20 before losing, if your mental is above 0 take 1 mental damage per turn
            case "Alchohol addiction Slot":
            case "Alchohol addiction Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Become an Alcoholic";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Your mental can go to -20 before losing, if your mental is above 0 take 1 mental damage per turn";
                break;

            case "Donate to streamer card": //lose all but 1 financial, if you lose more than 30 all outgoing damage is doubled
            case "Donate to streamer Slot":
            case "Donate to streamer Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Donate to a Streamer";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Lose all but 1 financial, if you lose more than 30 all outgoing damage is doubled";
                break;

            case "Buy get rich quick course": //-15 financial, gain 1 financial whenever you hit and enemy
            case "Buy get rich quick course Slot":
            case "Buy get rich quick course Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Buy a Get-Rich-Quick Course";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "-15 financial, gain 1 financial whenever you hit an enemy";
                break;

            case "Video Game addicion card": //+5 mental per combat, -2 financial per combat
            case "Video Game addicion Slot":
            case "Video Game addicion Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Become a Video Game addict";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "+5 mental per combat, -2 financial per combat";
                break;

            case "Go gambling card": //-10 financial, random payout
            case "Go gambling Slot":
            case "Go gambling Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Go Gambling";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "-10 financial, random payout";
                break;

            case "Youtuber card": //Whenever you take mental damage, gain 1 financial
            case "Youtuber Slot":
            case "Youtuber Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Become a Youtuber";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Whenever you take mental damage, gain 1 financial";
                break;

            case "Lemonade Stand card": //Gain 4 financial per combat
            case "Lemonade Stand Slot":
            case "Lemonade Stand Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Run a Lemonade Stand";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Gain 4 financial per combat";
                break;

            case "Sell kidney card": //lose 3 health, gain 30 financial
            case "Sell kidney Slot":
            case "Sell kidney Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Sell a Kidney";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Lose 3 health, gain 30 financial";
                break;

            case "Bully card"://gain + 1 bonus punch damage this fight every time you attack
            case "Bully Slot":
            case "Bully Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Become a Bully";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Gain +1 bonus punch damage this fight every time you attack";
                break;

            case "Manic episode card": //if you spend 5 or more energy in a turn, gain 5 mental, 5 health, and 2 permanent bonus damage
            case "Manic episode Slot":
            case "Manic episode Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Have a Manic Episode";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "If you spend 5 or more energy in a turn, gain 5 mental, 5 health, and 2 permanent bonus damage";
                break;

            case "Passive_aggressive card": //Whenever you lose mental, health, or financial on your turn. gain 2 bonus damage this turn
            case "Passive_aggressive Slot":
            case "Passive_aggressive Display":
                gameObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = "Become Passive-Aggressive";
                gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Whenever you lose mental, health, or financial on your turn, gain 2 bonus damage this turn";
                break;



        }

        if (Is_passive_card && gameObject.GetComponent<Toggle>().isOn) // format, choice cards will reference a passive card in the slot passive clone, passive clones will reference a stat display clone
                                                                        // if one of the references is null we know which is which. display clones will reference neither
        {
            if (Display_clone != null) // if this card has a display cone as all passive slot cards should, then display it
            {
                Display_clone.SetActive(true);
            }
        }

        else if (Is_passive_card && !gameObject.GetComponent<Toggle>().isOn)
        {
            if (Display_clone != null) // if this card has a display cone as all passive slot cards should, then display it
            {
                Display_clone.SetActive(false);
            }

        }


    }

    void Punch_text()   // 4 will always be the description unless you dont use prefab, 5 is the energy gameobject and child #2 of it is the text component
    {
        if (Game_Controller.GetComponent<Game_Manager_Script>().Punch_Bonus_Damage > 0 && Game_Controller.GetComponent<Game_Manager_Script>().Bonus_Damage_Independent > 0) //ifs are for if we have bonus damage or not
        {
            gameObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Deal " + Game_Controller.GetComponent<Game_Manager_Script>().Punch_Damage
                + " + " + Game_Controller.GetComponent<Game_Manager_Script>().Punch_Bonus_Damage + " + " + Game_Controller.GetComponent<Game_Manager_Script>().Bonus_Damage_Independent + " Damage";

            gameObject.transform.GetChild(5).transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = Energy_cost.ToString();
        }
        else if (Game_Controller.GetComponent<Game_Manager_Script>().Punch_Bonus_Damage > 0)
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
    }


    void Assign_Components()
    {
        Game_Controller = GameObject.Find("Game Manager");
      
            Rename_self();          // <-- renames based on the default prefab name + (N)// only works on specific passive cards for now// used to save shit load of time and headache


            Card_name = gameObject.name;

    }

    void Rename_self()
    {
        string raw = gameObject.name;

        // Which variant type are we?
        string variant_type = null;
        if (raw.StartsWith("Choice passive base Variant")) variant_type = "Choice";
        else if (raw.StartsWith("Display Stats Base Variant")) variant_type = "Display";
        else if (raw.StartsWith("Slot Passive base Variant")) variant_type = "Slot";

        if (variant_type == null) return;   // not a card variant ( already renamed, or a different prefab)

        // Extract N from the trailing " (N)".
        int open = raw.LastIndexOf('(');
        int close = raw.LastIndexOf(')');
        if (open < 0 || close < open) return;
        if (!int.TryParse(raw.Substring(open + 1, close - open - 1), out int n)) return;

        // (N) -> passive base name. Case numbers = the duplicate suffix number.
        string passive;
        switch (n)
        {
            case 1: passive = "Homeless"; break;
            case 2: passive = "Emotional scarring"; break;
            case 3: passive = "Caffeine addiction"; break;
            case 4: passive = "Learn karate"; break;
            case 5: passive = "Gooning addiction"; break;
            case 6: passive = "Capitalist"; break;
            case 7: passive = "Ambulance chaser"; break;
            case 8: passive = "Copium addict"; break;
            case 9: passive = "Homeless emporer"; break;
            case 10: passive = "Eat breakfast"; break;
            case 11: passive = "Travel"; break;
            case 12: passive = "Eat Taco Bell"; break;
            case 13: passive = "Get bbl"; break;
            case 14: passive = "Looksmax"; break;
            case 15: passive = "Sleep in"; break;
            case 16: passive = "Clean your house"; break;
            case 17: passive = "Alchohol addiction"; break;
            case 18: passive = "Donate to streamer"; break;
            case 19: passive = "Buy get rich quick course"; break;
            case 20: passive = "Video Game addicion"; break;
            case 21: passive = "Go gambling"; break;
            case 22: passive = "Youtuber"; break;
            case 23: passive = "Lemonade Stand"; break;
            case 24: passive = "Sell kidney"; break;
            case 25: passive = "Bully"; break;
            case 26: passive = "Manic episode"; break;
            case 27: passive = "Passive_aggressive"; break;
            default:
                Debug.LogWarning($"Rename_self: unknown passive number {n} on '{raw}'");
                return;
        }
        switch (variant_type)
        {
            case "Choice":
                gameObject.name = (n == 19) ? passive : passive + " card";
                break;
            case "Display":
                gameObject.name = passive + " Display";
                break;
            case "Slot":
                gameObject.name = passive + " Slot";
                break;
        }

    }


}
