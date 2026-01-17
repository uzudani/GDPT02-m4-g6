using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_LifeController : MonoBehaviour
{
    [SerializeField] Image lifeBar;

    public void UpdateLifeBar(float hp, float maxHp)
    {
        lifeBar.fillAmount = hp / maxHp; // (float)hp / maxHp se fossero stati int da forzare
    }
}
