using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Bs.Addressable;
using Bs.Core;
using Bs.Rendering;
using Cinemachine;
using Cs.Core;
using Cs.Core.IoC;
using Cs.Logging;
using Cs.Math;
using Cysharp.Threading.Tasks;
using FX;
using FX.Define;
using Microsoft.CodeAnalysis;
using NKC;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

[assembly: SuppressIldasm]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: CompilationRelaxations(8)]
[assembly: AssemblyVersion("0.0.0.0")]
[module: SuppressIldasm]
namespace Microsoft.CodeAnalysis
{
	[CompilerGenerated]
	[Microsoft.CodeAnalysis.Embedded]
	internal sealed class EmbeddedAttribute : Attribute
	{
	}
}
namespace System.Runtime.CompilerServices
{
	[Microsoft.CodeAnalysis.Embedded]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, AllowMultiple = false, Inherited = false)]
	[CompilerGenerated]
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			NullableFlags = new byte[1] { P_0 };
		}

		public NullableAttribute(byte[] P_0)
		{
			NullableFlags = P_0;
		}
	}
	[CompilerGenerated]
	[Microsoft.CodeAnalysis.Embedded]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			Flag = P_0;
		}
	}
}
public class PositionToAreaMask : MonoBehaviour
{
	public Renderer GroundRenderer;

	private MaterialPropertyBlock OBF_6545;

	private const string OBF_30442 = "_Position";

	private void Start()
	{
		if (OBF_6545 == null)
		{
			OBF_6545 = new MaterialPropertyBlock();
		}
	}

	private void Update()
	{
		if (GroundRenderer != null && OBF_6545 != null)
		{
			OBF_6545.SetVector("_Position", base.transform.position);
			GroundRenderer.SetPropertyBlock(OBF_6545);
		}
	}
}
public class VfxCameraManager : MonoBehaviour
{
	public Transform m_TargetRoot;

	public Camera m_MainCam;

	public CinemachineBrain m_CinemachineBrain;

	public CinemachineFreeLook m_FreeLookCam;

	private void Start()
	{
		m_MainCam.enabled = true;
		m_CinemachineBrain.enabled = true;
		OBF_5558();
	}

	private void OBF_5558()
	{
		if (m_TargetRoot != null)
		{
			Transform transform = m_TargetRoot.Find("ANIM_ROOT").Find("Bip001");
			if (transform != null)
			{
				m_FreeLookCam.Follow = transform;
				m_FreeLookCam.LookAt = transform;
			}
			else
			{
				Debug.LogWarning("Null Target");
			}
		}
		else
		{
			Debug.LogWarning("VfxUnitController에서 Unit 을 찾을 수 없습니다.");
		}
	}
}
public sealed class VfxNiloModelController : MonoBehaviour, NKC_FX_TIMESCALE.IOwner
{
	[SerializeField]
	private string unitName;

	[SerializeField]
	private string defaultAnimationName;

	[SerializeField]
	private string defaultSceneName;

	[SerializeField]
	private int readyLoopMaxCount = 1;

	private NKC_FX_TIMESCALE OBF_18351;

	private CinemachineFreeLookDev OBF_9152;

	private bool OBF_32065;

	private bool OBF_25949;

	private bool OBF_16841;

	private bool OBF_2170;

	private bool OBF_24376;

	public bool OBF_9080 => OBF_16841;

	public void ExecuteEnvAnim(string OBF_8622)
	{
		ReservePause(OBF_16841: false);
		OBF_8990.OBF_34015.OBF_13747(OBF_12718: false);
		OBF_8990.OBF_34015.OBF_32561(OBF_8622, OBF_8622.Contains("READY"));
	}

	public void ExecuteUnitEventSkip(string OBF_8622)
	{
		OBF_33737(OBF_8622, OBF_26669: true);
	}

	public void ExecuteUnitEvent(string OBF_8622)
	{
		OBF_33737(OBF_8622, OBF_26669: false);
	}

	public void ExecuteNovaBurstActive()
	{
		OBF_8990.OBF_34015.OBF_25743(OBF_3790: false, OBF_34128: true);
	}

	public void ExecuteNovaBurstCancel()
	{
		OBF_8990.OBF_34015.OBF_25743(OBF_3790: true, OBF_34128: false);
	}

	public void ExecuteNovaBurstLevelUp()
	{
		OBF_8990.OBF_34015.OBF_25743(OBF_3790: false, OBF_34128: false);
	}

	public void ExecuteUnitEventContinue(string OBF_8622)
	{
		ReservePause(OBF_16841: false);
		OBF_8990.OBF_34015.OBF_13747(OBF_12718: true);
		OBF_8990.OBF_34015.OBF_22965(OBF_0090: false);
		OBF_8990.OBF_34015.OBF_33737(OBF_8622);
	}

	public void ExecuteUnitEventFreeCam(string OBF_8622)
	{
		ReservePause(OBF_16841: false);
		OBF_8990.OBF_34015.OBF_13747(OBF_12718: false);
		OBF_8990.OBF_34015.OBF_22965(OBF_0090: true);
		OBF_8990.OBF_34015.OBF_33737(OBF_8622);
	}

	public void MoveMapXOffset(float OBF_32379)
	{
		OBF_8990.OBF_34015.OBF_27003(OBF_32379);
	}

	public void MoveMapZOffset(float OBF_8147)
	{
		OBF_8990.OBF_34015.OBF_27003(OBF_8147);
	}

	public void SetEndPause(bool OBF_5084)
	{
		OBF_8990.OBF_34015.OBF_14268 = OBF_5084;
	}

	public void ReserveStepping()
	{
		OBF_24376 = true;
		DynamicBoneUpdater.ReservePauseStep();
	}

	public void ReservePause(bool OBF_16841)
	{
		RenderTimer.SetPause(RenderTimer.PauseFlag.Default, OBF_16841);
		DynamicBoneUpdater.ReservePause(OBF_16841);
		if (OBF_18351 != null)
		{
			OBF_18351.UpdatePausedUi();
		}
	}

	private void Awake()
	{
		OBF_7187().Forget();
	}

	private void OBF_33737(string OBF_8622, bool OBF_26669)
	{
		OBF_18351.Pause(pause: false);
		OBF_8990.OBF_34015.OBF_13747(OBF_12718: false);
		OBF_8990.OBF_34015.OBF_22965(OBF_0090: false);
		OBF_8990.OBF_34015.OBF_33737(OBF_8622, OBF_26669);
	}

	private async UniTask OBF_7187()
	{
		GameObject gameObject = GameObject.Find("UnitArea");
		if (gameObject != null)
		{
			NKCComNiloModel componentInChildren = gameObject.GetComponentInChildren<NKCComNiloModel>(includeInactive: true);
			if (componentInChildren != null)
			{
				if (string.IsNullOrEmpty(unitName))
				{
					unitName = componentInChildren.gameObject.name;
					if (unitName.Contains("_MON_", StringComparison.OrdinalIgnoreCase))
					{
						unitName += "_01";
					}
				}
				Animator componentInChildren2 = componentInChildren.GetComponentInChildren<Animator>(includeInactive: true);
				if (componentInChildren2 != null)
				{
					if (componentInChildren2.cullingMode != AnimatorCullingMode.AlwaysAnimate)
					{
						Debug.LogWarning("<color=green><b>Unit Animator</b></color>의 <color=yellow><b>Culling Mode</b></color>가 <color=red><b>Always Animate</b></color>가 아니면, 카메라 연출이 정상 작동하지 않습니다.", componentInChildren2);
					}
				}
				else
				{
					Debug.LogWarning("Animator 컴포넌트를 찾을 수 없습니다. Unit 프리펩의 Animator 컴포넌트를 확인하세요.", componentInChildren);
				}
			}
			else
			{
				Debug.LogWarning("NKCComNiloModel 컴포넌트를 찾을 수 없습니다. Unit 프리펩의 컴포넌트를 확인하세요.", gameObject);
			}
		}
		else
		{
			Debug.LogWarning("UnitArea 오브젝트를 찾을 수 없습니다.", this);
		}
		GameObject gameObject2 = GameObject.Find("VfxUtilityContoller");
		OBF_18351 = gameObject2.GetComponentInChildren<NKC_FX_TIMESCALE>();
		if (OBF_18351 != null)
		{
			OBF_18351.SetOwner(this);
		}
		OBF_2170 = false;
		await OBF_16882();
		OBF_9152 = Camera.main.GetComponent<CinemachineFreeLookDev>();
		if (OBF_9152 != null && OBF_8990.OBF_34015.OBF_18530 != null)
		{
			OBF_9152.Initialize(OBF_8990.OBF_34015.OBF_18530.transform);
		}
	}

	private void OnDestroy()
	{
		if (OBF_18351 != null)
		{
			OBF_18351.SetOwner(null);
		}
	}

	private void Update()
	{
		if (!OBF_32065)
		{
			return;
		}
		OBF_16841 = DynamicBoneUpdater.Paused;
		OBF_2170 = OBF_24376;
		if (OBF_18351 != null)
		{
			OBF_18351.UpdatePausedUi();
		}
		OBF_25949 = false;
		if (DefineCheck.UNITY_EDITOR() && (OBF_8990.OBF_34015.OBF_9080 || OBF_16841))
		{
			OBF_25949 = IsAnimWindowRecording();
		}
		if (!OBF_16841 || OBF_2170)
		{
			float OBF_16230 = (OBF_2170 ? (1f / 30f) : OBF_15742.OBF_15557);
			if (!OBF_25949)
			{
				OBF_8990.OBF_34015.OBF_3052(OBF_16230);
			}
			OBF_8990.OBF_34015.OBF_9255(OBF_16230);
		}
	}

	private void LateUpdate()
	{
		if (OBF_32065 && (!OBF_16841 || OBF_2170))
		{
			float num = (OBF_2170 ? (1f / 30f) : OBF_15742.OBF_15557);
			if (!OBF_25949)
			{
				OBF_8990.OBF_34015.OBF_28754(num);
			}
			OBF_8990.OBF_34015.OBF_31265(num);
			OBF_24376 = false;
			OBF_2170 = false;
		}
	}

	private async UniTask OBF_16882()
	{
		await OBF_8990.OBF_34015.OBF_0307(unitName, defaultAnimationName, defaultSceneName, readyLoopMaxCount);
		OBF_32065 = true;
	}

	public static bool IsAnimWindowRecording()
	{
		return false;
	}

	private void OnDrawGizmos()
	{
		Camera main = Camera.main;
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix = Matrix4x4.TRS(main.transform.position, main.transform.rotation, Vector3.one);
		if (main.orthographic)
		{
			float z = main.farClipPlane - main.nearClipPlane;
			float z2 = (main.farClipPlane + main.nearClipPlane) * 0.5f;
			Gizmos.DrawWireCube(new Vector3(0f, 0f, z2), new Vector3(main.orthographicSize * 2f * main.aspect, main.orthographicSize * 2f, z));
		}
		else
		{
			Gizmos.DrawFrustum(Vector3.zero, main.fieldOfView, main.farClipPlane, main.nearClipPlane, main.aspect);
		}
		Gizmos.matrix = matrix;
	}
}
namespace Cinemachine
{
	[ExecuteAlways]
	[RequireComponent(typeof(CinemachineFreeLook))]
	public class CinemachineFreeLookDev : MonoBehaviour
	{
		public Transform m_Model;

		public Transform m_FollowTransform;

		public Transform m_LookAtTransform;

		public Transform m_TopRigTransform;

		public Transform m_MidRigTransform;

		public Transform m_LowRigTransform;

		public string m_FolloewBoneName = "ANIM_ROOT";

		public string m_LookAtBoneName = "Bip001 Spine";

		public string m_TopRigBoneName = "Bone_Nose";

		public string m_MidRigBoneName = "Bip001 Spine2";

		public string m_LowRigBoneName = "Bip001 Pelvis";

		private Transform OBF_27042;

		private CinemachineFreeLook OBF_23964;

		private void Awake()
		{
			OBF_13060();
			if (m_Model != null)
			{
				Initialize(m_Model);
			}
		}

		private void OnEnable()
		{
			if (m_Model != null)
			{
				Initialize(m_Model);
			}
		}

		private void Start()
		{
			if (OBF_23964 != null)
			{
				OBF_23964.enabled = true;
			}
		}

		private void OBF_13060()
		{
			OBF_23964 = GetComponent<CinemachineFreeLook>();
			if (OBF_23964 != null)
			{
				OBF_23964.enabled = false;
			}
		}

		public void Initialize(Transform OBF_29333)
		{
			m_Model = OBF_29333;
			OBF_27042 = OBF_27042;
			if (OBF_23964 == null)
			{
				OBF_23964 = GetComponent<CinemachineFreeLook>();
			}
			if (m_Model != null)
			{
				OBF_27042 = OBF_24785.OBF_31189(m_Model, "ANIM_ROOT");
			}
			if (OBF_27042 != null)
			{
				if (!m_FollowTransform)
				{
					m_FollowTransform = OBF_24785.OBF_31189(m_Model, m_FolloewBoneName);
				}
				if (!m_LookAtTransform)
				{
					m_LookAtTransform = OBF_24785.OBF_31189(m_Model, m_LookAtBoneName);
				}
				if (!m_TopRigTransform)
				{
					m_TopRigTransform = OBF_24785.OBF_31189(m_Model, m_TopRigBoneName);
				}
				if (!m_MidRigTransform)
				{
					m_MidRigTransform = OBF_24785.OBF_31189(m_Model, m_MidRigBoneName);
				}
				if (!m_LowRigTransform)
				{
					m_LowRigTransform = OBF_24785.OBF_31189(m_Model, m_LowRigBoneName);
				}
				OBF_23964.Follow = m_FollowTransform;
				OBF_23964.LookAt = m_LookAtTransform;
				OBF_23964.GetRig(0).LookAt = m_TopRigTransform;
				OBF_23964.GetRig(1).LookAt = m_MidRigTransform;
				OBF_23964.GetRig(2).LookAt = m_LowRigTransform;
			}
		}
	}
	[RequireComponent(typeof(CinemachineFreeLook))]
	public class CinemachineFreeLookZoom : MonoBehaviour
	{
		public Vector2 HeightRange = Vector2.zero;

		public Vector2 RadiusRange = Vector2.zero;

		private CinemachineFreeLook OBF_23964;

		private CinemachineRecomposer OBF_30139;

		public CinemachineFreeLook.Orbit[] originalOrbits = new CinemachineFreeLook.Orbit[0];

		[Range(0f, 1f)]
		public float StartValue = 0.1f;

		[Range(0.01f, 1f)]
		[Tooltip("The minimum scale for the orbits")]
		public float minScale = 0.5f;

		[Range(1f, 5f)]
		[Tooltip("The maximum scale for the orbits")]
		public float maxScale = 1f;

		[Tooltip("The Vertical axis.  Value is 0..1.  How much to scale the orbits")]
		public AxisState zAxis = new AxisState(0f, 1f, wrap: false, rangeLocked: true, 50f, 0.1f, 0.1f, "Mouse ScrollWheel", invert: false);

		private Vector2 OBF_24504 = Vector2.zero;

		private bool OBF_4217;

		public void SetFixedNear(bool OBF_5946)
		{
			base.enabled = !OBF_5946;
			if (OBF_5946)
			{
				HeightRange.x = 0.5f;
			}
			else
			{
				HeightRange = OBF_24504;
			}
			zAxis.Value = (OBF_5946 ? 0.005f : StartValue);
			OBF_10955(zAxis.Value);
		}

