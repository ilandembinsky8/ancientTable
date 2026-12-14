using System;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One DNA sample row: sequence chart, photo, Latin name, description and a "בחר" button.
// Game5Manager fills it with Show() and listens to OnSelected.
public class AnimalOption : MonoBehaviour
{
    [SerializeField] Image _sequenceImage;
    [SerializeField] Image _photoImage;
    [SerializeField] TextMeshProUGUI _latinText;
    [SerializeField] TextMeshProUGUI _descriptionText;
    [SerializeField] Button _selectButton;

    // Raised with this row's animal id when its button is pressed.
    public event Action<string> OnSelected;

    public DnaAnimal Animal { get; private set; }

    void Awake()
    {
        if (_selectButton != null) _selectButton.onClick.AddListener(Select);
    }

    void OnDestroy()
    {
        if (_selectButton != null) _selectButton.onClick.RemoveListener(Select);
    }

    public void Show(DnaAnimal animal)
    {
        Animal = animal;
        if (animal == null) return;
        if (_sequenceImage != null) _sequenceImage.sprite = animal.sequence;
        if (_photoImage != null) _photoImage.sprite = animal.photo;
        if (_latinText != null) _latinText.text = animal.id;
        if (_descriptionText != null) _descriptionText.text = ForRtl(_descriptionText, animal.description);
    }

    void Select()
    {
        if (Animal != null) OnSelected?.Invoke(Animal.id);
    }

    // TMP's right-to-left mode flips Latin letters and digits (DNA shows as AND),
    // so feed each Latin run reversed when the text object is RTL. Data stays readable.
    public static string ForRtl(TextMeshProUGUI textObj, string value)
    {
        if (string.IsNullOrEmpty(value) || textObj == null || !textObj.isRightToLeftText) return value;
        return Regex.Replace(value, "[A-Za-z0-9]+", m =>
        {
            char[] chars = m.Value.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        });
    }
}
