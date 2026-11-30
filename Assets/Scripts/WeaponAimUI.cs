
using UnityEngine;

public class WeaponAimUI : MonoBehaviour
{

    public Transform Cañon;
    public Camera cam;
    public RectTransform realAim;
    public Canvas canvas;

    public float maxDistance = 100f;


    private void LateUpdate()
    {



        Ray ray = new Ray(Cañon.position, Cañon.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {

            Vector3 screenPoint = cam.WorldToScreenPoint(hit.point);

            if (screenPoint.z > 0)
            {
                RectTransform canvasRect = canvas.transform as RectTransform;

                Camera uiCamera = null;

                if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                {
                    uiCamera = canvas.worldCamera;
                }

                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, uiCamera, out Vector2 localPoint))
                {
                    realAim.anchoredPosition = localPoint;
                    realAim.gameObject.SetActive(true);
                }
            }
            else
            {
                realAim.gameObject.SetActive(false);
            }
        }
        else
        {
            realAim.gameObject.SetActive(false);
        }

        Debug.DrawRay(Cañon.position, Cañon.forward * maxDistance, Color.red);
    }
}
