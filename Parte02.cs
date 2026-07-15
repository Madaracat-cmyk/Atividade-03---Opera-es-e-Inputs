using UnityEngine;

public class Parte02 : MonoBehaviour
{
    bool podeSeMover = true;

    void Update()
    {
        
        float horizontal = Input.GetAxisRaw("Horizontal");

        if (horizontal > 0)
            Debug.Log("Direita");
        else if (horizontal < 0)
            Debug.Log("Esquerda");
        else
            Debug.Log("Parado");

       
        float verticalSuave = Input.GetAxis("Vertical");
        Debug.Log("Vertical: " + verticalSuave);

       
        if (Input.GetKeyDown(KeyCode.Space))
        {
            transform.Translate(Vector3.up);
        }

       
        if (Input.GetKeyDown(KeyCode.F))
        {
            podeSeMover = false;
            Debug.Log("Movimentação travada");
        }

        if (podeSeMover)
        {
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
        }

       
        transform.Translate(Vector3.right);
    }
}
