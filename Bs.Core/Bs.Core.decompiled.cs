using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Bs.Core.Abstract;
using Bs.Core.Service;
using Bs.Core.Slack.Abstracts;
using Bs.Core.Slack.Elements;
using Cs.Core.IoC;
using Cs.Core.Util;
using Cs.Logging;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: AssemblyVersion("0.0.0.0")]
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
	[CompilerGenerated]
	[Microsoft.CodeAnalysis.Embedded]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, AllowMultiple = false, Inherited = false)]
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
namespace Bs.Core
{
	public enum ApplicationRunMode
	{
		Device,
		Editor,
		Simulator
	}
	public interface IEditor
	{
		static IEditor Instance => DiContainer.Instance.GetInstance<IEditor>();

		bool IsPlaying { get; }

		string P4StreamName { get; }

		ApplicationRunMode CurrentPlatform { get; }

		void EditorUtilitySetDirty(UnityEngine.Object obj);

		void EditorUtilitySetSceneDirty(Scene scene);

		void EditorGuiUtilityPingObject(UnityEngine.Object obj);

		bool IsPreviewSceneObject(UnityEngine.Object obj);

		bool IsGameObjectRenderedByCamera(GameObject go, Camera camera);

		bool IsAssetSimulationMode();

		void DumpBuildInfo(TextWriter writer);

		void QuitPlayer();

		void AssetDatabaseRefresh();

		void AssetDatabaseTryGetGUIDAndLocalFileIdentifier(Mesh mesh, out string guid, out long localId);

		void AssetDatabaseTryGetGUIDAndLocalFileIdentifier(Material material, out string guid, out long localId);

		UnityEngine.Object AssetDatabaseLoadAssetAtPath(string assetPath, Type type);

		int GetShderPropertyCount(Shader shader);

		string GetShaderPropertyName(Shader shader, int propertyIndex);

		bool MoveComponentUp(Component component);

		UnityEngine.Object GetCurrentDrawingSceneView();

		void TryEditorRepaint(UnityEngine.Object target);

		void SetHandleColor(Color color);

		void SetHandleMatrix(Matrix4x4 matrix);

		void DrawWireArc(Vector3 center, Vector3 normal, Vector3 from, float angle, float radius);

		void DrawWireDisc(Vector3 center, Vector3 normal, float radius);

		void DrawLine(Vector3 position1, Vector3 position2);

		void DrawWireCube(Vector3 center, Vector3 size);

		void DrawPolyLine(Vector3[] points);

		void DrawWireCapsule(Transform transform, Vector3 center, float radius, float height, CapsuleDirection direction, bool useHandles);

		void ValidateRequiredFields(MonoBehaviour component);

		bool IsMultiplayerHasTag(string tag);

		bool UseSteamApi();

		bool IsProductStream();
	}
	public enum EditorPrefsKeys
	{
		TempletLoadText,
		SimulateSafeArea,
		PacketDumpType,
		BypassPurchasing,
		EnableSteamApi,
		SteamLive,
		ExtraAssetUseRemote,
		WebSpriteUseRemote,
		BattleStartFocusUnitDisable,
		EditorBuildManifest
	}
	public interface IEditorPrefs
	{
		static IEditorPrefs Instance => DiContainer.Instance.GetInstance<IEditorPrefs>();

		string GetString(EditorPrefsKeys key, string defaultValue);

		bool GetBool(EditorPrefsKeys key, bool defaultValue);

		bool GetBool(EditorPrefsKeys key);
	}
	public interface IInAppReview
	{
		static IInAppReview Instance => DiContainer.Instance.GetInstance<IInAppReview>();

		UniTask<string> OpenReviewRequest(CancellationToken cancellationToken);
	}
	public interface IIosAttSupport
	{
		static IIosAttSupport Instance => DiContainer.Instance.GetInstance<IIosAttSupport>();

		bool NeedShowAttPopup { get; }

		UniTask Request();
	}
	public interface IIosProfiling
	{
		static IIosProfiling Instance => DiContainer.Instance.GetInstance<IIosProfiling>();

		ulong StartIntervalLoadAsset(string assetPath);

		void StopIntervalLoadAsset(ulong signpostId);
	}
	public enum PUBLISHER_TYPE
	{
		NONE,
		STEAM,
		FIREBASE
	}
	public enum NKC_PUBLISHER_RESULT_CODE
	{
		OK = 0,
		BUSY = 1,
		MAINTENANCE = 2,
		TIMEOUT = 3,
		FAIL_BAD_USERDATA = 4,
		FAIL_NO_SUPPORT = 5,
		MODULE_INIT_FAILED = 100,
		AUTH_LOGIN_FAIL_ALREADY_LOGIN = 200,
		AUTH_LOGIN_QUIT_USER = 201,
		AUTH_LOGIN_USER_RESOLVE_REQUIRED = 202,
		AUTH_LOGIN_FAIL_NOT_READY = 203,
		AUTH_LOGIN_FAIL_INVALID_LOGIN = 204,
		AUTH_LOGIN_FAIL_USER_CANCEL = 205,
		AUTH_LOGIN_FAIL_QUIT_USER_RESTORE = 206,
		AUTH_LOGIN_FAIL_USER_RESOLVE = 207,
		AUTH_LOGIN_FAIL_BAN = 208,
		AUTH_LOGIN_FAIL_INVALID_PROVIDER = 209,
		AUTH_LOGIN_FAIL_NOT_SUPPORTED = 210,
		AUTH_LOGIN_FAIL = 211,
		AUTH_MAPPING_FAIL_ALREADY_MAPPED = 300,
		AUTH_MAPPING_FAIL_LINK = 301,
		AUTH_MAPPING_FAIL_UNLINK = 302,
		AUTH_MAPPING_FAIL_UNLINK_NEEDS_LEAST_ONE = 303,
		AUTH_MAPPING_FAIL_NOT_SUPPORTED_IDP = 304,
		AUTH_MAPPING_FAIL_USER_CANCEL = 305,
		AUTH_CHANGEACCOUNT_SUCCESS_QUIT = 306,
		AUTH_CHANGEACCOUNT_FAIL_NO_CHANGEABLE = 307,
		AUTH_CHANGEACCOUNT_FAIL_QUIT = 308,
		AUTH_CHANGEACCOUNT_SUCCESS_GUEST_SYNC_RELOGIN = 309,
		AUTH_LOGOUT_FAIL = 350,
		AUTH_LOGOUT_NOT_LOGGED_IN = 351,
		AUTH_EXIT_FAIL = 352,
		AUTH_QR_LOGIN_FAIL = 353,
		NOTICE_NO_SHOW = 400,
		NOTICE_FAIL_CONNECT_FAIL = 401,
		NPRC_NOTICE_FAIL_BAD_OPTIONAL_BANNER_TYPE = 402,
		INAPP_FAIL_NOT_SUPPORTED = 500,
		INAPP_FAIL_NO_INAPP_PRODUCT = 501,
		INAPP_FAIL_REQUEST_INAPP_PRODUCT = 502,
		INAPP_FAIL_RESTORE = 520,
		INAPP_FAIL_RESTORE_ITEM_NOT_EXIST = 521,
		INAPP_FAIL_RESTORE_TRANSACTION_ERROR = 522,
		INAPP_NOT_EXIST_RESTORE_ITEM = 523,
		INAPP_FAIL_INVALID_SHOPTEMPLET = 524,
		INAPP_FAIL_INVALID_TOYPRODUCT = 525,
		INAPP_FAIL = 550,
		INAPP_FAIL_BAD_ITEM = 551,
		INAPP_FAIL_NOT_INAPP_ITEM = 552,
		INAPP_FAIL_TRANSACTION_ERROR = 553,
		INAPP_FAIL_TRANSACTION_DUPLICATED = 554,
		INAPP_RESTORE_NEEDED_ITEM_VENDOR_NOT_CONSUMED = 555,
		INAPP_FAIL_USER_CANCEL = 556,
		INAPP_FAIL_PARENT_DISAGREE = 557,
		INAPP_FAIL_SETTLEMENT_FUND = 558,
		PERMISSION_FAIL_REQUEST = 600,
		SERVERINFO_FAIL_SERVERINFO_UPDATE = 700,
		SERVERINFO_FAIL_FETCH_DOWNLOAD_ADDRESS = 701,
		SERVERINFO_FAIL_FETCH_TAG = 702,
		ACCOUNT_DATA_RESTORE_FAIL = 800,
		ACCOUNT_USER_QUIT_FAIL = 801,
		SURVEY_FAIL = 900,
		MARKETING_SNS_SHARE_FAIL = 1000,
		NOT_SUPPORT_PC_PLEASE_USE_MOBILE = 1001,
		TERM_FAIL = 1100,
		CONTACT_FAIL = 1101,
		STEAM_INITIALIZE_FAIL = 10000,
		FIREBASE_INITIALIZE_FAIL = 11001,
		FIREBASE_INTEGRITY_CHECK_FAIL = 11002,
		UNITY_SERVICE_INITIALIZATION_FAIL = 11003
	}
	public interface IPublisher
	{
		static string appCheckDebugToken;

