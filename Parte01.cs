using UnityEngine;

public class Parte01 : MonoBehaviour
{
    
        Vector3 posJogador = new Vector3(0, 0, 0);
        Vector3 posInimigo = new Vector3(5, 0, 0);

        void Start()
        {
            transform.position = new Vector3(0, 5, 0);

            transform.localScale = new Vector3(2, 2, 2);

            transform.position += Vector3.up * 3;

            float distancia = Vector3.Distance(posJogador, posInimigo);
            Debug.Log("Distância: " + distancia);
        }

        void Update()
        {
       
            if (Input.GetKeyDown(KeyCode.R))
            {
                transform.position = Vector3.zero;
            }

            float horizontal = Input.GetAxisRaw("Horizontal");

        if (horizontal > 0)
        {

            Debug.Log("Direita");
        }
        else if (horizontal < 0)
        {
            Debug.Log("Esquerda");
        }
        else
        {
            Debug.Log("Parado");
        }
        }
    }