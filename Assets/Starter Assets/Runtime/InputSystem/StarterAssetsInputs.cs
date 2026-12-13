using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using System.Collections;
#endif

namespace StarterAssets
{
	public class StarterAssetsInputs : MonoBehaviour
	{
		[Header("Character Input Values")]
		public Vector2 move;
		public Vector2 look;
		public bool jump;
		public bool sprint;

        [Header("Sonido de disparo")]
        public AudioSource audioSource;
        public AudioClip sonidoDisparo;

        [Header("Movement Settings")]
		public bool analogMovement;

		[Header("Mouse Cursor Settings")]
		public bool cursorLocked = true;
		public bool cursorInputForLook = true;

		[Header("Shooting Settings")]
		public GameObject projectileprefab;
		public Transform shootspawnpoint;
		public float shootforce = 30f;

		private int shotsFired = 0;
		private bool isReloading = false;

#if ENABLE_INPUT_SYSTEM
        public void OnMove(InputValue value)
		{
			MoveInput(value.Get<Vector2>());
		}

		public void OnLook(InputValue value)
		{
			if(cursorInputForLook)
			{
				LookInput(value.Get<Vector2>());
			}
		}

		//public void OnJump(InputValue value)
		//{
		//	JumpInput(value.isPressed);
		//}

		public void OnSprint(InputValue value)
		{
			SprintInput(value.isPressed);
		}

		public void OnShoot(InputValue value)
        {
            Debug.Log("Shoot Triggered");
			Shoot();
        }
#endif
        private void Shoot()
        {
            if (isReloading) return;

            Debug.Log("REAL SHOOT");
            if (audioSource != null && sonidoDisparo != null)
            {
                audioSource.PlayOneShot(sonidoDisparo);
            }
            GameObject newProjectile = Instantiate(projectileprefab, shootspawnpoint.position, shootspawnpoint.rotation);
            newProjectile.name = "Projectile " + Time.time;
            newProjectile.GetComponent<Rigidbody>().AddForce(shootspawnpoint.up * shootforce, ForceMode.Impulse);
            Destroy(newProjectile, 5f);

            shotsFired++;
            if (shotsFired >= 3)
            {
                StartCoroutine(Reload());
            }
        }

        private IEnumerator Reload()
        {
            isReloading = true;
            Debug.Log("Recargando...");
            yield return new WaitForSeconds(2f);
            shotsFired = 0;
            isReloading = false;
            Debug.Log("Recarga lista");
        }

        public void MoveInput(Vector2 newMoveDirection)
		{
			move = newMoveDirection;
		} 

		public void LookInput(Vector2 newLookDirection)
		{
			look = newLookDirection;
		}

		public void JumpInput(bool newJumpState)
		{
			jump = newJumpState;
		}

		public void SprintInput(bool newSprintState)
		{
			sprint = newSprintState;
		}
		
		private void OnApplicationFocus(bool hasFocus)
		{
			SetCursorState(cursorLocked);
		}

		private void SetCursorState(bool newState)
		{
			Cursor.lockState = newState ? CursorLockMode.Locked : CursorLockMode.None;
		}
	}
	
}