		static IPublisher Instance => DiContainer.Instance.GetInstance<IPublisher>();

		PUBLISHER_TYPE PublisherType { get; }

		NKCLocalization Localization { get; }

		NKCAuthentication Auth { get; }

		ConsentBase Consent { get; }

		InAppPurchase Iap { get; }

		ICloudMessaging Messaging { get; }

		IMMPModule MMPModule { get; }

		bool IsInitialized { get; }

		UniTask<NKC_PUBLISHER_RESULT_CODE> Initialize();

		void UpdateApp();
	}
	public interface IPushNotificationPlatform
	{
		static IPushNotificationPlatform Instance => DiContainer.Instance.GetInstance<IPushNotificationPlatform>();

		void Initialize();

		void OpenSettings();

		IEnumerator RequestPermission();

		void ScheduleNotification(PushNotification notification);

		void CancelNotification(int id);

		void OnForeground();
	}
	public enum NotificationType
	{
		WillPower,
		AccrueComplete
	}
	public sealed class PushNotification
	{
		[CompilerGenerated]
		private string <Data>k__BackingField = string.Empty;

		[CompilerGenerated]
		private int <BadgeNumber>k__BackingField = -1;

		[CompilerGenerated]
		private bool <ShowInForeground>k__BackingField;

		[CompilerGenerated]
		private DateTime? <DeliveryTime>k__BackingField;

		public int? Id { get; private set; }

		public string Title { get; set; } = string.Empty;

		public string Body { get; set; } = string.Empty;

		public bool ShowInForeground
		{
			[CompilerGenerated]
			set
			{
				<ShowInForeground>k__BackingField = value;
			}
		}

		public DateTime? DeliveryTime
		{
			[CompilerGenerated]
			set
			{
				<DeliveryTime>k__BackingField = value;
			}
		}

		public bool Scheduled => Id.HasValue;

		public PushNotification()
		{
		}

		public PushNotification(NotificationType id)
		{
			Id = (int)id;
		}

		public void OnScheduled(int id)
		{
			if (Scheduled)
			{
				Log.Error($"notification already scheduled. id:{Id}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Abstract\\PushNotification\\PushNotification.cs", 70);
			}
			else
			{
				Id = id;
			}
		}
	}
	public abstract class ConsentBase
	{
		public abstract bool AgreementCheck { get; set; }

		public virtual bool IsGdprConsented()
		{
			return true;
		}

		public virtual UniTask InitializeGdprAsync()
		{
			return UniTask.FromResult(AgreementCheck);
		}
	}
	public interface ICloudMessaging
	{
		string GetToken();

		void OnAgreementAccepted();

		UniTask<bool> Subscribe(string topic);

		UniTask<bool> Desubscribe(string topic);
	}
	public interface IMMPModule
	{
		void SendEvent(string eventId);

		void SendRevenueEvent(string eventId, int productId, string localPrice, string priceCurrency);
	}
	public sealed class MMPDummy : IMMPModule
	{
		public void SendEvent(string eventId)
		{
		}

		public void SendRevenueEvent(string eventId, int productId, string localPrice, string priceCurrency)
		{
		}
	}
	public abstract class InAppPurchase
	{
		public sealed class IapData
		{
			[CompilerGenerated]
			private readonly string <Key>k__BackingField;

			[CompilerGenerated]
			private readonly string <AppStoreName>k__BackingField;

			[CompilerGenerated]
			private readonly string <PlayStoreName>k__BackingField;

			public IapData(string key, int productId, bool isDevProduct)
			{
				<Key>k__BackingField = key;
				if (isDevProduct)
				{
					<AppStoreName>k__BackingField = $"stardev_{productId}";
					<PlayStoreName>k__BackingField = $"stardev_{productId}";
				}
				else
				{
					<AppStoreName>k__BackingField = $"star_{productId}";
					<PlayStoreName>k__BackingField = $"star_{productId}";
				}
			}
		}

		public Action<bool>? SteamOverlayCallback;

		public Action<PaymentCallback>? SteamPurchaseCallback;

		public virtual UniTask<PublisherCallback> RequestBillingProductList(List<IapData> products)
		{
			return UniTask.FromResult(new PublisherCallback(NKC_PUBLISHER_RESULT_CODE.OK));
		}

		public virtual UniTask<List<PaymentCallback>> GetIncompletePurchases(bool force)
		{
			return UniTask.FromResult(new List<PaymentCallback>());
		}

