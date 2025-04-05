using Bonk.StandardLibrary.Numerics;
using UnityEngine;
using Unity.Cinemachine;

namespace Bonk.StandardLibrary.Camera
{
    public class OrthographicCameraFitter
    {
        private Bounds bounds;
    
        private CinemachineCamera camera;
    
        private Vector2 offset;
    
        public Sticky stickySide = Sticky.NONE;
    
        public float margin = 0;
    
        public Bounds Bounds => bounds;
    
        public OrthographicCameraFitter(CinemachineCamera camera)
        {
            this.camera = camera;
        }
    
        public void SetObject(Bounds fitObject)
        {
            bounds = fitObject;
        }
    
        public float CalculateCameraSize()
        {
            offset = Vector2.zero;
            float size;
            var boundsAspect = bounds.size.x / bounds.size.y;
            if (boundsAspect < camera.Lens.Aspect)
            {
                size = bounds.size.y;
            }
            else
            {
                size = bounds.size.y / camera.Lens.Aspect * boundsAspect;
                offset = stickySide switch
                {
                    Sticky.TOP => Vector2.up * (((bounds.size.y - size) / 2) - margin),
                    Sticky.BOTTOM => Vector2.down * (((bounds.size.y - size) / 2) - margin),
                    _ => offset
                };
            }
            return (size / 2) + margin;
        }
    
        public Vector2 CalculateCameraPosition() => bounds.center + offset.ToVector3();
    
        public enum Sticky
        {
            NONE,
            TOP,
            BOTTOM
        }
    }
}
