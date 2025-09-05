//using UnityEditorInternal;
using AdvancedPeopleSystem;
using Polyperfect.Crafting.Framework;
using Polyperfect.Crafting.Integration;
using UnityEngine;
using UnityEngine.AI;

namespace Polyperfect.Crafting.Demo
{
    [DefaultExecutionOrder(10)]
    [RequireComponent(typeof(NavMeshAgent))]
    public class ThirdPersonCommandablePlayer : CommandablePlayer
    {
        #region Fields

        // public enum ActionType
        // {
        //     None,Move,Place,Interact
        // }

        //ActionType currentAction;
        public override string __Usage => "Allows various commands such as Move, Gather, and others to be issued.";
        public BaseItemStackInventory TargetInventory;
        public float InteractDistance = 1f;
        public float WalkSpeed = 1.5f;
        public float RunSpeed = 5f;
        public float VerticalReach = 3f;
        // CAMERA
        public Camera playerCamera;
        public bool cameraEnabled = true;
        public bool initCameraOnSpawn = true;
        public string cameraName = "Main Camera";
        public Vector3 cameraPositionOffset = new Vector3(0, 10, 1);
        public Vector3 cameraRotationOffset = new Vector3(45, 0, 0);

        public float minCameraHeight = 2,
            maxCameraHeight = 15,
            minCameraVertical = 1.5f,
            maxCameraVertical = 14.5f,
            cameraZoomSpeed = 15,
            cameraZoomPower = 15,
            cameraRotateSpeed = 150f;

        private float currentCameraHeight, cameraHeightTarget, currentCameraVertical, cameraVerticalTarget;
        public KeyCode moveKey = KeyCode.Mouse0,
            standKey = KeyCode.LeftShift,
            camRotateKeyLeft = KeyCode.LeftArrow,
            camRotateKeyRight = KeyCode.RightArrow;

        public bool allowHoldKey = true;
        public float holdMoveCd = 0.1f, nextHoldMove;
        public bool charLookAtCursorWhileStanding = true, canRotateCamera = true;
        ICommand currentCommand;
        NavMeshAgent _agent;
        public RuntimeAnimatorController controller;
        #endregion
        public void Awake()
        {
            InitCameraValues();
            InitCamera();
            initializeCharacter();
        }
        protected new void Start()
        {
            
            base.Start();
            
            _agent = GetComponent<NavMeshAgent>();
            //if (!TargetInventory)
            //{
            //    Debug.LogError($"No target inventory for {nameof(CommandablePlayer)} on {gameObject.name}.");
            //    enabled = false;
            //    return;
            //}
        }
        public void initializeCharacter()
        {
            this.transform.GetChild(0).GetComponent<CharacterCustomization>().LoadCharacterFromFile(Application.streamingAssetsPath + "/Kelvin.json");
            this.transform.GetChild(0).transform.GetComponent<Animator>().runtimeAnimatorController = controller;
            //this.transform.GetComponent<Animator>().avatar = this.transform.GetChild(0).GetComponent<Animator>().avatar;
            //Destroy(this.transform.GetChild(0).GetComponent<Animator>());
        }
        new void Update()
        {
            base.Update();
            switch (currentCommand)
            {
                case MoveCommand moveCommand:
                    if (IsInRangeOf(moveCommand.Position)) 
                        moveCommand.Complete();
                    break;
            }
            CameraLogic();
        }
        public void LateUpdate()
        {
            HandleCamera();
        }
        private void InitCameraValues()
        {
            currentCameraHeight = cameraPositionOffset.y;
            cameraHeightTarget = currentCameraHeight;
            currentCameraVertical = cameraPositionOffset.z;
            cameraVerticalTarget = currentCameraVertical;
        }
        private void InitCamera()
        {
            if (!initCameraOnSpawn && playerCamera != null) return;
            Camera cam = GameObject.Find(cameraName).GetComponent<Camera>();
            if (cam == null)
            {
                cam = Camera.main;
                if (cam == null)
                {
                    Debug.LogError("TOPDOWN_CLICK_CONTROLLER: NO CAMERA FOUND! MAKE SURE TO EITHER DRAG AND DROP ONE, OR ENABLE INIT CAMERA AND TYPE A VALID CAMERA NAME OR MAIN CAMERA TAG");
                }
                else
                {
                    playerCamera = cam;
                }
            }
            else
            {
                playerCamera = cam;
            }

            if (playerCamera == null) return;
            playerCamera.transform.eulerAngles = cameraRotationOffset;
            InstantCameraUpdate();
        }
        void InstantCameraUpdate()
        {
            Vector3 targetPos = transform.position - (playerCamera.transform.forward * currentCameraHeight);
            targetPos.z -= currentCameraVertical;
            playerCamera.transform.position = targetPos;
        }
        private void CameraLogic()
        {
            if (!cameraEnabled) return;
            CameraInputs();
            LerpCameraHeight();
        }
        private void CameraInputs()
        {
            HandleCameraZoom();
        }

