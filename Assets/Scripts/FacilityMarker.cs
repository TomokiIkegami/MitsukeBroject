using UnityEngine;

public class FacilityMarker : MonoBehaviour
{
    [Header("回転・浮遊設定")]
    public float rotateSpeed = 90f;     // 度/秒
    public float bobAmplitude = 0.25f;  // 上下揺れ幅(m)
    public float bobFrequency = 2.0f;   // 揺れる速さ

    [Header("常時カメラ正面向きにするUI（任意）")]
    public Transform labelTransform;    // 施設名テキストのTransform
    public bool lockYAxisOnly = true;   // trueだと水平回転のみ（傾き防止）

    private Vector3 startLocalPos;
    private Camera targetCamera;

    void Start()
    {
        startLocalPos = transform.localPosition;
        targetCamera = Camera.main;
    }

    void LateUpdate()
    {
        // 1. 目印自身の回転と上下動
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.Self);
        float offsetY = Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;
        transform.localPosition = startLocalPos + Vector3.up * offsetY;

        // 2. 施設名ラベルを常にカメラ側に向ける（ビルボード処理）
        if (labelTransform != null)
        {
            if (targetCamera == null) targetCamera = Camera.main;
            if (targetCamera != null)
            {
                Vector3 dir = labelTransform.position - targetCamera.transform.position;
                if (lockYAxisOnly) dir.y = 0f;

                if (dir.sqrMagnitude > 0.0001f)
                {
                    // UIの正面をカメラに向ける
                    labelTransform.rotation = Quaternion.LookRotation(dir);
                }
            }
        }
    }
}