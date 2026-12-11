using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
public class Game_Manager_Script : MonoBehaviour
{
    public int Max_Energy = 3;
    public int Energy = 3; // will be like 2 or three
    public int Punch_Damage = 4;
    public int Punch_Bonus_Damage = 4;
    public int Bonus_Damage_Independent;

    public int Health = 40;
    public int Max_Health = 40;
    public int Current_Block;


    public int Mental = 40;
    public int Max_Mental = 40;

    public int Financial = 5;

    public int Turn_number = 1;

    public int Start_bonus_number = 2;

    // starting bonus switches
    public bool Allowance = false;
    public bool Mean_parents = false;
    public bool Born_in_the_USA = false;
    public bool Antisocial = false;
    public bool Special = false;
    public bool Inheritance = false;
    public bool Good_genetics = false;
    public bool Intense_emotions = false;
    public bool Capitalist = false;
    public bool Thick_skin = false;
    public bool Sensitive = false;
    public bool Risk_taker = false;
    public bool Spontaneous = false;
    public bool Thirsty_parents = false;
    public bool Gay = false;
    public bool Masochist = false;
    public bool Hard_worker = false;
    public bool Gifted = false;
    public bool Skinny = false;
    public bool Addictive_personality = false;
   
    
    
    
    //passive choice switches
    
    public bool Become_Capitalist = false;
    public bool Callouses = false;
    public bool id = false;
    public bool Gfted = false;
    public bool Gifed = false;





    public GameObject Energy_count_object;

    public GameObject Health_Slider;
    public GameObject Mental_Slider;
    public GameObject Financial_Slider;


    public bool Punch_selected = false;
    public bool Block_selected = false;

    public Button End_turn;

    public Toggle Punch_toggle;
    public Toggle Block_toggle;

    public Thing_To_Be_Faced Thing_We_Currently_Facing; // this is a game object reference that is set through the list of objects we could be facing

    public List<Thing_To_Be_Faced> Things_to_be_faced_list;

    //enemy refrences
    public GameObject Bees;
    public GameObject Timeout;
    public GameObject The_Goose;
    public GameObject Bulllies;
    public GameObject Slavery;
    public GameObject College;
    public GameObject Taxes;
    public GameObject Depression;
    public GameObject Slavery_plus;
    public GameObject Ball_and_chain;
    public GameObject Kids;








    public List<GameObject> Active_enemies;













    void Start()            // create all things to be faced then add them to things to be faced list
    {
        Allowance = false;


        Generate_starting_bonuses();

        Financial_Slider.GetComponent<Slider>().maxValue = Max_Health;
        Health_Slider.GetComponent<Slider>().maxValue = Max_Health;
        Mental_Slider.GetComponent<Slider>().maxValue = Max_Mental;


        //adds all enemies and choice scenes to the to be faced list in order that they appear
        List_creation_cleanup();

        Thing_We_Currently_Facing = Things_to_be_faced_list[0]; // initializes the list

        Punch_toggle.onValueChanged.AddListener(OnToggleChanged);
        Block_toggle.onValueChanged.AddListener(OnToggleChanged); // need to add new cards here

        End_turn.onClick.AddListener(End_turn_action);
    }


    // Update is called once per frame
    void Update()
    {
        Energy_count_object.GetComponent<TextMeshProUGUI>().text = Energy.ToString() + "/" + Max_Energy.ToString();

        // update health bars
        Update_health_values();

        if (Thing_We_Currently_Facing != null) // thing we are facing could be a choice screen or group of enemies or any scene
        {
            Fuckoff_massive_scene_control_switch(); // shows and hides things as needed, acts as scene controll without switching scenes
        }

    }



    void OnToggleChanged(bool Is_toggled) // when the value of the punch card is changed we will switch the punch selected to true if it is eneabled, add cards here card
    {

        Debug.Log("die");

        if (Punch_toggle.isOn && !Punch_selected)
        {
            Punch_selected = true;
            Block_selected = false;
            Block_toggle.isOn = false;
            return;
        }
        if (Block_toggle.isOn && !Block_selected)
        {
            Punch_selected = false;
            Punch_toggle.isOn = false;
            Block_selected = true;
    
            return;
        }
        if (!Punch_toggle.isOn && Punch_selected)
        {
            Punch_selected = false;
            return;
        }
        if (!Block_toggle.isOn && Block_selected)
        {
            Block_selected = false;
            return;
        }
 

    }