		private void OnValidate()
		{
			minScale = Mathf.Max(0.01f, minScale);
			maxScale = Mathf.Max(minScale, maxScale);
		}

		private void Awake()
		{
			OBF_23964 = GetComponentInChildren<CinemachineFreeLook>();
			if (OBF_23964 != null)
			{
				if (originalOrbits.Length != OBF_23964.m_Orbits.Length)
				{
					originalOrbits = new CinemachineFreeLook.Orbit[OBF_23964.m_Orbits.Length];
					Array.Copy(OBF_23964.m_Orbits, originalOrbits, OBF_23964.m_Orbits.Length);
				}
				zAxis.Value = StartValue;
				OBF_10955(zAxis.Value);
			}
			OBF_24504 = HeightRange;
		}

		private void Update()
		{
			if (OBF_23964 != null && !OBF_4217)
			{
				zAxis.Update(Time.deltaTime);
				OBF_10955(zAxis.Value);
			}
		}

		private void OBF_10955(float OBF_20577)
		{
			float value = Mathf.Lerp(minScale, maxScale, OBF_20577);
			float value2 = Mathf.Lerp(minScale, maxScale, OBF_20577);
			for (int i = 0; i < Mathf.Min(originalOrbits.Length, OBF_23964.m_Orbits.Length); i++)
			{
				OBF_23964.m_Orbits[i].m_Height = originalOrbits[i].m_Height * Mathf.Clamp(value, HeightRange.x, HeightRange.y);
				OBF_23964.m_Orbits[i].m_Radius = originalOrbits[i].m_Radius * Mathf.Clamp(value2, RadiusRange.x, RadiusRange.y);
			}
		}
	}
	[RequireComponent(typeof(CinemachineCamera))]
	[ExecuteAlways]
	public class DevCinemachineFreeLook : MonoBehaviour
	{
		public Transform m_Model;

		public Transform m_FollowTransform;

		public Transform m_LookAtTransform;

		public bool AutoFindNiloModel = true;

		public string m_FolloewBoneName = "ANIM_ROOT";

		public string m_LookAtBoneName = "Bip001 Spine";

		private Transform OBF_27042;

		private CinemachineCamera OBF_4533;

		private void Awake()
		{
			OBF_13060();
			if (m_Model != null)
			{
				Initialize(m_Model);
			}
		}

		private void OnEnable()
		{
			if (m_Model != null)
			{
				Initialize(m_Model);
			}
		}

		private void Start()
		{
			if (OBF_4533 != null)
			{
				OBF_4533.enabled = true;
			}
		}

		private void OBF_13060()
		{
			OBF_4533 = GetComponent<CinemachineCamera>();
			if (OBF_4533 != null)
			{
				OBF_4533.enabled = false;
			}
			if (!(m_Model == null) || !AutoFindNiloModel)
			{
				return;
			}
			NKCComNiloModel[] array = UnityEngine.Object.FindObjectsByType<NKCComNiloModel>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			foreach (NKCComNiloModel nKCComNiloModel in array)
			{
				if (nKCComNiloModel != null && OBF_3102(nKCComNiloModel.transform))
				{
					Debug.Log("Nilo Model Found : " + nKCComNiloModel.name);
					m_Model = nKCComNiloModel.transform;
					break;
				}
			}
		}

		private bool OBF_3102(Transform OBF_11674)
		{
			Transform transform = OBF_11674;
			for (int i = 0; i < 4; i++)
			{
				transform = transform.parent;
				if (transform == null)
				{
					return false;
				}
				if (transform.name.Contains("UnitArea"))
				{
					return true;
				}
			}
			return true;
		}

		public void Initialize(Transform OBF_29333)
		{
			m_Model = OBF_29333;
			if (OBF_4533 == null)
			{
				OBF_4533 = GetComponent<CinemachineCamera>();
			}
			if (m_Model != null)
			{
				OBF_27042 = OBF_24785.OBF_31189(m_Model, "ANIM_ROOT");
			}
			if (OBF_27042 != null)
			{
				if (!m_FollowTransform)
				{
					m_FollowTransform = OBF_24785.OBF_31189(m_Model, m_FolloewBoneName);
				}
				if (!m_LookAtTransform)
				{
					m_LookAtTransform = OBF_24785.OBF_31189(m_Model, m_LookAtBoneName);
				}
				OBF_4533.Follow = m_FollowTransform;
				OBF_4533.LookAt = m_LookAtTransform;
			}
		}
	}
}
namespace UnityEngine
{
	public class CharacterStateEffectTestManager : MonoBehaviour
	{
		public GameObject Actor;

		private Animator OBF_17635;

		private bool OBF_32065;

		private void Start()
		{
			OBF_17635 = Actor.GetComponent<Animator>();
			if (OBF_17635 == null)
			{
				Debug.LogWarning("Null Animator");
				OBF_32065 = false;
			}
			else if (OBF_17635.runtimeAnimatorController == null)
			{
				Debug.LogWarning("Null Runtime Animator Controller");
				OBF_32065 = false;
			}
			else
			{
				OBF_32065 = true;
			}
		}

		public void SetRadio(bool OBF_23102)
		{
			if (OBF_32065)
			{
				OBF_23877(OBF_23102, "RADIO", "Radio");
			}
		}

		public void SetStealth(bool OBF_23102)
		{
			if (OBF_32065)
			{
				OBF_23877(OBF_23102, "STEALTH", "Stealth");
			}
		}

		public void SetRebound(bool OBF_23102)
		{
			if (OBF_32065)
			{
				OBF_17635.Play(OBF_23102 ? "BATTLE_STUN" : "BATTLE_ASTAND");
				OBF_23877(OBF_23102, "REBOUND", "Rebound");
				OBF_23877(OBF_23102, "REBOUND_OVERRIDE", "Rebound");
			}
		}

		private void OBF_23877(bool OBF_23102, string OBF_33893, string OBF_11103)
		{
			int layerIndex = OBF_17635.GetLayerIndex(OBF_33893);
			OBF_17635.SetLayerWeight(layerIndex, OBF_23102 ? 1f : 0f);
			OBF_17635.SetBool(OBF_11103, OBF_23102);
		}
	}
}
namespace NKC
{
	public sealed class off_ui_warn : MonoBehaviour
	{
	}
	public sealed class on_ui_warn : MonoBehaviour
	{
	}
	public sealed class pc_shortcut : MonoBehaviour
	{
	}
	public sealed class tuto_ui : MonoBehaviour
	{
	}
	[ExecuteAlways]
	public sealed class NKCArcpointTestScene : MonoBehaviour, global::OBF_8546<OBF_26901.OBF_5117>, OBF_11526
	{
		[SerializeField]
		private NKCArcpointViewer arcpointViewer;

		[SerializeField]
		private NKCArcpointController arcpointController;

		[SerializeField]
		private bool isOrthographic = true;

		[SerializeField]
		private float valueFovOrSize = 0.5f;

		[SerializeField]
		private NKCArcpointTestSceneUi ui;

		private OBF_24053 OBF_5242;

		public NKCArcpointViewer OBF_16753 => arcpointViewer;

		public L10nVoice? OBF_12475
		{
			get
			{
				if (!(arcpointViewer != null))
				{
					return null;
				}
				return arcpointViewer.OBF_12475;
			}
		}

		public L10nCode? OBF_25197 { get; private set; }

		public L10nCode OBF_1100 { get; private set; }

		public async UniTask Init()
		{
			if (!Application.isPlaying)
			{
				OBF_3630();
				return;
			}
			OBF_21865.OBF_29019 = true;
			OBF_21252.OBF_34015.OBF_0307();
			OBF_3630();
			EventTrigger eventTrigger = UnityEngine.Object.FindFirstObjectByType<EventTrigger>();
			if (eventTrigger != null)
			{
				OBF_7086.OBF_34015.OBF_28573(eventTrigger);
			}
			OBF_21555.OBF_34015.OBF_19419();
			if (DefineCheck.UNITY_EDITOR())
			{
				new OBF_23073();
				OBF_13912.OBF_21953<OBF_23073>();
			}
			OBF_20932.OBF_10955();
			await OBF_25978.OBF_34015.OBF_0307();
			if (arcpointViewer != null)
			{
				arcpointViewer.Open();
				arcpointController = UnityEngine.Object.FindFirstObjectByType<NKCArcpointController>();
				if (arcpointController != null)
				{
					OBF_31561 OBF_31561 = OBF_31561.OBF_10071.FirstOrDefault((OBF_31561 OBF_12034) => OBF_12034.OBF_13512 == OBF_24767.SLT_ARCPOINT && OBF_12034.OBF_16952 == arcpointController.name + ".prefab");
					if (OBF_31561 == null)
					{
						OBF_31561 = OBF_31561.OBF_10071.FirstOrDefault((OBF_31561 templet) => templet.OBF_13512 == OBF_24767.SLT_ARCPOINT);
					}
					OBF_5242 = OBF_24053.OBF_1501(OBF_31561);
					if (OBF_24053.OBF_20230(OBF_5242, null))
					{
						await arcpointViewer.TestSceneArcpoint(OBF_5242, arcpointController);
					}
				}
			}
			OBF_19727.OBF_5788(isOrthographic);
			if (isOrthographic)
			{
				OBF_19727.OBF_31487(valueFovOrSize);
			}
			else
			{
				OBF_19727.OBF_10662(valueFovOrSize);
			}
			if (arcpointViewer != null)
			{
				arcpointViewer.CameraPositionSetting();
			}
			OBF_1100 = OBF_21865.OBF_34015.OBF_29066.OBF_14047();
			if (ui != null)
			{
				ui.Init();
			}
			OBF_22503.OBF_34015.OBF_31517(this);
		}

		public async UniTask OnRecvAsync(OBF_26901.OBF_5117 OBF_26566, CancellationToken OBF_24900)
		{
			if (arcpointViewer != null)
			{
				if (Input.GetKey(KeyCode.LeftShift))
				{
					OBF_0912();
					await arcpointViewer.PlayFullSequence(NKCArcpointController.OBF_24034.Manual, NKCArcpointViewer.OBF_23227.Caption);
				}
				else if (Input.GetKey(KeyCode.RightShift))
				{
					OBF_0912();
					await arcpointViewer.PlayFullSequence(NKCArcpointController.OBF_24034.Auto, NKCArcpointViewer.OBF_23227.TalkBox);
				}
				else if (arcpointViewer.HandleTouch())
				{
					OBF_0912();
				}
			}
		}

		public void ToggleUi()
		{
			if (ui != null)
			{
				ui.gameObject.SetActive(!ui.gameObject.activeSelf);
			}
		}

		public void ToggleBgm()
		{
			float num = OBF_21252.OBF_34015.OBF_21501();
			num = ((num > 0f) ? 0f : 1f);
			OBF_21252.OBF_34015.OBF_8237(num);
			if (ui != null)
			{
				ui.RefereshBgmUi(num);
			}
		}

		public void ToggleVoice()
		{
			float num = OBF_21252.OBF_34015.OBF_30554();
			num = ((num > 0f) ? 0f : 1f);
			OBF_21252.OBF_34015.OBF_12996(num);
			if (ui != null)
			{
				ui.RefereshVoiceUi(num);
			}
		}

		public void SetTextLocale(L10nCode OBF_4363)
		{
			OBF_1100 = OBF_4363;
			SetVoiceLocale(OBF_0861(OBF_4363));
			if (ui != null)
			{
				ui.RefereshLocaleUi(OBF_4363);
			}
		}

		public void SetVoiceLocale(L10nVoice OBF_4363)
		{
			OBF_21865.OBF_34015.OBF_29066.OBF_21775 = OBF_4363;
		}

		private L10nVoice OBF_0861(L10nCode OBF_19670)
		{
			return OBF_19670 switch
			{
				L10nCode.KOR => L10nVoice.KOR, 
				L10nCode.JPN => L10nVoice.JPN, 
				_ => L10nVoice.JPN, 
			};
		}

		private void OBF_0912()
		{
			OBF_21865.OBF_34015.OBF_29066.OBF_30172 = OBF_1100;
			OBF_13912.OBF_34015.OBF_7797 = OBF_1100;
			OBF_25197 = OBF_1100;
		}

		private void Awake()
		{
			if (ui == null)
			{
				ui = UnityEngine.Object.FindFirstObjectByType<NKCArcpointTestSceneUi>();
			}
			if (arcpointViewer == null)
			{
				arcpointViewer = UnityEngine.Object.FindFirstObjectByType<NKCArcpointViewer>(FindObjectsInactive.Include);
			}
		}

		private async UniTask Start()
		{
			await Init();
		}

		private void OBF_3630()
		{
			OBF_19727.OBF_0307();
			OBF_19727.OBF_33357();
		}

		private void OnValidate()
		{
			if (Application.isEditor && !Application.isPlaying)
			{
				OBF_3630();
			}
		}

		private void OnApplicationQuit()
		{
			OBF_3630();
		}

		private void Update()
		{
			if (Application.isPlaying)
			{
				OBF_12432();
				OBF_15742.OBF_9255();
				float OBF_16230 = OBF_15742.OBF_15557;
				OBF_7086.OBF_34015.OBF_5299();
				OBF_19727.OBF_0028(OBF_16230);
				OBF_21252.OBF_34015.OBF_9255(OBF_16230);
				OBF_25978.OBF_34015.OBF_9255(OBF_16230);
				OBF_21555.OBF_34015.OBF_9255();
			}
			else
			{
				OBF_19727.OBF_17532(Camera.main, isOrthographic, valueFovOrSize);
			}
		}

		private void LateUpdate()
		{
			if (Application.isPlaying)
			{
				OBF_21252.OBF_34015.OBF_31265();
				OBF_21555.OBF_34015.OBF_31265();
			}
		}

		private void OBF_12432()
		{
			if (!(arcpointViewer != null) || OBF_24785.OBF_20266())
			{
				return;
			}
			if (Input.GetKeyDown(KeyCode.X))
			{
				ToggleUi();
				return;
			}
			if (Input.GetKeyDown(KeyCode.Q))
			{
				ToggleBgm();
				return;
			}
			if (Input.GetKeyDown(KeyCode.W))
			{
				ToggleVoice();
				return;
			}
			int num = Mathf.Min(ui.OBF_17189.Length, 9);
			for (int i = 0; i < num; i++)
			{
				int key = 49 + i;
				KeyCode key2 = (KeyCode)(257 + i);
				if (Input.GetKeyDown((KeyCode)key) || Input.GetKeyDown(key2))
				{
					SetTextLocale(ui.OBF_17189[i]);
				}
			}
		}

		[CompilerGenerated]
		private bool OBF_25130(OBF_31561 OBF_12034)
		{
			if (OBF_12034.OBF_13512 == OBF_24767.SLT_ARCPOINT)
			{
				return OBF_12034.OBF_16952 == arcpointController.name + ".prefab";
			}
			return false;
		}
	}
	public sealed class NKCArcpointTestSceneUi : MonoBehaviour
	{
		[SerializeField]
		private Button buttonBgm;

		[SerializeField]
		private Button buttonVoice;

		[SerializeField]
		private TextMeshProUGUI textBgm;

		[SerializeField]
		private TextMeshProUGUI textVoice;

		[SerializeField]
		private TMP_Dropdown dropdownLocale;

		[SerializeField]
		private TextMeshProUGUI textClipState;

		private L10nCode[] OBF_2572;

		private NKCArcpointTestScene OBF_21614;

		private string OBF_12297 = string.Empty;

