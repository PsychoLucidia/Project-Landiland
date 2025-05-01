using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DataGenerator : MonoBehaviour
{
    [SerializeField] LikeData like1;
    [SerializeField] LikeData like2;
    [SerializeField] LikeData like3;

    [SerializeField] TextMeshProUGUI like1Text;
    [SerializeField] TextMeshProUGUI like2Text;
    [SerializeField] TextMeshProUGUI like3Text;

    [ContextMenu("Generate Data")]
    public void GenerateData()
    {
        var manager = NPCDataManager.Instance;

        LikeData[] likes = { like1, like2, like3 };
        List<LikeData> selectedLikes = new List<LikeData>();

        for (int i = 0; i < 3; i++)
        {
            do
            {
                likes[i] = manager.GetLikeData();
            }
            while (selectedLikes.Contains(likes[i]));

            selectedLikes.Add(likes[i]);

            switch (i)
            {
                case 0:
                    like1 = likes[i];
                    break;
                case 1:
                    like2 = likes[i];
                    break;
                case 2:
                    like3 = likes[i];
                    break;
            }
        }

        like1Text.text = "Like 1: " + like1.like;
        like2Text.text = "Like 2: " + like2.like;
        like3Text.text = "Like 3: " + like3.like;
    }


}
