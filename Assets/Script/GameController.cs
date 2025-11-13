using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using Assets.Script;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameController : MonoBehaviour
{
    private UserCamera usercamera;
    public GameObject EndScene;
    public Transform Unicon;
    public Transform mainCamera;
    public SpriteRenderer[] Sprites;
    public SpriteRenderer Wall;
    private GameMode player;
    private Cube cube;
    private Ball ball;
    private Ufo ufo;
    private Ship ship;
    public UnityEvent Dead;
    public UnityEvent Finish;
    public Rigidbody2D rigibody;
    public bool IsReload { get; set; }
    [SerializeField] private ContactFilter2D floor;

    public void Start()
    {
        //IsReload = false;
        usercamera = UserCamera.Instance;
        player = GameMode.Instance;
        cube = Cube.Instance;
        ball = Ball.Instance;
        ufo = Ufo.Instance;
        ship = Ship.Instance;

        if (player.IsDead || player.IsPause || player.IsFinish)
        {
            IsReload = false;
            usercamera.Reset();
            player.Reset();
            cube.Reset();
            ball.Reset();
            ufo.Reset();
            ship.Reset();
        }
    }
    void Update()
    {
        CameraControl();
        CameraPositionChanged();
        CameraControlPosition();
        MaxVelocity();

        GetSpaceCube();
        GetSpaceShip();
        GetSpaceUfo();
        GetSpaceBall();

        ModeGravityChange();
        RotateBall();
        RotateCube();
    }

    private void GetSpaceCube()
    {
        if (Input.GetKey(KeyCode.Space) && cube.IsGrounded && player.Game_Mode == "cube")
        {
            CubeJump();
        }
    }
    private void GetSpaceBall()
    {
        if (Input.GetKey(KeyCode.Space) && player.Game_Mode == "ball")
        {
            ball.IsSpaceHeld = true;
        }
        else if (Input.GetKeyUp(KeyCode.Space) && player.Game_Mode == "ball")
        {
            ball.IsSpaceHeld = false;
        }

        if (ball.IsGrounded && player.Game_Mode == "ball" && ball.IsSpaceHeld)
        {
            BallJump();
            if (ball.GravityScale == 1)
            {
                cube.GravityChangeY();
                ufo.GravityChangeY();
            }
            else
            {
                cube.GravityChangeB();
                ufo.GravityChangeB();
            }
        }
    }

    private void GetSpaceUfo()
    {
        if (Input.GetKeyDown(KeyCode.Space) && player.Game_Mode == "ufo")
        {
            UfoJump();
        }
    }

    public void GetSpaceShip()
    {
        if (Input.GetKey(KeyCode.Space) && player.Game_Mode == "ship")
        {
            ship.isSpaceHeld = true;
            ShipJump();
        }
        else if (Input.GetKeyUp(KeyCode.Space) && player.Game_Mode == "ship")
        {
            ship.isSpaceHeld = false;
        }
        if (ship.isSpaceHeld)
        {
            ship.ShipMove();
        }
        else
        {
            ship.ShipStop();
        }
    }

    private void ModeGravityChange()
    {
        if (player.Game_Mode == "cube" || player.Game_Mode == "ufo" || player.Game_Mode == "ship")
        {
            if (cube.GravityY)
            {
                GravityChange();
            }
            else if (cube.GravityB)
            {
                GravityChange();
            }
        }
        if (player.Game_Mode == "ball")
        {
            if (ball.GravityY)
            {
                BallJump();
            }
            if (ball.GravityB)
            {
                BallJump();
            }
        }
    }

    public void GameModeCh()
    {
        /* Проверяем в какой игровой режим перешел игрок 
        и показываем соответсвующую иконку, остальные скрываем */
        SpriteRenderer[] GameSprites = player.GetArrayOfSprites(Sprites);
        foreach (SpriteRenderer spr in GameSprites)
        {
            if (spr && spr != GameSprites[0])
            {
                spr.gameObject.SetActive(false);
            }
        }
        if (player.Game_Mode == "cube")
        {
            GameSprites[1].gameObject.SetActive(true);
        }
        else if (player.Game_Mode == "ball")
        {
            GameSprites[2].gameObject.SetActive(true);
        }
        else if (player.Game_Mode == "ufo")
        {
            GameSprites[3].gameObject.SetActive(true);
        }
        else if (player.Game_Mode == "ship")
        {
            GameSprites[4].gameObject.SetActive(true);
        }
        player.GameModeChanged = false;
    }

    public void CubeJump()
    {
        if (cube.IsJumpPlus)
        {
            cube.JumpPlus(rigibody);
        }
        else
        {
            cube.Jump(rigibody);
        }
    }
    public void UfoJump()
    {
        if (ufo.IsJumpPlus)
        {
            ufo.JumpPlus(rigibody);
        }
        else
        {
            ufo.Jump(rigibody);
        }
    }
    public void ShipJump()
    {
        if (ship.IsJumpPlus)
        {
            ship.JumpPlus(rigibody);
        }
        else
        {
            ship.Jump(rigibody);
        }
    }
    public void BallJump()
    {
        ball.Jump(rigibody);
    }



    public void GravityChange()
    {
        // Меняем гравитацию относительно режима игры
        if (player.Game_Mode == "cube")
            cube.GravityChange(rigibody);
        else if (player.Game_Mode == "ufo")
            ufo.GravityChange(rigibody);
        else if (player.Game_Mode == "ship")
            ship.GravityChange(rigibody);
    }
    public void RotateUfo()
    {
        if (Sprites.Length >= 4)
        {
            SpriteRenderer UfoSprite = Sprites[3];
            if (!player.IsDead && !player.IsFinish)
            {
                if (ufo.GravityScale == 0)
                {
                    UfoSprite.transform.rotation = new Quaternion(0, 0, 0, 0);
                }
                else
                {
                    UfoSprite.transform.Rotate(0, 0, 180);
                }
            }
        }
    }
    public void RotateShip()
    {
        if (Sprites.Length >= 5)
        {
            SpriteRenderer ShipSprite = Sprites[4];
            if (!player.IsDead && !player.IsFinish)
            {
                if (ship.GravityScale == 0)
                {
                    ShipSprite.transform.rotation = new Quaternion(0, 0, 0, 0);
                }
                else
                {
                    ShipSprite.transform.Rotate(180, 0, 0);
                }
            }
        }
    }
    public void RotateBall()
    {
        /* Проверяем, что шар не находится в полете и
        не столкнулся с препятствием. Если условие выполняется,
        вращаем иконку шара по часовой стрелке (если гравитация
        положительная) и против часовой (если отрицательная),
        иначе прекращаем вращение. */
        if (Sprites.Length >= 3)
        {
            SpriteRenderer BallSprite = Sprites[2];
            if (!player.IsDead && !player.IsFinish)
            {
                if (ball.IsGrounded)
                {
                    if (ball.GravityScale == 0)
                    {
                        BallSprite.transform.Rotate(0, 0, (ball.Rotate * usercamera.speed) * (-1));
                    }
                    else
                    {
                        BallSprite.transform.Rotate(0, 0, ball.Rotate * usercamera.speed);
                    }
                }
                else
                {
                    if (ball.GravityScale == 0)
                    {
                        BallSprite.transform.Rotate(0, 0, ((ball.Rotate * usercamera.speed) / 2) * (-1));
                    }
                    else
                    {
                        BallSprite.transform.Rotate(0, 0, (ball.Rotate * usercamera.speed) / 2);
                    }
                }
            }
        }
    }
    public void RotateCube()
    {
        /* Проверяем, что куб находится в полете и
        не столкнулся с препятствием. Если условие выполняется,
        вращаем иконку куба по часовой стрелке (если гравитация
        положительная) и против часовой (если отрицательная),
        иначе прекращаем вращение. */
        SpriteRenderer IconSprite = Sprites[1];
        if (!cube.IsGrounded && !player.IsDead && !player.IsFinish)
        {
            if (cube.GravityScale == 0)
            {
                IconSprite.transform.Rotate(0, 0, (cube.Rotate * usercamera.speed) * (-1));
            }
            else
            {
                IconSprite.transform.Rotate(0, 0, cube.Rotate * usercamera.speed);
            }
        }
        else
        {
            IconSprite.transform.rotation = new Quaternion(0, 0, 0, 0);
        }
    }

    public void MaxVelocity()
    {
        if (player.Game_Mode != "ufo" && player.Game_Mode != "ship")
        {
            player.MaximVelocity(rigibody);
        }
        else if (player.Game_Mode == "ship")
        {
            ship.MaximVelocity(rigibody);
        }
        else
        {
            ufo.MaximVelocity(rigibody);
        }
    }

    public void CameraPositionChanged()
    {
        if (player.Game_Mode == "cube")
        {
            if (Unicon.position.y > mainCamera.position.y + player.PositionOfCameraY)
            {
                usercamera.CameraPosChanged(player, mainCamera);
            }
            if (Unicon.position.y < mainCamera.position.y - player.PositionOfCameraY)
            {
                usercamera.CameraNegChanged(player, mainCamera);
            }
        }
    }

    public void CameraControlPosition()
    {
        float cameraPositionX = mainCamera.position.x;
        // Устанавливаем новую позицию иконки
        if (player.GameModeChanged)
        {
            GameModeCh();
            if (Unicon.position.y > mainCamera.position.y - (player.PositionOfCameraY + 0.8f))
            {
                usercamera.CameraControlPos(player, mainCamera);
            }
        }
        foreach (SpriteRenderer spirte in Sprites)
        {
            spirte.transform.position = new Vector3(cameraPositionX - (player.PositionOfCamera + 0f),
                        Unicon.position.y, Unicon.position.z);
        }
    }

    public void CameraControl()
    {
        if (!EndScene.activeInHierarchy)
        {
            mainCamera.transform.position += new Vector3(usercamera.speed, 0, 0) * usercamera.speed * Time.deltaTime;
            Unicon.transform.position += new Vector3(usercamera.speed, 0, 0) * usercamera.speed * Time.deltaTime;
            if (Unicon.position.y >= player.DeadPositionY)
            {
                RestartLevel();
            }
        }
    }



    public void OnCollisionEnter2D(Collision2D collision)
    {
        /* Проверяем предметы с коллизией на соприкосновение с иконками игрока.
        Если игрок входит в область коллизии пола или платформы,
        то он приземляется. Если коллайдер игрока соприкасается с
        коллайдером препятствия (шипы и левая часть платформы),
        игра прекращается и уровень перезапускается */
        GameObject collisionObject = collision.gameObject;
        if (collisionObject.CompareTag("Floor") ||
            collisionObject.CompareTag("Cube"))
        {
            cube.Land(); // Игрок приземляется на платформу
            if (!ball.IsGrounded)
                ball.Land();
        }
        if (collisionObject.CompareTag("CubeLeft") ||
           collisionObject.CompareTag("Spike"))
        {
            RestartLevel();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        /* Проверка на выход игрока с платформы осуществляется
        с помощью дополнительных коллайдеров, которые установлены
        в конце каждой линии из платформ */
        GameObject collisionObject = collision.gameObject;
        if (collisionObject.CompareTag("Cube"))
        {
            if (cube.IsGrounded)
            {
                cube.IsGrounded = false;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PortalCube"))
        {
            player.GameModeChangeCube();
            if (!ball.IsGrounded)
            {
                cube.IsGrounded = false;
            }
        }
        if (other.CompareTag("PortalBall"))
        {
            player.GameModeChangeBall();
            ball.GravityB = cube.GravityB;
            ball.GravityY = cube.GravityY;
            if (!cube.IsGrounded)
            {
                ball.IsGrounded = false;
            }
        }
        if (other.CompareTag("PortalUfo"))
        {
            player.GameModeChangeUfo();
            rigibody.gravityScale = ufo.GravityForce;
        }
        if (other.CompareTag("PortalShip"))
        {
            player.GameModeChangeShip();
            rigibody.gravityScale = ship.GravityForce;
        }
        if (other.CompareTag("PortalY") && (cube.GravityScale == 0
            || ball.GravityScale == 0 || ufo.GravityScale == 0
            || ship.GravityScale == 0))
        {
            cube.GravityChangeY();
            ufo.GravityChangeY();
            ship.GravityChangeY();
            RotateUfo();
            RotateShip();
            if (player.Game_Mode != "ufo")
                rigibody.velocity = new Vector2(0, -5);
            ball.GravityChangeBallY();
        }
        if (other.CompareTag("PortalB") && (cube.GravityScale == 1
            || ball.GravityScale == 1 || ufo.GravityScale == 1
            || ship.GravityScale == 1))
        {
            cube.GravityChangeB();
            ufo.GravityChangeB();
            ship.GravityChangeB();
            RotateUfo();
            RotateShip();
            if (player.Game_Mode != "ufo")
                rigibody.velocity = new Vector2(0, 5);
            ball.GravityChangeBallB();
        }
        if (other.CompareTag("SphereY"))
        {
            cube.Land();
            cube.OfJumpPlus();
            ufo.OfJumpPlus();
            ship.OfJumpPlus();
        }
        else
        {
            cube.IsJumpPlus = false;
            ufo.IsJumpPlus = false;
            ship.IsJumpPlus = false;
        }
        if (other.CompareTag("PortalAccelerate"))
        {
            usercamera.Accelerate();
        }
        if (other.CompareTag("Star"))
        {
            Finish?.Invoke();
            End();
        }
    }
    private void RestartLevel()
    {
        Time.timeScale = 0f;
        IsReload = true;
        player.Dead();
        player.Pause();
        string current = SceneManager.GetActiveScene().name;
        LoadScene(current);
        Time.timeScale = 1f;
    }

    private void End()
    {
        player.Finish();
        Time.timeScale = 1f;
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneAsync(sceneName));
    }
    private IEnumerator LoadSceneAsync(string sceneName)
    {
        Time.timeScale = 0f;
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
        Time.timeScale = 1f;
    }

    public Transform GetUnicon()
    {
        return Unicon;
    }

    public GameMode GetPlayer()
    {
        return player;
    }
}
