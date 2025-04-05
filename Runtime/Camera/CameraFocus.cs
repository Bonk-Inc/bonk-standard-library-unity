using System.Collections;
using Bonk.StandardLibrary.Numerics;
using UnityEngine;
using Unity.Cinemachine;

namespace Bonk.StandardLibrary.Camera
{
    public class CameraFocus : MonoBehaviour
    {
        [SerializeField] 
        private float margin, lerpSpeed = 10;

        [SerializeField] 
        private OrthographicCameraFitter.Sticky stickySide;

        private CinemachineCamera cam;

        private OrthographicCameraFitter fitter;

        private Vector3 targetPosition;

        private float targetSize;

        private Coroutine zoomRoutine;

        private void Awake()
        {
            cam = GetComponent<CinemachineCamera>();
            fitter = new OrthographicCameraFitter(cam);
            SetFitterOptions();
            targetPosition = transform.position;
            targetSize = cam.Lens.OrthographicSize;
            zoomRoutine = StartCoroutine(CameraZoomRoutine());
        }

        public void SetFitterOptions()
        {
            fitter.stickySide = stickySide;
            fitter.margin = margin;
        }

        public void Focus(Bounds bounds, bool usePosition = true)
        {
            SetFitterOptions();
            fitter.SetObject(bounds);
            targetSize = fitter.CalculateCameraSize();
            if (usePosition) targetPosition = fitter.CalculateCameraPosition().ToVector3(transform.position.z);

            StopCoroutine(zoomRoutine);
            zoomRoutine = StartCoroutine(CameraZoomRoutine(usePosition));
        }

        public void ReFocus()
        {
            targetSize = fitter.CalculateCameraSize();
            targetPosition = fitter.CalculateCameraPosition().ToVector3(transform.position.z);
        }

        public void FocusInstant(Bounds bounds)
        {
            Focus(bounds);
            ReachTarget();
        }

        public void ReFocusInstant()
        {
            ReFocus();
            ReachTarget();
        }

        private IEnumerator CameraZoomRoutine(bool usePosition = true)
        {
            while (true)
            {
                // Debug.Log($"pos: {targetPosition} rot: {targetSize}");
                if (usePosition)
                    transform.position =
                        Vector3.Lerp(transform.position, targetPosition, lerpSpeed * Time.fixedDeltaTime);
                cam.Lens.OrthographicSize =
                    Mathf.Lerp(cam.Lens.OrthographicSize, targetSize, lerpSpeed * Time.fixedDeltaTime);
                yield return new WaitForFixedUpdate();
            }
        }

        private void ReachTarget()
        {
            transform.position = targetPosition;
            cam.Lens.OrthographicSize = targetSize;
        }

        public void FlipBounds()
        {
            //Maybe put this in the fitter with a flipped bool, which handles it when the bounds change aswell
            var currentBounds = fitter.Bounds;
            var extends = currentBounds.extents;
            var newExtends = new Vector3(extends.y, extends.x, extends.z);
            currentBounds.extents = newExtends;
            Focus(currentBounds);
        }
    }
}