		public L10nCode[] OBF_17189 => OBF_2572;

		public void Init()
		{
			buttonBgm.onClick.AddListener(OBF_15850);
			buttonVoice.onClick.AddListener(OBF_20832);
			dropdownLocale.onValueChanged.AddListener(OBF_31741);
			RefereshBgmUi(OBF_21252.OBF_34015.OBF_21501());
			RefereshVoiceUi(OBF_21252.OBF_34015.OBF_30554());
			RefereshLocaleUi(OBF_21865.OBF_34015.OBF_29066.OBF_14047());
			UpdateClipState(string.Empty, null, null);
		}

		public void UpdateClipState(string OBF_15256, L10nVoice? OBF_29880, L10nCode? OBF_19670)
		{
			if (textClipState != null)
			{
				textClipState.text = "Clip = " + OBF_15256 + "\nClipLang = " + OBF_29880.ToString() + "\nTextLang = " + OBF_19670.ToString();
			}
		}

		public void RefereshBgmUi(float OBF_30706)
		{
			if (textBgm != null)
			{
				textBgm.text = "BGM : " + ((OBF_30706 > 0f) ? "On" : "Off") + " (Q)";
			}
		}

		public void RefereshVoiceUi(float OBF_30706)
		{
			if (textVoice != null)
			{
				textVoice.text = "Voice : " + ((OBF_30706 > 0f) ? "On" : "Off") + " (W)";
			}
		}

		public void RefereshLocaleUi(L10nCode OBF_4363)
		{
			if (dropdownLocale != null)
			{
				int num = Array.IndexOf(OBF_2572, OBF_4363);
				if (num >= 0)
				{
					dropdownLocale.SetValueWithoutNotify(num);
				}
			}
		}

		private void OBF_15850()
		{
			if (OBF_21614 != null)
			{
				OBF_21614.ToggleBgm();
			}
		}

		private void OBF_20832()
		{
			if (OBF_21614 != null)
			{
				OBF_21614.ToggleVoice();
			}
		}

		private void OBF_31741(int OBF_23581)
		{
			if (OBF_21614 != null && OBF_23581 >= 0 && OBF_23581 < OBF_2572.Length)
			{
				OBF_21614.SetTextLocale(OBF_2572[OBF_23581]);
			}
		}

		private void Awake()
		{
			OBF_21614 = UnityEngine.Object.FindFirstObjectByType<NKCArcpointTestScene>();
			OBF_2572 = BsEnumUtil<L10nCode>.GetValues();
			Comparison<L10nCode> comparison = delegate(L10nCode a, L10nCode b)
			{
				L10nVoice? l10nVoice = a.ToVoiceLocale();
				L10nVoice? l10nVoice2 = b.ToVoiceLocale();
				if (l10nVoice.HasValue && !l10nVoice2.HasValue)
				{
					return -1;
				}
				return (!l10nVoice.HasValue && l10nVoice2.HasValue) ? 1 : (a - b);
			};
			Array.Sort(OBF_2572, comparison);
			if (!(dropdownLocale != null))
			{
				return;
			}
			dropdownLocale.ClearOptions();
			List<string> list = new List<string>();
			for (int num = 0; num < OBF_2572.Length; num++)
			{
				string text = OBF_2572[num].ToString();
				if (num < 10)
				{
					list.Add($"{text} ({num + 1})");
				}
				else
				{
					list.Add(text);
				}
			}
			dropdownLocale.AddOptions(list);
		}

		private void Update()
		{
			string text = string.Empty;
			if (!(OBF_21614 != null))
			{
				return;
			}
			NKCArcpointViewer viewer = OBF_21614.OBF_16753;
			if (viewer != null)
			{
				NKCArcpointController current = viewer.OBF_24158;
				if (current != null)
				{
					text = current.GetCurrentPlayingTouchCollisionClipName();
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				UpdateClipState(text, null, null);
			}
			else
			{
				UpdateClipState(text, OBF_21614.OBF_12475, OBF_21614.OBF_25197);
			}
		}
	}
	public class LookDevSceneTester : MonoBehaviour
	{
		private enum OBF_4975
		{
			Normal,
			Blur,
			KawaseBlur,
			DOF
		}

		public NKCDirectorCtrlGaussianBlur blurCtrl;

		public NKCDirectorCtrlDepthOfField dofCtrl;

		public NKCDirectorCtrlKawaseBlur kawaseCtrl;

		public Camera MainCamera;

		public GameObject CutSceneCamera;

		public GameObject ToggleVolumeObject;

		public TMP_Text dumpText;

		public Image caputreImage;

		public int MainCameraMask;

		private bool OBF_16145;

		public void ToggleCutSceneCamera()
		{
			if (CutSceneCamera != null)
			{
				CutSceneCamera.SetActive(!CutSceneCamera.activeSelf);
				OBF_19825();
			}
		}

		public void ToggleVolume()
		{
			if (ToggleVolumeObject != null)
			{
				ToggleVolumeObject.SetActive(!ToggleVolumeObject.activeSelf);
				OBF_19825();
			}
		}

		public void SetIdleMode()
		{
			OBF_11980(OBF_4975.Normal);
		}

		public void SetBlurMode()
		{
			OBF_11980(OBF_4975.Blur);
		}

		public void SetDofMode()
		{
			OBF_11980(OBF_4975.DOF);
		}

		public void SetKawaseMode()
		{
			OBF_11980(OBF_4975.KawaseBlur);
		}

		public void BlurAndCaptureCamera()
		{
			if (!(MainCamera == null))
			{
				OBF_11980(OBF_4975.Blur);
				CutSceneCamera.SetActive(value: false);
				RenderTexture temporary = RenderTexture.GetTemporary(Screen.width, Screen.height, 24);
				MainCamera.targetTexture = temporary;
				MainCamera.Render();
				MainCamera.targetTexture = null;
				CutSceneCamera.SetActive(value: true);
				RenderTexture.active = temporary;
				Texture2D texture2D = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, mipChain: false);
				texture2D.ReadPixels(new Rect(0f, 0f, Screen.width, Screen.height), 0, 0);
				texture2D.Apply();
				RenderTexture.active = null;
				caputreImage.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, Screen.width, Screen.height), Vector2.zero);
				SetIdleMode();
				caputreImage.gameObject.SetActive(value: true);
				MainCamera.cullingMask = 1;
				OBF_19825();
			}
		}

		private void Start()
		{
			MainCameraMask = MainCamera.cullingMask;
		}

		private void OBF_19825()
		{
			if (!(dumpText == null))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine($"blur = {blurCtrl.enabled}");
				stringBuilder.AppendLine($"dof = {dofCtrl.enabled}");
				stringBuilder.AppendLine($"kawase = {kawaseCtrl.enabled}");
				stringBuilder.AppendLine($"volume = {ToggleVolumeObject.activeSelf}");
				stringBuilder.AppendLine($"cutsceneCam = {CutSceneCamera.activeSelf}");
				dumpText.text = stringBuilder.ToString();
			}
		}

		private void OBF_11980(OBF_4975 OBF_0090)
		{
			OBF_16812();
			MainCamera.cullingMask = MainCameraMask;
			caputreImage.gameObject.SetActive(value: false);
			if (blurCtrl != null)
			{
				blurCtrl.enabled = OBF_0090 == OBF_4975.Blur;
			}
			if (dofCtrl != null)
			{
				dofCtrl.enabled = OBF_0090 == OBF_4975.DOF;
			}
			if (kawaseCtrl != null)
			{
				kawaseCtrl.enabled = OBF_0090 == OBF_4975.KawaseBlur;
			}
			OBF_19825();
		}

		private void OBF_16812()
		{
			if (OBF_16145)
			{
				return;
			}
			IDirectorCtrl[] componentsInChildren = GetComponentsInChildren<IDirectorCtrl>(includeInactive: true);
			if (componentsInChildren != null && componentsInChildren.Length != 0)
			{
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].Initialize();
				}
			}
			OBF_16145 = true;
		}
	}
	public class ModelIKTestManager : MonoBehaviour
	{
		private enum OBF_5839
		{
			NoReact,
			TouchDownAndDragHead,
			TouchDownOnly,
			TouchDragLookCamera
		}

		[SerializeField]
		private Transform transformCamera;

		[SerializeField]
		private Transform transformGameObject;

		[SerializeField]
		private NKCModelIKController modelIkController;

		[SerializeField]
		private NKCComNiloModel targetNiloModel;

		[SerializeField]
		private Camera targetCamera;

		[SerializeField]
		private Toggle toggleFixedZoomInNear;

		[SerializeField]
		private TMP_Dropdown dropdownTouchReact;

		[SerializeField]
		private TMP_Dropdown dropdownStrokeAniSelect;

		[SerializeField]
		private ScreenSpaceTouchEffectCanvas screenSpaceTouchEffectCanvas;

		[SerializeField]
		private NKCCursorTrail cursorTrail;

		[SerializeField]
		private AnimationClip[] replaceableAnimationClips;

		[SerializeField]
		private TMP_Text textMode;

		[SerializeField]
		private TMP_Text textLookAt;

		[SerializeField]
		private TMP_Text textWeight;

		[SerializeField]
		private TMP_Text textInputDiff;

		[SerializeField]
		private TMP_Text textApplyDiff;

		[SerializeField]
		private TMP_Text textNormalized;

		[SerializeField]
		private TMP_Text textEased;

		[SerializeField]
		private TMP_Text textAngle;

		private CinemachineFreeLookZoom OBF_15489;

		private CinemachineFreeLook OBF_9152;

		private OBF_5839 OBF_7624;

		private int OBF_15013 = 3;

		private bool OBF_12053;

		private bool OBF_31417;

		private bool OBF_13840;

		public void OnUiButtonLookCube()
		{
			if (!(transformGameObject == null))
			{
				OBF_30593(transformGameObject.position);
			}
		}

		public void OnUiButtonLookCamera()
		{
			if (!(transformCamera == null))
			{
				OBF_30593(transformCamera.position);
			}
		}

		public void OnUiToggleFixedZoomInNear(bool OBF_31417)
		{
			if (!(targetCamera == null))
			{
				this.OBF_31417 = OBF_31417;
				if (OBF_15489 != null)
				{
					OBF_15489.SetFixedNear(this.OBF_31417);
				}
				CinemachineRecomposer componentInChildren = targetCamera.GetComponentInChildren<CinemachineRecomposer>(includeInactive: true);
				if (componentInChildren != null)
				{
					componentInChildren.Dutch = (OBF_31417 ? (-50f) : 0f);
				}
			}
		}

		public void OnUiDropdownTouchReactMode(int OBF_23581)
		{
			if (Enum.IsDefined(typeof(OBF_5839), OBF_23581))
			{
				OBF_22444((OBF_5839)OBF_23581);
			}
		}

		public void OnUiDropdownStrokeAniSelect(int OBF_23581)
		{
			OBF_17703(OBF_23581);
		}

		private void OBF_30593(Vector3 OBF_13231)
		{
			if (OBF_17854())
			{
				if (OBF_7624 != OBF_5839.TouchDownOnly && OBF_7624 != OBF_5839.TouchDownAndDragHead)
				{
					OBF_22444(OBF_5839.TouchDownOnly);
				}
				if (modelIkController != null)
				{
					modelIkController.StartLookAt(OBF_13231, 0.5f, 2.5f, 0.5f);
				}
			}
		}

		private void OBF_22444(OBF_5839 OBF_0090)
		{
			OBF_7624 = OBF_0090;
			if (dropdownTouchReact != null && dropdownTouchReact.value != (int)OBF_0090)
			{
				dropdownTouchReact.value = (int)OBF_0090;
			}
			modelIkController.modeGazing.IsUsable = OBF_0090 == OBF_5839.TouchDownOnly || OBF_0090 == OBF_5839.TouchDownAndDragHead;
			modelIkController.modeDragHead.IsUsable = OBF_0090 == OBF_5839.TouchDownAndDragHead;
			modelIkController.modeDragLookAt.IsUsable = OBF_0090 == OBF_5839.TouchDragLookCamera;
			OBF_27580(OBF_0090 == OBF_5839.TouchDownOnly || OBF_0090 == OBF_5839.TouchDragLookCamera);
			OBF_31287(OBF_21537: false);
		}

		private void OBF_27580(bool OBF_21537)
		{
			if (screenSpaceTouchEffectCanvas != null)
			{
				screenSpaceTouchEffectCanvas.OBF_23879 = OBF_21537;
			}
			OBF_12053 = OBF_21537;
		}

		private void OBF_31287(bool OBF_21537)
		{
			if (screenSpaceTouchEffectCanvas != null)
			{
				screenSpaceTouchEffectCanvas.OBF_18968 = OBF_21537;
				screenSpaceTouchEffectCanvas.OBF_34435 = OBF_21537;
			}
			if (cursorTrail != null)
			{
				cursorTrail.EnableAll(OBF_21537);
			}
		}

		private bool OBF_17854()
		{
			if (targetNiloModel != null && targetNiloModel.OBF_17374 != null)
			{
				return modelIkController != null;
			}
			return false;
		}

		private void OBF_17713(bool OBF_21537)
		{
			OBF_13840 = OBF_21537;
			OBF_8990.OBF_34015.OBF_26581(!OBF_21537);
			OBF_31287(OBF_21537);
		}

		private void OBF_4359(bool OBF_21537)
		{
			if (OBF_15489 != null)
			{
				OBF_15489.enabled = OBF_21537;
			}
			if (OBF_9152 != null)
			{
				OBF_9152.enabled = OBF_21537;
			}
		}

		private void OBF_17703(int OBF_23581)
		{
			if (replaceableAnimationClips.Length == 0)
			{
				return;
			}
			Animator animator = targetNiloModel.OBF_17374.OBF_20745;
			List<KeyValuePair<AnimationClip, AnimationClip>> list = new List<KeyValuePair<AnimationClip, AnimationClip>>();
			AnimatorOverrideController animatorOverrideController = animator.runtimeAnimatorController as AnimatorOverrideController;
			AnimatorOverrideController animatorOverrideController2 = new AnimatorOverrideController(animatorOverrideController.runtimeAnimatorController);
			animatorOverrideController2.name = (animatorOverrideController.name.EndsWith("_COPY") ? animatorOverrideController.name : (animatorOverrideController.name + "_COPY"));
			animatorOverrideController.GetOverrides(list);
			string text = "UI_STROKE";
			string text2 = ((OBF_23581 > 0) ? $"UI_STROKE{ഊഈഉഌഊഇഈഊഈഌഅഅഈഋഅ}" : text);
			string text3 = text + "_START";
			string text4 = text2 + "_START";
			for (int i = 0; i < list.Count; i++)
			{
				KeyValuePair<AnimationClip, AnimationClip> keyValuePair = list[i];
				AnimationClip[] array;
				if (keyValuePair.Key.name == text)
				{
					array = replaceableAnimationClips;
					foreach (AnimationClip animationClip in array)
					{
						if (animationClip.name == text2)
						{
							list[i] = new KeyValuePair<AnimationClip, AnimationClip>(keyValuePair.Key, animationClip);
							break;
						}
					}
				}
				if (!(keyValuePair.Key.name == text3))
				{
					continue;
				}
				array = replaceableAnimationClips;
				foreach (AnimationClip animationClip2 in array)
				{
					if (animationClip2.name == text4)
					{
						list[i] = new KeyValuePair<AnimationClip, AnimationClip>(keyValuePair.Key, animationClip2);
						break;
					}
				}
			}
			animatorOverrideController2.ApplyOverrides(list);
			animator.runtimeAnimatorController = animatorOverrideController2;
		}

		private void OBF_13400()
		{
			if (OBF_17854())
			{
				textMode?.SetText($"Mode : {modelIkController.ഉഇഈഌഇഌഉഈഋഉഊഈഅഌഇ}");
				textLookAt?.SetText($"LookAt : {modelIkController.ഉഅആഋഇഌഅഇഈഌഅഌഅഋഊ.LookAtPosition}");
				textWeight?.SetText($"Weight : {modelIkController.ഉഅആഋഇഌഅഇഈഌഅഌഅഋഊ.GlobalWeight}");
			}
			else
			{
				textMode?.SetText(string.Empty);
				textLookAt?.SetText(string.Empty);
				textWeight?.SetText(string.Empty);
			}
			if (OBF_7624 == OBF_5839.TouchDownAndDragHead && OBF_13840 && OBF_17854())
			{
				NKCModelIIKDragHeadControlMode modeDragHead = modelIkController.modeDragHead;
				textInputDiff?.SetText($"Input DeltaX = {modeDragHead.DebugInputDiffValue}");
				textApplyDiff?.SetText($"Apply DeltaX = {modeDragHead.DebugApplyDiffValue}");
				textNormalized?.SetText($"Normalized Value = {modeDragHead.DebugNormalizedValue}");
				textEased?.SetText($"Eased Value = {modeDragHead.DebugEasedValue}");
				textAngle?.SetText($"Angle Degree = {modeDragHead.DebugAngleValue}");
			}
			else
			{
				textInputDiff?.SetText(string.Empty);
				textApplyDiff?.SetText(string.Empty);
				textNormalized?.SetText(string.Empty);
				textEased?.SetText(string.Empty);
				textAngle?.SetText(string.Empty);
			}
		}

		private void Start()
		{
			if (OBF_17854())
			{
				modelIkController.SetTargetCamera(targetCamera);
				modelIkController.SetTargetNiloModel(targetNiloModel);
				modelIkController.modeGazing.RestrictAnimationName = false;
				if (OBF_15489 == null)
				{
					OBF_15489 = targetCamera.GetComponent<CinemachineFreeLookZoom>();
				}
				if (OBF_9152 == null)
				{
					OBF_9152 = targetCamera.GetComponent<CinemachineFreeLook>();
				}
				NKCAnimationBlendingManager blendManager = targetNiloModel.GetBlendManager();
				if (blendManager != null)
				{
					blendManager.SetAnimation("UI_ASTAND", OBF_21129: true, OBF_9631: true);
				}
				else
				{
					targetNiloModel.GetNKCAnim().OBF_17173("UI_ASTAND", OBF_28601: true);
				}
			}
			if (dropdownTouchReact != null)
			{
				dropdownTouchReact.ClearOptions();
				dropdownTouchReact.AddOptions(Enum.GetNames(typeof(OBF_5839)).ToList());
				dropdownTouchReact.onValueChanged.AddListener(OnUiDropdownTouchReactMode);
			}
			OBF_22444(OBF_5839.TouchDownAndDragHead);
			if (dropdownStrokeAniSelect != null)
			{
				dropdownStrokeAniSelect.ClearOptions();
				List<string> list = new List<string> { "UI_STROKE" };
				for (int i = 1; i <= OBF_15013; i++)
				{
					list.Add($"UI_STROKE{i}");
				}
				dropdownStrokeAniSelect.AddOptions(list);
				dropdownStrokeAniSelect.onValueChanged.AddListener(OnUiDropdownStrokeAniSelect);
			}
		}

		private void Update()
		{
			if (OBF_12053)
			{
				bool num = OBF_4397.OBF_32495() && OBF_4397.OBF_16564() != OBF_4397.OBF_9743.Ui;
				Vector2? vector = OBF_4397.OBF_32840();
				if (num && vector.HasValue && cursorTrail != null)
				{
					cursorTrail.ShowEffect(vector.Value);
				}
			}
			switch (OBF_7624)
			{
			case OBF_5839.TouchDownAndDragHead:
			{
				bool num2 = OBF_4397.OBF_32495() && OBF_4397.OBF_16564() != OBF_4397.OBF_9743.Ui;
				Vector2? vector = OBF_4397.OBF_32840();
				if (num2)
				{
					if (vector.HasValue && modelIkController.modeDragHead.OBF_18950(vector.Value))
					{
						OBF_17713(OBF_21537: true);
					}
				}
				else if (OBF_13840 && OBF_4397.OBF_11085() && !vector.HasValue)
				{
					OBF_17713(OBF_21537: false);
				}
				break;
			}
			case OBF_5839.TouchDragLookCamera:
				if (OBF_4397.OBF_19118())
				{
					Vector2? vector = OBF_4397.OBF_32840();
					if (vector.HasValue)
					{
						OBF_31287(vector.HasValue);
					}
				}
				break;
			}
			OBF_13400();
		}
	}
	[ExecuteAlways]
	public sealed class NKCJourneyBackgroundSpineTestScene : MonoBehaviour, global::OBF_8546<OBF_26901.OBF_5117>, OBF_11526
	{
		[SerializeField]
		private GameObject testObject;

		[SerializeField]
		private bool showUnitPositionTestObject;

		[SerializeField]
		private bool isOrthographic = true;

		[SerializeField]
		private float valueFovOrSize = 0.5f;

		public async UniTask Init()
		{
			if (!Application.isPlaying)
			{
				OBF_19727.OBF_0307();
				return;
			}
			OBF_21252.OBF_34015.OBF_0307();
			OBF_19727.OBF_0307();
			if (!Application.isPlaying)
			{
				OBF_19727.OBF_26876 = (Action)Delegate.Remove(OBF_19727.OBF_26876, (Action)delegate
				{
					OBF_15245();
				});
				OBF_19727.OBF_26876 = (Action)Delegate.Combine(OBF_19727.OBF_26876, (Action)delegate
				{
					OBF_15245();
				});
			}
			EventTrigger eventTrigger = UnityEngine.Object.FindFirstObjectByType<EventTrigger>();
			if (eventTrigger != null)
			{
				OBF_7086.OBF_34015.OBF_28573(eventTrigger);
			}
			OBF_21555.OBF_34015.OBF_19419();
			await OBF_25978.OBF_34015.OBF_0307();
			OBF_19727.OBF_5788(isOrthographic);
			if (isOrthographic)
			{
				OBF_19727.OBF_31487(valueFovOrSize);
			}
			else
			{
				OBF_19727.OBF_10662(valueFovOrSize);
			}
			OBF_22503.OBF_34015.OBF_31517(this);
			if (!showUnitPositionTestObject || !(testObject != null))
			{
				return;
			}
			NKCJourneyPlayBgSpine nKCJourneyPlayBgSpine = UnityEngine.Object.FindAnyObjectByType<NKCJourneyPlayBgSpine>();
			if (!(nKCJourneyPlayBgSpine != null))
			{
				return;
			}
			for (int num = 1; num <= 10; num++)
			{
				if (Enum.TryParse<OBF_0639>($"SPINE_JOURNEY_NPC_{num}", out var result) && nKCJourneyPlayBgSpine.HasSpinePositionIndex(result))
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(testObject);
					gameObject.SetActive(value: true);
					nKCJourneyPlayBgSpine.AttachSpinePositionGameObject(result, gameObject, 1f);
				}
			}
		}

		public async UniTask OnRecvAsync(OBF_26901.OBF_5117 OBF_26566, CancellationToken OBF_24900)
		{
		}

		private void OBF_15245()
		{
			if (!Application.isPlaying)
			{
				NKCSpineSkeletonAnimationController[] componentsInChildren = base.transform.GetComponentsInChildren<NKCSpineSkeletonAnimationController>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].OnChangeAspectRatio();
				}
			}
		}

		private async UniTask Start()
		{
			await Init();
		}

		private void OnValidate()
		{
			if (Application.isEditor && !Application.isPlaying)
			{
				OBF_19727.OBF_0307();
			}
		}

		private void Update()
		{
			if (Application.isPlaying)
			{
				OBF_15742.OBF_9255();
				float OBF_16230 = OBF_15742.OBF_15557;
				OBF_7086.OBF_34015.OBF_5299();
				OBF_19727.OBF_0028(OBF_16230);
				OBF_21252.OBF_34015.OBF_9255(OBF_16230);
				OBF_25978.OBF_34015.OBF_9255(OBF_16230);
				OBF_21555.OBF_34015.OBF_9255();
			}
			else
			{
				OBF_19727.OBF_17532(Camera.main, isOrthographic, valueFovOrSize);
			}
		}

		private void LateUpdate()
		{
			if (Application.isPlaying)
			{
				OBF_21252.OBF_34015.OBF_31265();
				OBF_21555.OBF_34015.OBF_31265();
			}
		}

		private void OnDestroy()
		{
			if (!Application.isPlaying)
			{
				OBF_19727.OBF_26876 = (Action)Delegate.Remove(OBF_19727.OBF_26876, (Action)delegate
				{
					OBF_15245();
				});
			}
		}

		[CompilerGenerated]
		private void OBF_21834()
		{
			OBF_15245();
		}

		[CompilerGenerated]
		private void OBF_3753()
		{
			OBF_15245();
		}

		[CompilerGenerated]
		private void OBF_3339()
		{
			OBF_15245();
		}
	}
}
public sealed class OBF_8990
{
	[CompilerGenerated]
	private sealed class OBF_17123
	{
		public string actionName;