    void End_turn_action() // when happens fill energy and take incoming damage
    {
        Energy = Max_Energy;
 
        foreach (GameObject Enemy in Active_enemies) // first check enemy damage type, then deal the damage accorcingly
        {
            if (Enemy != null)// if the enemy is dead or an error occurs
            {
                switch (Enemy.GetComponent<Enemy_Control>().Damage_type[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_type.Count]) // find damage type in list and loop through the list using remainder of the move count
                {
                    case 0:
                        break;

                    case 1:
                        int incoming_damage = Enemy.GetComponent<Enemy_Control>().Damage_value[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_value.Count];
                        int incoming_after_block = incoming_damage - Current_Block;
                       
                        if(incoming_after_block < 0) { incoming_after_block = 0; }// so we dont heal the player for over blocking

                        if(Current_Block < incoming_damage)
                        {
                            Current_Block = 0;
                        }
                        else if(Current_Block > incoming_damage)
                        {
                            Current_Block -= incoming_damage;
                        }

                        Health -= incoming_after_block; // same as above but with the damage values
                        break;

                    case 2:
                        Mental -= Enemy.GetComponent<Enemy_Control>().Damage_value[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_value.Count];
                        break;

                    case 3:
                        Financial -= Enemy.GetComponent<Enemy_Control>().Damage_value[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_value.Count];
                        break;

                }
            }
        }

        Turn_number++;
        Current_Block = 0; // do start of turn block stuff after this
        if (Thick_skin) { Current_Block = 1; }
    }


    void Update_enemy_intent()
    {
        foreach (GameObject Enemy in Active_enemies) // this is to 
        {
            if (Enemy != null)// if the enemy is dead or an error occurs
            {
                switch (Enemy.GetComponent<Enemy_Control>().Damage_type[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_type.Count]) 
                {
                    case 0: // the first child will be the moddable damage indicator, the second is the health slider composed of bg, fill area, handle, and health text. the first child of the indicator is the cover box and the second is the text box
                        Enemy.transform.GetChild(0).GetComponent<Image>().sprite = Enemy.transform.GetChild(0).GetComponent<Damage_Indicator_manager>().Damage_indicator_Waiting;
                        Enemy.transform.GetChild(0).transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "0" ;
                        break;

                    case 1:
                        Enemy.transform.GetChild(0).GetComponent<Image>().sprite = Enemy.transform.GetChild(0).GetComponent<Damage_Indicator_manager>().Damage_indicator_Health;

                        if (Enemy.GetComponent<Enemy_Control>().Damage_value[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_value.Count] < 0) // if the money loss number is negative then show a plus sign
                        {
                            Enemy.transform.GetChild(0).transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "+" + ((Enemy.GetComponent<Enemy_Control>().Damage_value[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_value.Count]) * -1).ToString();
                        }
                        else
                        {
                            Enemy.transform.GetChild(0).transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = Enemy.GetComponent<Enemy_Control>().Damage_value[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_value.Count].ToString();
                        }

                        break;

                    case 2:
                        Enemy.transform.GetChild(0).GetComponent<Image>().sprite = Enemy.transform.GetChild(0).GetComponent<Damage_Indicator_manager>().Damage_indicator_Mental;

                        if (Enemy.GetComponent<Enemy_Control>().Damage_value[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_value.Count] < 0) // if the money loss number is negative then show a plus sign
                        {
                            Enemy.transform.GetChild(0).transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "+" + ((Enemy.GetComponent<Enemy_Control>().Damage_value[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_value.Count]) * -1).ToString();
                        }
                        else
                        {
                            Enemy.transform.GetChild(0).transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = Enemy.GetComponent<Enemy_Control>().Damage_value[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_value.Count].ToString();
                        }
                        break;

                    case 3:
                        Enemy.transform.GetChild(0).GetComponent<Image>().sprite = Enemy.transform.GetChild(0).GetComponent<Damage_Indicator_manager>().Damage_indicator_Financial;

                        if (Enemy.GetComponent<Enemy_Control>().Damage_value[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_value.Count] < 0) // if the money loss number is negative then show a plus sign
                        {
                            Enemy.transform.GetChild(0).transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "+" + ((Enemy.GetComponent<Enemy_Control>().Damage_value[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_value.Count]) * -1).ToString();
                        }
                        else
                        {
                            Enemy.transform.GetChild(0).transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = Enemy.GetComponent<Enemy_Control>().Damage_value[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_value.Count].ToString();
                        }
                        break;

                }
            }
        }
    }

