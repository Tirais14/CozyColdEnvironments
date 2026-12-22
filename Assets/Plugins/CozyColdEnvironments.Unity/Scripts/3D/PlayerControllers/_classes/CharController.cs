using CCEnvs.UnityX.ComponentInjections;
using CCEnvs.UnityX.Components;
using CCEnvs.UnityX.EditorSerialization;
using R3;
using UnityEngine;

#nullable enable
namespace CCEnvs.UnityX.D3
{
    [DisallowMultipleComponent]
    public class CharController : CCBehaviour
    {
        public const float SURFACE_CAST_DISTANCE_MIN = 0.01f;
        public const float MOVE_SPEED_MIN = 0f;
        public const float AIR_MOVE_SPEED_MIN = 0f;
        public const float JUMP_HEIGHT_MIN = 0f;
        public const float FLY_MOVE_SPEED_MIN = 0f;
        public const float RUN_SPEED_MODIFIER_MIN = 0f;

        public const float SURFACE_CAST_DISTANCE_DEFAULT = 0.4f;
        public const float GRAVITY_DEFAULT = -35f;

        [Header("Settings")]
        [Space(6f)]

        [SerializeField, Min(MOVE_SPEED_MIN)]
        protected float moveSpeed = 6f;

        [SerializeField, Min(FLY_MOVE_SPEED_MIN)]
        protected float airSpeedModifier = 0.5f;

        [SerializeField, Min(JUMP_HEIGHT_MIN)]
        protected float jumpHeight = 1.6f;

        [SerializeField, Min(RUN_SPEED_MODIFIER_MIN)]
        protected float runSpeedModifier = 1.45f;

        [Header("Physics")]
        [Space(6f)]

        [SerializeField]
        protected Transform surfaceCastPoint;

        [SerializeField]
        protected SerializedNullable<LayerMask> surfaceLayers;

        [SerializeField, Min(SURFACE_CAST_DISTANCE_MIN)]
        protected float surfaceCastDistance = SURFACE_CAST_DISTANCE_DEFAULT;

        [SerializeField]
        protected float gravity = GRAVITY_DEFAULT;

        private readonly ReactiveProperty<Vector3> lastTravelDistance = new();

        private Vector3 velocity;
        private Vector3 moveDirection;

        private Vector3? targetPoint;

        private bool jumpRequested;

        [field: GetBySelf]
        public CharacterController core { get; private set; } = null!;

        public bool IsGrounded { get; private set; }
        public bool IsRunning { get; private set; }
        public bool IsMoveToCompleted { get; private set; }

        public float RunSpeedModifier {
            get => runSpeedModifier;
            private set => runSpeedModifier = Mathf.Max(RUN_SPEED_MODIFIER_MIN, value);
        }
        public float MoveSpeed {
            get => moveSpeed;
            private set => moveSpeed = Mathf.Max(MOVE_SPEED_MIN, value);
        }
        public float AirSpeedModifier {
            get => airSpeedModifier;
            private set => airSpeedModifier = Mathf.Max(AIR_MOVE_SPEED_MIN, value);
        }
        public float JumpHeight {
            get => jumpHeight;
            private set => jumpHeight = Mathf.Max(JUMP_HEIGHT_MIN, value);
        }
        public Transform SurfaceCastPoint {
            get => surfaceCastPoint;
            private set => surfaceCastPoint = value;
        }
        public float Gravity {
            get => gravity;
            private set => gravity = value;
        }
        public float SurfaceCastDistance {
            get => surfaceCastDistance;
            private set => surfaceCastDistance = Mathf.Max(SURFACE_CAST_DISTANCE_MIN, value);
        }

        public LayerMask? SurfaceLayers {
            get => surfaceLayers;
            private set => surfaceLayers = value;
        }

        protected virtual void Update()
        {
        }

        protected virtual void LateUpdate()
        {
            if (core.enabled)
            {
                RaycastSurface();
                HandlePhysics();
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            lastTravelDistance.Dispose();
        }

        public void Run(bool state = true)
        {
            if (state && IsGrounded)
                IsRunning = true;
            else
                IsRunning = false;
        }

        public void Move(Vector3 dir)
        {
            moveDirection = dir;
        }

        public void MoveTo(Vector3 target)
        {
            targetPoint = target;
            IsMoveToCompleted = false;
        }

        public void StopMoveTo()
        {
            targetPoint = null;
            IsMoveToCompleted = false;
        } 

        public void MoveByInput(Vector2 inputValue)
        {
            var dir = new Vector3(inputValue.x, 0f, inputValue.y).normalized;

            Move(dir);
        }

        public void Jump()
        {
            if (!jumpRequested && IsGrounded)
                jumpRequested = true;
        }

        public Observable<Vector3> ObserveTravelDistance() => lastTravelDistance;

        protected virtual Vector3 ResolveDirection(Vector3 moveDirection)
        {
            return cTransform.right * moveDirection.x + cTransform.forward * moveDirection.z;
        }

        private void RaycastSurface()
        {
            IsGrounded = Physics.CheckSphere(
                surfaceCastPoint.transform.position,
                surfaceCastDistance / 2,
                surfaceLayers.Data ?? Physics.AllLayers
                );
        }

        private void TryJump()
        {
            if (!IsGrounded)
                return;

            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpRequested = false;
        }

        private float ResolveMoveSpeed()
        {
            if (IsRunning)
                return moveSpeed * RunSpeedModifier;
            else if (!IsGrounded)
                return moveSpeed * airSpeedModifier;

            return moveSpeed;
        }

        private void HandlePhysics()
        {
            if (IsGrounded && velocity.y < 0f)
                velocity.y = -2f;

            if (targetPoint.HasValue || moveDirection != Vector3.zero)
                ApplyMoveDirection();

            if (jumpRequested)
                TryJump();

            ApplyGravity();

            moveDirection = default;
            IsRunning = false;
        }

        private void ApplyMoveDirection()
        {
            var dir = ResolveDirection(moveDirection);
            var speed = ResolveMoveSpeed();
            var motion = speed * Time.deltaTime * dir;

            if (targetPoint.HasValue)
            {
                var toTarget = targetPoint.Value - cTransform.position;
                toTarget.y = 0f;

                if (toTarget.magnitude <= motion.magnitude)
                {
                    motion = toTarget;
                    StopMoveTo();
                    IsMoveToCompleted = true;
                    moveDirection = Vector3.zero;
                }
                else
                {
                    motion = toTarget.normalized * motion.magnitude;
                }
            }

            var previousPos = cTransform.position;
            core.Move(motion);
            lastTravelDistance.Value = cTransform.position - previousPos;
        }

        private void ApplyGravity()
        {
            velocity.y += gravity * Time.deltaTime;

            core.Move(velocity * Time.deltaTime);
        }
    }
}
