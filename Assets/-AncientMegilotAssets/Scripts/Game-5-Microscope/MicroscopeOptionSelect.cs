using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MicroscopeOptionSelect : OptionSelectBase
{
    [Header("Microscope Select UI")]
    [SerializeField] protected Image _scrollImage;
    [SerializeField] protected TextMeshProUGUI _optionHeaderNumber;
    [SerializeField] protected TextMeshProUGUI _optionSiteName;
    [SerializeField] protected TextMeshProUGUI _optionHandWritingName;
    [SerializeField] protected TextMeshProUGUI _optionDialectName;
    [SerializeField] protected TextMeshProUGUI _optionLanguageName;
    [SerializeField] protected TextMeshProUGUI _optionLanguageTypeName;
    [SerializeField] protected TextMeshProUGUI _optionMaterialName;
    [SerializeField] protected TextMeshProUGUI _optionTimeName;

}