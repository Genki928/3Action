using UnityEngine;

public class BranchMover : MonoBehaviour
{
    [SerializeField] float _distance = 3f; // ’†S‚©‚ç•Ð‘¤‚É“®‚­‹——£
    [SerializeField] float _period = 2f;   // 1‰•œ‚É‚©‚©‚é•b”
    Vector3 _startPos;
    float _timer = 0.0f;

    void Start() => _startPos = transform.position;

    public void MoveUpdate()
    {
        _timer += Time.deltaTime;
        var posX = Mathf.Sin(_timer * Mathf.PI * 2.0f / _period) * _distance;
        transform.position = _startPos + Vector3.right * posX;
    }
}