		public virtual bool CheckPendingPurchase(int productTempletId, out string paymentId)
		{
			paymentId = string.Empty;
			return false;
		}

		public virtual bool TryGetPendingPurchase([NotNullWhen(true)] out List<PaymentCallback>? paymentCallbacks)
		{
			paymentCallbacks = null;
			return false;
		}

		public virtual UniTask<PaymentCallback> Purchase(string productID)
		{
			return UniTask.FromResult(PaymentCallback.CreateErrorCode(NKC_PUBLISHER_RESULT_CODE.INAPP_FAIL));
		}

		public abstract string GetLocalPrice(string marketID, float originPriceKrw, float originPriceUsd, float originalJpy);

		public abstract string GetPriceCurrency(string marketID);
	}
	public enum LOGIN_IDP_TYPE
	{
		None,
		Google,
		AppleId,
		Steam,
		Guest
	}
	public abstract class NKCAuthentication
	{
		public abstract void Init();

		public abstract UniTask<PublisherCallback> GetAccessToken(bool forceRefresh);

		public abstract bool CanAutoLogin();

		public abstract bool LoginToPublisherCompleted();

		public abstract bool IsGuest();

		public virtual UniTask<PublisherCallback> AddMapping(LOGIN_IDP_TYPE provider)
		{
			return UniTask.FromResult(PublisherCallback.OK);
		}

		public virtual UniTask<PublisherCallback> RemoveMapping(LOGIN_IDP_TYPE idp)
		{
			return UniTask.FromResult(PublisherCallback.OK);
		}

		public virtual List<LOGIN_IDP_TYPE> GetAuthMappingList()
		{
			return new List<LOGIN_IDP_TYPE>();
		}

		public virtual LOGIN_IDP_TYPE GetRecentLogginedIdpType()
		{
			return LOGIN_IDP_TYPE.None;
		}

		public abstract UniTask<PublisherCallback> LoginForLastLoggedInProvider();

		public virtual UniTask<PublisherCallback> LoginByIDP(LOGIN_IDP_TYPE idp)
		{
			return UniTask.FromResult(PublisherCallback.OK);
		}

		public abstract void Logout();

		public bool TryGetLastLogginedUserUid(out string userUid)
		{
			if (!CanAutoLogin())
			{
				userUid = string.Empty;
				return false;
			}
			userUid = PlayerPrefs.GetString("NKMUserUid", string.Empty);
			return !string.IsNullOrEmpty(userUid);
		}

		public void OnBsideLoginCompleted(string userUid, bool successful)
		{
			PlayerPrefs.SetString("NKMUserUid", userUid);
			BsideLoginCompleted(successful);
		}

		protected abstract void BsideLoginCompleted(bool successful);
	}
	public abstract class NKCLocalization
	{
		public abstract void Init();

		public virtual string GetWebApiLanguage()
		{
			return string.Empty;
		}

		public virtual string GetIPCountry()
		{
			return string.Empty;
		}
	}
	public sealed class Payment
	{
		public string? StoreSpecificId { get; }

		public string? CurrencyCode { get; }

		public decimal Price { get; }

		public string? PaymentId { get; }

		public ulong OrderId { get; }

		public Payment(ulong orderId)
		{
			OrderId = orderId;
		}
	}
	public sealed class PaymentCallback
	{
		private readonly Action? onComfired;

		public NKC_PUBLISHER_RESULT_CODE ResultCode { get; }

		public Payment? PaymentData { get; }

		private PaymentCallback(Action? onComfired, NKC_PUBLISHER_RESULT_CODE resultCode, Payment? paymentData)
		{
			this.onComfired = onComfired;
			ResultCode = resultCode;
			PaymentData = paymentData;
		}

		public static PaymentCallback CreateSteamPayment(Payment paymentData)
		{
			return new PaymentCallback(null, NKC_PUBLISHER_RESULT_CODE.OK, paymentData);
		}

		public static PaymentCallback CreateErrorCode(NKC_PUBLISHER_RESULT_CODE resultCode)
		{
			return new PaymentCallback(null, resultCode, null);
		}

		public void ConfirmOrder()
		{
			onComfired?.Invoke();
		}
	}
	public readonly struct PublisherCallback
	{
		public static PublisherCallback OK = new PublisherCallback(NKC_PUBLISHER_RESULT_CODE.OK);

		[CompilerGenerated]
		private readonly string <AdditionalError>k__BackingField;

		public NKC_PUBLISHER_RESULT_CODE ResultCode { get; }

		public string Token { get; }

		public ulong SteamuserId { get; }

		public PublisherCallback(NKC_PUBLISHER_RESULT_CODE errorCode)
		{
			ResultCode = errorCode;
			<AdditionalError>k__BackingField = string.Empty;
			Token = string.Empty;
			SteamuserId = 0uL;
		}

		public PublisherCallback(NKC_PUBLISHER_RESULT_CODE errorCode, string additionalError)
		{
			ResultCode = errorCode;
			<AdditionalError>k__BackingField = additionalError;
			Token = string.Empty;
			SteamuserId = 0uL;
		}

		public PublisherCallback(string token, ulong steamuserId)
		{
			ResultCode = NKC_PUBLISHER_RESULT_CODE.OK;
			<AdditionalError>k__BackingField = string.Empty;
			Token = token;
			SteamuserId = steamuserId;
		}
	}
	public static class AnimationUtil
	{
		public static AnimationCurve CopyAnimationCurve(AnimationCurve old)
		{
			return new AnimationCurve(old.keys)
			{
				preWrapMode = old.preWrapMode,
				postWrapMode = old.postWrapMode
			};
		}

		public static Gradient CopyGradient(Gradient old)
		{
			Gradient gradient = new Gradient();
			gradient.mode = old.mode;
			gradient.colorSpace = old.colorSpace;
			gradient.SetKeys(old.colorKeys, old.alphaKeys);
			return gradient;
		}
	}
	public static class BsEnumUtil<T> where T : Enum
	{
		private static readonly T[] Values = (T[])Enum.GetValues(typeof(T));

		private static string[] strings = null;

		public static int Count => Values.Length;

		public static T[] GetValues()
		{
			return Values;
		}

		public static T GetLast()
		{
			return Values[Values.Length - 1];
		}

		public static int FindIndex(T value)
		{
			return Array.IndexOf(Values, value);
		}

		public static string[] GetNames()
		{
			if (strings == null)
			{
				strings = Enum.GetNames(typeof(T));
			}
			return strings;
		}
	}
	public static class CollectionExtensions
	{
		public static int FindIndex<T>(this IReadOnlyList<T> self, Predicate<T> match)
		{
			for (int i = 0; i < self.Count; i++)
			{
				if (match(self[i]))
				{
					return i;
				}
			}
			return -1;
		}

