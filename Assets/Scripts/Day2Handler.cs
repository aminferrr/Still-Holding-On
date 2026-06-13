using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Day2Handler : MonoBehaviour
{
    public BathroomScenario bathroom;
    void OnEnable() => bathroom.StartBathroomScenario();
}