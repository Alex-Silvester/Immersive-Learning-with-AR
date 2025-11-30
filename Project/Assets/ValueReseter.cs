using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ValueReseter : MonoBehaviour
{
    [SerializeField] List<DrawArc> arcs;
    [SerializeField] QuestionManager questionManager;

    [Header("Sliders")]
    [SerializeField] List<Slider> sliders;
    [SerializeField] List<float> sliderValues;

    public void resetValues()
    {
        foreach(DrawArc arc in arcs)
        {
            arc.resetValues();
            arc.gameObject.GetComponent<clickScript>().resetColor();
        }

        for(int i = 0; i < sliderValues.Count; i++)
        {
            sliders[i].value = sliderValues[i];
        }

        questionManager.reset();
    }        
}
