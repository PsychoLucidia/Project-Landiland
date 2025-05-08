using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SimulationHandler : MonoBehaviour
{
    public static SimulationHandler Instance;

    [SerializeField] NPCMatchHolder _currentMatchHolder;

    [SerializeField] SimulationParts _currentPart;

    [SerializeField] List<int> _results = new();

    [SerializeField] Sprite[] _successSprites;
    [SerializeField] Sprite[] _failSprites;
    
    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(this); }
    }

    void Start()
    {
        EventsManager.Instance.gameEvents.UpdateSimulationPart(SimulationParts.Prepare);
    }

    void OnEnable()
    {
        EventsManager.Instance.gameEvents.OnUpdateSimulationPart += SetCurrentPart;
    }

    void OnDisable()
    {
        EventsManager.Instance.gameEvents.OnUpdateSimulationPart -= SetCurrentPart;
    }

    void OnDestroy()
    {
        EventsManager.Instance.gameEvents.OnUpdateSimulationPart -= SetCurrentPart;
    }

    void SetCurrentPart(SimulationParts part)
    {
        _currentPart = part;

        switch (part)
        {
            case SimulationParts.Prepare:
                EPrepareState();
                break;
            case SimulationParts.Start:
                EStartState();
                break;
            case SimulationParts.Compare:
                ECompareState();
                break;
            case SimulationParts.End:
                EEndState();
                break;
            case SimulationParts.Results:
                EResultState();
                break;
        }
    }

    void EPrepareState()
    {
        StartCoroutine(PrepareCor());
    }

    IEnumerator PrepareCor()
    {
        _currentMatchHolder = NPCRegistry.Instance.RemoveFromMatches();
        yield return new WaitForSeconds(2f);
        EventsManager.Instance.gameEvents.UpdateSimulationPart(SimulationParts.Compare);
    }

    void EStartState()
    {
        StartCoroutine(StartCor());
    }

    IEnumerator StartCor()
    {
        _currentMatchHolder = NPCRegistry.Instance.RemoveFromMatches();
        yield return new WaitForSeconds(0.5f);
        EventsManager.Instance.gameEvents.UpdateSimulationPart(SimulationParts.Compare);
    }

    void ECompareState()
    {
        StartCoroutine(CompareCor());
    }

    IEnumerator CompareCor()
    {
        int total = 0;

        total += CompareRace();
        total += CompareRaceTwo();
        total += CompareBodyType();
        total += CompareBodyTypeTwo();
        total += CompareLikes();
        total += CompareLikesTwo();

        _results.Add(total);

        EventsManager.Instance.gameEvents.SendDateComparison(_currentMatchHolder.data1, _currentMatchHolder.data2);

        yield return new WaitForSeconds(2f);

        if (total >= 0)
        {
            EventsManager.Instance.gameEvents.DateSuccess(_successSprites[Random.Range(0, _successSprites.Length)]);
        }
        else if (total < 0)
        {
            EventsManager.Instance.gameEvents.DateFailed(_failSprites[Random.Range(0, _failSprites.Length)]);
        }

        yield return new WaitForSeconds(2f);
        EventsManager.Instance.gameEvents.UpdateSimulationPart(SimulationParts.End);
    }

    void EEndState()
    {
        StartCoroutine(EndCor());
    }

    IEnumerator EndCor()
    {
        yield return new WaitForSeconds(0.5f);

        if (NPCRegistry.Instance.NPCMatchesCount > 0)
        {
            EventsManager.Instance.gameEvents.UpdateSimulationPart(SimulationParts.Start);
        }
        else
        {
            EventsManager.Instance.gameEvents.UpdateSimulationPart(SimulationParts.Results);
        }
    }

    void EResultState()
    {
        StartCoroutine(ResultsCor());
    }

    IEnumerator ResultsCor()
    {
        EventsManager.Instance.gameEvents.ShowReputationText(true);

        int loopCount = _results.Count;
        for (int i = 0; i < loopCount; i++)
        {
            int result = _results[0];
            _results.RemoveAt(0);
            GameManager.Instance.SetReputation(result);
            yield return new WaitForSeconds(0.5f);
        }

        yield return new WaitForSeconds(2f);

        if (GameManager.Instance.reputation > 0)
        {
            yield return new WaitForSeconds(2f);
            GameSceneManager.Instance.LoadSceneAsync("Typing");
            EventsManager.Instance.gameEvents.NextLevel();
        }
        else
        {
            EventsManager.Instance.gameEvents.GameStateChanged(GameState.GameOver);
            EventsManager.Instance.gameEvents.ShowReputationText(false);
        }
    }

    int CompareRace()
    {
        if (_currentMatchHolder.data1.preferredRace == _currentMatchHolder.data2.race) { return 8; }
        else
        {
            List<string> otherRaces1 = new(_currentMatchHolder.data2.otherPreferredRaces);
            if (otherRaces1.Contains(_currentMatchHolder.data1.preferredRace)) { return 5; }
            else { return -2; }
        }
    }

    int CompareRaceTwo()
    {
        if (_currentMatchHolder.data2.preferredRace == _currentMatchHolder.data1.race) { return 8; }
        else
        {
            List<string> otherRaces2 = new(_currentMatchHolder.data1.otherPreferredRaces);
            if (otherRaces2.Contains(_currentMatchHolder.data2.preferredRace)) { return 5; }
            else { return -2; }
        }
    }

    int CompareBodyType()
    {
        if (_currentMatchHolder.data1.gotPreferredBodyType.Equals("Masculine"))
        {
            if (_currentMatchHolder.data2.gotPreferredBodyType.Equals("Feminine")) { return 5; }
            else { return -2; }
        }
        else if (_currentMatchHolder.data1.gotPreferredBodyType.Equals("Feminine"))
        {
            if (_currentMatchHolder.data2.gotPreferredBodyType.Equals("Masculine")) { return 5; }
            else { return -2; }
        }
        else if (_currentMatchHolder.data1.gotPreferredBodyType.Equals("Androgynous"))
        {
            if (_currentMatchHolder.data2.gotPreferredBodyType.Equals("Androgynous")) { return 8; }
            else if (_currentMatchHolder.data2.gotPreferredBodyType.Equals("Feminine") || _currentMatchHolder.data2.gotPreferredBodyType.Equals("Masculine")) { return 3; }
        }
        return 0;
    }

    int CompareBodyTypeTwo()
    {
        if (_currentMatchHolder.data2.gotPreferredBodyType.Equals("Masculine"))
        {
            if (_currentMatchHolder.data1.gotPreferredBodyType.Equals("Feminine")) { return 3; }
            else { return -2; }
        }
        else if (_currentMatchHolder.data2.gotPreferredBodyType.Equals("Feminine"))
        {
            if (_currentMatchHolder.data1.gotPreferredBodyType.Equals("Masculine")) { return 3; }
            else { return -2; }
        }
        else if (_currentMatchHolder.data2.gotPreferredBodyType.Equals("Androgynous"))
        {
            if (_currentMatchHolder.data1.gotPreferredBodyType.Equals("Androgynous")) { return 5; }
            else if (_currentMatchHolder.data1.gotPreferredBodyType.Equals("Feminine") || _currentMatchHolder.data1.gotPreferredBodyType.Equals("Masculine")) { return 3; }
        }
        return 0;
    }

    int CompareLikes()
    {
        int thisTotal = 0;

        List<string> like1 = new();
        List<string> like2 = new();
        bool isSame = false;

        like1.Add(_currentMatchHolder.data1.like1);
        like2.Add(_currentMatchHolder.data2.like1);
        like1.Add(_currentMatchHolder.data1.like2);
        like2.Add(_currentMatchHolder.data2.like2);
        like1.Add(_currentMatchHolder.data1.like3);
        like2.Add(_currentMatchHolder.data2.like3);

        foreach (string like in like1)
        {
            if (like2.Contains(like))
            {
                thisTotal += 8;
                isSame = true;
            }
        }

        if (!isSame)
        {
            thisTotal -= 6;

            List<string> otherLikes1 = new List<string>(_currentMatchHolder.data2.otherLikes1);
            if (otherLikes1.Contains(_currentMatchHolder.data1.like1)) { thisTotal += 3; }
            else
            {
                thisTotal -= 1;
            }

            List<string> otherLikes2 = new List<string>(_currentMatchHolder.data2.otherLikes2);
            if (otherLikes2.Contains(_currentMatchHolder.data1.like2)) { thisTotal += 3; }
            else
            {
                thisTotal -= 1;
            }

            List<string> otherLikes3 = new List<string>(_currentMatchHolder.data2.otherLikes3);
            if (otherLikes3.Contains(_currentMatchHolder.data1.like3)) { thisTotal += 3; }
            else
            {
                thisTotal -= 1;
            }
        }

        return thisTotal;
    }

    int CompareLikesTwo()
    {
        int thisTotal = 0;

        List<string> like1 = new();
        List<string> like2 = new();
        bool isSame = false;

        like1.Add(_currentMatchHolder.data2.like1);
        like2.Add(_currentMatchHolder.data1.like1);
        like1.Add(_currentMatchHolder.data2.like2);
        like2.Add(_currentMatchHolder.data1.like2);
        like1.Add(_currentMatchHolder.data2.like3);
        like2.Add(_currentMatchHolder.data1.like3);

        foreach (string like in like1)
        {
            if (like2.Contains(like))
            {
                thisTotal += 8;
                isSame = true;
            }
        }

        if (!isSame)
        {
            thisTotal -= 6;

            List<string> otherLikes1 = new List<string>(_currentMatchHolder.data1.otherLikes1);
            if (otherLikes1.Contains(_currentMatchHolder.data2.like1)) { thisTotal += 3; }
            else
            {
                thisTotal -= 1;
            }

            List<string> otherLikes2 = new List<string>(_currentMatchHolder.data1.otherLikes2);
            if (otherLikes2.Contains(_currentMatchHolder.data2.like2)) { thisTotal += 3; }
            else
            {
                thisTotal -= 1;
            }

            List<string> otherLikes3 = new List<string>(_currentMatchHolder.data1.otherLikes3);
            if (otherLikes3.Contains(_currentMatchHolder.data2.like3)) { thisTotal += 3; }
            else
            {
                thisTotal -= 1;
            }
        }

        return thisTotal;
    }
}
