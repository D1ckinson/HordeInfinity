using UnityEngine;

public class Test : MonoBehaviour
{
    public float Delay;
    public bool IsRay;
    public int RaysCount = 5;

    private float _currentDelay;
    private RaycastHit[] _hit = new RaycastHit[10];
    private Collider[] _results = new Collider[10];

    private void Update()
    {
        if (_currentDelay > 0)
        {
            _currentDelay -= Time.deltaTime;

            return;
        }

        _currentDelay = Delay;
        Debug.Log(1);
        if (IsRay)
        {
            for (int i = 0; i < 5; i++)
            {
                Physics.RaycastNonAlloc(transform.position, Vector3.forward, _hit, 5);
            }
        }
        else
        {
            Physics.OverlapSphereNonAlloc(transform.position, 6, _results);
        }
    }
}
