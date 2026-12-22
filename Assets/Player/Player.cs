using UnityEngine;
using GearCompatibility;

public class Player : MonoBehaviour
{
    public delegate void objectChange();
    public static event objectChange PlayerChanged;
    public static event objectChange StartPlayerReturn;

    public static GameObject PlayerObject {get; private set;}
    public static Transform PlayerTransform {get; private set;}
    public static Transform TargetPlayerTransform {get; private set;}
    public static Vector3 Position => PlayerTransform == null ? Vector3.zero : PlayerTransform.position;
    public static bool Alive => PlayerShipData.Active;
    public static bool Healthy => _playerShipState != null && _playerShipState.IsAlive;
    public static bool CanControl => PlayerController.CanControl;

    public static bool CanAttack {get; set;} = true;
    public static ShipClass Class {get; private set;}

    // private static GameObject _firstPlayerExample;
    private static Vector3 _oldPlayerPosition;
    private static Vector3 _playerMoveDirection;
    private static float _foresightAddition;
    private static PlayerShipState _playerShipState;

    public static void Initialize(GameObject player, ShipClass shipClass) // надо переработать
    {
        PlayerObject = Instantiate(player, Vector3.zero, Quaternion.identity);
        PlayerTransform = PlayerObject.transform;
        TargetPlayerTransform = PlayerTransform;
        ResetPrediction();

        _playerShipState = FindObjectOfType<PlayerShipState>();

        Class = shipClass;

        // _firstPlayerExample = Instantiate(PlayerObject);
        // _firstPlayerExample.SetActive(false);
    }

    private void OnEnable() {
        ShipStats.StatChanged += ObserveStat;
        _foresightAddition = ShipStats.GetValue("ForesightAddition");
    }

    private void OnDisable() {
        ShipStats.StatChanged -= ObserveStat;

        //Application.targetFrameRate
    }

    private void FixedUpdate() 
    {
        if (TargetPlayerTransform == null)
            return;

        Vector3 position = Rigidbody2DMotion.PositionOf(TargetPlayerTransform);
        _playerMoveDirection = Vector3.Lerp(_playerMoveDirection, position - _oldPlayerPosition, 4f * Time.fixedDeltaTime);
        _oldPlayerPosition = position;
    }

    private void ObserveStat(string name, float val)
    {
        if (name == "ForesightAddition")
        {
            _foresightAddition = ShipStats.GetValue("ForesightAddition");
        }

    }

    public static Vector3 GetPlayerPosition(float foresight = 0f)
    {
        if (TargetPlayerTransform == null)
            return Vector3.zero;

        return Rigidbody2DMotion.PositionOf(TargetPlayerTransform) + _playerMoveDirection * (foresight + _foresightAddition);
    }

    public static void UpdatePlayer()
    {
        PlayerChanged?.Invoke();
    }

    public static void SetTargetPlayer(Transform targetTransform)
    {
        TargetPlayerTransform = targetTransform;
        ResetPrediction();
    }

    public static void ResetTargetPlayer()
    {
        TargetPlayerTransform = PlayerTransform;
        ResetPrediction();
    }

    public static void ReplacePlayer(GameObject playerBody)
    {
        Vector3 pos = PlayerTransform.position;
        Destroy(PlayerObject);

        GameObject newPlayer = Instantiate(playerBody, pos, Quaternion.identity);
        newPlayer.SetActive(true);
        PlayerObject = newPlayer;

        PlayerTransform = newPlayer.transform;
        TargetPlayerTransform = PlayerTransform;
        ResetPrediction();
        PlayerController.ReplacePlayer(PlayerTransform);
        PlayerChanged?.Invoke();
    }

    public static void ReturnFirstPlayer()
    {
        // ReplacePlayer(_firstPlayerExample);
        StartPlayerReturn?.Invoke();
    }

    private static void ResetPrediction()
    {
        _oldPlayerPosition = Rigidbody2DMotion.PositionOf(TargetPlayerTransform);
        _playerMoveDirection = Vector3.zero;
    }
}