		public static bool Contains<T>(this IReadOnlyList<T> self, Predicate<T> match)
		{
			return self.FindIndex(match) != -1;
		}

		public static int AppendValue<TV>(this Dictionary<TV, int> self, TV key, int value)
		{
			int value2;
			return self[key] = (self.TryGetValue(key, out value2) ? (value2 + value) : value);
		}

		public static long AppendValue<TV>(this Dictionary<TV, long> self, TV key, long value)
		{
			long value2;
			return self[key] = (self.TryGetValue(key, out value2) ? (value2 + value) : value);
		}
	}
	public static class CsharpExtensions
	{
		public static void ClearNotNull(this Array array)
		{
			if (array != null)
			{
				Array.Clear(array, 0, array.Length);
			}
		}

		public static string RemoveTag(string input)
		{
			return Regex.Replace(input, "<(.|\\n)*?>", string.Empty);
		}

		public static string RemoveNonRenderCharacters(string input)
		{
			return Regex.Replace(input, "\\p{C}+", string.Empty);
		}

		public static string RemoveSpaces(string input)
		{
			return Regex.Replace(input, "\\s+", string.Empty);
		}
	}
	public static class DateTimeExtensions
	{
		public static DateTime RoundUp(this DateTime dt, TimeSpan d)
		{
			long num = dt.Ticks % d.Ticks;
			long num2 = ((num != 0L) ? (d.Ticks - num) : 0);
			return new DateTime(dt.Ticks + num2, dt.Kind);
		}

		public static string ToStringWithKoreaUTC(this DateTime dt)
		{
			return $"{dt:yyyy-MM-dd HH:mm:ss} (UTC+9)";
		}
	}
	public enum CapsuleDirection
	{
		X,
		Y,
		Z
	}
	public static class MathExtensions
	{
		public static readonly Rect NormalRect = new Rect(Vector2.zero, Vector2.one);

		public static Vector2 ToVector2TruncateZ(this Vector3 v)
		{
			return new Vector2(v.x, v.y);
		}

		public static float PointCrossProduct(Vector2 a, Vector2 b, Vector2 c)
		{
			return (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
		}

		public static bool IsPoint2DInsideTriangle2D(Vector2 triangle0, Vector2 triangle1, Vector2 triangle2, Vector2 point)
		{
			float num = PointCrossProduct(triangle0, triangle1, point);
			float num2 = PointCrossProduct(triangle1, triangle2, point);
			float num3 = PointCrossProduct(triangle2, triangle0, point);
			if (!(num >= 0f) || !(num2 >= 0f) || !(num3 >= 0f))
			{
				if (num <= 0f && num2 <= 0f)
				{
					return num3 <= 0f;
				}
				return false;
			}
			return true;
		}

		public static Vector2 GetLeftTop(this Rect rect)
		{
			return new Vector2(rect.xMin, rect.yMax);
		}

		public static Vector2 GetRightTop(this Rect rect)
		{
			return rect.max;
		}

		public static Vector2 GetLeftBottom(this Rect rect)
		{
			return rect.min;
		}

		public static Vector2 GetRightBottom(this Rect rect)
		{
			return new Vector2(rect.xMax, rect.yMin);
		}
	}
	public static class MonoBehaviourExt
	{
		public static void Open(this MonoBehaviour self)
		{
			self.gameObject.SetActive(value: true);
		}

		public static void Close(this MonoBehaviour self)
		{
			self.gameObject.SetActive(value: false);
		}

		public static void SetActive(this MonoBehaviour self, bool active)
		{
			self.gameObject.SetActive(active);
		}

		public static bool IsAlive(this UnityEngine.Object self)
		{
			if (self != null)
			{
				return self;
			}
			return false;
		}

		public static bool IsDestroyed(this UnityEngine.Object self)
		{
			return !self.IsAlive();
		}

		public static void ResetToDefault(this Transform self)
		{
			if (self != null)
			{
				self.localPosition = Vector3.zero;
				self.localScale = Vector3.one;
				self.localRotation = Quaternion.identity;
			}
		}

		public static string GetHierarchyName(Transform transform)
		{
			return GetHierarchyName(transform, "/");
		}

		public static string GetHierarchyName(Transform transform, string separator)
		{
			if (transform == null)
			{
				return string.Empty;
			}
			List<Transform> list = new List<Transform> { transform };
			Transform parent = transform.parent;
			while (parent != null)
			{
				list.Insert(0, parent);
				parent = parent.parent;
			}
			IEnumerable<string> values = list.Select((Transform tr) => tr.name);
			return string.Join(separator, values);
		}

		public static void SetLayerRecursively(GameObject go, int layer)
		{
			if (!(go == null))
			{
				go.layer = layer;
				Transform transform = go.transform;
				for (int i = 0; i < transform.childCount; i++)
				{
					SetLayerRecursively(transform.GetChild(i).gameObject, layer);
				}
			}
		}

		public static void RemoveCloneName(UnityEngine.Object go)
		{
			if (!(go == null) && go.name.EndsWith("(Clone)"))
			{
				go.name = go.name.Substring(0, go.name.Length - 7);
			}
		}
	}
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public class SBColorUsageAttribute : PropertyAttribute
	{
		public string newDisplayName = string.Empty;

		public bool showAlpha;

		public bool hdr;

		public SBColorUsageAttribute(bool showAlpha = true, bool hdr = false)
		{
			newDisplayName = string.Empty;
			this.showAlpha = showAlpha;
			this.hdr = hdr;
		}
	}
	public static class TextureUtil
	{
		private static HashSet<RenderTexture> renderTextures = new HashSet<RenderTexture>();

		public static RenderTexture CreateRenderTexture(string name, RenderTextureDescriptor desc)
		{
			RenderTexture renderTexture = new RenderTexture(desc);
			renderTexture.name = name;
			renderTextures.Add(renderTexture);
			return renderTexture;
		}

		public static void DestroyRenderTexture(RenderTexture renderTexture)
		{
			if (renderTexture != null)
			{
				renderTextures.Remove(renderTexture);
				renderTexture.Release();
				UnityEngine.Object.Destroy(renderTexture);
			}
		}
	}
	public enum L10nCode
	{
		KOR,
		ENG,
		JPN,
		CHN,
		TWN,
		FRA,
		DEU,
		ESP,
		PRT,
		THA,
		IND,
		VIE
	}
	public enum L10nVoice
	{
		KOR,
		JPN
	}
	public static class L10nEnumExtensions
	{
		public static string GetLanguagePostfix(this L10nCode self)
		{
			return $"_{self}";
		}

		public static string GetLanguagePostfix(this L10nVoice self)
		{
			return $"_{self}";
		}

