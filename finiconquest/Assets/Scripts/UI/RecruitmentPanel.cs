using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RecruitmentPanel : MonoBehaviour
{
    [Header("Unit Data")]
    public UnitData infantryData;
    public UnitData archerData;
    public UnitData cavalryData;

    [Header("Lane Selection (0=North, 1=Center, 2=South)")]
    private int _selectedLane = 1;

    [Header("Lane Buttons")]
    public Button[] laneButtons;
    public Color selectedLaneColor = Color.green;
    public Color normalLaneColor = Color.white;

    [Header("Unit Buttons")]
    public Button infantryButton;
    public Button archerButton;
    public Button cavalryButton;
    public TextMeshProUGUI infantryCostText;
    public TextMeshProUGUI archerCostText;
    public TextMeshProUGUI cavalryCostText;

    void Start()
    {
        if (infantryData != null && infantryCostText != null)
            infantryCostText.text = $"{infantryData.goldCost}g";
        if (archerData != null && archerCostText != null)
            archerCostText.text = $"{archerData.goldCost}g";
        if (cavalryData != null && cavalryCostText != null)
            cavalryCostText.text = $"{cavalryData.goldCost}g";

        SelectLane(1);
    }

    public void SelectLane(int lane)
    {
        _selectedLane = lane;
        for (int i = 0; i < laneButtons.Length; i++)
        {
            var img = laneButtons[i].GetComponent<Image>();
            if (img != null) img.color = (i == lane) ? selectedLaneColor : normalLaneColor;
        }
    }

    public void SpawnInfantry() => Spawn(infantryData);
    public void SpawnArcher()   => Spawn(archerData);
    public void SpawnCavalry()  => Spawn(cavalryData);

    void Spawn(UnitData data)
    {
        if (data == null) return;
        if (!GameStateManager.Instance.IsPlaying()) return;
        UnitSpawner.Instance.TrySpawnPlayerUnit(data, _selectedLane);
    }
}