		internal bool OBF_30239(OBF_19476 e)
		{
			return e.OBF_27435 == actionName;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_5714
	{
		public bool includeMonster;

		public bool includeRaidBoss;

		internal bool OBF_16023(OBF_18308 x)
		{
			if (x.OBF_3065 == OBF_33029.OBF_2010.NUT_SAVIOR)
			{
				return true;
			}
			if (includeMonster && x.OBF_3065 == OBF_33029.OBF_2010.NUT_MONSTER)
			{
				return true;
			}
			if (includeRaidBoss && x.OBF_3065 == OBF_33029.OBF_2010.NUT_RAID_MONSTER)
			{
				return true;
			}
			return false;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OBF_29633
	{
		public OBF_8990 <>4__this;

		public NKCBattleCineCameraRoot cineCameraRoot;
	}

	[CompilerGenerated]
	private sealed class OBF_17319
	{
		public string actionName;

		internal bool OBF_14283(string targetName)
		{
			return targetName.Equals(actionName);
		}
	}

	private readonly OBF_9813 OBF_12558 = new OBF_9813();

	private readonly OBF_9813 OBF_12896 = new OBF_9813();

	private readonly OBF_9813 OBF_27255 = new OBF_9813();

	private readonly OBF_32043 OBF_26783 = new OBF_32043();

	private readonly OBF_32043 OBF_0818 = new OBF_32043();

	private readonly string[] OBF_22999 = new string[5] { "BATTLE_BURST", "BATTLE_SPECIAL", "BATTLE_HYPER", "BATTLE_WIN", "BATTLE_LOSE" };

	private bool OBF_11419;

	private bool OBF_10407;

	private bool OBF_30518;

	private bool OBF_6678;

	private bool OBF_32065;

	private GameObject OBF_1136;

	private GameObject OBF_27111;

	private GameObject OBF_10696;

	private GameObject OBF_15970;

	private GameObject OBF_21310;

	private GameObject OBF_15606;

	private GameObject OBF_33561;

	private GameObject OBF_11721;

	private Toggle OBF_6813;

	private Toggle OBF_22011;

	private Toggle OBF_33510;

	private Toggle OBF_22085;

	private TMP_InputField OBF_16512;

	private TextMeshProUGUI OBF_8606;

	private CinemachineBrain OBF_9451;

	private NKCComUnitRoot[] OBF_29624;

	private NKCComNiloModel[] OBF_28241;

	private NKCComCameraModel OBF_30016;

	private NKCBundleInstance OBF_1939;

	private NKCComNiloModel OBF_22752;

	private Animator[] OBF_16683;

	private TMP_Dropdown OBF_31078;

	private TMP_Dropdown OBF_6593;

	private Toggle OBF_19295;

	private Toggle OBF_10045;

	private Toggle OBF_5310;

	private Volume OBF_20045;

	private GameObject OBF_24264;

	private GameObject OBF_15260;

	private GameObject OBF_15637;

	private OBF_18308 OBF_30729;

	private OBF_31415 OBF_13295;

	private OBF_19476 OBF_7725;

	private bool OBF_32422;

	private OBF_10652 OBF_10452;

	private float OBF_25184;

	private NKCComTargetBinder OBF_1735;

	private TextMeshProUGUI OBF_8483;

	private int OBF_23911;

	private int OBF_31035;

	private int OBF_25153;

	private int OBF_33955;

	private float OBF_17494;

	private float OBF_28304;

	private string OBF_19444;

	private string OBF_7813 = string.Empty;

	private string OBF_12424;

	private int OBF_20087;

	private int OBF_25953;

	private float OBF_6961;

	private float OBF_31949;

	private float OBF_1834;

	private float OBF_26120;

	private bool OBF_25005;

	private Button[] OBF_32820;

	private List<OBF_18308> OBF_31994;

	private OBF_18308 OBF_21181;

	private OBF_31415 OBF_3039;

	private readonly List<int> OBF_8479 = new List<int>();

	private Animator OBF_1219;

	private int OBF_13459;

	public static OBF_8990 OBF_34015 => Singleton<OBF_8990>.Instance;

	public bool OBF_9080 => OBF_11419;

	public bool OBF_14268 { get; set; }

	public NKCComCameraModel OBF_18530 => OBF_30016;

	public async UniTask OBF_0307(string OBF_2110, string OBF_19444, string OBF_31869, int OBF_20087)
	{
		OBF_31769.OBF_13490 = true;
		OBF_21252.OBF_34015.OBF_0307();
		OBF_19727.OBF_0307();
		OBF_21797.OBF_0307();
		OBF_33171.OBF_34015.OBF_0307();
		await OBF_11411(OBF_2110);
		await OBF_25978.OBF_34015.OBF_0307();
		await OBF_27754.OBF_0307();
		GameObject gameObject = GameObject.Find("OptionControl");
		if (gameObject != null)
		{
			gameObject.GetComponent<QualitySelector>().Init();
			OBF_11721 = gameObject;
		}
		OBF_27111 = GameObject.Find("VfxUnitController");
		if (OBF_27111 != null)
		{
			OBF_32820 = OBF_27111.GetComponentsInChildren<Button>();
		}
		OBF_1136 = GameObject.Find("VfxUtilityContoller");
		if (OBF_1136 != null)
		{
			OBF_10696 = OBF_1136.transform.Find("RuleOfThirds").gameObject;
			OBF_15970 = OBF_1136.transform.Find("Ctrl").gameObject;
			OBF_21310 = OBF_1136.transform.Find("FPS").gameObject;
			OBF_15606 = OBF_1136.transform.Find("AnimationInfo").gameObject;
			OBF_33561 = OBF_1136.transform.Find("CameraInfo").gameObject;
			OBF_8606 = OBF_1136.transform.Find("AnimationInfo").GetComponent<TextMeshProUGUI>();
			OBF_16512 = OBF_1136.transform.Find("Ctrl/Input_startframe").GetComponent<TMP_InputField>();
			OBF_6813 = OBF_1136.transform.Find("Ctrl/ToggleVFX").GetComponent<Toggle>();
			OBF_22011 = OBF_1136.transform.Find("Ctrl/ToggleMeshCamera").GetComponent<Toggle>();
			OBF_33510 = OBF_1136.transform.Find("Ctrl/ToggleHideUiOnPlay").GetComponent<Toggle>();
			OBF_22085 = OBF_1136.transform.Find("Ctrl/ToggleAutoPlayReadyNext").GetComponent<Toggle>();
		}
		OBF_22011.SetIsOnWithoutNotify(PlayerPrefs.GetInt("TEST_MESHCAM", 0) == 0);
		OBF_22011.onValueChanged.AddListener(delegate(bool b)
		{
			PlayerPrefs.SetInt("TEST_MESHCAM", (!b) ? 1 : 0);
		});
		OBF_33510.SetIsOnWithoutNotify(PlayerPrefs.GetInt("TEST_HIDE_UI_ON_PLAY", 0) == 0);
		OBF_33510.onValueChanged.AddListener(delegate(bool b)
		{
			PlayerPrefs.SetInt("TEST_HIDE_UI_ON_PLAY", (!b) ? 1 : 0);
		});
		OBF_22085.SetIsOnWithoutNotify(PlayerPrefs.GetInt("TEST_AUTO_PLAY_READY_NEXT", 0) == 0);
		OBF_22085.onValueChanged.AddListener(delegate(bool b)
		{
			PlayerPrefs.SetInt("TEST_AUTO_PLAY_READY_NEXT", (!b) ? 1 : 0);
		});
		OBF_8483 = GameObject.Find("CameraInfo").GetComponent<TextMeshProUGUI>();
		OBF_20045 = GameObject.Find("NV_MAP").GetComponent<Volume>();
		OBF_31078 = GameObject.Find("VfxMapController").GetComponent<TMP_Dropdown>();
		OBF_6593 = GameObject.Find("VfxEnemyController").GetComponent<TMP_Dropdown>();
		OBF_19295 = GameObject.Find("VfxEnemyFilter").GetComponent<Toggle>();
		OBF_19295.onValueChanged.AddListener(delegate
		{
			OBF_5381();
		});
		OBF_10045 = GameObject.Find("VfxRaidBossFilter").GetComponent<Toggle>();
		OBF_10045.onValueChanged.AddListener(delegate
		{
			OBF_5381();
		});
		this.OBF_20087 = OBF_20087;
		OBF_5381();
		OBF_16512.onValueChanged.AddListener(delegate(string OBF_24825)
		{
			OBF_12136(OBF_24825);
		});
		OBF_31078.onValueChanged.AddListener(delegate(int OBF_24825)
		{
			OBF_11283(OBF_24825).Forget();
		});
		OBF_6593.onValueChanged.AddListener(delegate(int OBF_24825)
		{
			OBF_25707(OBF_24825).Forget();
		});
		OBF_5310 = GameObject.Find("UseAnimationEndPause").GetComponent<Toggle>();
		OBF_9451 = Camera.main.GetComponent<CinemachineBrain>();
		GameObject.Find("SceneStage").SetActive(value: false);
		OBF_24264 = GameObject.Find("UnitArea");
		OBF_15260 = GameObject.Find("EnvArea");
		OBF_15637 = GameObject.Find("EnemyArea");
		if (OBF_24264 == null)
		{
			Log.Error("spawnUnit이 없습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\TestScene\\__Resources__\\Script\\NKCModelTestManager.cs", 212);
			return;
		}
		if (OBF_15260 == null)
		{
			OBF_15260 = new GameObject("EnvArea");
		}
		OBF_1735 = OBF_24264.gameObject.GetComponentInChildren<NKCComTargetBinder>();
		OBF_16683 = OBF_15260.GetComponentsInChildren<Animator>(includeInactive: true);
		if (OBF_15637 == null)
		{
			Log.Warn("spawnEnemy가 없습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\TestScene\\__Resources__\\Script\\NKCModelTestManager.cs", 230);
		}
		OBF_31949 = OBF_8018.OBF_0069;
		if (OBF_15637 != null)
		{
			OBF_15637.transform.position = new Vector3(0f, 0f, OBF_31949);
		}
		OBF_29624 = OBF_24264.GetComponentsInChildren<NKCComUnitRoot>(includeInactive: true);
		NKCComUnitRoot[] array = OBF_29624;
		for (int num = 0; num < array.Length; num++)
		{
			array[num].Initialize();
		}
		OBF_28241 = OBF_24264.GetComponentsInChildren<NKCComNiloModel>(includeInactive: true);
		if (OBF_28241.Any())
		{
			OBF_30016 = OBF_28241[0];
			OBF_13295 = OBF_31415.OBF_33596(OBF_30729, OBF_28241[0], OBF_23729: true);
		}
		else
		{
			OBF_9451.enabled = false;
			if (OBF_16683 != null && OBF_16683.Length != 0)
			{
				OBF_30016 = OBF_16683[0].GetComponent<NKCComCameraModel>();
			}
		}
		if (OBF_30016 == null)
		{
			Log.Warn("인터널 카메라 모델(NKCComCameraModel)이 없습니다. UnitArea 및 EnvArea 체크", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\TestScene\\__Resources__\\Script\\NKCModelTestManager.cs", 267);
			return;
		}
		NKCComNiloModel[] array2 = OBF_28241;
		foreach (NKCComNiloModel nKCComNiloModel in array2)
		{
			nKCComNiloModel.SetUseAutoAnim(OBF_32657: false);
			nKCComNiloModel.SetUseUpdateApp(OBF_33981: true);
			if (TestSceneRoot.OBF_34015 != null)
			{
				Animator[] componentsInChildren = nKCComNiloModel.GetComponentsInChildren<Animator>(includeInactive: true);
				foreach (Animator animator in componentsInChildren)
				{
					if (TestSceneRoot.OBF_34015.OBF_8916)
					{
						Debug.Log("KeepAnimatorStateOnDisable : " + animator.gameObject.name, animator);
						animator.keepAnimatorStateOnDisable = true;
					}
					if (TestSceneRoot.OBF_34015.OBF_26045)
					{
						Debug.Log("WriteDefaultValuesOnDisable : " + animator.gameObject.name, animator);
						animator.writeDefaultValuesOnDisable = true;
					}
				}
			}
			if ((await NKCBundleInstance.CreateAsync(countOnly: false, "VFX_BUFF_NOVA_BURST_CHARGE.prefab", nKCComNiloModel.transform)).Instance.TryGetComponent<Animator>(out OBF_1219))
			{
				OBF_1219.writeDefaultValuesOnDisable = true;
				OBF_1219.keepAnimatorStateOnDisable = true;
			}
		}
		TestSceneRoot instance = TestSceneRoot.OBF_34015;
		if (instance != null)
		{
			NKCBattleCineCameraRoot cineCameraRoot = instance.GetCineCameraRoot();
			cineCameraRoot.gameObject.SetActive(value: true);
			cineCameraRoot.SetFocus(OBF_13295);
			NKCBattleSettingsRoot battleSettingsRoot = instance.GetBattleSettingsRoot();
			float startAtNormTime = battleSettingsRoot.internalCameraOffset.startAtNormTime;
			float startAtNormTimeHyper = battleSettingsRoot.internalCameraOffset.startAtNormTimeHyper;
			OBF_11437 nKCAnim = OBF_28241[0].GetNKCAnim();
			nKCAnim.OBF_8563("BATTLE_ASTAND_SPECIAL_READY", OBF_11074.OBF_13583.InternalCameraBlendIn, startAtNormTime);
			nKCAnim.OBF_8563("BATTLE_ASTAND_HYPER_READY", OBF_11074.OBF_13583.InternalCameraBlendIn, startAtNormTimeHyper);
			nKCAnim.OBF_28950 = OBF_31098;
		}
		if (!string.IsNullOrWhiteSpace(OBF_31869))
		{
			await OBF_11283(OBF_31869);
		}
		else
		{
			await OBF_11283(0);
		}
		OBF_32065 = true;
		OBF_17173(OBF_19444, OBF_12718: true);
		this.OBF_19444 = OBF_19444;
		if (OBF_16683 != null)
		{
			Animator[] componentsInChildren = OBF_16683;
			for (int num = 0; num < componentsInChildren.Length; num++)
			{
				componentsInChildren[num].Play(OBF_19444);
			}
		}
	}

	public void OBF_11756(bool OBF_24630)
	{
		if (OBF_15970 != null && OBF_15970.transform.childCount > 0)
		{
			for (int i = 0; i < OBF_15970.transform.childCount; i++)
			{
				OBF_24785.OBF_26411(OBF_15970.transform.GetChild(i), !OBF_24630);
			}
		}
		OBF_24785.OBF_26411(OBF_21310, !OBF_24630);
		OBF_24785.OBF_26411(OBF_15606, !OBF_24630);
		OBF_24785.OBF_26411(OBF_33561, !OBF_24630);
		OBF_24785.OBF_26411(OBF_31078, !OBF_24630);
		OBF_24785.OBF_26411(OBF_6593, !OBF_24630);
		OBF_24785.OBF_26411(OBF_19295.gameObject, !OBF_24630);
		OBF_24785.OBF_26411(OBF_10045.gameObject, !OBF_24630);
		OBF_24785.OBF_26411(OBF_5310.gameObject, !OBF_24630);
		OBF_24785.OBF_26411(OBF_11721, !OBF_24630);
		if (OBF_32820 != null && OBF_32820.Length != 0)
		{
			for (int j = 0; j < OBF_32820.Length; j++)
			{
				OBF_24785.OBF_26411(OBF_32820[j], !OBF_24630);
			}
		}
	}

	public void OBF_9255(float OBF_16230)
	{
		OBF_14792();
		OBF_26112(OBF_16230);
		OBF_7043(OBF_16230);
		OBF_21252.OBF_34015.OBF_9255(OBF_16230);
		OBF_15742.OBF_9255();
		OBF_25184 += OBF_16230;
		if (OBF_1735 != null && OBF_1735.TargetBinder != null && OBF_15637 != null)
		{
			OBF_24785.OBF_27146(OBF_1735.TargetBinder, OBF_15637.transform.position.x, 0f, OBF_15637.transform.position.z);
		}
		if (OBF_24785.OBF_20266())
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.H))
		{
			OBF_33510.isOn = !OBF_33510.isOn;
		}
		if (Input.GetKeyDown(KeyCode.R))
		{
			OBF_22085.isOn = !OBF_22085.isOn;
		}
		if (Input.GetKeyDown(KeyCode.Q))
		{
			OBF_11419 = !OBF_11419;
			if (OBF_16683 != null)
			{
				Animator[] array = OBF_16683;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].speed = ((!OBF_11419) ? 1 : 0);
				}
			}
			return;
		}
		if (Input.GetKeyDown(KeyCode.T))
		{
			OBF_24785.OBF_26411(OBF_10696, !OBF_10696.activeInHierarchy);
		}
		if (Input.GetKeyDown(KeyCode.U))
		{
			OBF_33510.isOn = false;
			OBF_25005 = !OBF_25005;
			OBF_11756(OBF_25005);
		}
	}