		public static L10nVoice? ToVoiceLocale(this L10nCode textLocale)
		{
			return textLocale switch
			{
				L10nCode.KOR => L10nVoice.KOR, 
				L10nCode.JPN => L10nVoice.JPN, 
				_ => null, 
			};
		}

		public static string ToSprite(this L10nCode textLocale)
		{
			return $"UI_LANGUAGE_TEXT_{textLocale}.png";
		}
	}
	public class NKCPronouns
	{
		public class Pronoun
		{
			private class PronounPair
			{
				public string Pronoun1 { get; private set; }

				public string Pronoun2 { get; private set; }

				public PronounPair(string pronoun1, string pronoun2)
				{
					Pronoun1 = pronoun1;
					Pronoun2 = pronoun2;
				}
			}

			private Regex pronounRegex = new Regex("그\\/그녀|He\\/She|he\\/she|彼\\/彼女");

			private Dictionary<string, PronounPair> pronounPatternPaird = new Dictionary<string, PronounPair>
			{
				{
					"그/그녀",
					new PronounPair("그", "그녀")
				},
				{
					"He/She",
					new PronounPair("He", "She")
				},
				{
					"he/she",
					new PronounPair("he", "she")
				},
				{
					"彼/彼女",
					new PronounPair("彼", "彼女")
				}
			};

			public string Replace(string src, bool male)
			{
				using Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				MatchCollection matchCollection = pronounRegex.Matches(src);
				int num = 0;
				foreach (Match item in matchCollection)
				{
					PronounPair pronounPair = pronounPatternPaird[item.Value];
					utf16ValueStringBuilder.Append(src, num, item.Index - num);
					if (male)
					{
						utf16ValueStringBuilder.Append(pronounPair.Pronoun1);
					}
					else
					{
						utf16ValueStringBuilder.Append(pronounPair.Pronoun2);
					}
					num = item.Index + item.Length;
				}
				utf16ValueStringBuilder.Append(src, num, src.Length - num);
				return utf16ValueStringBuilder.ToString();
			}
		}

		private static Pronoun pronoun = new Pronoun();

		public static string ReplacePronoun(string src, bool male)
		{
			return pronoun.Replace(src, male);
		}
	}
	public static class PlayerLoopUtil
	{
		public struct PlayerLoopAddParam
		{
			public Type type;

			public PlayerLoopSystem.UpdateFunction updateDelegate;

			public string categoryName;

			public string systemName;
		}

		public static void AddPlayerLoops(params PlayerLoopAddParam[] paramList)
		{
			if (paramList != null && paramList.Length != 0)
			{
				PlayerLoopSystem playerLoop = PlayerLoop.GetCurrentPlayerLoop();
				bool flag = false;
				for (int i = 0; i < paramList.Length; i++)
				{
					PlayerLoopAddParam playerLoopAddParam = paramList[i];
					bool flag2 = AddPlayerLoop(new PlayerLoopSystem
					{
						type = playerLoopAddParam.type,
						updateDelegate = playerLoopAddParam.updateDelegate
					}, ref playerLoop, playerLoopAddParam.categoryName, playerLoopAddParam.systemName);
					flag = flag || flag2;
				}
				if (flag)
				{
					PlayerLoop.SetPlayerLoop(playerLoop);
				}
			}
		}

		private static bool AddPlayerLoop(PlayerLoopSystem method, ref PlayerLoopSystem playerLoop, string categoryName, string systemName, bool last = false)
		{
			int num = Array.FindIndex(playerLoop.subSystemList, (PlayerLoopSystem s) => s.type.Name == categoryName);
			PlayerLoopSystem playerLoopSystem = playerLoop.subSystemList[num];
			PlayerLoopSystem[] subSystemList = playerLoopSystem.subSystemList;
			if (Array.Exists(subSystemList, (PlayerLoopSystem system) => system.type == method.type && system.updateDelegate == method.updateDelegate))
			{
				return false;
			}
			PlayerLoopSystem[] array = new PlayerLoopSystem[subSystemList.Length + 1];
			int num2 = subSystemList.Length;
			if (!last)
			{
				num2 = 1 + Array.FindIndex(subSystemList, (PlayerLoopSystem h) => h.type.Name.Contains(systemName));
			}
			if (num2 > 0)
			{
				Array.Copy(subSystemList, 0, array, 0, num2);
			}
			array[num2] = method;
			int num3 = subSystemList.Length - num2;
			if (num3 > 0)
			{
				Array.Copy(subSystemList, num2, array, num2 + 1, num3);
			}
			playerLoopSystem.subSystemList = array;
			playerLoop.subSystemList[num] = playerLoopSystem;
			return true;
		}
	}
	public static class DefineCheck
	{
		public static bool UNITY_STANDALONE()
		{
			return true;
		}

		public static bool UNITY_EDITOR()
		{
			return false;
		}

		public static bool UNITY_ANDROID()
		{
			return false;
		}

		public static bool UNITY_IOS()
		{
			return false;
		}

		public static bool SERVICE()
		{
			return true;
		}

		public static bool IS_PREFAB_MODE(GameObject gameObject)
		{
			return false;
		}

		public static bool STEAM_DISABLED()
		{
			return false;
		}
	}
	public static class EnvironmentCheck
	{
		public static bool SteamDisabled()
		{
			if (!IEditor.Instance.UseSteamApi())
			{
				return true;
			}
			if (DefineCheck.UNITY_STANDALONE() && bool.TryParse(Environment.GetEnvironmentVariable("DISABLE_STEAM"), out var result) && result)
			{
				return true;
			}
			if (DefineCheck.STEAM_DISABLED())
			{
				return true;
			}
			return false;
		}
	}
	public interface ISlackInitializer
	{
		void Initialize();
	}
}
namespace Bs.Core.Thread
{
	public sealed class MainThreadDispatcher : MonoBehaviour, IMainThreadDispatcher
	{
		private readonly ConcurrentQueue<Action> jobQueue = new ConcurrentQueue<Action>();

		public static MainThreadDispatcher Instance { get; private set; }

