using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform[] _treeTransformArray;
    [SerializeField] private Transform[] _spawnTransformArray;

    private NavMeshAgent _navAgent;
    
    Transform _targetTreeTransform;

    private float _stealTimerMax = 3;
    private float _stealTimer = 0;
    private float _targetOffset = 0.5f;

    enum EnemyState
    {
        walking,
        stealing,
        escape
    }

    EnemyState _currentEnemyState = EnemyState.walking;
    
    private void Start()
    {
        _navAgent = GetComponent<NavMeshAgent>();
        //send this boi there
        SetNavigationTo(FindCLosestTransform(_treeTransformArray));
    }

    private void Update()
    {
        switch (_currentEnemyState)
        {
            case EnemyState.walking :
                if (HasReachedDestination())
                {
                    //reached destination
                    _currentEnemyState = EnemyState.stealing;
                }
                break;
            case EnemyState.stealing :
                _stealTimer += Time.deltaTime;
                if (_stealTimer >= _stealTimerMax)
                {
                    //Stole gift spawn on head and set a return point
                    SetNavigationTo(FindCLosestTransform(_spawnTransformArray));
                    _currentEnemyState = EnemyState.escape;
                }
                break;
            case EnemyState.escape :
                if (HasReachedDestination())
                {
                    //reached destination
                    Debug.Log("Stolen gift");
                }
                break;
        }
        Debug.Log(_currentEnemyState);
    }
    private bool HasReachedDestination()
    {
        return !_navAgent.pathPending &&
               _navAgent.hasPath &&
               _navAgent.remainingDistance <= _navAgent.stoppingDistance &&
               _navAgent.velocity.sqrMagnitude < 0.01f;
    }
    public void SetNavigationTo(Transform target)
    {
        Vector3 targetDestination = target.position + new Vector3(Random.Range(0,_targetOffset), 0, Random.Range(0,_targetOffset));
        _navAgent.SetDestination(targetDestination);
    }
    public Transform FindCLosestTransform(Transform[] transformArray)
    {
        float closestTreeDistance = 100;
        Transform targetTransform = null;
        foreach (Transform tr in transformArray)
        {
            //check if this tree is closer than previous
            if (Vector3.Distance(tr.position, transform.position) <= closestTreeDistance)
            {
                //yes transform is closer
                targetTransform = tr; 
                closestTreeDistance = Vector3.Distance(tr.position, transform.position);
            }

        }
        return targetTransform;
    }
}