	public void OBF_31265(float OBF_16230)
	{
		OBF_9522();
		OBF_18828(OBF_16230);
	}

	public void OBF_9522()
	{
		OBF_29633 OBF_29633 = default(OBF_29633);
		OBF_29633.<>4__this = this;
		if (!OBF_32065)
		{
			return;
		}
		OBF_29633.cineCameraRoot = TestSceneRoot.OBF_34015.GetCineCameraRoot();
		float num = 0f;
		OBF_32242 OBF_32243 = OBF_7725 as OBF_32242;
		OBF_11437 nKCAnim = OBF_28241[0].GetNKCAnim();
		if (nKCAnim == null)
		{
			return;
		}
		if (OBF_32243 != null)
		{
			if (OBF_32243.OBF_16618 > 0f)
			{
				if (OBF_32243.OBF_16618 < nKCAnim.GetAnimTimeNow(OBF_29554: false))
				{
					return;
				}
				OBF_10652 obj = OBF_10452;
				if (obj != null && obj.OBF_6240)
				{
					return;
				}
			}
			for (int i = 0; i < OBF_32243.OBF_5516.Count; i++)
			{
				if (OBF_32243.OBF_5516[i].OBF_0700(nKCAnim.GetAnimTimeNow(OBF_29554: false)))
				{
					return;
				}
			}
			num = OBF_32243.OBF_30728;
		}
		if ((OBF_9451.enabled && !OBF_29633.cineCameraRoot.gameObject.activeSelf) || OBF_10407)
		{
			return;
		}
		if (OBF_7725 != null)
		{
			if (OBF_7725.OBF_17075 == "USN_ASTAND_ATTACK_READY")
			{
				NKCBattleSystemCameraSettings battleCameraSettings = TestSceneRoot.OBF_34015.GetBattleCameraSettings();
				if (OBF_32422)
				{
					OBF_10652 obj2 = OBF_10452;
					if (obj2 != null && !obj2.OBF_6240)
					{
						OBF_23036(battleCameraSettings.FocusUnitReady.Init, ref OBF_29633);
						goto IL_0267;
					}
				}
				if (!OBF_19727.OBF_32933())
				{
					OBF_23036(battleCameraSettings.FocusUnitReady.Loop, ref OBF_29633);
				}
			}
			else if (OBF_7725.OBF_17075 == "USN_ATTACK" && OBF_3039 != null)
			{
				if (OBF_32422)
				{
					OBF_24785.OBF_26411(OBF_29633.cineCameraRoot, OBF_16254: true);
					List<OBF_31415> OBF_18678 = new List<OBF_31415> { OBF_13295 };
					List<OBF_31415> OBF_20425 = new List<OBF_31415> { OBF_3039 };
					OBF_29633.cineCameraRoot.SetUnitInfo(OBF_18678, OBF_20425);
					NKCBattleMapUnitSlotSettings battleMapUnitSlotSettings = TestSceneRoot.OBF_34015.GetBattleMapUnitSlotSettings();
					OBF_29633.cineCameraRoot.SetInfo(battleMapUnitSlotSettings, OBF_18924.NMPT_BATTLE_SLOT_1_A, OBF_21181.OBF_3065 == OBF_33029.OBF_2010.NUT_RAID_MONSTER, OBF_4763: false, -3.4f);
					OBF_29633.cineCameraRoot.SetTarget(OBF_3039);
					OBF_29633.cineCameraRoot.PlayCinemachineCamera("ALLY_ATTACK_MELEE", OBF_22349: false);
				}
			}
			else
			{
				OBF_29633.cineCameraRoot.PlayCinemachineCamera(string.Empty, OBF_22349: false);
				NKCComCameraModel nKCComCameraModel = OBF_30016;
				OBF_10652 obj3 = OBF_10452;
				nKCComCameraModel.PlayInternalCamera((obj3 != null && obj3.OBF_6240) ? 0f : num);
			}
			goto IL_0267;
		}
		OBF_29633.cineCameraRoot.PlayCinemachineCamera(string.Empty, OBF_22349: false);
		OBF_30016.PlayInternalCamera(num);
		return;
		IL_0267:
		OBF_32422 = false;
	}

	public void OBF_26112(float OBF_16230)
	{
		if (OBF_32065 && !(OBF_17494 > 0f) && !(OBF_22752 == null) && !OBF_11419)
		{
			OBF_22752.UpdateApp(OBF_16230);
		}
	}

	public void OBF_18828(float OBF_16230)
	{
		if (OBF_32065 && !(OBF_17494 > 0f) && !(OBF_22752 == null) && !OBF_11419)
		{
			OBF_22752.LateUpdateApp(OBF_16230);
		}
	}

