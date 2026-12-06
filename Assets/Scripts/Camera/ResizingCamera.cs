using NSMB.Utilities.Extensions;
using UnityEngine;

namespace NSMB.Cameras {
    public class ResizingCamera : MonoBehaviour {

        //---Serialized Variables
        [SerializeField] protected Camera ourCamera;

        public virtual void OnValidate() {
            this.SetIfNull(ref ourCamera);
        }

        public virtual void Start() {
            ClampCameraAspectRatio();
        }

        public virtual void Update() {
            ClampCameraAspectRatio();
        }

        protected void ClampCameraAspectRatio(float target = 14f/4f) {
            float aspect = ourCamera.aspect;
            if (Mathf.Abs((16f / 9f) - aspect) < 0.05f) {
                aspect = 16f / 9f;
            }

            if (aspect >= 16f / 9f) {
                // Ultrawide or 16:9: keep the fixed vertical view.
                ourCamera.orthographicSize = target;
            } else {
                // Narrower aspect: fit horizontally instead.
                ourCamera.orthographicSize = Mathf.Min(target, target * (16f / 9f) / aspect);
            }
        }
    }
}
