using UnityEngine;

[System.Serializable]
public class PlayerInput
{
    public int deviceId;
    public Device device;
    public bool[] fred;
    public bool strumPressed;
    public bool startPressed;
    public bool starPressed;
    public float tilt, whammy;

    public enum Device
    {
        Keyboard,
        Xinput
    }

    public PlayerInput(Device _device, int _deviceId)
    {
        device = _device;
        deviceId = _deviceId;
        fred = new bool[5];
    }

    public void Update()
    {
        // Cada jugador usa teclas diferentes y mando independiente.
        KeyCode[] keys = deviceId == 0
            ? new [] { KeyCode.A, KeyCode.S, KeyCode.D, KeyCode.F, KeyCode.G }
            : new [] { KeyCode.J, KeyCode.K, KeyCode.L, KeyCode.Semicolon, KeyCode.Quote };
        XInput.Button[] buttons = { XInput.Button.X, XInput.Button.A, XInput.Button.B, XInput.Button.Y, XInput.Button.LB };
        bool keyboardStrum = false;
        for (int i = 0; i < 5; i++)
        {
            fred[i] = Input.GetKey(keys[i]) || XInput.GetButton(deviceId, buttons[i]);
            keyboardStrum |= Input.GetKeyDown(keys[i]);
        }
        strumPressed = keyboardStrum || XInput.GetButtonDown(deviceId, XInput.Button.DPadDown) || XInput.GetButtonDown(deviceId, XInput.Button.DPadUp);
        startPressed = Input.GetKeyDown(KeyCode.Return) || XInput.GetButtonDown(deviceId, XInput.Button.Start);
        starPressed = Input.GetKeyDown(deviceId == 0 ? KeyCode.Space : KeyCode.RightShift) || XInput.GetButtonDown(deviceId, XInput.Button.RB);
        tilt = XInput.GetAxis(deviceId, XInput.Axis.RY);
        whammy = XInput.GetAxis(deviceId, XInput.Axis.RX);
    }
}