	public void OBF_3052(float OBF_16230)
	{
		if (!OBF_32065 || !OBF_28241.Any() || OBF_28241[0].GetNKCAnim() == null)
		{
			return;
		}
		if (OBF_28241[0].GetNKCAnim().GetAnimName().Equals("BATTLE_ASTAND") && OBF_33510.isOn)
		{
			OBF_25005 = false;
			OBF_11756(OBF_25005);
		}
		if (OBF_28241[0].GetNKCAnim().OBF_6612())
		{
			if (OBF_22085.isOn)
			{
				OBF_25953++;
				if (OBF_25953 > OBF_20087)
				{
					OBF_25953 = 0;
					if (OBF_12424.Contains("READY"))
					{
						if (OBF_12424.Contains("ATTACK"))
						{
							OBF_33737("BATTLE_ATTACK", OBF_26669: false);
						}
						else if (OBF_12424.Contains("SPECIAL"))
						{
							OBF_33737("BATTLE_SPECIAL", OBF_26669: false);
						}
						else if (OBF_12424.Contains("HYPER"))
						{
							OBF_33737("BATTLE_HYPER", OBF_26669: false);
						}
					}
				}
			}
			if (OBF_30518)
			{
				OBF_1136.BroadcastMessage("Pause", true, SendMessageOptions.RequireReceiver);
				return;
			}
			if (OBF_6961 != 0f)
			{
				OBF_17173(OBF_12424, OBF_12718: false);
			}
			else if (!OBF_14268 && !OBF_28241[0].GetNKCAnim().OBF_11253(OBF_12424))
			{
				OBF_19476 OBF_19477 = OBF_7725;
				if (!(OBF_19477 is OBF_32242 OBF_32243) || OBF_19477.OBF_2529 != OBF_33258.NUST_DYING || !(OBF_25184 < OBF_32243.OBF_18887))
				{
					string OBF_8622 = (string.IsNullOrWhiteSpace(OBF_19444) ? "BATTLE_ASTAND" : OBF_19444);
					OBF_33737(OBF_8622);
				}
			}
		}
		AnimatorClipInfo[] clipInfos = OBF_28241[0].GetNKCAnim().GetClipInfos();
		if (clipInfos != null && clipInfos.Length != 0 && clipInfos[0].clip.name == "BATTLE_ASTAND")
		{
			OBF_10407 = false;
			OBF_9451.enabled = true;
		}
		OBF_8483.text = (OBF_28241[0].OBF_25129 ? "CAM1" : "CAM2");
		if (!(OBF_28304 <= 0f))
		{
			return;
		}
		NKCComNiloModel[] array = OBF_28241;
		foreach (NKCComNiloModel nKCComNiloModel in array)
		{
			if (OBF_11419)
			{
				if (!OBF_6813.isOn)
				{
					nKCComNiloModel.ManualUpdateVFXs(OBF_16230);
				}
			}
			else
			{
				nKCComNiloModel.UpdateApp(OBF_16230);
			}
		}
		OBF_12558.OBF_9255(OBF_16230);
		OBF_12896.OBF_9255(OBF_16230);
		OBF_27255.OBF_9255(OBF_16230);
		OBF_26783.OBF_9255(OBF_16230);
		OBF_0818.OBF_9255(OBF_16230);
		OBF_28241[0].OBF_17552 = OBF_27255.OBF_27775();
		OBF_28241[0].OBF_1936 = OBF_26783.OBF_27775().OBF_12920();
		OBF_28241[0].OBF_0967 = OBF_0818.OBF_27775().OBF_12920();
		OBF_24264.transform.position = new Vector3(OBF_1834, 0f, OBF_12558.OBF_27775() + OBF_26120);
		if (!(OBF_7725 is OBF_32242 OBF_32244))
		{
			return;
		}
		OBF_11437 nKCAnim = OBF_28241[0].GetNKCAnim();
		if (OBF_23911 < OBF_32244.OBF_32327.Count && OBF_32244.OBF_32327[OBF_23911].OBF_15484 < nKCAnim.GetAnimTimeNow(OBF_29554: false))
		{
			if (OBF_22752 != null)
			{
				OBF_30213("BATTLE_DAMAGE_A", OBF_12718: false);
			}
			OBF_15667(OBF_32244.OBF_32327[OBF_23911]).Forget();
			OBF_19727.OBF_6068(OBF_32244.OBF_32327[OBF_23911].OBF_4820, OBF_32244.OBF_32327[OBF_23911].OBF_5155);
			OBF_23911++;
		}
		if (OBF_31035 < OBF_32244.OBF_11049.Count && OBF_32244.OBF_11049[OBF_31035].OBF_15484 < nKCAnim.GetAnimTimeNow(OBF_29554: false))
		{
			OBF_31737.OBF_17709 OBF_17709 = OBF_32244.OBF_11049[OBF_31035];
			Vector3 vector = OBF_27606(OBF_17709);
			if (OBF_17709.OBF_15750)
			{
				OBF_12558.OBF_29549(vector.z);
				OBF_12896.OBF_29549(vector.x);
			}
			else
			{
				OBF_12896.OBF_21249(vector.x, OBF_17709.OBF_15433 - OBF_17709.OBF_15484, OBF_17709.OBF_17258.OBF_4770());
				OBF_12558.OBF_21249(vector.z, OBF_17709.OBF_15433 - OBF_17709.OBF_15484, OBF_17709.OBF_17258.OBF_4770());
			}
			OBF_31035++;
		}
		OBF_32763();
		OBF_5330(OBF_32244);
		OBF_12566(OBF_32244);
	}

	public void OBF_28754(float OBF_17060)
	{
		if (!OBF_32065 || !(OBF_28304 <= 0f))
		{
			return;
		}
		NKCComNiloModel[] array = OBF_28241;
		foreach (NKCComNiloModel nKCComNiloModel in array)
		{
			if (!OBF_11419)
			{
				nKCComNiloModel.LateUpdateApp(OBF_17060);
			}
		}
	}

	public bool OBF_32569(string OBF_8622)
	{
		return OBF_22999.Any((string targetName) => targetName.Equals(OBF_8622));
	}

	public void OBF_17173(string OBF_8622, bool OBF_12718)
	{
		OBF_17173(OBF_8622, OBF_12718, OBF_26669: false);
	}

	public void OBF_17173(string OBF_8622, bool OBF_12718, bool OBF_26669)
	{
		if (!OBF_32065)
		{
			return;
		}
		OBF_19727.OBF_25188(!OBF_32569(OBF_8622));
		OBF_12424 = OBF_8622;
		NKCComNiloModel[] array = OBF_28241;
		foreach (NKCComNiloModel nKCComNiloModel in array)
		{
			nKCComNiloModel.GetNKCAnim().OBF_17173(OBF_8622, OBF_12718, OBF_26669 ? 1f : OBF_6961);
			if (OBF_26669)
			{
				nKCComNiloModel.gameObject.SetActive(value: false);
				nKCComNiloModel.gameObject.SetActive(value: true);
			}
		}
		OBF_27255.OBF_0307();
		OBF_26783.OBF_0307();
		OBF_0818.OBF_0307();
	}

	public void OBF_30213(string OBF_8622, bool OBF_12718)
	{
		if (OBF_32065 && !(OBF_22752 == null))
		{
			OBF_12424 = OBF_8622;
			OBF_22752.GetNKCAnim().OBF_17173(OBF_8622, OBF_12718, OBF_6961);
		}
	}

	public void OBF_32561(string OBF_18177, bool OBF_3565)
	{
		Animator[] array = OBF_16683;
		foreach (Animator animator in array)
		{
			if (OBF_3565)
			{
				animator.Rebind();
			}
			animator.SetTrigger(OBF_18177);
		}
	}

	public void OBF_13747(bool OBF_12718)
	{
		OBF_30518 = OBF_12718;
	}

	public void OBF_26581(bool OBF_24723)
	{
		OBF_6678 = OBF_24723;
	}

	public void OBF_22965(bool OBF_0090)
	{
		OBF_10407 = OBF_0090;
		if (OBF_0090)
		{
			OBF_9451.enabled = true;
		}
	}

	public void OBF_25743(bool OBF_3790, bool OBF_34128)
	{
		if (OBF_1219 == null)
		{
			return;
		}
		OBF_11437 nKCAnim = OBF_28241[0].GetNKCAnim();
		if (nKCAnim == null || !nKCAnim.OBF_5983("VFX", out var OBF_31734))
		{
			return;
		}
		if (OBF_34128)
		{
			OBF_13459 = 0;
			OBF_1219.SetTrigger("NOVA_BURST_ACTIVE");
			OBF_31734.SetTrigger("NOVA_BURST_ACTIVE");
			return;
		}
		OBF_1219.ResetTrigger("NOVA_BURST_ACTIVE");
		OBF_31734.ResetTrigger("NOVA_BURST_ACTIVE");
		OBF_13459 = ((!OBF_3790) ? Math.Min(OBF_13459 + 1, 1) : 0);
		int num = OBF_13459;
		OBF_1219.SetInteger("NOVA_BURST_LEVEL", num);
		OBF_31734.SetInteger("NOVA_BURST_LEVEL", num);
		if (num == 0)
		{
			OBF_1219.SetTrigger("NOVA_BURST_CANCEL");
			OBF_31734.SetTrigger("NOVA_BURST_CANCEL");
		}
		else
		{
			OBF_1219.ResetTrigger("NOVA_BURST_CANCEL");
			OBF_31734.ResetTrigger("NOVA_BURST_CANCEL");
		}
		OBF_31734.gameObject.SetActive(value: false);
		OBF_31734.gameObject.SetActive(value: true);
	}

	public void OBF_33737(string OBF_8622)
	{
		OBF_33737(OBF_8622, OBF_26669: false);
	}

	public void OBF_33737(string OBF_8622, bool OBF_26669)
	{
		OBF_27754.OBF_2271(OBF_7813);
		OBF_20045.profile = OBF_27754.OBF_24460().GetVolumeProfile();
		if (OBF_33510.isOn)
		{
			OBF_25005 = true;
			OBF_11756(OBF_25005);
		}
		OBF_25953 = 0;
		Animator[] array = OBF_16683;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Play(OBF_8622);
		}
		if (OBF_22011.isOn && !OBF_10407)
		{
			OBF_9451.enabled = false;
		}
		OBF_23911 = 0;
		OBF_31035 = 0;
		OBF_25153 = 0;
		OBF_33955 = 0;
		foreach (int item in OBF_8479)
		{
			OBF_21252.OBF_34015.OBF_27934(item, OBF_17092: false, 0f);
		}
		OBF_8479.Clear();
		OBF_17173(OBF_8622, OBF_12718: false, OBF_26669);
		if (!string.IsNullOrEmpty(OBF_16512.text))
		{
			OBF_12424 = OBF_8622;
			OBF_12136(OBF_16512.text);
		}
		if (OBF_30729 == null)
		{
			Debug.LogError("Null UnitTemplet");
			return;
		}
		OBF_7725 = OBF_30729.OBF_4382.OBF_17149.OBF_26857().FirstOrDefault((OBF_19476 e) => e.OBF_27435 == OBF_8622);
		if (OBF_7725 == null)
		{
			Debug.LogError("Null UnitScript");
			return;
		}
		OBF_32422 = true;
		OBF_10452 = new OBF_10652(OBF_26669, 0f, OBF_3894: false);
		OBF_25184 = 0f;
		TestSceneRoot.OBF_34015.GetCineCameraRoot().PlayCinemachineCamera(string.Empty, OBF_22349: false);
		if (!(OBF_7725 is OBF_32242 OBF_32243))
		{
			return;
		}
		NKCComNiloModel nKCComNiloModel = OBF_28241[0];
		if (nKCComNiloModel != null)
		{
			nKCComNiloModel.transform.position = Vector3.zero;
		}
		if (OBF_15637 != null)
		{
			OBF_15637.transform.position = new Vector3(0f, 0f, OBF_31949);
			OBF_15637.transform.rotation = Quaternion.Euler(new Vector3(0f, 180f, 0f));
		}
		bool OBF_12893 = false;
		if (!string.IsNullOrEmpty(OBF_32243.OBF_24967))
		{
			OBF_18398(OBF_32243.OBF_24967, OBF_32243);
			OBF_12893 = true;
		}
		if (!string.IsNullOrEmpty(OBF_32243.OBF_13127))
		{
			OBF_10377(OBF_32243.OBF_13127, OBF_32243);
		}
		OBF_5330(OBF_32243.OBF_14067, OBF_32243);
		OBF_28561(OBF_32243, OBF_12893);
		if (!string.IsNullOrEmpty(OBF_32243.OBF_8692))
		{
			OBF_27754.OBF_2271(OBF_32243.OBF_8692);
			OBF_20045.profile = OBF_27754.OBF_24460().GetVolumeProfile();
			GameObject gameObject = GameObject.Find("MAP_CAMERA");
			if (gameObject != null)
			{
				gameObject.SetActive(value: false);
			}
		}
	}

	public void OBF_14792()
	{
		if (!OBF_28241.Any())
		{
			OBF_8606.text = string.Empty;
			return;
		}
		OBF_11437 nKCAnim = OBF_28241[0].GetNKCAnim();
		AnimatorClipInfo[] clipInfos = nKCAnim.GetClipInfos();
		float length = nKCAnim.GetStateInfo().length;
		int num = Mathf.FloorToInt(Mathf.Repeat(1f * nKCAnim.GetAnimTimeNow(OBF_29554: false), length) * 30f);
		int num2 = Mathf.FloorToInt(length * 30f);
		int num3 = Mathf.FloorToInt(Mathf.Repeat(1f * nKCAnim.GetAnimTimeNow(OBF_29554: false), length) * 60f);
		int num4 = Mathf.FloorToInt(length * 60f);
		if (clipInfos.Length != 0 && clipInfos[0].clip != null)
		{
			OBF_8606.text = clipInfos[0].clip.name + "<br>" + num + " / " + num2 + " : " + num3 + " / " + num4;
		}
		else
		{
			OBF_8606.text = string.Empty;
		}
	}

	public async UniTask OBF_11411(string OBF_2110)
	{
		OBF_20932.OBF_10955();
		OBF_30729 = OBF_18308.OBF_10454(OBF_2110);
		if (OBF_30729 != null)
		{
			foreach (OBF_32242 item in OBF_30729.OBF_4382.OBF_17149.OBF_23943)
			{
				string OBF_8692 = item.OBF_8692;
				if (!string.IsNullOrEmpty(OBF_8692))
				{
					await OBF_27754.OBF_2925(OBF_23886: false, OBF_8692, OBF_13656: false, OBF_32565: true);
				}
			}
		}
		else
		{
			Debug.LogWarning("Invalid UnitName : " + OBF_2110);
		}
	}

	public void OBF_27003(float OBF_32379)
	{
		OBF_1834 += OBF_32379;
		OBF_15637.transform.position = new Vector3(OBF_1834, 0f, OBF_31949 + OBF_26120);
	}

	private async UniTask OBF_11283(int OBF_23581)
	{
		string OBF_21614 = OBF_31078.options[OBF_23581].text;
		if (OBF_23581 == 0)
		{
			OBF_21614 = "MAP_BATTLE_UNIT_TEST_ROOM.unity";
		}
		await OBF_11283(OBF_21614);
	}

