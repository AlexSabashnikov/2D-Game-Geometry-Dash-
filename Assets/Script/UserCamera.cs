using UnityEngine;

namespace Assets.Script
{
    public class UserCamera
    {
        public float speed { get; private set; }
        public float smoothSpeed { get; private set; }
        public UserCamera()
        {
            Reset();
        }
        public void Reset() {
            smoothSpeed = 0.03f;
            speed = 3.2f;
        }
        public void Accelerate()
        {
            speed = 3.7f;
        }
        public void CameraPosChanged(GameMode player, Transform mainCamera)
        {
            Vector3 desiredPosition = new Vector3(mainCamera.position.x,
                    mainCamera.position.y + player.PositionOfCameraY,
                    mainCamera.position.z);
            mainCamera.transform.position = Vector3.Lerp(mainCamera.position,
                desiredPosition, smoothSpeed);
        }
        public void CameraNegChanged(GameMode player, Transform mainCamera)
        {
            Vector3 desiredPosition = new Vector3(mainCamera.position.x,
                    mainCamera.position.y - player.PositionOfCameraY,
                    mainCamera.position.z);
            mainCamera.transform.position = Vector3.Lerp(mainCamera.position,
                desiredPosition, smoothSpeed);
        }
        public void CameraControlPos(GameMode player, Transform mainCamera)
        {
            if (player.Game_Mode != "cube")
            {
                mainCamera.transform.position = new Vector3(mainCamera.position.x,
                       player.PositionOfCameraY + 2,
                       mainCamera.position.z);
            }
        }
        private static UserCamera instance;
        public static UserCamera Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new UserCamera();
                }
                return instance;
            }
        }
    }
    public class Platform
    {
        public float Transport { get; private set; }

        public Platform()
        {
            Transport = 180f;
        }
    }
}