		public static void CreateInstance()
		{
			GameObject gameObject = new GameObject("(Singleton) MainThreadDispatcher", typeof(MainThreadDispatcher));
			if (!gameObject.TryGetComponent<MainThreadDispatcher>(out var _))
			{
				Log.Error("[MainThreadDispatcher] get component failed. name:MainThreadDispatcher", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Thread\\MainThreadDispatcher.cs", 26);
				UnityEngine.Object.Destroy(gameObject);
			}
			else
			{
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				Instance = gameObject.GetComponentInChildren<MainThreadDispatcher>();
			}
		}

		public void Post(IEnumerator action)
		{
			jobQueue.Enqueue(delegate
			{
				StartCoroutine(action);
			});
		}

		public void Post(Action action)
		{
			jobQueue.Enqueue(action);
		}

		public void Post(Func<UniTask> func)
		{
			jobQueue.Enqueue(UniTask.Action(async delegate
			{
				await func();
			}));
		}

		public void Post(Func<Task> func)
		{
			jobQueue.Enqueue(UniTask.Action(async delegate
			{
				await func();
			}));
		}

		public void Reserve(TimeSpan span, Action action)
		{
			Action action2 = UniTask.Action(async delegate
			{
				await UniTask.Delay(span, ignoreTimeScale: true);
				action();
			});
			Post(action2);
		}

		public void Reserve(TimeSpan span, Action action, CancellationToken token)
		{
			Action action2 = UniTask.Action(async delegate
			{
				await UniTask.Delay(span, ignoreTimeScale: true, PlayerLoopTiming.Update, token);
				if (!token.IsCancellationRequested)
				{
					action();
				}
			});
			Post(action2);
		}

		public Task PostAsync(Action action)
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			Post((Action)WrappedAction);
			return tcs.Task;
			void WrappedAction()
			{
				try
				{
					action();
					tcs.TrySetResult(result: true);
				}
				catch (Exception exception)
				{
					tcs.TrySetException(exception);
				}
			}
		}

		private void Update()
		{
			Action result;
			while (jobQueue.TryDequeue(out result))
			{
				result();
			}
		}
	}
	public sealed class MainThreadRepeater
	{
		private readonly DateTime startAt = ServiceTime.Recent;

		private readonly TimeSpan interval;

		private readonly Action action;

		private readonly string file;

		private readonly int line;

		private volatile bool active = true;

		public int RepeatCount { get; private set; }

		public MainThreadRepeater(TimeSpan span, Action action, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			if (span.TotalMilliseconds < 32.0)
			{
				throw new Exception($"[WeakRepeaterOnActor] too short interval. span:{span}");
			}
			interval = span;
			this.action = action;
			this.file = file;
			this.line = line;
			SetTimer(in interval);
		}

		private void SetTimer(in TimeSpan span)
		{
			if (active)
			{
				MainThreadDispatcher.Instance.Reserve(span, OnTimer);
			}
		}

		private void OnTimer()
		{
			if (active)
			{
				int repeatCount = RepeatCount + 1;
				RepeatCount = repeatCount;
				action();
				SetTimer(in interval);
			}
		}
	}
}
namespace Bs.Core.Slack
{
	public struct SlackEndpoint
	{
		public string Token;

		public string Channel;
	}
	public sealed class SlackMessageBuilder : IDisposable
	{
		[Serializable]
		private class SlackUploadUrlResponse
		{
			public bool ok;

			public string upload_url;

			public string file_id;
		}

		[Serializable]
		private class SlackFileInfo
		{
			public string id;

			public string title;
		}

		[Serializable]
		private class SlackCompleteUploadRequest
		{
			public SlackFileInfo[] files;

			public string channel_id;

			public string initial_comment;
		}

		[Serializable]
		private class SlackCompleteUploadResponse
		{
			public bool ok;

			public string error;
		}

		public static string UserName;

		public static SlackEndpoint[] Endpoints;

		private bool disposed;

		public string IconEmoji { get; } = ":desktop_computer:";

		public string Text { get; }

		public SnippetData Snippet { get; set; }

		public List<Attachment> Attachments { get; } = new List<Attachment>();

		public List<IBlock> Blocks { get; } = new List<IBlock>();

		public string FilePath { get; set; }

		private static bool HasAnyEndpont
		{
			get
			{
				if (Endpoints != null)
				{
					return Endpoints.Length != 0;
				}
				return false;
			}
		}

		public void PresetSnippet(string title, string text)
		{
			Snippet = new SnippetData
			{
				Title = title,
				Content = text
			};
		}

		public void PresetFile(string filePath)
		{
			FilePath = filePath;
		}

		public void Dispose()
		{
			SendAsync().Forget();
		}