    void Generate_starting_bonuses()
    {

        for (int i = 0; i < Start_bonus_number; i++)// give number of start bonuses based on bonus num
        {

            int temp = Random.Range(1, 20);

            switch (temp)
            {
                case 1: // implemented
                    Health = Max_Health; // good healthcare
                    Mental = Max_Mental;
                    break;

                case 2:  // implemented
                    Max_Health += 10; // meat shield
                    Health += 10;
                    break;

                case 3:  // implemented
                    Financial += 10; //rich parents
                    break;

                case 4:
                    Spontaneous = true; // Gain 1 random passive choice effect
                    break;

                case 5:
                    Mean_parents = true; // mean parents -2 health per combat. punches deal 2 more damage
                    break;

                case 6:
                    Born_in_the_USA = true; // born in the usa. give the player a one time use insta kill gun
                    break;

                case 7:
                    Antisocial = true; //Antisocial: start combats with 1 extra energy, start human combats with -1 energy
                    break;

                case 8:
                    Special = true; // Special: attacks reduce incoming mental damage by 2
                    break;

                case 9:
                    Inheritance = true; // inheritance: after challenge 9 gain 25 dollars
                    break;

                case 10:
                    Good_genetics = true; // Good Genetics: punches deal 1 more damage
                    break;

                case 11:
                    Intense_emotions = true; //Intense emotions: the first passive effect you gain is doubled
                    break;

                case 12:
                    Sensitive = true; //Sensitive: Heal 3 mental per combat
                    break;

                case 13:
                    Thick_skin = true; // Thick skin: gives 1 physical block per turn
                    break;

                case 14:
                    Risk_taker = true;//Risk taker: when below 10 health increase all damage dealt by 50%
                    break;

                case 15:
                    Thirsty_parents = true; // Thirsty parents: starting mental - 10, Money gained during slavery is doubled
                    break;

                case 16:
                    Gay = true; //Gay:  ball and chain fight is reduced to 1 hp. Bullies Gain +1 damage on all attacks
                    break;

                case 17:
                    Masochist = true; // Masochist: gain 4 hp the first time you take physical damage each combat
                    break;

                case 18:
                    Gifted = true; // Gifted: when gaining mental, gain 1 more
                    break;

                case 19:
                    Skinny = true;//Skinny: -10 max hp and current hp, start combats with 2 extra energy     (needsif statement for if this effects current health) 
                    break;

                case 20: 
                    Addictive_personality = true; // Addictive_personality: all addiction related choices have 2x the upsides and downsides
                    break;
            }
        }
    }


    void Allowance_call()
    {
        if (Allowance == true) { Financial += 1; }
    }