	private async UniTask OBF_11283(string OBF_21614)
	{
		if (!(OBF_21614 == OBF_7813))
		{
			await OBF_27754.OBF_2925(OBF_23886: false, OBF_21614, OBF_13656: true, OBF_32565: true);
			OBF_27754.OBF_2271(OBF_21614);
			OBF_20045.profile = OBF_27754.OBF_24460().GetVolumeProfile();
			await OBF_27754.OBF_2862(OBF_7813);
			OBF_7813 = OBF_21614;
		}
	}

	private async UniTask OBF_25707(int OBF_24951)
	{
		if (OBF_15637 == null)
		{
			return;
		}
		if (OBF_22752 != null)
		{
			OBF_22752.Unload();
			Addressables.ReleaseInstance(OBF_22752.gameObject);
			OBF_22752 = null;
		}
		if (OBF_1939 != null)
		{
			OBF_1939.Dispose();
			OBF_1939 = null;
		}
		OBF_18308 OBF_18309 = (OBF_21181 = OBF_31994[OBF_24951]);
		Transform parent = OBF_15637.transform.Find("SpawnUnit0/PosUnit0");
		var (nKCBundleInstance, nKCComNiloModel) = await NKCComNiloModel.InstantiateByBundleInstanceAndModel(OBF_23886: false, OBF_15251.BATTLE, OBF_18309.OBF_4382.OBF_21140, OBF_8417: true);
		if (nKCBundleInstance != null)
		{
			if (OBF_1939 != null)
			{
				OBF_1939.Dispose();
			}
			OBF_1939 = nKCBundleInstance;
		}
		if (nKCComNiloModel != null)
		{
			OBF_3039 = OBF_31415.OBF_33596(OBF_21181, nKCComNiloModel, OBF_23729: false);
			OBF_13295.OBF_34110(OBF_3039);
			nKCComNiloModel.SetParent(parent, OBF_21750: false);
			nKCComNiloModel.SetLocalPos(0f, 0f, 0f);
			OBF_22752 = nKCComNiloModel;
			OBF_22752.gameObject.transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
			OBF_22752.SetUseAutoAnim(OBF_32657: false);
			OBF_22752.SetUseUpdateApp(OBF_33981: true);
			OBF_22752.GetASNiloUnitTouch()?.SetActiveUnitInput(OBF_32770: false);
		}
		OBF_30213("BATTLE_ASTAND", OBF_12718: true);
	}

	private Vector3 OBF_27606(OBF_31737.OBF_17709 OBF_23747)
	{
		Vector3 position = OBF_24264.transform.position;
		Vector3 position2 = OBF_15637.transform.position;
		Vector3 result = default(Vector3);
		switch (OBF_23747.OBF_16251)
		{
		case OBF_23562.NEMT_SELF:
			result.x = 0f;
			result.y = 0f;
			result.z = 0f;
			break;
		case OBF_23562.NEMT_CENTER:
			result.x = OBF_8018.OBF_6457 * 2.5f;
			result.y = 0f;
			result.z = 0f;
			break;
		case OBF_23562.NEMT_TARGET:
		{
			float num = (position2 - position).magnitude + OBF_23747.OBF_24039;
			Vector3 normalized = (position2 - position).normalized;
			Vector3 vector = position + normalized * (num - OBF_8018.OBF_6457);
			result.x = vector.x;
			result.y = vector.y;
			result.z = vector.z;
			break;
		}
		case OBF_23562.NEMT_TARGET_X:
			result.x = position2.x;
			result.y = position.y;
			result.z = position.z;
			break;
		case OBF_23562.NEMT_CENTER_MIDDLE:
			result.x = OBF_8018.OBF_6457 * 2.5f;
			result.y = 0f;
			result.z = OBF_8018.OBF_0069 / 2f;
			break;
		case OBF_23562.NEMT_CENTER_FRONT:
			result.x = OBF_8018.OBF_6457 * 2.5f;
			result.y = 0f;
			result.z = OBF_8018.OBF_0069 - OBF_8018.OBF_6457;
			break;
		}
		return result;
	}

	private void OBF_18398(string OBF_3169, OBF_32242 OBF_12247)
	{
		NKCComNiloModel nKCComNiloModel = OBF_28241[0];
		OBF_4774 OBF_4775 = OBF_4774.OBF_10454(OBF_3169);
		if (OBF_4775 != null && !(nKCComNiloModel == null))
		{
			OBF_31610 OBF_31611 = ((!OBF_4775.OBF_10726) ? OBF_8018.OBF_1036(OBF_4775, nKCComNiloModel.transform.position.x, nKCComNiloModel.transform.position.x, -1, new OBF_31591(OBF_23729: true, null, OBF_8715.BATTLE_SLOT_4)) : OBF_8018.OBF_6603(OBF_4775, nKCComNiloModel.transform.position.x, nKCComNiloModel.transform.position.z, -1, new OBF_31591(OBF_23729: true, null, OBF_8715.BATTLE_SLOT_4)));
			float num = ((!string.IsNullOrEmpty(OBF_12247.OBF_8692) && !OBF_12247.OBF_8692.Equals("MAP_BATTLE_HYPER_COMMON_SCENE.unity") && !OBF_12247.OBF_8692.Equals("MAP_BATTLE_EMPTY_SCENE.unity")) ? 0f : 3.4f);
			nKCComNiloModel.transform.position = new Vector3(OBF_31611.OBF_24825 - num, OBF_31611.OBF_9262, OBF_31611.OBF_0816);
			float y = OBF_4775.OBF_7640(nKCComNiloModel.transform.rotation.y, OBF_34379: false, OBF_8715.BATTLE_SLOT_4);
			nKCComNiloModel.transform.rotation = Quaternion.Euler(new Vector3(nKCComNiloModel.transform.rotation.x, y, nKCComNiloModel.transform.rotation.z));
		}
	}

	private void OBF_10377(string OBF_3169, OBF_32242 OBF_12247)
	{
		OBF_4774 OBF_4775 = OBF_4774.OBF_10454(OBF_3169);
		if (OBF_4775 != null && !(OBF_15637 == null))
		{
			OBF_31610 OBF_31611 = OBF_8018.OBF_6603(OBF_4775, OBF_15637.transform.position.x, OBF_15637.transform.position.z, -1, OBF_31591.OBF_25600);
			float num = ((!string.IsNullOrEmpty(OBF_12247.OBF_8692) && !OBF_12247.OBF_8692.Equals("MAP_BATTLE_HYPER_COMMON_SCENE.unity") && !OBF_12247.OBF_8692.Equals("MAP_BATTLE_EMPTY_SCENE.unity")) ? 0f : 3.4f);
			OBF_15637.transform.position = new Vector3(OBF_31611.OBF_24825 - num, OBF_31611.OBF_9262, OBF_31611.OBF_0816);
			float y = OBF_4775.OBF_7640(OBF_15637.transform.rotation.y, OBF_34379: false, OBF_8715.BATTLE_SLOT_4);
			OBF_15637.transform.rotation = Quaternion.Euler(new Vector3(OBF_15637.transform.rotation.x, y, OBF_15637.transform.rotation.z));
		}
	}

	private void OBF_12136(string OBF_22839)
	{
		OBF_6961 = 0f;
		if (OBF_22839 != string.Empty && int.TryParse(OBF_16512.text, out var result))
		{
			float length = OBF_28241[0].GetNKCAnim().GetStateInfo().length;
			OBF_6961 = (float)result / 30f / length;
			OBF_17173(OBF_12424, OBF_12718: false);
		}
	}

	private void OBF_5381()
	{
		bool includeMonster = OBF_19295.isOn;
		bool includeRaidBoss = OBF_10045.isOn;
		OBF_31994 = global::OBF_34202<OBF_18308>.OBF_10071.Where(delegate(OBF_18308 x)
		{
			if (x.OBF_3065 == OBF_33029.OBF_2010.NUT_SAVIOR)
			{
				return true;
			}
			if (includeMonster && x.OBF_3065 == OBF_33029.OBF_2010.NUT_MONSTER)
			{
				return true;
			}
			return (includeRaidBoss && x.OBF_3065 == OBF_33029.OBF_2010.NUT_RAID_MONSTER) ? true : false;
		}).ToList();
		List<TMP_Dropdown.OptionData> options = OBF_31994.Select((OBF_18308 x) => new TMP_Dropdown.OptionData($"[{x.അഊഇഉഋആആഇഊഈഅഊഈഇഇ}]{ഈആഋഇഅഅഈഅഌഅഊഉഅഊഉ.ഈഇഊഈഋഋആഈഈഈഌഇഈഊആ(x.ഉഉഈആഉഋഌഌഇഅഇഉഈഋഈ)}")).ToList();
		OBF_6593.ClearOptions();
		OBF_6593.AddOptions(options);
	}

	private async UniTask OBF_15667(OBF_31737.OBF_17809 OBF_12462)
	{
		await UniTask.Delay(TimeSpan.FromSeconds(0.07999999821186066));
		OBF_28304 = OBF_12462.OBF_25971;
		OBF_17494 = OBF_12462.OBF_22551;
	}

	private void OBF_7043(float OBF_16230)
	{
		if (OBF_28304 >= 0f)
		{
			OBF_28304 -= OBF_16230;
		}
		if (OBF_17494 >= 0f)
		{
			OBF_17494 -= OBF_16230;
		}
	}

	private void OBF_32763()
	{
		OBF_11437 nKCAnim = OBF_28241[0].GetNKCAnim();
		OBF_10652 obj = OBF_10452;
		float num = ((obj != null && obj.OBF_6240) ? 3.4028235E+38f : nKCAnim.GetAnimTimeNow(OBF_29554: false));
		if (OBF_25153 >= OBF_7725.OBF_24719.Count || !(OBF_7725.OBF_24719[OBF_25153].OBF_15484 < num))
		{
			return;
		}
		OBF_31737.OBF_23336 OBF_23336 = OBF_7725.OBF_24719[OBF_25153];
		if (OBF_23336 == null)
		{
			OBF_25153++;
			return;
		}
		int OBF_15828 = -1;
		if (RandomGenerator.Range(0f, 1f) <= OBF_23336.OBF_16539 && OBF_23336.OBF_28556(OBF_15828, out string OBF_17837))
		{
			OBF_10652 obj2 = OBF_10452;
			if (obj2 == null || !obj2.OBF_6240 || OBF_23336.OBF_14032)
			{
				int num2 = 0;
				if (OBF_23336.OBF_10688)
				{
					num2 = OBF_21252.OBF_34015.OBF_4773(OBF_17837, 0, OBF_7340: true, OBF_8325: true, OBF_23336.OBF_27764);
					OBF_8479.Add(num2);
				}
				else
				{
					num2 = OBF_21252.OBF_34015.OBF_11831(OBF_17837, 0, OBF_23336.OBF_27764, OBF_23336.OBF_14032);
					OBF_8479.Add(num2);
				}
			}
		}
		OBF_25153++;
		OBF_32763();
	}

	private void OBF_5330(OBF_32242 OBF_12247)
	{
		if (OBF_12247 != null)
		{
			float animTimeNow = OBF_28241[0].GetNKCAnim().GetAnimTimeNow(OBF_29554: false);
			if (OBF_33955 < OBF_12247.OBF_17001.Count && OBF_12247.OBF_17001[OBF_33955].OBF_15484 < animTimeNow)
			{
				OBF_31737.OBF_32404 OBF_32404 = OBF_12247.OBF_17001[OBF_33955];
				OBF_33955++;
				OBF_5330(OBF_32404, OBF_12247);
				OBF_28561(OBF_12247, !string.IsNullOrEmpty(OBF_32404.OBF_24967));
			}
		}
	}

	private void OBF_5330(OBF_31737.OBF_32404 OBF_3287, OBF_32242 OBF_12247)
	{
		if (!string.IsNullOrEmpty(OBF_3287.OBF_24967))
		{
			OBF_18398(OBF_3287.OBF_24967, OBF_12247);
		}
		if (!string.IsNullOrEmpty(OBF_3287.OBF_13127))
		{
			OBF_10377(OBF_3287.OBF_13127, OBF_12247);
		}
	}

	private void OBF_12566(OBF_32242 OBF_24313)
	{
		if (OBF_24313 != null)
		{
			NKCComNiloModel nKCComNiloModel = OBF_28241[0];
			OBF_11437 nKCAnim = nKCComNiloModel.GetNKCAnim();
			OBF_33258 OBF_2529 = OBF_24313.OBF_2529;
			bool num = OBF_2529 == OBF_33258.NUST_DIE || OBF_2529 == OBF_33258.NUST_DYING;
			OBF_10652 obj = OBF_10452;
			float num2 = ((obj != null && obj.OBF_6240) ? 3.4028235E+38f : nKCAnim.GetAnimTimeNow(OBF_29554: false));
			if (num && OBF_24313.OBF_22173 > 0f && OBF_24313.OBF_22173 < num2)
			{
				nKCComNiloModel.SetAnimationStateDie(OBF_11416: true);
				nKCComNiloModel.SetVfxActive(OBF_23102: false);
			}
			else
			{
				nKCComNiloModel.SetAnimationStateDie(OBF_11416: false);
			}
		}
	}

	private void OBF_28561(OBF_32242 OBF_12247, bool OBF_12893)
	{
		NKCComNiloModel nKCComNiloModel = OBF_28241[0];
		GameObject gameObject = OBF_15637;
		if (OBF_12247 != null && !(nKCComNiloModel == null) && !(gameObject == null))
		{
			if (OBF_12247.OBF_20101)
			{
				nKCComNiloModel.transform.LookAt(new Vector3(gameObject.transform.position.x, nKCComNiloModel.transform.position.y, gameObject.transform.position.z));
			}
			else if (OBF_12893)
			{
				nKCComNiloModel.transform.LookAt(new Vector3(3.4f, nKCComNiloModel.transform.position.y, OBF_31949));
			}
			else
			{
				nKCComNiloModel.transform.rotation = Quaternion.Euler(Vector3.zero);
			}
		}
	}

	private void OBF_31098(string OBF_23109, float OBF_31057, OBF_11074.OBF_13583 OBF_5597)
	{
		if (OBF_21181 != null && OBF_21181.OBF_3065 == OBF_33029.OBF_2010.NUT_RAID_MONSTER)
		{
			NKCBattleSettingsRoot.CameraOffsets internalCameraOffset = TestSceneRoot.OBF_34015.GetBattleSettingsRoot().internalCameraOffset;
			float OBF_0715 = (internalCameraOffset.useFixedBlendTime ? internalCameraOffset.fixedBlendTime : (OBF_31057 * (1f - internalCameraOffset.startAtNormTime)));
			OBF_27255.OBF_21249(internalCameraOffset.offsetFov, OBF_0715, internalCameraOffset.blendType);
			OBF_26783.OBF_21249(internalCameraOffset.offsetEyePos, OBF_0715, internalCameraOffset.blendType);
			OBF_0818.OBF_21249(internalCameraOffset.offsetLookAt, OBF_0715, internalCameraOffset.blendType);
		}
	}

	[CompilerGenerated]
	private void OBF_17481(bool OBF_15515)
	{
		OBF_5381();
	}

	[CompilerGenerated]
	private void OBF_6358(bool OBF_15515)
	{
		OBF_5381();
	}

	[CompilerGenerated]
	private void OBF_13205(string OBF_24825)
	{
		OBF_12136(OBF_24825);
	}

	[CompilerGenerated]
	private void OBF_23007(int OBF_24825)
	{
		OBF_11283(OBF_24825).Forget();
	}

