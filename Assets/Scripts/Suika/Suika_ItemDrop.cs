using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Suika_ItemDrop : MonoBehaviour
{
    public GameObject[] fruticas;
    public GameObject[] siguiente;
    public GameObject frutaActual;
    public Transform spawnPoint;
    public bool canDrop = true;
    public Rigidbody2D rb;
    void Start()
    {
        StartCoroutine(SpawnFruit());
    }

    // Update is called once per frame
    void Update()
    {
        frutaActual.transform.position = spawnPoint.position;
    }

    public IEnumerator SpawnFruit()
    {
        yield return new WaitForSeconds(0.5f);
        frutaActual = Instantiate(siguiente[0], spawnPoint);
        rb = frutaActual.GetComponent<Rigidbody2D>();
        canDrop = true;
    }

    public void CrearFrutas()
    {

    }

    public void OnDrop(InputAction.CallbackContext context)
    {
        if(context.performed && canDrop)
        {
            frutaActual.transform.SetParent(null, true);
            rb.bodyType = RigidbodyType2D.Dynamic;
            canDrop = false;
            StartCoroutine(SpawnFruit());
        }
    }
}
