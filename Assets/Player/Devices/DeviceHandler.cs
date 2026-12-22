using System.Collections;
using UnityEngine;

public class DeviceHandler : MonoBehaviour
{
    // private AttackHandler deviceAttack;
    // private Device _device;
    // private bool _initialized;
    // private IEnumerator _chargingCoroutine;
    // private IEnumerator _dischargingCoroutine;

    // private float _chargingFloat;

    // private float _baseChargeTime = 4f;
    // private float _useChargeBoost => Mathf.Clamp(RR.Get(RuntimeStat.DeviceReloadBoostAfterUse), 0f, 0.8f);
    // private float _dischargingSpeed => Mathf.Max(0f, 0.025f * RR.Get(RuntimeStat.DeviceResetSpeedMultiplier));
    // private DeviceUI _deviceUI;

    // public float ChargeTime => Mathf.Max(0.0001f, _baseChargeTime * RR.Get(RuntimeStat.DeviceChargeTimeBoostMultiplier)
    //     + RR.Get(RuntimeStat.DeviceChargeTimeBoostFlat));

    // public bool Workable => _device != null && _device.isActiveAndEnabled;

    // public void Initialize() 
    // {
    //     FindNewDeviceUI();
    //     StopAllCoroutines();
    //     Player.StartPlayerReturn -= FindNewDeviceUI;
    //     Player.StartPlayerReturn += FindNewDeviceUI;

    //     _chargingCoroutine = Charging();
    //     _dischargingCoroutine = Discharging();

    //     _initialized = true;
    //     PlayerController.BeginDrag -= OnBeginDrag;
    //     PlayerController.EndDrag -= OnEndDrag;
    //     PlayerController.BeginDrag += OnBeginDrag;
    //     PlayerController.EndDrag += OnEndDrag;
    //     if (PlayerController.IsControlling)
    //         OnBeginDrag();
    // }

    // private void OnDisable() {
    //     PlayerController.BeginDrag -= OnBeginDrag;
    //     PlayerController.EndDrag -= OnEndDrag;
    //     Player.StartPlayerReturn -= FindNewDeviceUI;
    //     StopAllCoroutines();
    //     _initialized = false;
    // }

    // public void SetDevice(Device device)
    // {
    //     _device = device;
    //     deviceAttack = device != null ? new AttackHandler(device.Fire) : null;
    //     if (device != null)
    //         _baseChargeTime = device.FireReload;
    //     _chargingFloat = 0f;
    //     if (_initialized)
    //     {
    //         FindNewDeviceUI();
    //         if (PlayerController.IsControlling)
    //             OnBeginDrag();
    //     }
    // }

    // private void OnBeginDrag()
    // {
    //     if (!_initialized || !Workable)
    //         return;
    //     StopCoroutine(_dischargingCoroutine);
    //     StopCoroutine(_chargingCoroutine);
    //     StartCoroutine(_chargingCoroutine);
    //     //print("begin");
    // }

    // private void OnEndDrag()
    // {
    //     if (!_initialized)
    //         return;
    //     StopCoroutine(_chargingCoroutine);
    //     // if (_prepared)
    //     // {
    //     //     Use();
    //     //     return;
    //     // }
    //     StopCoroutine(_dischargingCoroutine);
    //     StartCoroutine(_dischargingCoroutine);
    //     //print("end");
    // }

    // private IEnumerator Charging()
    // {
    //     while (true)
    //     {
    //         if (Workable)
    //             _chargingFloat += Time.deltaTime;

    //         CheckCharge();
    //         yield return null;
    //     }
    // }

    // private IEnumerator Discharging()
    // {
    //     while (true)
    //     {
    //         //_chargingFloat -= Time.deltaTime * 4f;
    //         _chargingFloat = Mathf.Lerp(_chargingFloat, 0, _dischargingSpeed);

    //         CheckCharge();
    //         yield return null;
    //     }
    // }

    // private void CheckCharge()
    // {
    //     if (!Workable)
    //         return;

    //     if (_chargingFloat >= ChargeTime)
    //         Use();

    //     _deviceUI?.Fill(_chargingFloat / ChargeTime);
    // }

    // public void Use()
    // {
    //     if (!Workable)
    //         return;
    //     deviceAttack?.Invoke();

    //     _chargingFloat = ChargeTime * _useChargeBoost;
    //     _deviceUI?.Fill(_chargingFloat / ChargeTime);
    // }

    // private void FindNewDeviceUI()
    // {
    //     GameObject uiObject = GameObject.FindWithTag("DeviceCharge");
    //     _deviceUI = uiObject != null ? uiObject.GetComponent<DeviceUI>() : null;
    //     if (_deviceUI != null)
    //     {
    //         if (Workable)
    //             _deviceUI.Show();
    //         else
    //             _deviceUI.Hide();
    //     }
    //     _chargingFloat = 0;
    // }
}
