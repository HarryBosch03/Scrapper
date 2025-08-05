using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime
{
    [RequireComponent(typeof(CharacterMotor))]
    public class CharacterMotorInput : MonoBehaviour
    {
        public float mouseSensitivity = 0.3f;
        public float rollSensitivity = 90f;
        public float rollInputSmoothing = 0.1f;

        private float smoothedRollInput;
        private CharacterMotor motor;
        private Camera mainCam;

        private void Awake()
        {
            motor = GetComponent<CharacterMotor>();
            mainCam = Camera.main;
        }

        private void OnEnable()
        {
            Cursor.lockState = CursorLockMode.Locked;
        }

        private void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
        }

        private void Update()
        {
            var kb = Keyboard.current;
            var m = Mouse.current;

            var input = new Vector3();
            input.x = kb.dKey.ReadValue() - kb.aKey.ReadValue();
            input.z = kb.wKey.ReadValue() - kb.sKey.ReadValue();
            input.y = kb.spaceKey.ReadValue() - kb.leftShiftKey.ReadValue();
            input = Vector3.ClampMagnitude(input, 1);

            motor.moveDirection = motor.targetRotation * input;
            motor.brake = kb.spaceKey.isPressed && kb.leftShiftKey.isPressed;
            
            var mouseDelta = m.delta.ReadValue() * mouseSensitivity;

            var rollInput = (kb.eKey.ReadValue() - kb.qKey.ReadValue()) * rollSensitivity;
            smoothedRollInput = Mathf.Lerp(smoothedRollInput, rollInput, Mathf.Min(1f, Time.deltaTime / rollInputSmoothing));
            var rollDelta = smoothedRollInput * Time.deltaTime; 
            var rotationDelta = Quaternion.Euler(-mouseDelta.y, mouseDelta.x, rollDelta);

            motor.targetRotation *= rotationDelta;
        }

        private void LateUpdate()
        {
            mainCam.transform.position = motor.transform.position;
            mainCam.transform.rotation = motor.targetRotation;
        }

        private void OnGUI()
        {
            DrawCrosshair();
            DrawStats();
        }

        private void DrawStats()
        {
            var rect = new Rect(0f, 0f, 100f, 18f);
            rect.y = (Screen.height - rect.height) / 2;

            var texturePad = 9f;
            GUI.DrawTexture(new Rect(rect.x, rect.y - texturePad / 2f, rect.width, rect.height + texturePad), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(0f, 0f, 0f, 0.5f), Vector4.zero, Vector4.zero);
            using (new GUILayout.AreaScope(rect))
            {
                GUILayout.Label($"Speed: {motor.Body.linearVelocity.magnitude:N2} m/s");
            }
        }

        private void DrawCrosshair()
        {
            var center = new Vector2(Screen.width / 2, Screen.height / 2);
            GUI.matrix = Matrix4x4.TRS(center, Quaternion.identity, new Vector3(1, -1, 1));
            
            GUI.DrawTexture(new Rect(-1, -1, 2, 2), Texture2D.whiteTexture);
            
            var forwardPoint = motor.transform.position + motor.transform.forward;
            var rotationIndicatorPosition = (Vector2)mainCam.WorldToScreenPoint(forwardPoint);
            rotationIndicatorPosition -= center;

            var rollAxis = motor.targetRotation * Vector3.forward;
            var rollRef0 = Vector3.ProjectOnPlane(motor.transform.up, rollAxis).normalized;
            var rollRef1 = motor.targetRotation * Vector3.up;
            var rotationIndicatorRotation = Vector3.SignedAngle(rollRef0, rollRef1, rollAxis);

            GUI.matrix = Matrix4x4.TRS(center, Quaternion.Euler(0, 0, rotationIndicatorRotation), new Vector3(1, -1, 1));
            GUI.matrix *= Matrix4x4.Translate(rotationIndicatorPosition);
            
            var armSpacing = 3f;
            var armLength = 6f;

            GUI.DrawTexture(new Rect(armSpacing, -1, armLength, 2), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(-armSpacing - armLength, -1, armLength, 2), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(-1, -armSpacing - armLength, 2, armLength), Texture2D.whiteTexture);
            
            GUI.matrix = Matrix4x4.identity;
        }
    }
}