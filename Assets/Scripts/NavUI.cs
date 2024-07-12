using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NavUI : MonoBehaviour
{

    public GameObject PhysExam;
    public GameObject History;
    public GameObject Screenings;

    public void TogglePhysExam()
    {
        PhysExam.SetActive(!PhysExam.activeSelf);
    }

    public void ToggleHistoryExam()
    {
        History.SetActive(!History.activeSelf);
    }

    public void ToggleScreenings()
    {
        Screenings.SetActive(!Screenings.activeSelf);
    }
}
