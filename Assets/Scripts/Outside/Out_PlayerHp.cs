using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Out_PlayerHp : MonoBehaviour
{
    public Out_PlayerController playerController;
    public float vida;
    public float vidaMax;
    public Image barraVida;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = GetComponent<Out_PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        barraVida.fillAmount = vida / vidaMax;

        if (vida > vidaMax)
        {
            vida = vidaMax;
        }

        if (vida <= 0)
        {
            playerController.isDead = true;
            playerController.canMove = false;
        }
        
        if (vida < 0)
        {
            vida = 0;
        }
    }
}
