using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class CountryDropdown : MonoBehaviour
{
    private TMP_Dropdown dropdown;
    private List<string> countryNames;

    void Start()
    {
        countryNames = ServiceAPI.GetCountries();
        dropdown = GetComponent<TMP_Dropdown>();

        // Limpa as opções existentes do Dropdown
        dropdown.ClearOptions();

        // Cria a lista de opções do Dropdown
        List<TMP_Dropdown.OptionData> optionDataList = new();

        // Preenche a lista de opções com os nomes dos países
        foreach (string countryName in countryNames)
        {
            TMP_Dropdown.OptionData optionData = new(countryName);
            optionDataList.Add(optionData);
        }

        // Define as opções do Dropdown
        dropdown.options = optionDataList;

        // Encontra o índice do país "Brasil"
        int brazilIndex = countryNames.IndexOf("Brasil");

        // Define o objeto OptionData selecionado no Dropdown
        dropdown.SetValueWithoutNotify(brazilIndex);
    }
}