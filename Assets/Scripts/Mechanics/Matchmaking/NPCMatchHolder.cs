using UnityEngine;

[System.Serializable]
public class NPCMatchHolder
{
    public NPCData data1;
    public NPCData data2;

    public NPCMatchHolder(NPCData data1, NPCData data2)
    {
        this.data1 = data1;
        this.data2 = data2;
    }
}