    void List_creation_cleanup()
    {
        Things_to_be_faced_list = new List<Thing_To_Be_Faced>();
        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(true, "Bees", Bees));
        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(false, "Choice1", null)); // change null to the ui objects to display

        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(true, "Timeout", Timeout));
        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(false, "Choice2", null));

        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(true, "The_Goose", The_Goose));
        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(false, "Choice3", null));

        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(true, "Bullies", Bulllies));
        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(false, "Choice4", null));

        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(true, "Slavery", Slavery));
        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(false, "Choice5", null));

        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(true, "College", College));
        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(false, "Choice6", null));

        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(true, "Taxes", Taxes));
        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(false, "Choice7", null));

        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(true, "Depression", Depression));
        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(false, "Choice8", null));

        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(true, "Slavery_plus", Slavery_plus));
        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(false, "Choice9", null));

        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(true, "Ball and chain", Ball_and_chain));
        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(false, "Choice10", null));

        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(true, "Kids", Kids));
        Things_to_be_faced_list.Add(new Thing_To_Be_Faced(false, "Choice11", null));

    }


    void Fuckoff_massive_scene_control_switch()  // called every frame, spawns, changes actions of, and kills enemies depending on the facing object and turn number
    {
            switch (Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing)) // what is the index of the thing we are currently facing. use this information to create the scenes
            {
                case 0: // if it is the bees
                Enemy_spawn_and_death_simplifier(Bees);
                    break;

                case 1:
                Thing_We_Currently_Facing = Things_to_be_faced_list[(Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing) + 1)]; // until choices are created just increment counter
                break;

                case 2: // if it is Timeout
                Enemy_spawn_and_death_simplifier(Timeout);
                break;

                case 3:
                Thing_We_Currently_Facing = Things_to_be_faced_list[(Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing) + 1)]; // until choices are created just increment counter
                break;

                case 4:// if it is The_Goose
                Enemy_spawn_and_death_simplifier(The_Goose);
                break;

                case 5:
                Thing_We_Currently_Facing = Things_to_be_faced_list[(Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing) + 1)]; // until choices are created just increment counter
                break;

                case 6:// if it is Bulllies
                Enemy_spawn_and_death_simplifier(Bulllies);
                break;

                case 7:
                Thing_We_Currently_Facing = Things_to_be_faced_list[(Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing) + 1)]; // until choices are created just increment counter
                break;

                case 8:// if it is Slavery
                Enemy_spawn_and_death_simplifier(Slavery);
                break;

                case 9:
                Thing_We_Currently_Facing = Things_to_be_faced_list[(Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing) + 1)]; // until choices are created just increment counter
                break;

                case 10:// if it is College
                Enemy_spawn_and_death_simplifier(College);
                break;

                case 11:
                Thing_We_Currently_Facing = Things_to_be_faced_list[(Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing) + 1)]; // until choices are created just increment counter
                break;

                case 12:// if it is Taxes
                Enemy_spawn_and_death_simplifier(Taxes);
                break;

                case 13:
                Thing_We_Currently_Facing = Things_to_be_faced_list[(Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing) + 1)]; // until choices are created just increment counter
                break;

                case 14:// if it is Depression
                Enemy_spawn_and_death_simplifier(Depression);
                break;

                case 15:
                Thing_We_Currently_Facing = Things_to_be_faced_list[(Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing) + 1)]; // until choices are created just increment counter
                break;

                case 16:// if it is Slavery_plus
                Enemy_spawn_and_death_simplifier(Slavery_plus);
                break;

                case 17:
                Thing_We_Currently_Facing = Things_to_be_faced_list[(Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing) + 1)]; // until choices are created just increment counter
                break;

                case 18:
                Enemy_spawn_and_death_simplifier(Ball_and_chain);
                break;

                case 19:
                Thing_We_Currently_Facing = Things_to_be_faced_list[(Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing) + 1)]; // until choices are created just increment counter
                break;

                case 20:// if it is Kids
                Enemy_spawn_and_death_simplifier(Kids);
                break;

                case 21:
                Thing_We_Currently_Facing = Things_to_be_faced_list[(Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing) + 1)]; // until choices are created just increment counter
                break;

            }
    }
    

    void Enemy_spawn_and_death_simplifier(GameObject Enemy_object)
    {
        if(Enemy_object.transform.childCount > 2 && !Enemy_object.activeInHierarchy) // if there are more than 1 enemy
        {
            Enemy_object.SetActive(true);

            for (int i = 0; i < Enemy_object.transform.childCount - 1; i++) 
            {
                Active_enemies.Add(Enemy_object.transform.GetChild(i).gameObject); // we will never remove items from the active list, just go through and check if each contain a valid reference
            }

        }
        else if (!Enemy_object.activeInHierarchy) // all enemies start as inactive so this will run once only
        {
            Enemy_object.SetActive(true);
            Active_enemies.Add(Enemy_object.transform.GetChild(0).gameObject); // we will never remove items from the active list, just go through and check if each contain a valid reference
        }

        else // if the enemies are already added to the active enemies list and properly spawned in then we can instead change their intent
        {
            Update_enemy_intent(); // changes the text and image of the enemy intent prefab
        }

        if (Enemy_object.transform.childCount == 1) // when the children of the bees object are gone, change the facing object and destroy the dead enemy
        {
            Destroy(Enemy_object);
            Thing_We_Currently_Facing = Things_to_be_faced_list[(Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing) + 1)]; // face the next object
            Allowance_call();
            Turn_number = 1;
            Energy = Max_Energy;
            Debug.Log(Enemy_object.name + "ded lol");
        }
    }



    void Update_health_values() // update health bars
    {
        Health_Slider.GetComponent<Slider>().value = Health;
        Mental_Slider.GetComponent<Slider>().value = Mental;
        Financial_Slider.GetComponent<Slider>().value = Financial;


        if(Current_Block > 0)
        {
            Health_Slider.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = Health.ToString() + "<color=#C0C0C0FF>(+" + Current_Block.ToString() + ")" + "</color>" + "/" + Max_Health.ToString();
        }
        else
        {
            Health_Slider.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = Health.ToString() + "/" + Max_Health.ToString();
        }


       
        Mental_Slider.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = Mental.ToString() + "/" + Max_Mental.ToString();
        Financial_Slider.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = "$" + Financial.ToString();

    }



    public class Thing_To_Be_Faced
    {

        public bool Is_Enemy;

        string Name;

        GameObject Facing_Object_ref;

        public Thing_To_Be_Faced(bool isenemy, string name, GameObject facing_object_ref)
        {
            Is_Enemy = isenemy;
            Name = name;
            Facing_Object_ref = facing_object_ref;
        }

    }





}

