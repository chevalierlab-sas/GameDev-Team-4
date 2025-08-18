using UnityEngine;

public class ArrowHint : MonoBehaviour
{
    [SerializeField] GameObject hintPrefab;
    [SerializeField] float offset = 50f;

    private Camera mainCamera;
    private RectTransform ArrowUI;
    private Canvas canvas;
    private bool isOffScreen;

    private void Awake()
    {
        mainCamera = Camera.main;
        canvas = FindFirstObjectByType<Canvas>();
        GameObject arrowObj = Instantiate(hintPrefab, canvas.transform); // buat bikin clone dari prefab ke hierarchy
        ArrowUI = arrowObj.GetComponent<RectTransform>();
    }

    private void Update()
    {
        Vector2 viewportPos = mainCamera.WorldToViewportPoint(transform.position); //ngubah posisi world ke viewport
        if(gameObject.CompareTag("Enemy"))
            isOffScreen = viewportPos.x < 0 || viewportPos.x > 1 || viewportPos.y < 0 || viewportPos.y > 1;
        else if (gameObject.CompareTag("Portal"))
            isOffScreen = (viewportPos.x < 0 || viewportPos.x > 1 || viewportPos.y < 0 || viewportPos.y > 1) && FindFirstObjectByType<Objective>().isFinished; ;

        ArrowUI.gameObject.SetActive(isOffScreen); // aktifkan atau nonaktifkan UI Arrow

        if (isOffScreen)
        {
            Vector2 dir = (transform.position - mainCamera.transform.position).normalized; // cari arah dari posisi kamera ke posisi musuh
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg; // ubah arah ke sudut derajat
            ArrowUI.rotation = Quaternion.Euler(0, 0, angle);

            Vector2 screenPos = mainCamera.WorldToScreenPoint(transform.position); // ubah posisi world ke screen
            screenPos.x = Mathf.Clamp(screenPos.x, offset, Screen.width - offset); // batasi posisi x
            screenPos.y = Mathf.Clamp(screenPos.y, offset, Screen.height - offset); // batasi posisi y

            ArrowUI.position = screenPos; // set posisi UI Arrow
        }
    }

    private void OnDisable()
    {
        if(ArrowUI != null)
        {
            Destroy(ArrowUI.gameObject); // pastikan ArrowUI dihapus saat objek ini dihancurkan
        }
    }
}