		public UniTask SendAsync()
		{
			if (disposed)
			{
				return UniTask.CompletedTask;
			}
			disposed = true;
			if (!HasAnyEndpont)
			{
				Log.Warn("[Slack] No Endpoints available to send message.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 74);
				return UniTask.CompletedTask;
			}
			SlackEndpoint[] endpoints = Endpoints;
			for (int i = 0; i < endpoints.Length; i++)
			{
				SlackEndpoint endpoint = endpoints[i];
				try
				{
					if (Snippet != null)
					{
						return SendSnippet(endpoint);
					}
					if (UserName != null && FilePath != null)
					{
						return SendFileWithMessage(endpoint);
					}
					if (UserName != null)
					{
						return SendMessage(endpoint);
					}
					if (FilePath != null)
					{
						return SendFile(endpoint);
					}
				}
				catch (Exception root)
				{
					Log.Warn("[Slack] channel:" + endpoint.Channel + " exception:" + NKCExceptionUtil.FlattenInnerExceptions(root), "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 102);
				}
			}
			return UniTask.CompletedTask;
		}

		private static bool DecideFileMime(string filePath, out string mime)
		{
			string text = Path.GetExtension(filePath).Remove(0, 1);
			if (!(text == "zip"))
			{
				if (text == "png")
				{
					mime = "image/png";
					return true;
				}
				mime = string.Empty;
				return false;
			}
			mime = "application/zip";
			return true;
		}

		private async UniTask SendSnippet(SlackEndpoint endpoint)
		{
			string arg = UnityWebRequest.EscapeURL(Snippet.Title);
			int byteCount = Encoding.UTF8.GetByteCount(Snippet.Content);
			string s = $"filename={arg}&length={byteCount}";
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			using UnityWebRequest getUrlRequest = new UnityWebRequest("https://slack.com/api/files.getUploadURLExternal", "POST");
			getUrlRequest.uploadHandler = new UploadHandlerRaw(bytes);
			getUrlRequest.downloadHandler = new DownloadHandlerBuffer();
			getUrlRequest.SetRequestHeader("Authorization", "Bearer " + endpoint.Token);
			getUrlRequest.SetRequestHeader("Content-Type", "application/x-www-form-urlencoded");
			await getUrlRequest.SendWebRequest();
			if (getUrlRequest.result != UnityWebRequest.Result.Success)
			{
				Log.Error("[Slack] Failed to get upload URL: " + getUrlRequest.error, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 147);
				return;
			}
			SlackUploadUrlResponse urlResponse = JsonUtility.FromJson<SlackUploadUrlResponse>(getUrlRequest.downloadHandler.text);
			if (!urlResponse.ok)
			{
				Log.Error("[Slack] Get upload URL failed: " + getUrlRequest.downloadHandler.text, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 155);
				return;
			}
			using UnityWebRequest uploadRequest = new UnityWebRequest(urlResponse.upload_url, "POST");
			byte[] bytes2 = Encoding.UTF8.GetBytes(Snippet.Content);
			uploadRequest.uploadHandler = new UploadHandlerRaw(bytes2);
			uploadRequest.downloadHandler = new DownloadHandlerBuffer();
			await uploadRequest.SendWebRequest();
			if (uploadRequest.result != UnityWebRequest.Result.Success)
			{
				Log.Error("[Slack] Failed to upload content: " + uploadRequest.error, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 169);
				return;
			}
			SlackCompleteUploadRequest slackCompleteUploadRequest = new SlackCompleteUploadRequest();
			slackCompleteUploadRequest.files = new SlackFileInfo[1]
			{
				new SlackFileInfo
				{
					id = urlResponse.file_id,
					title = Snippet.Title
				}
			};
			slackCompleteUploadRequest.channel_id = endpoint.Channel;
			SlackCompleteUploadRequest slackCompleteUploadRequest2 = slackCompleteUploadRequest;
			if (!string.IsNullOrEmpty(Text))
			{
				slackCompleteUploadRequest2.initial_comment = Text;
			}
			string s2 = JsonUtility.ToJson(slackCompleteUploadRequest2);
			byte[] bytes3 = Encoding.UTF8.GetBytes(s2);
			using UnityWebRequest completeRequest = new UnityWebRequest("https://slack.com/api/files.completeUploadExternal", "POST");
			completeRequest.uploadHandler = new UploadHandlerRaw(bytes3);
			completeRequest.downloadHandler = new DownloadHandlerBuffer();
			completeRequest.SetRequestHeader("Authorization", "Bearer " + endpoint.Token);
			completeRequest.SetRequestHeader("Content-Type", "application/json; charset=utf-8");
			await completeRequest.SendWebRequest();
			if (completeRequest.result != UnityWebRequest.Result.Success)
			{
				Log.Error("[Slack] Failed to complete upload: " + completeRequest.error, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 205);
				return;
			}
			SlackCompleteUploadResponse slackCompleteUploadResponse = JsonUtility.FromJson<SlackCompleteUploadResponse>(completeRequest.downloadHandler.text);
			if (!slackCompleteUploadResponse.ok)
			{
				Log.Error("[Slack] Complete upload failed: " + completeRequest.downloadHandler.text, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 213);
				if (!string.IsNullOrEmpty(slackCompleteUploadResponse.error) && slackCompleteUploadResponse.error == "invalid_arguments")
				{
					Log.Warn("[Slack] Channel ID format error. Expected format: C/G/D/Z + alphanumeric (e.g., C1234567890). Received: " + endpoint.Channel, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 218);
				}
			}
			else
			{
				Log.Info("[Slack] Successfully sent snippet: " + Snippet.Title);
			}
		}

		private async UniTask SendMessage(SlackEndpoint endpoint)
		{
			WWWForm wWWForm = new WWWForm();
			wWWForm.AddField("token", endpoint.Token);
			wWWForm.AddField("channel", endpoint.Channel);
			wWWForm.AddField("username", UserName);
			wWWForm.AddField("icon_emoji", IconEmoji);
			if (!string.IsNullOrEmpty(Text))
			{
				wWWForm.AddField("text", Text);
			}
			if (Blocks.Any())
			{
				string value = JsonUtil.ToLowerCaseKeyJson(Blocks);
				wWWForm.AddField("blocks", value);
			}
			if (Attachments.Any())
			{
				string value2 = JsonUtil.ToLowerCaseKeyJson(Attachments);
				wWWForm.AddField("attachments", value2);
			}
			using UnityWebRequest request = UnityWebRequest.Post("https://slack.com/api/chat.postMessage", wWWForm);
			await request.SendWebRequest();
			if (request.result != UnityWebRequest.Result.Success)
			{
				Log.Error(request.error, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 256);
			}
			await UniTask.Delay(TimeSpan.FromSeconds(2.0));
			Log.Info("sending slack attachment.");
		}

		private async UniTask SendFile(SlackEndpoint endpoint)
		{
			if (!File.Exists(FilePath))
			{
				Log.Error("[Slack] filePath not exist.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 278);
				return;
			}
			if (!DecideFileMime(FilePath, out var _))
			{
				Log.Error("[Slack] unsupported file extension. filePath:" + FilePath, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 284);
				return;
			}
			byte[] fileBytes = File.ReadAllBytes(FilePath);
			string fileName = Path.GetFileName(FilePath);
			string deviceName = SystemInfo.deviceName;
			await UploadFileToSlack(endpoint, fileName, fileBytes, deviceName);
		}

		private async UniTask SendFileWithMessage(SlackEndpoint endpoint)
		{
			if (!File.Exists(FilePath))
			{
				Log.Error("[Slack] filePath not exist.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 299);
				return;
			}
			if (!DecideFileMime(FilePath, out var _))
			{
				Log.Error("[Slack] unsupported file extension. filePath:" + FilePath, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 305);
				return;
			}
			byte[] fileBytes = File.ReadAllBytes(FilePath);
			string fileName = Path.GetFileName(FilePath);
			string initialComment = null;
			if (Attachments.Any() && !string.IsNullOrEmpty(Attachments[0].Text))
			{
				initialComment = Attachments[0].Text;
			}
			await UploadFileToSlack(endpoint, fileName, fileBytes, initialComment);
		}

		private async UniTask UploadFileToSlack(SlackEndpoint endpoint, string fileName, byte[] fileBytes, string initialComment)
		{
			string arg = UnityWebRequest.EscapeURL(fileName);
			string s = $"filename={arg}&length={fileBytes.Length}";
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			using UnityWebRequest getUrlRequest = new UnityWebRequest("https://slack.com/api/files.getUploadURLExternal", "POST");
			getUrlRequest.uploadHandler = new UploadHandlerRaw(bytes);
			getUrlRequest.downloadHandler = new DownloadHandlerBuffer();
			getUrlRequest.SetRequestHeader("Authorization", "Bearer " + endpoint.Token);
			getUrlRequest.SetRequestHeader("Content-Type", "application/x-www-form-urlencoded");
			await getUrlRequest.SendWebRequest();
			if (getUrlRequest.result != UnityWebRequest.Result.Success)
			{
				Log.Error("[Slack] Failed to get upload URL: " + getUrlRequest.error, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 341);
				return;
			}
			SlackUploadUrlResponse urlResponse = JsonUtility.FromJson<SlackUploadUrlResponse>(getUrlRequest.downloadHandler.text);
			if (!urlResponse.ok)
			{
				Log.Error("[Slack] Get upload URL failed: " + getUrlRequest.downloadHandler.text, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 349);
				return;
			}
			using UnityWebRequest uploadRequest = new UnityWebRequest(urlResponse.upload_url, "POST");
			uploadRequest.uploadHandler = new UploadHandlerRaw(fileBytes);
			uploadRequest.downloadHandler = new DownloadHandlerBuffer();
			await uploadRequest.SendWebRequest();
			if (uploadRequest.result != UnityWebRequest.Result.Success)
			{
				Log.Error("[Slack] Failed to upload file: " + uploadRequest.error, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 362);
				return;
			}
			SlackCompleteUploadRequest slackCompleteUploadRequest = new SlackCompleteUploadRequest();
			slackCompleteUploadRequest.files = new SlackFileInfo[1]
			{
				new SlackFileInfo
				{
					id = urlResponse.file_id,
					title = fileName
				}
			};
			slackCompleteUploadRequest.channel_id = endpoint.Channel;
			SlackCompleteUploadRequest slackCompleteUploadRequest2 = slackCompleteUploadRequest;
			if (!string.IsNullOrEmpty(initialComment))
			{
				slackCompleteUploadRequest2.initial_comment = initialComment;
			}
			string s2 = JsonUtility.ToJson(slackCompleteUploadRequest2);
			byte[] bytes2 = Encoding.UTF8.GetBytes(s2);
			using UnityWebRequest completeRequest = new UnityWebRequest("https://slack.com/api/files.completeUploadExternal", "POST");
			completeRequest.uploadHandler = new UploadHandlerRaw(bytes2);
			completeRequest.downloadHandler = new DownloadHandlerBuffer();
			completeRequest.SetRequestHeader("Authorization", "Bearer " + endpoint.Token);
			completeRequest.SetRequestHeader("Content-Type", "application/json; charset=utf-8");
			await completeRequest.SendWebRequest();
			if (completeRequest.result != UnityWebRequest.Result.Success)
			{
				Log.Error("[Slack] Failed to complete upload: " + completeRequest.error, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 398);
				return;
			}
			SlackCompleteUploadResponse slackCompleteUploadResponse = JsonUtility.FromJson<SlackCompleteUploadResponse>(completeRequest.downloadHandler.text);
			if (!slackCompleteUploadResponse.ok)
			{
				Log.Error("[Slack] Complete upload failed: " + completeRequest.downloadHandler.text, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 406);
				if (!string.IsNullOrEmpty(slackCompleteUploadResponse.error) && slackCompleteUploadResponse.error == "invalid_arguments")
				{
					Log.Warn("[Slack] Channel ID format error. Expected format: C/G/D/Z + alphanumeric (e.g., C1234567890). Received: " + endpoint.Channel, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Core\\Slack\\SlackMessageBuilder.cs", 411);
				}
			}
			else
			{
				Log.Info("[Slack] Successfully uploaded file: " + fileName);
			}
		}
	}
}
namespace Bs.Core.Slack.Elements
{
	public sealed class Attachment
	{
		public string Text { get; }
	}
	public sealed class SnippetData
	{
		public string Title { get; set; } = string.Empty;

		public string Content { get; set; } = string.Empty;
	}
}
namespace Bs.Core.Slack.Abstracts
{
	public interface IBlock
	{
	}
}
namespace Bs.Core.Service
{
	public static class NKCExceptionUtil
	{
		public static string FlattenInnerExceptions(Exception root)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (StringWriter writer = new StringWriter(stringBuilder))
			{
				DumpExceptions(root, writer, 0);
			}
			return stringBuilder.ToString();
		}

		public static StackFrameData PickPrimeStack(Exception exception)
		{
			if (exception is AggregateException ex)
			{
				return PickPrimeStack(ex.InnerExceptions.First());
			}
			if (exception.InnerException != null)
			{
				return PickPrimeStack(exception.InnerException);
			}
			return ParseStackFrame(exception.StackTrace);
		}

		private static void DumpExceptions(Exception exception, StringWriter writer, int depth)
		{
			if (exception == null)
			{
				return;
			}
			writer.WriteLine($"**** depth:{depth} {exception.GetType().Name} message:{exception.Message}");
			writer.WriteLine(exception.StackTrace);
			if (exception is AggregateException ex)
			{
				{
					foreach (Exception innerException in ex.InnerExceptions)
					{
						DumpExceptions(innerException, writer, depth + 1);
					}
					return;
				}
			}
			DumpExceptions(exception.InnerException, writer, depth + 1);
		}

		private static StackFrameData ParseStackFrame(string frame)
		{
			if (string.IsNullOrEmpty(frame))
			{
				return StackFrameData.Invalid;
			}
			Match match = Regex.Match(frame, "in (.+):(\\d+)\\b");
			if (!match.Success)
			{
				return StackFrameData.Invalid;
			}
			return new StackFrameData(match.Groups[1].Value, int.Parse(match.Groups[2].Value));
		}
	}
	public readonly struct StackFrameData : IEquatable<StackFrameData>
	{
		public static StackFrameData Invalid => new StackFrameData(string.Empty, 0);

		public string File { get; }

		public int Line { get; }

		public StackFrameData(string file, int line)
		{
			File = file;
			Line = line;
		}

		public static bool operator ==(StackFrameData left, StackFrameData right)
		{
			return left.Equals(right);
		}

		public static bool operator !=(StackFrameData left, StackFrameData right)
		{
			return !(left == right);
		}

		public override bool Equals(object other)
		{
			if (other == null)
			{
				return false;
			}
			if (other is StackFrameData other2)
			{
				return Equals(other2);
			}
			return false;
		}

		public bool Equals(StackFrameData other)
		{
			if (File == other.File)
			{
				return Line == other.Line;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(File, Line);
		}

		public override string ToString()
		{
			return $"{File}:{Line}";
		}
	}
}
namespace Bs.Core.Abstract
{
	public interface IEventChannel
	{
		void StrongPublish<TMessage>(TMessage message);

		void Publish<TMessage>(TMessage message);
	}
	public interface IMainThreadDispatcher
	{
		void Post(Action action);

		void Post(Func<Task> func);
	}
	public interface IProfileMarker
	{
		void BeginSample(string name);

		void EndSample();
	}
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public readonly struct ScopedProfileMarker : IDisposable
	{
		private static readonly IProfileMarker Marker = DiContainer.Instance.GetInstance<IProfileMarker>();

		public ScopedProfileMarker(string name)
		{
			Marker.BeginSample(name);
		}

		public void Dispose()
		{
			Marker.EndSample();
		}
	}
	public interface IWebView
	{
		void Initialize(GameObject target, int width, int height);

		void OpenWeb(string uri);

		void OnClosed();
	}
	public interface IWindowsExtends
	{
		static IWindowsExtends Instance => DiContainer.Instance.GetInstance<IWindowsExtends>();

		void RefreshHandle();

		void FocusWindow();

		bool CheckMultiClient();

		void Release();
	}
}