        private void HandleCameraZoom()
        {
            if (Input.mouseScrollDelta.y == 0) return;
            float heightDifference = Input.mouseScrollDelta.y < 0f ? cameraZoomPower : -cameraZoomPower;
            cameraHeightTarget = currentCameraHeight + heightDifference;
            cameraVerticalTarget = currentCameraVertical + heightDifference;
            if (cameraHeightTarget > maxCameraHeight) cameraHeightTarget = maxCameraHeight;
            else if (cameraHeightTarget < minCameraHeight) cameraHeightTarget = minCameraHeight;
            if (cameraVerticalTarget > maxCameraVertical) cameraVerticalTarget = maxCameraVertical;
            else if (cameraVerticalTarget < minCameraVertical) cameraVerticalTarget = minCameraVertical;
        }
        private void LerpCameraHeight()
        {
            //currentCameraHeight = Mathf.Lerp(currentCameraHeight, cameraHeightTarget, Time.deltaTime * cameraZoomSpeed);
            //currentCameraVertical = Mathf.Lerp(currentCameraVertical, cameraVerticalTarget, Time.deltaTime * cameraZoomSpeed);
        }
        private void HandleCamera()
        {
            if (!cameraEnabled) return;
            if (canRotateCamera)
            {
                Vector3 eulerAngles = playerCamera.transform.rotation.eulerAngles;
                if (Input.GetKey(camRotateKeyLeft))
                {
                    playerCamera.transform.rotation = Quaternion.Euler(eulerAngles.x,
                        eulerAngles.y - cameraRotateSpeed * Time.deltaTime, eulerAngles.z);

                }
                else if (Input.GetKey(camRotateKeyRight))
                {
                    playerCamera.transform.rotation = Quaternion.Euler(eulerAngles.x,
                        eulerAngles.y + cameraRotateSpeed * Time.deltaTime, eulerAngles.z);
                }
            }

            playerCamera.transform.position = (transform.position + Vector3.up * 0.8f) - (playerCamera.transform.forward * currentCameraHeight);
        }
        // bool IsAbleToStartPlacing()
        // {
        //     return Vector3.Distance(placeInfo.Position, transform.position) < InteractDistance;
        // }
        //
        // bool IsAbleToStartInteracting() => interactTarget && Vector3.Distance(transform.position,interactTarget.transform.position)<InteractDistance;

        public void MoveTo(Vector3 item)
        {
            StopInteracting();
            SetDestination(item);
            //currentAction = ActionType.Move;
        }  

        Vector3 lastSetDest;
        void SetDestination(Vector3 item)
        {
            var shouldRun = Vector3.Distance(item, lastSetDest) < .5f;
            _agent.speed = shouldRun ? RunSpeed : WalkSpeed;
            lastSetDest = item;
            
            _agent.SetDestination(item);
            _agent.stoppingDistance = .5f;
        }
        
        /*public void PlaceAtPosition(Vector3 position)
        {
            StopInteracting();
            SetDestination(position);
            //currentAction = ActionType.Place;
            var placeOrientation = Quaternion.LookRotation(Vector3.ProjectOnPlane(position - transform.position, Vector3.up), Vector3.up);
            placeInfo = new PlacementInfo(position, placeOrientation);
        }
        public void PlaceWithInfo(PlacementInfo info,Action<GameObject> onComplete)
        {
            StopInteracting();
            SetDestination(info.Position);
            //currentAction = ActionType.Place;
            placeInfo = info;
            onPlaceComplete = onComplete;
        }*/

        public void StopMoving()
        {
            SetDestination(_agent.nextPosition);
            //currentAction = ActionType.None;
        }


        // void MoveToAndInteractWith(BaseInteractable target)
        // {
        //     SetDestination(target.transform.position);
        //     if (interactTarget == target)
        //         return;
        //     StopInteracting();   
        //     _agent.stoppingDistance = InteractDistance*.5f;
        //     interactTarget = target;
        //     //currentAction = ActionType.Interact;
        // }

        


        public override void IssueCommand(ICommand command)
        {
            command.OnDone += () =>
            {
                if (currentCommand == command) 
                    currentCommand = null;
            };
            switch (command)
            {
                case MoveCommand moveCommand:
                    currentCommand?.Cancel();
                    MoveTo(moveCommand.Position);
                    currentCommand = command;
                    break; 
                case InteractCommand interactCommand:
                    var targetPosition = interactCommand.Interactable.transform.position;
                    if (!interactCommand.Interactable.transform.IsChildOf(transform)&&!IsInRangeOf(targetPosition))
                    {
                        var interimMoveCommand = new MoveCommand(targetPosition);
                        interimMoveCommand.OnComplete += ()=>IssueCommand(interactCommand);
                        interimMoveCommand.OnCancel += ()=>interactCommand.Cancel();
                        IssueCommand(interimMoveCommand);
                    }
                    else
                    {
                        InteractWith(interactCommand.Interactable);
                        interactCommand.Complete();
                    }

                    break;
                case PlaceCommand placeCommand:
                    var placePosition = placeCommand.Info.Position;
                    if (!IsInRangeOf(placePosition))
                    {
                        var interimMoveCommand = new MoveCommand(placePosition);
                        interimMoveCommand.OnComplete += ()=>IssueCommand(placeCommand);
                        interimMoveCommand.OnCancel += ()=>placeCommand.Cancel();
                        IssueCommand(interimMoveCommand);
                    }
                    else
                    {
                        var placed = ExecutePlace(placeCommand.Info);
                        if (placed)
                            placeCommand.Complete();
                        else
                            placeCommand.Cancel();
                    }

                    break;
                case StopCommand _:
                    currentCommand?.Cancel();
                    StopInteracting();
                    StopMoving();
                    command.Complete();
                    break;
                default:
                    command.Cancel();
                    break;
            }
        }

        bool IsInRangeOf(Vector3 targetPosition)
        {
            var displacement = targetPosition - transform.position;
            var up = Vector3.up;
            var verticalDisplacement = Vector3.Project(displacement,up);
            var horizontalDisplacement = Vector3.ProjectOnPlane(displacement, up);
            if (Vector3.Dot(verticalDisplacement,up) > 0)
                verticalDisplacement = Vector3.MoveTowards(verticalDisplacement, Vector3.zero, VerticalReach);
            
            return (verticalDisplacement+horizontalDisplacement).magnitude < InteractDistance;
        }
        public void BuyItem(string id)
        {
           TargetInventory.InsertPossible(new ItemStack(new RuntimeID(long.Parse(id)), 1));
        }
    }
}