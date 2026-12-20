#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

namespace Bnu.GuideAI
{
    [DefaultExecutionOrder(-200)]
    public sealed class GuideSimulatorToggle : MonoBehaviour
    {
        GameObject simulator;
        Transform head;
        Vector3 savedHeadPosition;
        Quaternion savedHeadRotation;
        InputAction toggleAction;
        bool toggleRequested;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Initialize()
        {
            var input = FindFirstObjectByType<GuideMicrophoneInput>();
            if (input && !input.GetComponent<GuideSimulatorToggle>())
                input.gameObject.AddComponent<GuideSimulatorToggle>();
        }

        void OnEnable()
        {
            toggleAction = new InputAction("Toggle XR Simulator", InputActionType.Button, "<Keyboard>/tab");
            toggleAction.performed += OnToggle;
            toggleAction.Enable();
        }

        void OnToggle(InputAction.CallbackContext context) => toggleRequested = true;

        void Update()
        {
            if (!toggleRequested) return;
            toggleRequested = false;
            Toggle();
        }

        public void Toggle()
        {
            if (simulator)
            {
                simulator.SetActive(false);
                Destroy(simulator);
                simulator = null;
                if (head) head.SetLocalPositionAndRotation(savedHeadPosition, savedHeadRotation);
                return;
            }

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Samples/XR Interaction Toolkit/3.3.1/XR Interaction Simulator/XR Interaction Simulator.prefab");
            if (!prefab)
            {
                Debug.LogError("未找到 XR 模拟器预制体。");
                return;
            }
            head = Camera.main ? Camera.main.transform : null;
            if (head)
            {
                savedHeadPosition = head.localPosition;
                savedHeadRotation = head.localRotation;
            }
            simulator = Instantiate(prefab);
            simulator.GetComponent<XRInteractionSimulator>().cycleDevicesInput.inputSourceMode =
                XRInputButtonReader.InputSourceMode.Unused;
        }

        void OnDisable()
        {
            toggleAction?.Dispose();
            toggleAction = null;
            if (!simulator) return;
            simulator.SetActive(false);
            Destroy(simulator);
            simulator = null;
        }
    }
}
#endif
