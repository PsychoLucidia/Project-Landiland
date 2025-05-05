using System;
using UnityEngine;
using UnityEngine.UI;

public class GameEvents
{
    public event Action<PauseState> OnGamePause;
    public void GamePause(PauseState pauseState) => OnGamePause?.Invoke(pauseState);
    public event Action<GameState> OnGameStateChanged;
    public void GameStateChanged(GameState gameState) => OnGameStateChanged?.Invoke(gameState);
    public event Action OnNextLevel;
    public void NextLevel() => OnNextLevel?.Invoke();

    // Typing Game Events
    public event Action<string> OnInputfieldTextChanged;
    public void InputfieldTextChanged(string text) => OnInputfieldTextChanged?.Invoke(text);
    public event Action<string> OnWordCompleted;
    public void WordCompleted(string word) => OnWordCompleted?.Invoke(word);
    public event Action<string> OnWordMissed;
    public void WordMissed(string word) => OnWordMissed?.Invoke(word);
    public event Action<NPCData> OnUpdateNPCData;
    public void UpdateNPCData(NPCData npcData) => OnUpdateNPCData?.Invoke(npcData);
    public event Action<InterviewParts> OnUpdateInterviewPart;
    public void UpdateInterviewPart(InterviewParts part) => OnUpdateInterviewPart?.Invoke(part);

    // Matchmaking Game Events
    public event Action<bool> OnButtonToggle;
    public void ButtonToggle(bool toggle) => OnButtonToggle?.Invoke(toggle);
    public event Action<bool> OnShowMatchmakingUI;
    public void ShowMatchmakingUI(bool show) => OnShowMatchmakingUI?.Invoke(show);
    public event Action<MatchmakingParts> OnUpdateMatchmakingPart;
    public void UpdateMatchmakingPart(MatchmakingParts part) => OnUpdateMatchmakingPart?.Invoke(part);

    // Simulation Game Events
    public event Action<SimulationParts> OnUpdateSimulationPart;
    public void UpdateSimulationPart(SimulationParts part) => OnUpdateSimulationPart?.Invoke(part);
    public event Action<Sprite> OnDateSuccess;
    public void DateSuccess(Sprite image) => OnDateSuccess?.Invoke(image);
    public event Action<Sprite> OnDateFailed;
    public void DateFailed(Sprite image) => OnDateFailed?.Invoke(image);
    public event Action<NPCData, NPCData> OnSendDateComparison;
    public void SendDateComparison(NPCData npc1, NPCData npc2) => OnSendDateComparison?.Invoke(npc1, npc2);
    public event Action<bool> OnShowReputationText;
    public void ShowReputationText(bool show) => OnShowReputationText?.Invoke(show);
}
