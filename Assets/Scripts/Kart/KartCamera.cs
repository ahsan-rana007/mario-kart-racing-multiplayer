using UnityEngine;

public class KartCamera : KartComponent, ICameraController
{
	public ParticleSystem speedLines;

	public Transform rig;
	public Transform camNode;
	public Transform forwardVP;
	public Transform backwardVP;
	public Transform forwardBoostVP;
	public Transform backwardBoostVP;
	public Transform finishVP;
	public float lerpFactorVP = 3f;
	public float lerpFactorFOV = 1.5f;
	public float normalFOV = 60;
	public float boostFOV = 70;
	public float finishFOV = 45;
	public bool useFinishVP;
	public bool player1;
	public bool player2;

	private float _currentFOV = 60;
	private Transform _viewpoint;
	private bool _shouldLerpCamera = true;
	private bool _lastFrameLookBehind;


    public override void OnLapCompleted(int lap, bool isFinish)
	{
		base.OnLapCompleted(lap, isFinish);

		if (isFinish)
		{
			useFinishVP = true;
		}
	}

	public override void Render()
	{
		base.Render();

		if (Object.HasInputAuthority && _shouldLerpCamera && !GameManager.IsCameraControlled)
		{
			rig.rotation = transform.rotation;
			GameManager.GetCameraControl(this);
		}
	}

	public bool ControlCamera(Camera cam)
	{
		if (this.Equals(null))
		{
			Debug.LogWarning("Releasing camera from kart");
			return false;
		}

		_viewpoint = GetViewpoint();

		if (_shouldLerpCamera)
		{
			ControlCameraLerp(cam);
			if(GameData.splitScreen == 1 && player2)
                ControlCameraLerp(multiCamHold.instance.player2);
        }			
		else
		{
			ControlCameraDriving(cam);
            if (GameData.splitScreen == 1 && player2)
                ControlCameraDriving(multiCamHold.instance.player2);
        }
		return true;
	}

	private void ControlCameraDriving(Camera cam)
	{
		if(GameData.splitScreen ==0)
		{
            var lookBehindThisFrame = _lastFrameLookBehind != Kart.Input.IsLookBehindPressed;

            rig.localEulerAngles = _viewpoint.localEulerAngles;

            _lastFrameLookBehind = Kart.Input.IsLookBehindPressed;

            camNode.localPosition = Vector3.Lerp(
                camNode.localPosition,
                _viewpoint.localPosition,
                Time.deltaTime * lerpFactorVP);

            cam.transform.position = camNode.position;
            cam.transform.rotation = Quaternion.LookRotation(camNode.forward, Vector3.up);
            SetFOV(cam);
        }
		else
		{
			if(player1)
			{
                var lookBehindThisFrame = _lastFrameLookBehind != Kart.Input.IsLookBehindPressed;

                rig.localEulerAngles = _viewpoint.localEulerAngles;

                _lastFrameLookBehind = Kart.Input.IsLookBehindPressed;

                camNode.localPosition = Vector3.Lerp(
                    camNode.localPosition,
                    _viewpoint.localPosition,
                    Time.deltaTime * lerpFactorVP);

                cam.transform.position = camNode.position;
                cam.transform.rotation = Quaternion.LookRotation(camNode.forward, Vector3.up);
                SetFOV(cam);
            }
			if(player2)
			{
				bool tempLookBehind = false;
				if (Input.GetKey(KeyCode.RightAlt))
				{
					tempLookBehind = true;
				}
				else
				{
					tempLookBehind = false;
				}

                var lookBehindThisFrame = _lastFrameLookBehind != tempLookBehind;

                rig.localEulerAngles = _viewpoint.localEulerAngles;

                _lastFrameLookBehind = tempLookBehind;

                camNode.localPosition = Vector3.Lerp(
                    camNode.localPosition,
                    _viewpoint.localPosition,
                    Time.deltaTime * lerpFactorVP);

                cam.transform.position = camNode.position;
                cam.transform.rotation = Quaternion.LookRotation(camNode.forward, Vector3.up);
                SetFOV(cam);
            }
		}
		
	}

	private void ControlCameraLerp(Camera cam)
	{
		cam.transform.position = Vector3.Lerp(cam.transform.position, camNode.position, Time.deltaTime * 2f);
		cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, camNode.rotation, Time.deltaTime * 2f);
		if (Vector3.Distance(cam.transform.position, camNode.position) < 0.05f &&
			Vector3.Dot(cam.transform.forward, camNode.forward) > 0.95f)
		{
			_shouldLerpCamera = false;
		}
	}

	private void SetFOV(Camera cam)
	{
		_currentFOV = useFinishVP ? finishFOV : Kart.Controller.BoostTime > 0 ? boostFOV : normalFOV;
		cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, _currentFOV, Time.deltaTime * lerpFactorFOV);
	}

	private Transform GetViewpoint()
	{
		if(GameData.splitScreen == 0)
		{
            if (Kart.Controller == null) return null;
            if (useFinishVP) return finishVP;

            if (Kart.Input.IsLookBehindPressed)
            {
                return Kart.Controller.BoostTime > 0 ? backwardBoostVP : backwardVP;
            }

            return Kart.Controller.BoostTime > 0 ? forwardBoostVP : forwardVP;
        }
		else
		{
			if(player1)
			{
                if (Kart.Controller == null) return null;
                if (useFinishVP) return finishVP;

                if (Kart.Input.IsLookBehindPressed)
                {
                    return Kart.Controller.BoostTime > 0 ? backwardBoostVP : backwardVP;
                }

                return Kart.Controller.BoostTime > 0 ? forwardBoostVP : forwardVP;
            }
			if(player2)
			{
				bool tempLookBehind = Input.GetKey(KeyCode.RightAlt) ? true : false;

                if (Kart.Controller == null) return null;
                if (useFinishVP) return finishVP;

                if (tempLookBehind)
                {
                    return Kart.Controller.BoostTime > 0 ? backwardBoostVP : backwardVP;
                }

                return Kart.Controller.BoostTime > 0 ? forwardBoostVP : forwardVP;
            }
		}
		return null;
		
	}
}