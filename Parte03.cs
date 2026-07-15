using UnityEngine;

public class Parte03 : MonoBehaviour
{

    public float velocidade = 5f;
    public float distanciaDash = 5f;

    float multiplicadorTempo = 1f;
    float tempoSobrevivido = 0f;

    void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift))
            multiplicadorTempo = 0.5f;
        else
            multiplicadorTempo = 1f;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direcao = new Vector3(horizontal, 0, vertical);

        transform.Translate(direcao * velocidade * multiplicadorTempo * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Z) || Input.GetMouseButtonDown(0))
        {
            transform.Translate(Vector3.forward * distanciaDash);
        }

        tempoSobrevivido += Time.deltaTime;
        Debug.Log("Tempo: " + tempoSobrevivido);

        if (transform.position.x > 5)
        {
            velocidade *= -1;
        }

        if (transform.position.x < -5)
        {
            velocidade *= -1;
        }
    }
}