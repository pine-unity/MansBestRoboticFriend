using System.Collections;
using System.Collections.Generic;

public class Action
{
    public string name;
    public int praises;
    public int scolds;

    // create a new Action object for every possible action in the game
    // (e.g. kick, lay, etc.)
    public Action(string name)
    {
        this.name = name;
        praises = 0;
        scolds = 0;
    }

    public void addPraise()
    {
        praises++;
    }

    public void addScold()
    {
        scolds++;
    }

}
