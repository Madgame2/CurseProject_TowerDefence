using Scenes.SessionRework.Scripts.Services.HelthPoints;
using Unity.VisualScripting;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
[DisallowMultipleComponent]
public class HealthBarComponent : MonoBehaviour, IHealthPointView
{
    [Header("References")]
    [SerializeField] private NpcHelthBarViewBase _hpViewPrefab;

    [SerializeField, HideInInspector]
    private NpcHelthBarViewBase _hpView;
    
    public NpcHelthBarViewBase HpView => _hpView;

    public float CurrentHpPresent {get => HpView.Value; set => HpView.Value = value;}
    
    private void OnEnable()
    {
        EnsureHpBar();
        
    }

    private void EnsureHpBar()
    {
        if (_hpView != null)
            return;

        // Сначала ищем уже существующий HP Bar
        _hpView = GetComponentInChildren<NpcHelthBarViewBase>(true);

        if (_hpView != null)
            return;

        if (_hpViewPrefab == null)
            return;

        // Создаём HP Bar
#if UNITY_EDITOR
        if (!Application.IsPlaying(gameObject))
        {
            _hpView = (NpcHelthBarViewBase)PrefabUtility.InstantiatePrefab(
                _hpViewPrefab.gameObject
            ).GetComponent<NpcHelthBarViewBase>();

            Undo.RegisterCreatedObjectUndo(
                _hpView.gameObject,
                "Create HP Bar"
            );

            _hpView.transform.SetParent(transform, false);

            EditorUtility.SetDirty(this);
            return;
        }
#endif

        _hpView = Instantiate(_hpViewPrefab, transform, false);
    }

    private void OnDestroy()
    {
        if (_hpView == null)
            return;

#if UNITY_EDITOR
        if (!Application.IsPlaying(gameObject))
        {
            Undo.DestroyObjectImmediate(_hpView.gameObject);
            _hpView = null;
            return;
        }
#endif

        Destroy(_hpView.gameObject);
        _hpView = null;
    }
    
}