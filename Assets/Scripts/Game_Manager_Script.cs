using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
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
    public int Current_Mental_Block;
    public int Current_Financial_Block;

    public int Mental = 40;
    public int Max_Mental = 40;

    public int Financial = 5;

    public int Turn_number = 1;

    public int Start_bonus_number = 2;

    public bool Card_slot_1_full = false;
    public bool Card_slot_2_full = false;
    public bool Card_slot_3_full = false;
    public bool Card_slot_4_full = false;

    public List<GameObject> Card_slots;
    public GameObject Card_slot_1;
    public GameObject Card_slot_2;
    public GameObject Card_slot_3;
    public GameObject Card_slot_4;
    int Slots_filled = 0;

    public List<GameObject> Card_choice_slots;
    public GameObject Card_choice_slot_1;
    public GameObject Card_choice_slot_2;
    public GameObject Card_choice_slot_3;
    public GameObject Card_choice_slot_4;
    public GameObject Card_choice_slots_parent;

    public List<GameObject> Taken_cards;

    public List<GameObject> Temp_choices_card_reference_holder;

    public int Number_of_taken_passives; // used to increment counter which determines which card slot to put new passives in

    public List<GameObject> All_passive_slots;
    public GameObject Taken_passive_cards_slot_1;
    public GameObject Taken_passive_cards_slot_2;
    public GameObject Taken_passive_cards_slot_3;
    public GameObject Taken_passive_cards_slot_4;
    public GameObject Taken_passive_cards_slot_5;
    public GameObject Taken_passive_cards_slot_6;
    public GameObject Taken_passive_cards_slot_7;
    public GameObject Taken_passive_cards_slot_8;
    public GameObject Taken_passive_cards_slot_9;
    public GameObject Taken_passive_cards_slot_10;
    public GameObject Taken_passive_cards_slot_11;
    public GameObject Taken_passive_cards_slot_12;
    public GameObject Taken_passive_cards_slot_13;
    public GameObject Taken_passive_cards_slot_14;
    public GameObject Taken_passive_cards_slot_15;

    public GameObject Choice_screen_cover;
    public bool Choice_made = false;

    public GameObject titlescreen;


    public int Energy_per_turn_spend_counter;

    // starting bonus switches
    public bool Allowance = false;
    public bool Mean_parents = false;
    public bool Born_in_the_USA = false;
    public bool Antisocial = false;
    public bool Special = false;
    public bool Inheritance = false;
    public bool Good_genetics = false;
    public bool Intense_emotions = false;
    public bool Thick_skin = false;
    public bool Sensitive = false;
    public bool Risk_taker = false;
    public bool Spontaneous = false;
    public bool Thirsty_parents = false;
    public bool Gay = false;
    public bool Masochist = false;
    public bool Masochist_used = false;
    public bool Hard_worker = false;
    public bool Gifted = false;
    public bool Skinny = false;
    public bool Addictive_personality = false;


    public GameObject Start_bonus_card1;
    public GameObject Start_bonus_card2;


    public int Bully_bonus_damage;


    public List<string> Start_bonuses;

    public string Start_bonus_1;
    public string Start_bonus_2;
    public int Start_bonuses_given;

    public GameObject Energy_count_object;

    public GameObject Health_Slider;
    public GameObject Mental_Slider;
    public GameObject Financial_Slider;

    public AudioSource Punch;
    public AudioSource Mental_change;
    public AudioSource Financial_change;
    public AudioSource Health_change;


    public Button End_turn;

    public GameObject Punch_toggle; // the cards themselves
    public GameObject Block_toggle;


    public Thing_To_Be_Faced Thing_We_Currently_Facing; // this is a game object reference that is set through the list of objects we could be facing

    public List<Thing_To_Be_Faced> Things_to_be_faced_list;




    public GameObject It_is_what_it_is;
    public GameObject Hit_vape;
    public GameObject Only_fanse;
   



    //List of cards to activate, 
    public List<GameObject> List_of_cards; // all potential cards added to this list to be picked from at random
    public List<GameObject> List_of_all_cards_in_game; // same as list of cards, but we do not remove from this list as it is used for toggling and such

    // these are the choice cards, make sure they are not the display cards when adding passive cards
    //another note, only add these to the list creator once they have a valid reference in the inspector
    public GameObject card_1;
    public GameObject card_2;
    public GameObject card_3;
    public GameObject card_4;
    public GameObject card_5;
    public GameObject card_6;
    public GameObject card_7;
    public GameObject card_8;
    public GameObject card_9;
    public GameObject card_10;
    public GameObject card_11;
    public GameObject card_12;
    public GameObject card_13;
    public GameObject card_14;
    public GameObject card_15;
    public GameObject card_16;
    public GameObject card_17;
    public GameObject card_18;
    public GameObject card_19;
    public GameObject card_20;
    public GameObject card_21;
    public GameObject card_22;
    public GameObject card_23;
    public GameObject card_24;
    public GameObject card_25;
    public GameObject card_26;
    public GameObject card_27;
    public GameObject card_28;
    public GameObject card_29;
    public GameObject card_30;
    public GameObject card_31;
   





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


    //passive choice switches

    public bool Homeless = false;
    public bool Emotional_scarring = false;
    public bool Caffeine_addiction = false;
    public bool Learn_karate = false;
    public bool Become_gooner = false;
    public bool Capitalist = false;
    public bool Become_Capitalist = false;
    public bool Ambulance_chaser = false;
    public bool Copium_addict = false;
    public bool Copium_addict_used = false;
    public bool Homeless_emporer = false;
    public bool Eat_breakfast = false;
    public bool Taco_bell = false;
    public bool Looksmax = false;
    public bool Clean_house = false;
    public bool Alcohol_addiction = false;
    public bool Donate_to_streamer = false;
    public bool Get_rich_quick = false;
    public bool Video_game = false;
    public bool Youtuber = false;
    public bool Lemonade = false;
    public bool Bully = false;
    public bool Manic = false;
    public bool Passive_aggressive = false;
    public bool Sleepin = false;

    public int Mental_last_value;
    public int health_last_value;
    public int financial_last_value;


    void Start()            // create all things to be faced then add them to things to be faced list
    {
        Start_bonuses.Add(Start_bonus_1);
        Start_bonuses.Add(Start_bonus_2);
        Generate_starting_bonuses();

        Start_bonus_card1.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = Start_bonus_1;
        Start_bonus_card2.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = Start_bonus_2;


        Financial_Slider.GetComponent<Slider>().maxValue = Max_Health;
        Health_Slider.GetComponent<Slider>().maxValue = Max_Health;
        Mental_Slider.GetComponent<Slider>().maxValue = Max_Mental;

        List_creation_cleanup();        //adds all enemies and choice scenes to the to be faced list in order that they appear

        Thing_We_Currently_Facing = Things_to_be_faced_list[0]; // initializes the list


        foreach (GameObject card in List_of_all_cards_in_game) // add listener to all card toggles, we define what is called by the listener in oncardtoggled
        {
            GameObject captured = card;
            card.GetComponent<Toggle>().onValueChanged.AddListener(IsOn => On_card_toggled(captured, IsOn));
        }

        End_turn.onClick.AddListener(End_turn_action);
    }


    private void OnMouseDown()
    {
        if (titlescreen.activeInHierarchy)
        {
            titlescreen.SetActive(false);
            Start_bonus_card1.SetActive(false);
            Start_bonus_card2.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        CheckValue(Health, "health");
        CheckValue(Financial, "financial");
        CheckValue(Mental, "Mental");
        Energy_count_object.GetComponent<TextMeshProUGUI>().text = Energy.ToString() + "/" + Max_Energy.ToString();

        if (Manic && Energy_per_turn_spend_counter >= 5 ) { Mental += 5; Health += 5; Bonus_Damage_Independent += 2; }

        if(Copium_addict && !Copium_addict_used && Mental <=1) { Mental += 20; } //remember, if copium is active and shit we dont want to kill player when below 1 osadd shit to lose con
        // update health bars
        Update_health_values();

        if (Thing_We_Currently_Facing != null) // thing we are facing could be a choice screen or group of enemies or any scene
        {
            Fuckoff_massive_scene_control_switch(); // shows and hides things as needed, acts as scene controll without switching scenes
        }

        if(Mental <= 0|| Health <= 0 || Financial <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }



    }

    void CheckValue(int currentValue, string valuetocheck)
    {
        if(valuetocheck == "health")
        {
            if (currentValue != health_last_value)
            {
                Health_change.Play();
                health_last_value = currentValue;
            }
        }
        if (valuetocheck == "financial")
        {
            if (currentValue != financial_last_value)
            {
                Financial_change.Play();
                financial_last_value = currentValue;
            }
        }
        if (valuetocheck == "Mental")
        {
            if (currentValue != Mental_last_value)
            {
                Mental_change.Play();
                Mental_last_value = currentValue;
            }
        }

    }

    void On_card_toggled(GameObject Card, bool IsOn) // when a card is toggled, is it on? if it is then great 
    {
        if (IsOn)  // turn off other switches when we flip one, 
        {
            foreach(GameObject card in List_of_all_cards_in_game)
            {
                if(card != Card)
                {
                    card.GetComponent<Toggle>().isOn = false; // turn that bitch off if it is not the toggle we just flipped on
                }
            }
        }

        if(Card.GetComponent<Card_Value_Update>().Is_Choice == true) // if it is a choice that meants it is an option on screen so this will turn it into the thing you have choosen
        {
           Card.GetComponent<Card_Value_Update>().Is_Choice = false;
            Card.GetComponent<Card_Value_Update>().Was_choosen = true; // for differentiation when we are adding all the choices back to the list

            if (Card.GetComponent<Card_Value_Update>().Is_active_card)
            {
                Card.gameObject.transform.position = Card_slots[Slots_filled].gameObject.transform.position; // slot into next card slot
                Slots_filled += 1;
                Card.GetComponent<Toggle>().isOn = false; // de activate card so it doesn't say ready after you add it
                Taken_cards.Add(Card); // for now this is just used to hide the card during choice phases
            }

            else if (Card.GetComponent<Card_Value_Update>().Is_passive_card) // this is referencing the choice card, all display cards will not be choices
            {
                Card.gameObject.transform.position = new Vector2(-1000,1000); // move choice card tf out the way
                Card.GetComponent<Toggle>().isOn = false; // de activate card so it does not interfere with other stuff
                Card.SetActive(false); // hide it so it may not interfere with other things

                Taken_cards.Add(Card.GetComponent<Card_Value_Update>().Passive_slot_clone); // we want to show and hide the passive slot version on scene changes

                All_passive_slots[Number_of_taken_passives].SetActive(true); //show the slot now
                Card.GetComponent<Card_Value_Update>().Passive_slot_clone.transform.position = All_passive_slots[Number_of_taken_passives].transform.position; // move the slot clone itno position
                Number_of_taken_passives ++; 



            }
            Choice_made = true;
        }

    }

  

    void End_turn_action() // when happens fill energy and take incoming damage
    {
        Energy = Max_Energy;
        if (Alcohol_addiction && Mental > 0) { Mental -= 1; if (Youtuber) { Financial += 1; } if (Addictive_personality) { Mental -= 1; if (Youtuber) { Financial += 1; } } }
        if (Sleepin) { Energy -= 1; }
        if (Clean_house) { Mental += Turn_number; }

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
                            if (Masochist && !Masochist_used) { Health += 4; Masochist_used = true; }
                         
                        }
                        else if(Current_Block > incoming_damage)
                        {
                            Current_Block -= incoming_damage;
                        }

                        if(incoming_after_block >= 8 && Ambulance_chaser) { Financial += 8; if (Capitalist) { Mental += 1; } }
                        Health -= incoming_after_block; // same as above but with the damage values
                        break;

                    case 2:
                        int incoming_damage1 = Enemy.GetComponent<Enemy_Control>().Damage_value[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_value.Count];
                        int incoming_after_block1 = incoming_damage1 - Current_Mental_Block;

                        if (incoming_after_block1 < 0) { incoming_after_block = 0; }// so we dont heal the player for over blocking

                        if (Current_Block < incoming_damage1)
                        {
                            Current_Block = 0;
                            if (Youtuber) { Financial += 1; }
                        }
                        else if (Current_Block > incoming_damage1)
                        {
                            Current_Block -= incoming_damage1;
                        }

                        Mental -= incoming_after_block1; // same as above but with the damage values
                        break;

                    case 3:
                        int incoming_damage2 = Enemy.GetComponent<Enemy_Control>().Damage_value[(Turn_number - 1) % Enemy.GetComponent<Enemy_Control>().Damage_value.Count];
                        int incoming_after_block2 = incoming_damage2- Current_Financial_Block;

                        if (incoming_after_block2 < 0) { incoming_after_block = 0; }// so we dont heal the player for over blocking

                        if (Current_Block < incoming_damage2)
                        {
                            Current_Block = 0;
                        }
                        else if (Current_Block > incoming_damage2)
                        {
                            Current_Block -= incoming_damage2;
                        }

                        Financial -= incoming_after_block2; // same as above but with the damage values
                        break;

                }
            }
        }

        Turn_number++;
        if (Mean_parents) { Health -= 2;  }
        if (Sensitive) { Mental += 3; }
        Current_Financial_Block = 0;
        Current_Mental_Block = 0;
        Current_Block = 0; // do start of turn block stuff after this
        Masochist_used = false;

        foreach(GameObject activeenemy in Active_enemies)
        {
            if (Looksmax)
            {
                activeenemy.gameObject.GetComponent<Enemy_Control>().Call_looksmax();
            }
        }
 

        if (Caffeine_addiction) { Financial -= 2; if (Addictive_personality) { Financial -= 2; } }


        if(Financial < 10 && Homeless)
        {
            Current_Financial_Block += 2;
        }


        if (Thick_skin) { Current_Block += 1; }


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

    void Generate_starting_bonuses() // 
    {

        for (int i = 0; i < Start_bonus_number; i++)// give number of start bonuses based on bonus num
        {

            int temp = Random.Range(1, 20);

            switch (temp)
            {
                case 1: // implemented
                    Health = Max_Health; // good healthcare
                    Mental = Max_Mental;
                    Start_bonuses[Start_bonuses_given] = "good healthcare start full health";
                    Start_bonuses_given++;
                    break;

                case 2:  // implemented // meat shield
                    Health += 15;
                    Start_bonuses[Start_bonuses_given] = "meat shield +15 health";
                    Start_bonuses_given++;
                    break;

                case 3:  // implemented
                    Financial += 10; //rich parents
                    Start_bonuses[Start_bonuses_given] = "rich parents +10 starting money";
                    Start_bonuses_given++;
                    break;

                case 4: //done
                    Spontaneous = true; // gain between -2 and +3 bonus damage on your punches
                    Start_bonuses[Start_bonuses_given] = "Spontaneous gain between -2 and +3 bonus damage on your punches";
                    Start_bonuses_given++;
                    break;

                case 5://done
                    Mean_parents = true; // mean parents -2 health per combat. punches deal 2 bonus damage
                    Start_bonuses[Start_bonuses_given] = "mean parents -2 health per combat. punches deal 2 bonus damage";
                    Start_bonuses_given++;
                    Punch_Bonus_Damage += 2;
                    break;

                case 6:
                    /*
                Born_in_the_USA = true; // born in the usa. give the player a one time use insta kill gun
                Start_bonuses[Start_bonuses_given] = "start full health";
                Start_bonuses_given++;
                     */
                    break;

            case 7:
                /*
               Antisocial = true; //Antisocial: start combats with 1 extra energy, start human combats with -1 energy, just check the facinglist value, if it matches a human and the turn is 1 
               Start_bonuses[Start_bonuses_given] = "start full health";
               Start_bonuses_given++;
                    */
                    break;

               case 8://done
                   Special = true; // Special: attacking gives 1 mental block
                   Start_bonuses[Start_bonuses_given] = "Special: attacking gives 1 mental block";
                   Start_bonuses_given++;
                   break;

               case 9:
                   /*
                  Inheritance = true; // inheritance: after challenge 9 gain 25 dollars
                  Start_bonuses[Start_bonuses_given] = "start full health";
                  Start_bonuses_given++;
                   */
                    break;

               case 10://done
                   Good_genetics = true; // Good Genetics: punches deal 1 more damage
                   Start_bonuses[Start_bonuses_given] = "Good Genetics: punches deal 1 more damage";
                   Start_bonuses_given++;
                    Punch_Bonus_Damage += 1;
                   break;

               case 11:
                   /*
                   Intense_emotions = true; //+1mental when gaining mental, -1 mental when taking mental damage
                   Start_bonuses[Start_bonuses_given] = "start full health";
                   Start_bonuses_given++;
                   */
                    break;

                case 12: // done
                    Sensitive = true; //Sensitive: Heal 3 mental per combat
                    Start_bonuses[Start_bonuses_given] = "Sensitive: Heal 3 mental per combat";
                    Start_bonuses_given++;
                    break;

                case 13://done
                    Thick_skin = true; // Thick skin: gives 1 physical block per turn
                    Start_bonuses[Start_bonuses_given] = "Thick skin: gives 1 physical block per turn";
                    Start_bonuses_given++;
                    break;

                case 14:
                    /*
                    Risk_taker = true;//Risk taker: when below 10 health increase all damage dealt by 50%
                    */
                    break;

                case 15:
                    /*
                    Thirsty_parents = true; // Thirsty parents: starting mental - 10, Money gained during slavery is doubled
                    */
                    break;

                case 16:
                    /*
                    Gay = true; //gay, while above 30 mental gain a 2hp shield every turn
                    */
                    break;

                case 17: // done
                    Masochist = true; // Masochist: gain 4 hp the first time you take physical damage each combat
                    Start_bonuses[Start_bonuses_given] = "Masochist: gain 4 hp the first time you take physical damage each combat";
                    Start_bonuses_given++;
                    break;

                case 18:
                    /*
                    Gifted = true; // Gifted: when gaining mental, gain 1 more
                    Start_bonuses[Start_bonuses_given] = "Sensitive: Heal 3 mental per combat";
                    Start_bonuses_given++;
                    */
                    break;

                case 19:
                    /*
                    Skinny = true;//Skinny: -10 max hp and current hp, start combats with 2 extra energy     (needsif statement for if this effects current health) 
                    */
                    break;

                case 20: 
                    Addictive_personality = true; // Addictive_personality: all addiction related choices have 2x the upsides and downsides
                    Start_bonuses[Start_bonuses_given] = "Addictive_personality: all addiction related choices have 2x the upsides and downsides";
                    Start_bonuses_given++;
                    break;
            }
        }
    }


    void Passive_item_toggleboard(string Passive_card_name)
    {
        switch (Passive_card_name)
        {
            case "Homeless card": //Become Homeless: While below 10 financial gain a 2 financial shield per turn
                Homeless = true; //done
                break;

            case "Emotional scarring card": //If you take mental damage during your turn, gain 2 mental shield
                Emotional_scarring = true; //remember
                break;

            case "Caffeine addiction card": //Start each combat with 2 more energy, Lose 2 financial per combat
                Caffeine_addiction = true;  // done
                break;

            case "Learn karate card": //Double all bonus punch damage
                Learn_karate = true;//done
                Punch_Bonus_Damage *= 2;
                break;

            case "Gooning addiction card": //Start fights with 1 less energy and heal 4 mental, cranking hog yields double mental    side note this does count as an addiction
                Become_gooner = true;
                break;

            case "Capitalist card": //Whenever you gain money, gain 1 mental
                Capitalist = true;//remember
                break;

            case "Ambulance chaser card": //Whenever you take more than 8 damage from a physical attack, gain 8 dollars
                Ambulance_chaser = true; //done
                break;

            case "Copium addict card": //The first time you would fall below 1 mental, gain 20. 
                Copium_addict = true;  //done
                break;

            case "Homeless emporer card": //Deal 2 more damage with anything except your punch
                Homeless_emporer = true; //done
                Bonus_Damage_Independent += 2;
                Punch_Bonus_Damage -= 2; // to account for buff accidentally given
                
                break;

            case "Eat breakfast card": //Start combats with 1 extra energy
                Eat_breakfast = true; // done
                break;

            case "Travel card": //Instantly gain 15 mental and lose 5 money
                Financial -= 5; //done
                Mental += 15;
                break;

            case "Eat Taco Bell card": //instantly gain 15 mental, lose 1 hp per fight 
                Mental += 15; //done
                Taco_bell = true;
                break;

            case "Get bbl card": // punches deal 2 bonus damage for each 10 hp you have currently
                Punch_Bonus_Damage += (Health / 10); //done
                break;

            case "Looksmax card": //if your hp is higher than the enemies, mog them to death (deal 5 damage per turn)
                Looksmax = true; //done
                break;

            case "Sleep in card": //-1 energy every turn, gain 5 bonus damage on all attacks
                Sleepin = true; // done
                Bonus_Damage_Independent += 5; 
                break;

            case "Clean your house card": //-20 mental, gain mental equal to the turn number every turn
                Mental -= 20; // done
                if (Youtuber) { Financial += 1; }
                Clean_house = true;
                break;

            case "Alchohol addiction card": // Your mental can go to -20 before losing, if your mental is above 0 take 1 mental damage per turn
                Alcohol_addiction = true; // remember
                break;

            case "Donate to streamer card": //lose all but 1 financial, if you lose more than 30 all outgoing damage is doubled
                if(Financial > 30) { Punch_Damage *= 2; Bonus_Damage_Independent *= 2; } // done
                Financial -= (Financial - 1);
                
                Donate_to_streamer = true;
                break;

            case "Buy get rich quick course": //-15 financial, gain 1 financial whenever you hit and enemy
                Financial -= 15; // done
                Get_rich_quick = true;
                break;


            case "Video Game addicion card": //+5 mental per combat, -2 financial per combat
                Video_game = true; // done
                break;

            case "Go gambling card": //-10 financial, random payout done
                int gamble = Random.Range(0, 100); // done
                if(gamble < 11)
                {
                    Financial += 1;
                    //play loser sound
                }
                if(gamble > 10 && gamble < 40)
                {
                    Financial += 10;
                }
                if(gamble > 39 && gamble < 90)
                {
                    Financial += 20;
                }
                if (gamble > 89)
                {
                    Financial += 50;
                    
                }
                break;

            case "Youtuber card": //Whenever you take mental damage, gain 1 financial
                Youtuber = true; // remember
                break;

            case "Lemonade Stand card": //Gain 4 financial per combat
                Lemonade = true;//done
                break;

            case "Sell kidney card": //lose 3 health, gain 30 financial
                Health -= 3;//done
                if (Youtuber) { Financial += 1; if (Capitalist) { Mental += 1; } }
                Financial += 30;
                if (Capitalist) { Mental += 1; }
                break;

            case "Bully card"://gain + 1 bonus punch damage this fight every time you attack
                Bully = true; // done
                break;

            case "Manic episode card": //if you spend 5 or more energy in a turn, gain 5 mental, 5 health, and 2 permanent bonus damage
                Manic = true; // remember
                break;

            case "Passive_aggressive card": //Whenever you lose mental, health, or financial on your turn. gain 2 bonus damage this turn
                Passive_aggressive = true; //remember for active cardsa especially
                break;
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

        // all the cards added to the card list 

        List_of_cards.Add(card_1); //list of cards is the list of cards available to choose from that can be changed when we pick a card it is removed from the list
        List_of_cards.Add(card_2);
        List_of_cards.Add(card_3);
        List_of_cards.Add(card_4);
        List_of_cards.Add(card_5);
        List_of_cards.Add(card_6);
        List_of_cards.Add(card_7);
        List_of_cards.Add(card_8);
        List_of_cards.Add(card_9);
        List_of_cards.Add(card_10);
        List_of_cards.Add(card_11);
        List_of_cards.Add(card_12);
        List_of_cards.Add(card_13);
        List_of_cards.Add(card_14);
        List_of_cards.Add(card_15);
        List_of_cards.Add(card_16);
        List_of_cards.Add(card_17);
        List_of_cards.Add(card_18);
        List_of_cards.Add(card_19);
        List_of_cards.Add(card_20);
        List_of_cards.Add(card_21);
        List_of_cards.Add(card_22);
        List_of_cards.Add(card_23);
        List_of_cards.Add(card_24);
        List_of_cards.Add(card_25);
        List_of_cards.Add(card_26);
        List_of_cards.Add(card_27);
        List_of_cards.Add(card_28);
        List_of_cards.Add(card_29);
        List_of_cards.Add(card_30);
        List_of_cards.Add(card_31);
       



        // also add them here 
        Debug.Log("start");
        List_of_all_cards_in_game.Add(Punch_toggle); // list of all cards in game is the list of every card no matter what, this is for toggle control and flipping all switches off
        List_of_all_cards_in_game.Add(Block_toggle);
        List_of_all_cards_in_game.Add(card_1);
        List_of_all_cards_in_game.Add(card_2);
        List_of_all_cards_in_game.Add(card_3);
        List_of_all_cards_in_game.Add(card_4);
        List_of_all_cards_in_game.Add(card_5);
        List_of_all_cards_in_game.Add(card_6);
        List_of_all_cards_in_game.Add(card_7);
        List_of_all_cards_in_game.Add(card_8);
        List_of_all_cards_in_game.Add(card_9);
        List_of_all_cards_in_game.Add(card_10);
        List_of_all_cards_in_game.Add(card_11);
        List_of_all_cards_in_game.Add(card_12);
        List_of_all_cards_in_game.Add(card_13);
        List_of_all_cards_in_game.Add(card_14);
        List_of_all_cards_in_game.Add(card_15);
        List_of_all_cards_in_game.Add(card_16);
        List_of_all_cards_in_game.Add(card_17);
        List_of_all_cards_in_game.Add(card_18);
        List_of_all_cards_in_game.Add(card_19);
        List_of_all_cards_in_game.Add(card_20);
        List_of_all_cards_in_game.Add(card_21);
        List_of_all_cards_in_game.Add(card_22);
        List_of_all_cards_in_game.Add(card_23);
        List_of_all_cards_in_game.Add(card_24);
        List_of_all_cards_in_game.Add(card_25);
        List_of_all_cards_in_game.Add(card_26);
        List_of_all_cards_in_game.Add(card_27);







        Debug.Log("finish");



        // all the card slot and choice positions for moving stuff
        Card_choice_slots.Add(Card_choice_slot_1);
        Card_choice_slots.Add(Card_choice_slot_2);
        Card_choice_slots.Add(Card_choice_slot_3);
        Card_choice_slots.Add(Card_choice_slot_4);

        Card_slots.Add(Card_slot_1);
        Card_slots.Add(Card_slot_2);
        Card_slots.Add(Card_slot_3);
        Card_slots.Add(Card_slot_4);


        All_passive_slots.Add(Taken_passive_cards_slot_1);
        All_passive_slots.Add(Taken_passive_cards_slot_2);
        All_passive_slots.Add(Taken_passive_cards_slot_3);
        All_passive_slots.Add(Taken_passive_cards_slot_4);
        All_passive_slots.Add(Taken_passive_cards_slot_5);
        All_passive_slots.Add(Taken_passive_cards_slot_6);
        All_passive_slots.Add(Taken_passive_cards_slot_7);
        All_passive_slots.Add(Taken_passive_cards_slot_8);
        All_passive_slots.Add(Taken_passive_cards_slot_9);
        All_passive_slots.Add(Taken_passive_cards_slot_10);
        All_passive_slots.Add(Taken_passive_cards_slot_11);
        All_passive_slots.Add(Taken_passive_cards_slot_12);
        All_passive_slots.Add(Taken_passive_cards_slot_13);
        All_passive_slots.Add(Taken_passive_cards_slot_14);
        All_passive_slots.Add(Taken_passive_cards_slot_15);


    }


    void Fuckoff_massive_scene_control_switch()  // called every frame, spawns, changes actions of, and kills enemies depending on the facing object and turn number
    {
            switch (Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing)) // what is the index of the thing we are currently facing. use this information to create the scenes
            {
                case 0: // if it is the bees
                Enemy_spawn_and_death_simplifier(Bees);
                    break;

                case 1: // the first choice screen
                Choice_screen_action_cleanup(); // contains everything involving the choice screen
                break;

                case 2: // if it is Timeout
                Enemy_spawn_and_death_simplifier(Timeout);
                break;

                case 3:
                Choice_screen_action_cleanup();
                break;

                case 4:// if it is The_Goose
                Enemy_spawn_and_death_simplifier(The_Goose);
                break;

                case 5:
                Choice_screen_action_cleanup();
                break;

                case 6:// if it is Bulllies
                Enemy_spawn_and_death_simplifier(Bulllies);
                break;

                case 7:
                Choice_screen_action_cleanup();
                break;

                case 8:// if it is Slavery
                Enemy_spawn_and_death_simplifier(Slavery);
                break;

                case 9:
                Choice_screen_action_cleanup();
                break;

                case 10:// if it is College
                Enemy_spawn_and_death_simplifier(College);
                break;

                case 11:
                Choice_screen_action_cleanup(); 
                break;

                case 12:// if it is Taxes
                Enemy_spawn_and_death_simplifier(Taxes);
                break;

                case 13:
                Choice_screen_action_cleanup();
                break;

                case 14:// if it is Depression
                Enemy_spawn_and_death_simplifier(Depression);
                break;

                case 15:
                Choice_screen_action_cleanup();
                break;

                case 16:// if it is Slavery_plus
                Enemy_spawn_and_death_simplifier(Slavery_plus);
                break;

                case 17:
                Choice_screen_action_cleanup();
                break;

                case 18:
                Enemy_spawn_and_death_simplifier(Ball_and_chain);
                break;

                case 19:
                Choice_screen_action_cleanup();
                break;

                case 20:// if it is Kids
                Enemy_spawn_and_death_simplifier(Kids);
                break;

                case 21:
                Thing_We_Currently_Facing = Things_to_be_faced_list[(Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing) + 1)]; // will swap to the end win screen
                break;

            }
    }
    
    void Choice_screen_action_cleanup()
    {
        if (!Choice_screen_cover.activeInHierarchy) // only do this once then after choice made the cover screen will de activate but the switch will move on to case to first
        {
            foreach(GameObject card in Taken_cards)
            {
                card.SetActive(false);
            }

            Choice_screen_cover.SetActive(true);
            Card_choice_slots_parent.SetActive(true);


            for (int i = 0; i < 4; i++)
            {
                int Card_Choice = Random.Range(0, List_of_cards.Count - 1); // choose random card from list of cards

                List_of_cards[Card_Choice].transform.position = Card_choice_slots[i].transform.position; // move card to choice slot
                List_of_cards[Card_Choice].SetActive(true); // make it visible and clickable
                List_of_cards[Card_Choice].gameObject.GetComponent<Card_Value_Update>().Is_Choice = true; // is choice will be so that we can click it and have the behavior be different from when we own it

                Temp_choices_card_reference_holder.Add(List_of_cards[Card_Choice]);

                List_of_cards.RemoveAt(Card_Choice); // remove the card choosen as a possible pull from the list. if it is not choosen then add it back to the list afterwards
            }
        }

        if (Choice_made) // add back the temp taken away choice cards and clear the temp list
        {
            Choice_made = false; // reset for next choosing faze
            Choice_screen_cover.SetActive(false);
            Card_choice_slots_parent.SetActive(false);

            foreach (GameObject card in Temp_choices_card_reference_holder)
            {
                if (!card.gameObject.GetComponent<Card_Value_Update>().Was_choosen) // if we took the card do not add it back to the pool
                {
                    List_of_cards.Add(card); // this is where we add the card to the list again
                    card.gameObject.SetActive(false);
                    card.gameObject.transform.position = new Vector2(-1000, 1000); // move out the way
                }


                else if (card.gameObject.GetComponent<Card_Value_Update>().Was_choosen) //veryimportant
                {
                    Passive_item_toggleboard(card.name); // the name of the parent object of the card, depending on this we will flip a desired bool and or activate other effects
                }


            }

            Temp_choices_card_reference_holder.Clear();

            foreach (GameObject card in Taken_cards) // at the beggining we hid all our taken cards, now we will change to the next combat screen and display them again
            {
                    card.SetActive(true);
            }

            Thing_We_Currently_Facing = Things_to_be_faced_list[(Things_to_be_faced_list.IndexOf(Thing_We_Currently_Facing) + 1)]; //face next thing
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
            if (Sleepin) { Energy -= 1; }
            if (Caffeine_addiction) { Energy += 2; if (Addictive_personality) { Energy += 2; } } 
            if (Eat_breakfast) { Energy += 1; }
            if (Taco_bell) { Health -= 1; }
            if (Video_game) { Financial -= 2; Mental += 5; if (Addictive_personality) { Financial -= 2; Mental += 5; } }
            if (Lemonade) { Financial += 4; if (Capitalist) { Mental += 1; } }
            Punch_Bonus_Damage -= Bully_bonus_damage;
            Bully_bonus_damage = 0;
            Deselect_all_cards();

            Debug.Log(Enemy_object.name + "ded lol");
        }
    }


    void Deselect_all_cards() // for when we switch to the choice screen or whatever
    {
        Punch_toggle.GetComponent<Toggle>().isOn = false;

        Block_toggle.GetComponent<Toggle>().isOn = false;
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

