using UnityEngine;

public class DeplacementRandom : MonoBehaviour
{
    public float vitesseMin = 0.02f;
    public float vitesseMax = 0.08f;
    public float direction =1f;
    float vitesseAleatoire;
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Vitesse Aleatoire
    vitesseAleatoire = Random.Range(vitesseMin, vitesseMax);
    }

    // Update is called once per frame
    void Update()
    {
//Deplacement
transform.Translate(0, direction*vitesseAleatoire, 0);

//Warp
if (transform.position.y >7f)
{
    transform.position = new Vector2(transform.position.x, -6.5f);
}
if (transform.position.y < -7f)
{
    transform.position = new Vector2(transform.position.x,6.5f);
}
    }
}
