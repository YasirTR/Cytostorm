using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "diger/DataBase")]

public class DataBase : ScriptableObject
{
    public List<int> lvlcost,lvl,specialcards;
    [TextArea(3, 10)]
    public List<string> description,Names;
    public List<Sprite> sprites;
}