	[CompilerGenerated]
	private void OBF_28717(int OBF_24825)
	{
		OBF_25707(OBF_24825).Forget();
	}

	[CompilerGenerated]
	private void OBF_23036(NKCBattleSystemCameraSettings.TrackingCameraSettings OBF_29138, ref OBF_29633 P_1)
	{
		if (OBF_7725 != null)
		{
			if (OBF_3039 == null)
			{
				OBF_10652 obj = OBF_10452;
				float OBF_28906 = ((obj != null && obj.OBF_6240) ? 0f : OBF_29138.TrackingTime);
				OBF_31610 OBF_31611 = new OBF_31610(OBF_1834, 0f, OBF_12558.OBF_27775() + OBF_26120);
				OBF_31610 OBF_31612 = OBF_1735.TargetBinder.localPosition.OBF_3237();
				OBF_19727.OBF_21699.OBF_14849(OBF_3537: false, 1f, OBF_22446: true, OBF_31611.OBF_24825, OBF_31611.OBF_9262, OBF_31611.OBF_0816, OBF_31612.OBF_24825, OBF_31612.OBF_9262, OBF_31612.OBF_0816, OBF_28906, OBF_29138.AddDist, OBF_29138.Angle, OBF_29138.EyeHeight, OBF_29138.LookAtHeight, OBF_29138.UpVector.x, OBF_29138.UpVector.y, OBF_29138.UpVector.z, OBF_29138.Fov, OBF_29138.ShiftX);
			}
			else if (OBF_32422)
			{
				OBF_24785.OBF_26411(P_1.cineCameraRoot, OBF_16254: true);
				List<OBF_31415> OBF_18678 = new List<OBF_31415> { OBF_13295 };
				List<OBF_31415> OBF_20425 = new List<OBF_31415> { OBF_3039 };
				P_1.cineCameraRoot.SetUnitInfo(OBF_18678, OBF_20425);
				NKCBattleMapUnitSlotSettings battleMapUnitSlotSettings = TestSceneRoot.OBF_34015.GetBattleMapUnitSlotSettings();
				P_1.cineCameraRoot.SetInfo(battleMapUnitSlotSettings, OBF_18924.NMPT_BATTLE_SLOT_1_A, OBF_21181.OBF_3065 == OBF_33029.OBF_2010.NUT_RAID_MONSTER, OBF_4763: false, -3.4f);
				P_1.cineCameraRoot.SetTarget(OBF_3039);
				P_1.cineCameraRoot.PlayCinemachineCamera("TARGET_ENEMY", OBF_22349: false);
			}
		}
	}
}
public sealed class OBF_31415 : OBF_7503
{
	public int OBF_32878 { get; }

	public OBF_18308 OBF_17447 { get; }

	public NKCComNiloModel OBF_19311 { get; }

	public OBF_31415? OBF_4796 { get; private set; }

	public bool OBF_26564 { get; }

	public bool OBF_25039 { get; }

	private OBF_31415(OBF_18308 OBF_12034, NKCComNiloModel OBF_29333, bool OBF_23729)
	{
		<OBF_27093>k__BackingField = true;
		base..ctor();
		<OBF_29357>k__BackingField = OBF_12034;
		<OBF_17542>k__BackingField = OBF_29333;
		<OBF_27093>k__BackingField = OBF_23729;
	}

	public bool OBF_17463()
	{
		return OBF_25039;
	}

	public void OBF_34110(OBF_31415 OBF_28569)
	{
		OBF_4796 = OBF_28569;
	}

	public float OBF_18198()
	{
		return 0f;
	}

	public Vector3 OBF_34316()
	{
		if (OBF_19311 == null)
		{
			return Vector3.zero;
		}
		return OBF_19311.transform.position;
	}

	public Quaternion OBF_15240()
	{
		if (OBF_19311 == null)
		{
			return Quaternion.identity;
		}
		return OBF_19311.transform.rotation;
	}

	public bool OBF_20285(out OBF_7503 OBF_11162)
	{
		OBF_11162 = OBF_4796;
		return OBF_4796 == null;
	}

	public NKCComNiloModel? OBF_7262()
	{
		return OBF_19311;
	}

	public static OBF_31415? OBF_33596(OBF_18308 OBF_12034, NKCComNiloModel OBF_29333, bool OBF_23729)
	{
		if (OBF_12034 == null || OBF_29333 == null)
		{
			return null;
		}
		return new OBF_31415(OBF_12034, OBF_29333, OBF_23729);
	}
}
namespace NKC
{
	public class NKCScreenCapture : MonoBehaviour
	{
		public Renderer TargetRenderer;

		private MaterialPropertyBlock OBF_6545;

		private Texture2D OBF_14129;

		private Texture2D OBF_8508;

		private WaitForEndOfFrame OBF_23843 = new WaitForEndOfFrame();

		private bool OBF_22158;

		private IEnumerator OBF_25024()
		{
			yield return OBF_23843;
			OBF_6545.SetTexture("_BaseMap", ScreenCapture.CaptureScreenshotAsTexture());
			TargetRenderer.SetPropertyBlock(OBF_6545);
		}

		private void OBF_32103()
		{
			OBF_22158 = true;
			if (OBF_6545 == null)
			{
				OBF_6545 = new MaterialPropertyBlock();
			}
			if (OBF_23843 == null)
			{
				OBF_23843 = new WaitForEndOfFrame();
			}
		}

		private void LateUpdate()
		{
			if (OBF_22158)
			{
				OBF_22158 = false;
				StartCoroutine(OBF_25024());
			}
		}
	}
	public class QualitySelector : MonoBehaviour
	{
		[SerializeField]
		private TMP_Dropdown selector;

		public void Init()
		{
			selector.value = (int)OBF_21865.OBF_34015.OBF_14348.OBF_6334;
			selector.onValueChanged.RemoveAllListeners();
			selector.onValueChanged.AddListener(OBF_15781);
		}

		private void OBF_15781(int OBF_20577)
		{
			OBF_21865.OBF_34015.OBF_14348.OBF_6334 = (OBF_14432)OBF_20577;
		}
	}
	public class ScreenSpaceTouchEffectCanvas : MonoBehaviour
	{
		[SerializeField]
		public GameObject prefabTouchEffect;

		[SerializeField]
		public float effectScale = 1f;

		[SerializeField]
		public float effectInterval = 0.1f;

		[SerializeField]
		private Canvas canvas;

		[SerializeField]
		private CanvasScaler canvasScaler;

		[SerializeField]
		private Camera camera;

		[SerializeField]
		private TrailRenderer trail;

		private List<Animator> OBF_12069 = new List<Animator>();

		private bool OBF_3861;

		private Vector2 OBF_20908;

		private float OBF_21010;

		public bool OBF_16359
		{
			get
			{
				if (canvas != null && canvasScaler != null && camera != null)
				{
					return trail != null;
				}
				return false;
			}
		}

		public bool OBF_23879 { get; set; }

		public bool OBF_18968 { get; set; }

		public bool OBF_34435 { get; set; }

		public void TempSendMessageScreenSpaceTouchEffectCanvasShowTouchEffect(bool OBF_22616)
		{
			OBF_23879 = OBF_22616;
		}

		public void TempSendMessageScreenSpaceTouchEffectCanvasShowDragIntervalEffect(bool OBF_22616)
		{
			OBF_18968 = OBF_22616;
		}

		public void TempSendMessageScreenSpaceTouchEffectCanvasShowDragTrail(bool OBF_22616)
		{
			OBF_34435 = OBF_22616;
		}

		private void Awake()
		{
			if (camera == null)
			{
				camera = base.gameObject.GetComponentInChildren<Camera>(includeInactive: true);
			}
			if (canvas == null)
			{
				canvas = base.gameObject.GetComponentInChildren<Canvas>(includeInactive: true);
			}
			if (canvasScaler == null)
			{
				canvasScaler = base.gameObject.GetComponentInChildren<CanvasScaler>(includeInactive: true);
			}
			if (trail == null)
			{
				trail = base.gameObject.GetComponentInChildren<TrailRenderer>(includeInactive: true);
			}
		}

		private void Start()
		{
			if (OBF_16359)
			{
				OBF_16669(OBF_7483: false);
				if (camera != null)
				{
					OBF_19727.OBF_1027(camera);
				}
			}
		}

		private void Update()
		{
			if (OBF_16359)
			{
				OBF_25385();
				OBF_16564();
			}
		}

		private void OnDestroy()
		{
			if (OBF_12069 != null)
			{
				OBF_12069.Clear();
				OBF_12069 = null;
			}
			if (camera != null)
			{
				OBF_19727.OBF_22539(camera);
			}
		}

		private void OBF_25385()
		{
			for (int i = 0; i < OBF_12069.Count; i++)
			{
				Animator animator = OBF_12069[i];
				if (animator != null && animator.gameObject.activeSelf && animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
				{
					OBF_24785.OBF_26411(animator.gameObject, OBF_16254: false);
				}
			}
		}

		private void OBF_16564()
		{
			if (OBF_3861)
			{
				if (OBF_4397.OBF_19118())
				{
					Vector2? vector = OBF_4397.OBF_30344();
					if (!vector.HasValue)
					{
						return;
					}
					Vector2 OBF_0436 = OBF_4397.OBF_3204(canvasScaler, vector.Value);
					OBF_21010 += Time.unscaledDeltaTime;
					if (OBF_21010 >= effectInterval && vector.Value != OBF_20908)
					{
						OBF_21010 = 0f;
						OBF_20908 = vector.Value;
						if (OBF_18968)
						{
							OBF_17816(OBF_0436);
						}
					}
					OBF_16669(OBF_34435);
					OBF_14337(OBF_0436);
				}
				else
				{
					OBF_16669(OBF_7483: false);
					OBF_21010 = 0f;
					OBF_3861 = false;
				}
			}
			else
			{
				if (!OBF_4397.OBF_32495())
				{
					return;
				}
				Vector2? vector2 = OBF_4397.OBF_32840();
				if (vector2.HasValue)
				{
					Vector2 OBF_0437 = OBF_4397.OBF_3204(canvasScaler, vector2.Value);
					OBF_20908 = vector2.Value;
					if (OBF_23879)
					{
						OBF_17816(OBF_0437);
					}
					OBF_16669(OBF_7483: false);
					OBF_14337(OBF_0437);
					OBF_21010 = 0f;
					OBF_3861 = true;
				}
			}
		}

		private void OBF_17816(Vector2 OBF_0436)
		{
			if (!OBF_16359)
			{
				return;
			}
			Animator animator = null;
			for (int i = 0; i < OBF_12069.Count; i++)
			{
				Animator animator2 = OBF_12069[i];
				if (!animator2.gameObject.activeSelf)
				{
					animator = animator2;
					animator.transform.SetAsLastSibling();
					break;
				}
			}
			if (animator == null)
			{
				animator = UnityEngine.Object.Instantiate(prefabTouchEffect).GetComponent<Animator>();
				if (animator == null)
				{
					return;
				}
				animator.transform.SetParent(base.gameObject.transform, worldPositionStays: false);
				OBF_12069.Add(animator);
			}
			animator.transform.localScale = effectScale * Vector3.one;
			RectTransform componentInChildren = animator.GetComponentInChildren<RectTransform>();
			if (!(componentInChildren == null))
			{
				OBF_24785.OBF_5623(componentInChildren, OBF_0436.x, OBF_0436.y);
				OBF_24785.OBF_26411(animator.gameObject, OBF_16254: true);
				animator.Play("BASE");
			}
		}

		private void OBF_16669(bool OBF_7483)
		{
			if (OBF_16359)
			{
				trail.emitting = OBF_7483;
			}
		}

		private void OBF_14337(Vector2 OBF_0436)
		{
			if (OBF_16359)
			{
				trail.transform.localPosition = OBF_0436 - 0f * canvasScaler.referenceResolution;
			}
		}

		public ScreenSpaceTouchEffectCanvas()
		{
			<OBF_31880>k__BackingField = true;
			<OBF_17039>k__BackingField = true;
			<OBF_6696>k__BackingField = true;
			base..ctor();
		}
	}
	public class SRPBatcherBatchTest : MonoBehaviour
	{
		public GameObject TestObject;

		public Vector3Int BatchLayout = new Vector3Int(1, 1, 1);

		public float PerDistance = 0.1f;

		private void Start()
		{
			if (TestObject == null)
			{
				return;
			}
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Vector3 zero3 = Vector3.zero;
			int num = 0;
			for (int i = 0; i < BatchLayout.x; i++)
			{
				num = Mathf.Clamp(BatchLayout.x - 1, 0, BatchLayout.x);
				zero = Vector3.right * PerDistance * num * 0.5f + Vector3.left * PerDistance * i;
				for (int j = 0; j < BatchLayout.y; j++)
				{
					num = Mathf.Clamp(BatchLayout.y - 1, 0, BatchLayout.y);
					zero2 = Vector3.forward * PerDistance * num * 0.5f + Vector3.back * PerDistance * j;
					for (int k = 0; k < BatchLayout.z; k++)
					{
						num = Mathf.Clamp(BatchLayout.z - 1, 0, BatchLayout.z);
						zero3 = Vector3.up * PerDistance * num * 0.5f + Vector3.down * PerDistance * k;
						if (UnityEngine.Object.Instantiate(TestObject, base.transform.position + zero + zero2 + zero3, Quaternion.identity, base.transform).TryGetComponent<MeshRenderer>(out var component))
						{
							component.material.color = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value, 1f);
						}
					}
				}
			}
		}
	}
	[ExecuteAlways]
	public class TestSceneRoot : MonoBehaviour, IBundleInstanceDefaultParentProvider
	{
		[SerializeField]
		[Header("Configuration")]
		private NKCBattleSystemCameraSettings battleCameraSettings;

		[SerializeField]
		private NKCBattleCineCameraRoot cineCameraRoot;

		[SerializeField]
		private NKCBattleSettingsRoot battleSettingsRoot;

		[SerializeField]
		private NKCBattleMapUnitSlotSettings unitSlotSettings;

		[SerializeField]
		private bool keepAnimatorStateOnDisable = true;

		[SerializeField]
		private bool writeDefaultValuesOnDisable = true;

		public static TestSceneRoot OBF_34015 { get; private set; }

		public bool OBF_8916 => keepAnimatorStateOnDisable;

		public bool OBF_26045 => writeDefaultValuesOnDisable;

		public Transform OBF_5158 => base.transform;

		public NKCBattleSystemCameraSettings GetBattleCameraSettings()
		{
			return battleCameraSettings;
		}

		public NKCBattleMapUnitSlotSettings GetBattleMapUnitSlotSettings()
		{
			return unitSlotSettings;
		}

		public NKCBattleCineCameraRoot GetCineCameraRoot()
		{
			return cineCameraRoot;
		}

		public NKCBattleSettingsRoot GetBattleSettingsRoot()
		{
			return battleSettingsRoot;
		}

		private void Awake()
		{
			OBF_34015 = this;
			Shader.SetGlobalFloat(OBF_32826.OBF_11936, 1f);
			if (IEditor.Instance.IsPlaying)
			{
				DiContainer.Instance.AddSingleton((IBundleInstanceDefaultParentProvider)this);
			}
			NKCDirectorCtrl.BattleModeFlagTestScene = true;
			OBF_7254.OBF_0307();
			OBF_7254.OBF_28536(OBF_3254: true);
		}

		private void OnDestroy()
		{
			NKCDirectorCtrl.BattleModeFlagTestScene = false;
		}
	}
}
