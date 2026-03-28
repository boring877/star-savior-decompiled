using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Bs.Core;
using Cs.Core;
using Cs.Core.IoC;
using Cs.Core.Util;
using Cs.Logging;
using Cs.Math;
using Cysharp.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.Exceptions;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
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
namespace Bs.Addressable
{
	public static class BundleSingleInstances
	{
		private static List<NKCBundleResource<GameObject>> bundles = new List<NKCBundleResource<GameObject>>();

		public static void UnloadBundles()
		{
			int i = 0;
			for (int count = bundles.Count; i < count; i++)
			{
				bundles[i].Dispose();
			}
			bundles.Clear();
		}

		public static async UniTask UnloadAndGcBundles()
		{
			if (bundles.Count > 0)
			{
				UnloadBundles();
				await NKCAddressable.UnloadUnusedAssetsAndGC();
			}
		}
	}
	public class NKCBundleInstance : IDisposable
	{
		public sealed class Typed<TComponent> : NKCBundleInstance where TComponent : MonoBehaviour
		{
			public TComponent Component { get; private set; }

			public Typed(string address, AsyncOperationHandle<GameObject> handle, GameObject instance, TComponent component)
				: base(address, handle, instance)
			{
				Component = component;
			}

			public static TComponent CheckType(AsyncOperationHandle<GameObject> handle, string address)
			{
				if (handle.Result == null || !handle.Result.TryGetComponent<TComponent>(out var component))
				{
					Log.Error("[BundleInstance] component not found. address:" + address + " typeName:" + typeof(TComponent).Name, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleInstance.cs", 256);
					return null;
				}
				return component;
			}

			protected override void OnDispose()
			{
				base.OnDispose();
				Component = null;
			}
		}

		private readonly AsyncOperationHandle<GameObject> handle;

		private bool disposed;

		public GameObject Instance { get; private set; }

		public string Address { get; }

		protected NKCBundleInstance(string address, AsyncOperationHandle<GameObject> handle, GameObject instance)
		{
			Address = address;
			this.handle = handle;
			Instance = instance;
		}

		public static UniTask<NKCBundleInstance> CreateAsync(bool countOnly, string address)
		{
			return CreateAsync(countOnly, address, null);
		}

		public static UniTask<NKCBundleInstance> CreateAsync(bool countOnly, string address, Transform parent)
		{
			return CreateAsync(countOnly, address, null, parent);
		}

		public static async UniTask<NKCBundleInstance> CreateAsync(bool countOnly, string address, L10nCode? localeCode, Transform parent)
		{
			address = CheckAddress(address, localeCode);
			using (new AsyncCountHelper(countOnly, address))
			{
				if (countOnly)
				{
					return null;
				}
				parent = CheckParent(parent);
				ulong sid = IIosProfiling.Instance.StartIntervalLoadAsset(address);
				AsyncOperationHandle<GameObject> handle = Addressables.InstantiateAsync(address, parent);
				await handle.Task;
				NKCBundleInstance nKCBundleInstance;
				if (CheckOperationException(handle, address))
				{
					nKCBundleInstance = null;
				}
				else
				{
					RemainAddressableCounter.AddInstanceLoadCount(address);
					nKCBundleInstance = new NKCBundleInstance(address, handle, handle.Result);
					MonoBehaviourExt.RemoveCloneName(nKCBundleInstance.Instance);
				}
				IIosProfiling.Instance.StopIntervalLoadAsset(sid);
				return nKCBundleInstance;
			}
		}

		public static UniTask<Typed<TComponent>> CreateTypedAsync<TComponent>(bool countOnly, string address) where TComponent : MonoBehaviour
		{
			return CreateTypedAsync<TComponent>(countOnly, address, null);
		}

		public static UniTask<Typed<TComponent>> CreateTypedAsync<TComponent>(bool countOnly, string address, Transform parent) where TComponent : MonoBehaviour
		{
			return CreateTypedAsync<TComponent>(countOnly, address, null, parent);
		}

		public static async UniTask<Typed<TComponent>> CreateTypedAsync<TComponent>(bool countOnly, string address, L10nCode? localeCode, Transform parent) where TComponent : MonoBehaviour
		{
			address = CheckAddress(address, localeCode);
			using (new AsyncCountHelper(countOnly, address))
			{
				if (countOnly)
				{
					return null;
				}
				parent = CheckParent(parent);
				ulong sid = IIosProfiling.Instance.StartIntervalLoadAsset(address);
				AsyncOperationHandle<GameObject> handle = Addressables.InstantiateAsync(address, parent);
				await handle.Task;
				Typed<TComponent> typed;
				if (CheckOperationException(handle, address))
				{
					typed = null;
				}
				else
				{
					TComponent val = Typed<TComponent>.CheckType(handle, address);
					if (val == null)
					{
						typed = null;
					}
					else
					{
						RemainAddressableCounter.AddInstanceLoadCount(address);
						typed = new Typed<TComponent>(address, handle, handle.Result, val);
						MonoBehaviourExt.RemoveCloneName(typed.Instance);
					}
				}
				IIosProfiling.Instance.StopIntervalLoadAsset(sid);
				return typed;
			}
		}

		public static NKCBundleInstance CreateSync(string address, Transform parent)
		{
			return CreateSync(address, null, parent);
		}

		public static NKCBundleInstance CreateSync(string address, L10nCode? localeCode, Transform parent)
		{
			address = CheckAddress(address, localeCode);
			ulong num = 0uL;
			try
			{
				parent = CheckParent(parent);
				num = IIosProfiling.Instance.StartIntervalLoadAsset(address);
				AsyncOperationHandle<GameObject> asyncOperationHandle = Addressables.InstantiateAsync(address, parent);
				asyncOperationHandle.WaitForCompletion();
				NKCBundleInstance nKCBundleInstance;
				if (CheckOperationException(asyncOperationHandle, address))
				{
					nKCBundleInstance = null;
				}
				else
				{
					RemainAddressableCounter.AddInstanceLoadCount(address);
					nKCBundleInstance = new NKCBundleInstance(address, asyncOperationHandle, asyncOperationHandle.Result);
					MonoBehaviourExt.RemoveCloneName(nKCBundleInstance.Instance);
				}
				IIosProfiling.Instance.StopIntervalLoadAsset(num);
				return nKCBundleInstance;
			}
			catch (Exception ex)
			{
				Log.Error("[BundleInstance] 인스턴스 생성 실패. address:" + address + " exception:" + ex.Message, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleInstance.cs", 157);
				if (num != 0L)
				{
					IIosProfiling.Instance.StopIntervalLoadAsset(num);
				}
				return null;
			}
		}

		public void Dispose()
		{
			if (disposed)
			{
				return;
			}
			disposed = true;
			try
			{
				OnDispose();
				if (handle.IsValid())
				{
					Addressables.ReleaseInstance(handle);
					RemainAddressableCounter.RemoveInstanceLoadCount(Address);
				}
				else
				{
					Log.Debug($"[BundleInstance] release skipped. address:{Address} - isValid: {handle.IsValid()}, isDone: {handle.IsDone}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleInstance.cs", 186);
				}
			}
			catch (Exception ex)
			{
				Log.Error("[BundleInstance] release failed. address:" + Address + " message:" + ex.Message, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleInstance.cs", 191);
			}
		}

		protected virtual void OnDispose()
		{
			Instance = null;
		}

		private static string CheckAddress(string address, L10nCode? localeCode)
		{
			address = address.ReplaceToValidAddressableName();
			if (localeCode.HasValue && !NKCAddressable.Instance.HasKey(address))
			{
				string text = AddressableExt.MakeLocaleAddress(address, localeCode.Value);
				if (!NKCAddressable.Instance.HasKey(text))
				{
					Log.Warn($"[BundleInstance] address not found. use ENG fallback. address:{address} localeCode:{localeCode.Value}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleInstance.cs", 209);
					text = AddressableExt.MakeLocaleAddress(address, L10nCode.ENG);
				}
				address = text;
			}
			return address;
		}

		private static Transform CheckParent(Transform parent)
		{
			if (parent == null && DiContainer.Instance.TryGetInstance<IBundleInstanceDefaultParentProvider>(out var instance))
			{
				parent = instance.DefaultParent;
			}
			return parent;
		}

		private static bool CheckOperationException(AsyncOperationHandle<GameObject> handle, string address)
		{
			if (handle.Status != AsyncOperationStatus.Succeeded || handle.OperationException != null || handle.Result == null)
			{
				Log.Error($"[AddressInstance] loading result is null. address:{address} handleValid:{handle.IsValid()}  exception:{handle.OperationException.Message}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleInstance.cs", 236);
				return true;
			}
			return false;
		}
	}
	public sealed class NKCBundleInstanceHolder
	{
		private readonly Dictionary<string, NKCBundleInstance> bundleDictionary;

		public void UnCacheAll()
		{
			Log.Debug($"[NKCBundleInstanceHolder] UnCache {bundleDictionary.Count} Handles", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleInstanceHolder.cs", 41);
			foreach (NKCBundleInstance value in bundleDictionary.Values)
			{
				value.Dispose();
			}
			bundleDictionary.Clear();
		}
	}
	public sealed class NKCBundleResource<TObject> : IDisposable
	{
		private readonly AsyncOperationHandle<TObject> handle;

		private bool disposed;

		public string Address { get; }

		public TObject Instance => handle.Result;

		public NKCBundleResource(string address, AsyncOperationHandle<TObject> handle)
		{
			Address = address;
			this.handle = handle;
		}

		public static async UniTask<NKCBundleResource<TObject>?> CreateAsync(string? address)
		{
			return await CreateAsync(address, string.Empty);
		}

		public static async UniTask<NKCBundleResource<TObject>?> CreateAsync(string? address, string? localeCode)
		{
			address = address.ReplaceToValidAddressableName();
			if (string.IsNullOrEmpty(address))
			{
				Log.Error("[AddressResource] invalid address:" + address, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleResource.cs", 47);
				return null;
			}
			if (!string.IsNullOrEmpty(localeCode))
			{
				string text = AddressableExt.MakeLocaleAddress(address, localeCode);
				if (NKCAddressable.Instance.HasKey(text))
				{
					address = text;
				}
			}
			ulong sid = 0uL;
			if (!DefineCheck.UNITY_EDITOR())
			{
				sid = IIosProfiling.Instance.StartIntervalLoadAsset(address);
			}
			AsyncOperationHandle<TObject> handle = Addressables.LoadAssetAsync<TObject>(address);
			await handle.Task;
			NKCBundleResource<TObject> result;
			if (handle.Status != AsyncOperationStatus.Succeeded || handle.OperationException != null)
			{
				Log.Error("[AddressResource] loading failed. address:" + address + " exception:" + handle.OperationException.Message, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleResource.cs", 74);
				result = null;
			}
			else
			{
				RemainAddressableCounter.AddAssetLoadCount(address);
				result = new NKCBundleResource<TObject>(address, handle);
			}
			if (!DefineCheck.UNITY_EDITOR())
			{
				IIosProfiling.Instance.StopIntervalLoadAsset(sid);
			}
			return result;
		}

		public static NKCBundleResource<TObject>? CreateSync(string? address)
		{
			return CreateSync(address, string.Empty);
		}

		public static NKCBundleResource<TObject>? CreateSync(string? address, L10nCode? localeCode)
		{
			return CreateSync(address, localeCode?.ToString());
		}

		public static NKCBundleResource<TObject>? CreateSync(string? address, string? localeCode)
		{
			address = address.ReplaceToValidAddressableName();
			if (string.IsNullOrEmpty(address))
			{
				Log.Error("[AddressResource] invalid address:" + address, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleResource.cs", 111);
				return null;
			}
			if (!string.IsNullOrEmpty(localeCode))
			{
				string text = AddressableExt.MakeLocaleAddress(address, localeCode);
				if (NKCAddressable.Instance.HasKey(text))
				{
					address = text;
				}
			}
			ulong signpostId = 0uL;
			if (!DefineCheck.UNITY_EDITOR())
			{
				signpostId = IIosProfiling.Instance.StartIntervalLoadAsset(address);
			}
			AsyncOperationHandle<TObject> asyncOperationHandle = Addressables.LoadAssetAsync<TObject>(address);
			asyncOperationHandle.WaitForCompletion();
			NKCBundleResource<TObject> result;
			if (asyncOperationHandle.Status != AsyncOperationStatus.Succeeded || asyncOperationHandle.OperationException != null)
			{
				Log.Error("[AddressResource] loading failed. address:" + address + " exception:" + asyncOperationHandle.OperationException.Message, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleResource.cs", 138);
				result = null;
			}
			else
			{
				RemainAddressableCounter.AddAssetLoadCount(address);
				result = new NKCBundleResource<TObject>(address, asyncOperationHandle);
			}
			if (!DefineCheck.UNITY_EDITOR())
			{
				IIosProfiling.Instance.StopIntervalLoadAsset(signpostId);
			}
			return result;
		}

		public static bool TryCreateSync(string? address, out NKCBundleResource<TObject>? instance)
		{
			address = address.ReplaceToValidAddressableName();
			if (!NKCAddressable.Instance.HasKey(address))
			{
				instance = null;
				return false;
			}
			try
			{
				instance = CreateSync(address);
			}
			catch (Exception arg)
			{
				Log.Warn($"[AddressResource] failed to create instance. address:{address} ex:{arg}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleResource.cs", 171);
				instance = null;
			}
			return instance != null;
		}

		public static bool TryCreateSync(string? address, L10nVoice? localeCode, out NKCBundleResource<TObject>? instance)
		{
			address = address.ReplaceToValidAddressableName();
			try
			{
				instance = CreateSync(address, localeCode?.ToString());
			}
			catch (Exception arg)
			{
				Log.Warn($"[AddressResource] failed to create instance. address:{address} ex:{arg}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleResource.cs", 189);
				instance = null;
			}
			return instance != null;
		}

		public void Dispose()
		{
			if (!disposed)
			{
				disposed = true;
				Addressables.Release(handle);
				RemainAddressableCounter.RemoveAssetLoadCount(Address);
			}
		}
	}
	public sealed class NKCBundleScene : IDisposable
	{
		private readonly AsyncOperationHandle<SceneInstance> handle;

		private bool disposed;

		public string Address { get; }

		public Scene Instance { get; private set; }

		private NKCBundleScene(string name, AsyncOperationHandle<SceneInstance> handle)
		{
			Address = name;
			this.handle = handle;
		}

		public static async UniTask<NKCBundleScene> CreateAsync(bool countOnly, string name, LoadSceneMode loadSceneMode)
		{
			using (new AsyncCountHelper(countOnly, name))
			{
				if (countOnly)
				{
					return null;
				}
				NKCBundleScene result = new NKCBundleScene(name, Addressables.LoadSceneAsync(name, loadSceneMode));
				if (!result.handle.IsValid())
				{
					Log.Error("[BundleScene] scene load handle invalid. name: " + name, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleScene.cs", 40);
					return null;
				}
				RemainAddressableCounter.AddSceneLoadCount(name);
				SceneInstance sceneInstance = await result.handle.Task;
				if (result.handle.Status != AsyncOperationStatus.Succeeded)
				{
					Log.Error("[BundleScene] scene load failed. name: " + name, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleScene.cs", 50);
					if (result.handle.OperationException != null)
					{
						Log.Error("[BundleScene] scene load exception: " + result.handle.OperationException.Message, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\Accessor\\NKCBundleScene.cs", 54);
					}
					return null;
				}
				_ = sceneInstance.Scene;
				result.Instance = sceneInstance.Scene;
				_ = loadSceneMode;
				return result;
			}
		}

		public UniTask UnloadAsync()
		{
			if (disposed)
			{
				return UniTask.CompletedTask;
			}
			disposed = true;
			RemainAddressableCounter.RemoveSceneLoadCount(Address);
			return Addressables.UnloadSceneAsync(handle, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects).ToUniTask();
		}

		public void Dispose()
		{
			UnloadAsync().Forget();
		}
	}
	public sealed class RemainAddressableCounter
	{
		private static readonly Dictionary<string, int> LoadSceneDictionary = new Dictionary<string, int>();

		private static readonly Dictionary<string, int> LoadInstanceDictionary = new Dictionary<string, int>();

		private static readonly Dictionary<string, int> LoadAssetDictionary = new Dictionary<string, int>();

		public static void SaveRemainAssetList()
		{
		}

		public static void AddSceneLoadCount(string address)
		{
			if (Application.isEditor)
			{
				LoadSceneDictionary.AppendValue(address, 1);
			}
		}

		public static void RemoveSceneLoadCount(string address)
		{
			if (Application.isEditor)
			{
				LoadSceneDictionary.AppendValue(address, -1);
			}
		}

		public static void AddInstanceLoadCount(string address)
		{
			if (Application.isEditor)
			{
				LoadInstanceDictionary.AppendValue(address, 1);
			}
		}

		public static void RemoveInstanceLoadCount(string address)
		{
			if (Application.isEditor)
			{
				LoadInstanceDictionary.AppendValue(address, -1);
			}
		}

		public static void AddAssetLoadCount(string address)
		{
			if (Application.isEditor)
			{
				LoadAssetDictionary.AppendValue(address, 1);
			}
		}

		public static void RemoveAssetLoadCount(string address)
		{
			if (Application.isEditor)
			{
				LoadAssetDictionary.AppendValue(address, -1);
			}
		}
	}
	public static class AddressableExt
	{
		public static string MakeLocaleAddress(string address, L10nCode locale)
		{
			return $"{address}_{locale}";
		}

		public static string MakeLocaleAddress(string address, L10nVoice locale)
		{
			return $"{address}_{locale}";
		}

		public static string MakeLocaleAddress(string address, string locale)
		{
			return address + "_" + locale;
		}

		public static bool TryGetFallback(string fileName, L10nVoice localeCode, bool checkCommonResource, out string candidateId)
		{
			candidateId = fileName;
			if (checkCommonResource && NKCAddressable.Instance.HasKey(candidateId))
			{
				return true;
			}
			candidateId = MakeLocaleAddress(fileName, localeCode);
			if (NKCAddressable.Instance.HasKey(candidateId))
			{
				return true;
			}
			candidateId = MakeLocaleAddress(fileName ?? "", L10nVoice.KOR);
			if (NKCAddressable.Instance.HasKey(candidateId))
			{
				return true;
			}
			return false;
		}

		public static bool TryGetFallback(string fileName, L10nCode localeCode, bool checkCommonResource, out string candidateId)
		{
			candidateId = fileName;
			if (checkCommonResource && NKCAddressable.Instance.HasKey(candidateId))
			{
				return true;
			}
			candidateId = MakeLocaleAddress(fileName, localeCode);
			if (NKCAddressable.Instance.HasKey(candidateId))
			{
				return true;
			}
			candidateId = MakeLocaleAddress(fileName ?? "", L10nCode.KOR);
			if (NKCAddressable.Instance.HasKey(candidateId))
			{
				return true;
			}
			return false;
		}

		public static string MakeLocaleLabel(L10nCode localeCode)
		{
			return $"Locale_{localeCode}";
		}

		public static string MakeVoiceLabel(L10nVoice localeCode)
		{
			return $"Voice_{localeCode}";
		}

		public static string? ReplaceToValidAddressableName(this string? self)
		{
			if (self == null)
			{
				return null;
			}
			if (self.EndsWith(".PNG"))
			{
				string text = self.Replace(".PNG", ".png");
				Debug.LogWarning("Invalid Addressable Name. [" + self + "] -> [" + text + "]");
				return text;
			}
			return self;
		}
	}
	public struct AssetReferenceInstance
	{
		private AsyncOperationHandle<GameObject> handle;

		public bool HasInstance => GetLoadedInstance() != null;

		public static async UniTask<AssetReferenceInstance?> InstantiateAsync(AssetReference assetReference, Transform parent)
		{
			if (AssetReferenceUtil.CheckAssetReferenceInvalid(assetReference))
			{
				return null;
			}
			AsyncOperationHandle<GameObject> handle = assetReference.InstantiateAsync(parent);
			await handle.Task;
			if (AssetReferenceUtil.CheckAssetReferenceLoadFailed(handle))
			{
				return null;
			}
			MonoBehaviourExt.RemoveCloneName(handle.Result);
			return new AssetReferenceInstance
			{
				handle = handle
			};
		}

		public static AssetReferenceInstance? InstantiateSync(AssetReference assetReference, Transform parent)
		{
			if (AssetReferenceUtil.CheckAssetReferenceInvalid(assetReference))
			{
				return null;
			}
			AsyncOperationHandle<GameObject> asyncOperationHandle = assetReference.InstantiateAsync(parent);
			asyncOperationHandle.WaitForCompletion();
			if (AssetReferenceUtil.CheckAssetReferenceLoadFailed(asyncOperationHandle))
			{
				return null;
			}
			MonoBehaviourExt.RemoveCloneName(asyncOperationHandle.Result);
			return new AssetReferenceInstance
			{
				handle = asyncOperationHandle
			};
		}

		public GameObject GetLoadedInstance()
		{
			if (handle.IsValid())
			{
				return handle.Result;
			}
			return null;
		}

		public void Release()
		{
			if (handle.IsValid())
			{
				handle.Release();
			}
			handle = default(AsyncOperationHandle<GameObject>);
		}
	}
	public struct AssetReferenceInstance<TComponent> where TComponent : Component
	{
		private AsyncOperationHandle<GameObject> handle;

		private TComponent instance;

		public static AssetReferenceInstance<TComponent>? InstantiateSync(AssetReference assetReference, Transform parent)
		{
			if (AssetReferenceUtil.CheckAssetReferenceInvalid(assetReference))
			{
				return null;
			}
			AsyncOperationHandle<GameObject> asyncOperationHandle = assetReference.InstantiateAsync(parent);
			asyncOperationHandle.WaitForCompletion();
			if (AssetReferenceUtil.CheckAssetReferenceLoadFailed(asyncOperationHandle))
			{
				return null;
			}
			TComponent val = CheckTypeComponent(asyncOperationHandle);
			if (val == null)
			{
				return null;
			}
			MonoBehaviourExt.RemoveCloneName(asyncOperationHandle.Result);
			return new AssetReferenceInstance<TComponent>
			{
				handle = asyncOperationHandle,
				instance = val
			};
		}

		public TComponent GetLoadedInstance()
		{
			return instance;
		}

		public void Release()
		{
			if (handle.IsValid())
			{
				handle.Release();
			}
			if (instance != null)
			{
				UnityEngine.Object.Destroy(instance.gameObject);
			}
			instance = null;
			handle = default(AsyncOperationHandle<GameObject>);
		}

		private static TComponent CheckTypeComponent(AsyncOperationHandle<GameObject> handle)
		{
			TComponent component = handle.Result.GetComponent<TComponent>();
			if (component == null)
			{
				Log.Error($"[AssetReferenceInstance] loaded GameObject has no component type {typeof(TComponent)}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\AssetReferenceInstance.cs", 158);
				handle.Release();
				return null;
			}
			return component;
		}
	}
	public struct AssetReferenceResource<TObject> where TObject : UnityEngine.Object
	{
		private AsyncOperationHandle<TObject> handle;

		public static async UniTask<AssetReferenceResource<TObject>?> LoadAsync(AssetReferenceT<TObject> assetReference)
		{
			if (AssetReferenceUtil.CheckAssetReferenceInvalid(assetReference))
			{
				return null;
			}
			AsyncOperationHandle<TObject> handle = assetReference.LoadAssetAsync();
			await handle.Task;
			if (AssetReferenceUtil.CheckAssetReferenceLoadFailed(handle))
			{
				return null;
			}
			return new AssetReferenceResource<TObject>
			{
				handle = handle
			};
		}

		public TObject GetLoadedResource()
		{
			if (handle.IsValid())
			{
				return handle.Result;
			}
			return null;
		}

		public void Release()
		{
			if (handle.IsValid())
			{
				handle.Release();
			}
			handle = default(AsyncOperationHandle<TObject>);
		}
	}
	public class AssetReferenceSingleInstanceContainer<TComponent> : IDisposable where TComponent : Component
	{
		private Dictionary<AssetReference, AssetReferenceInstance<TComponent>> instanceDic = new Dictionary<AssetReference, AssetReferenceInstance<TComponent>>();

		public Dictionary<AssetReference, AssetReferenceInstance<TComponent>>.ValueCollection Instances
		{
			get
			{
				if (instanceDic == null)
				{
					Log.Error("[AssetReferenceSingleInstanceContainer] access to released AssetReferenceSingleInstanceContainer", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\AssetReferenceSingleInstanceContainerTyped.cs", 22);
					return null;
				}
				return instanceDic.Values;
			}
		}

		public TComponent GetLoadedInstance(AssetReference assetReference)
		{
			if (instanceDic.TryGetValue(assetReference, out var value))
			{
				return value.GetLoadedInstance();
			}
			return null;
		}

		public TComponent InstantiateSync(AssetReference assetReference, Transform parent)
		{
			if (CheckReleased())
			{
				return null;
			}
			TComponent loadedInstance = GetLoadedInstance(assetReference);
			if (loadedInstance != null)
			{
				return loadedInstance;
			}
			AssetReferenceInstance<TComponent>? instance = AssetReferenceInstance<TComponent>.InstantiateSync(assetReference, parent);
			return CheckAfterLoad(assetReference, instance);
		}

		public void Clear()
		{
			if (instanceDic == null)
			{
				return;
			}
			foreach (KeyValuePair<AssetReference, AssetReferenceInstance<TComponent>> item in instanceDic)
			{
				item.Value.Release();
			}
			instanceDic.Clear();
		}

		public void Dispose()
		{
			Clear();
			instanceDic = null;
		}

		private bool CheckReleased()
		{
			if (instanceDic == null)
			{
				Log.Error("[AssetReferenceSingleInstanceContainer] access to released AssetReferenceSingleInstanceContainer", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\AssetReferenceSingleInstanceContainerTyped.cs", 97);
				return true;
			}
			return false;
		}

		private TComponent CheckAfterLoad(AssetReference assetReference, AssetReferenceInstance<TComponent>? instance)
		{
			if (!instance.HasValue)
			{
				return null;
			}
			instanceDic.Add(assetReference, instance.Value);
			return instance.Value.GetLoadedInstance();
		}
	}
	public static class AssetReferenceUtil
	{
		public static bool CheckAssetReferenceInvalid(AssetReference assetReference)
		{
			if (assetReference == null || !assetReference.RuntimeKeyIsValid())
			{
				Log.Error($"[AssetReferenceUtil] AssetReference is null or invalid key : {assetReference?.RuntimeKey}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\AssetReferenceUtil.cs", 15);
				return true;
			}
			return false;
		}

		public static bool CheckAssetReferenceLoadFailed<TObject>(AsyncOperationHandle<TObject> handle) where TObject : UnityEngine.Object
		{
			if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null)
			{
				Log.Error("[AssetReferenceUtil] AssetReference load failed. " + handle.DebugName, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\AssetReferenceUtil.cs", 26);
				handle.Release();
				return true;
			}
			return false;
		}
	}
	public readonly struct AsyncCountHelper : IDisposable
	{
		public static Action<int>? OnCountChanged;

		private readonly bool countOnly;

		private readonly string assetName;

		public AsyncCountHelper(bool countOnly, string assetName)
		{
			this.countOnly = countOnly;
			this.assetName = assetName;
			if (countOnly)
			{
				AsyncLoadMonitor.Instance.Register(assetName);
			}
		}

		public void Dispose()
		{
			if (!countOnly)
			{
				AsyncLoadMonitor.Instance.Unregister(assetName);
				OnCountChanged?.Invoke(AsyncLoadMonitor.Instance.CalcLoadingPercent());
			}
		}
	}
	public sealed class AsyncLoadMonitor
	{
		private readonly Dictionary<string, int> resourceCount = new Dictionary<string, int>();

		private int totalCount;

		internal static AsyncLoadMonitor Instance { get; private set; } = new AsyncLoadMonitor();

		private AsyncLoadMonitor()
		{
		}

		public static AsyncLoadMonitor Reset()
		{
			Instance = new AsyncLoadMonitor();
			return Instance;
		}

		public void CalcTotalCount()
		{
			totalCount = resourceCount.Values.Sum();
		}

		internal void Register(string assetName)
		{
			resourceCount.TryGetValue(assetName, out var value);
			resourceCount[assetName] = value + 1;
		}

		internal void Unregister(string assetName)
		{
			if (resourceCount.TryGetValue(assetName, out var value))
			{
				resourceCount[assetName] = value.Clamp(0, value - 1);
			}
		}

		internal int CalcLoadingPercent()
		{
			if (totalCount == 0)
			{
				return 0;
			}
			int num = resourceCount.Values.Sum();
			return (int)((float)(totalCount - num) * 100f / (float)totalCount);
		}
	}
	public sealed class AudioClipContainer
	{
		private static readonly string[] VoiceExtensionCandidates = new string[2] { ".ogg", ".wav" };

		private readonly Dictionary<L10nVoice, Dictionary<string, NKCBundleResource<AudioClip>>> localeClips = new Dictionary<L10nVoice, Dictionary<string, NKCBundleResource<AudioClip>>>();

		public static bool HasVoiceExtension(string fileName)
		{
			return VoiceExtensionCandidates.Any((string extension) => fileName.EndsWith(extension, StringComparison.InvariantCultureIgnoreCase));
		}

		public static string SelectVoiceFileCandidate(string voiceFileId, L10nVoice localeCode)
		{
			if (HasVoiceExtension(voiceFileId))
			{
				if (NKCAddressable.Instance.HasKey(voiceFileId))
				{
					return voiceFileId;
				}
				if (AddressableExt.TryGetFallback(voiceFileId, localeCode, checkCommonResource: false, out string candidateId))
				{
					return candidateId;
				}
			}
			else
			{
				string[] voiceExtensionCandidates = VoiceExtensionCandidates;
				foreach (string text in voiceExtensionCandidates)
				{
					string text2 = voiceFileId + text;
					if (NKCAddressable.Instance.HasKey(text2))
					{
						return text2;
					}
					if (AddressableExt.TryGetFallback(text2, localeCode, checkCommonResource: false, out string candidateId2))
					{
						return candidateId2;
					}
				}
			}
			return string.Empty;
		}

		public async UniTask LoadAsync(HashSet<string> voiceNames, HashSet<string> soundNames, L10nVoice localeCode)
		{
			List<string> loadingResourceIds = new List<string>();
			List<UniTask<NKCBundleResource<AudioClip>>> list = new List<UniTask<NKCBundleResource<AudioClip>>>();
			if (!localeClips.TryGetValue(localeCode, out var clipsInLocale))
			{
				clipsInLocale = new Dictionary<string, NKCBundleResource<AudioClip>>();
				localeClips.Add(localeCode, clipsInLocale);
			}
			if (voiceNames != null && voiceNames.Count > 0)
			{
				foreach (string voiceName in voiceNames)
				{
					if (!clipsInLocale.TryGetValue(voiceName, out var _))
					{
						string text = SelectVoiceFileCandidate(voiceName, localeCode);
						if (!string.IsNullOrEmpty(text))
						{
							loadingResourceIds.Add(voiceName);
							list.Add(NKCBundleResource<AudioClip>.CreateAsync(text));
						}
					}
				}
			}
			if (soundNames != null && soundNames.Count > 0)
			{
				foreach (string soundName in soundNames)
				{
					if (!clipsInLocale.TryGetValue(soundName, out var _) && !string.IsNullOrEmpty(soundName))
					{
						loadingResourceIds.Add(soundName);
						list.Add(NKCBundleResource<AudioClip>.CreateAsync(soundName));
					}
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			NKCBundleResource<AudioClip>[] array = await UniTask.WhenAll(list);
			for (int i = 0; i < array.Length; i++)
			{
				NKCBundleResource<AudioClip> value3 = array[i];
				string key = loadingResourceIds[i];
				if (clipsInLocale.TryGetValue(key, out var value4))
				{
					if (value4 == null)
					{
						clipsInLocale[key] = value3;
					}
				}
				else
				{
					clipsInLocale.Add(key, value3);
				}
			}
		}

		public AudioClip CreateVoice(string voiceFileId, L10nVoice localeCode)
		{
			if (!localeClips.TryGetValue(localeCode, out var value))
			{
				value = new Dictionary<string, NKCBundleResource<AudioClip>>();
				localeClips.Add(localeCode, value);
			}
			if (!value.TryGetValue(voiceFileId, out var value2))
			{
				string text = SelectVoiceFileCandidate(voiceFileId, localeCode);
				if (!string.IsNullOrEmpty(text))
				{
					NKCBundleResource<AudioClip>.TryCreateSync(text, localeCode, out value2);
				}
				value.Add(voiceFileId, value2);
			}
			return value2?.Instance;
		}

		public AudioClip Create(string assetName, L10nVoice localeCode)
		{
			if (!localeClips.TryGetValue(localeCode, out var value))
			{
				value = new Dictionary<string, NKCBundleResource<AudioClip>>();
				localeClips.Add(localeCode, value);
			}
			if (!value.TryGetValue(assetName, out var value2))
			{
				NKCBundleResource<AudioClip>.TryCreateSync(assetName, out value2);
				value.Add(assetName, value2);
			}
			return value2?.Instance;
		}

		public AudioClip GetLoadedClip(string name, L10nVoice localeCode)
		{
			if (localeClips.TryGetValue(localeCode, out var value) && value.TryGetValue(name, out var value2))
			{
				return value2?.Instance;
			}
			return null;
		}

		public void Clear()
		{
			foreach (Dictionary<string, NKCBundleResource<AudioClip>> value in localeClips.Values)
			{
				foreach (NKCBundleResource<AudioClip> value2 in value.Values)
				{
					value2?.Dispose();
				}
				value.Clear();
			}
		}
	}
	[Serializable]
	public class PrefabEnumSelector<TEnum> where TEnum : Enum
	{
		[SerializeField]
		private AssetReferenceGameObject[] enumPrefabs = new AssetReferenceGameObject[0];

		private AssetReferenceInstance handle;

		private int index = -1;

		public GameObject Instance => handle.GetLoadedInstance();

		public void InstantiateSync(TEnum value, Transform parent)
		{
			int num = FindPrefabIndex(value);
			if (!CheckPreInstance(num) && num != -1 && enumPrefabs[num] != null)
			{
				AssetReferenceInstance? instanceReference = AssetReferenceInstance.InstantiateSync(enumPrefabs[num], parent);
				AfterInstantiate(instanceReference, num);
			}
		}

		public void Release()
		{
			if (handle.HasInstance)
			{
				handle.Release();
				index = -1;
			}
		}

		private bool CheckPreInstance(int checkIndex)
		{
			if (handle.HasInstance)
			{
				if (index == checkIndex)
				{
					return true;
				}
				Release();
			}
			return false;
		}

		private void AfterInstantiate(AssetReferenceInstance? instanceReference, int index)
		{
			if (!instanceReference.HasValue)
			{
				Release();
				return;
			}
			handle = instanceReference.Value;
			this.index = index;
		}

		private int FindPrefabIndex(TEnum value)
		{
			return BsEnumUtil<TEnum>.FindIndex(value);
		}
	}
	public class PrefabInstanceBehaviour : MonoBehaviour
	{
		[SerializeField]
		protected AssetReferenceGameObject prefab;

		protected PrefabInstancer instancer;

		public GameObject Instance => instancer.Instance;

		public void InstantiateSync()
		{
			instancer.InstantiateSync(base.transform);
			PostInstantiate();
		}

		public async UniTask InstantiateAsync()
		{
			await instancer.InstantiateAsync(base.transform);
			PostInstantiate();
		}

		public virtual void RemoveInstance()
		{
			instancer.RemoveInstance();
		}

		protected virtual void PostInstantiate()
		{
		}

		protected void DetectPrefab()
		{
			instancer.prefab = prefab;
		}

		protected void Awake()
		{
			DetectPrefab();
		}

		protected void OnValidate()
		{
			DetectPrefab();
		}

		protected void OnDestroy()
		{
			RemoveInstance();
		}
	}
	[Serializable]
	public struct PrefabInstancer
	{
		[SerializeField]
		public AssetReferenceGameObject prefab;

		private AssetReferenceInstance instanceReference;

		public GameObject Instance => instanceReference.GetLoadedInstance();

		public void InstantiateSync(Transform parent)
		{
			if (Instance != null)
			{
				Instance.gameObject.SetActive(value: true);
			}
			else if (prefab != null)
			{
				AssetReferenceInstance? assetReferenceInstance = AssetReferenceInstance.InstantiateSync(prefab, parent);
				OnAfterInstantiate(assetReferenceInstance);
			}
		}

		public async UniTask InstantiateAsync(Transform parent)
		{
			if (Instance != null)
			{
				Instance.gameObject.SetActive(value: true);
			}
			else if (prefab != null)
			{
				OnAfterInstantiate(await AssetReferenceInstance.InstantiateAsync(prefab, parent));
			}
		}

		public void RemoveInstance()
		{
			instanceReference.Release();
		}

		private void OnAfterInstantiate(AssetReferenceInstance? instanceReference)
		{
			if (instanceReference.HasValue)
			{
				this.instanceReference = instanceReference.Value;
				if (Instance != null)
				{
					Instance.gameObject.SetActive(value: true);
				}
			}
		}
	}
	public interface IBundleInstanceDefaultParentProvider
	{
		Transform DefaultParent { get; }
	}
	public enum DownloadResult
	{
		Canceled,
		Failed,
		Succeed,
		AlreadyDownloaded
	}
	public sealed class NKCAddressable
	{
		public static string AddressablePath = string.Empty;

		public CancellationTokenSource CancelManualTokenSource = new CancellationTokenSource();

		private UniTask? initializeTask;

		private string lastErrorMsg;

		private bool isAwaitedInitialize;

		public static NKCAddressable Instance => Singleton<NKCAddressable>.Instance;

		public static void StartInitialize()
		{
			Instance.initializeTask = Instance.InitializeAsync();
		}

		public static async UniTask<bool> WaitForInitialization()
		{
			_ = 1;
			try
			{
				if (Instance.isAwaitedInitialize)
				{
					return true;
				}
				while (!Instance.initializeTask.HasValue)
				{
					await UniTask.Yield();
				}
				await Instance.initializeTask.Value;
				Instance.isAwaitedInitialize = true;
				return true;
			}
			catch (Exception arg)
			{
				Log.Error($"[NKCAddressable] Addressable Initialization Failed - Exception : {arg}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 92);
				return false;
			}
		}

		public static string GetDownloadError(AsyncOperationHandle fromHandle)
		{
			try
			{
				if (fromHandle.Status != AsyncOperationStatus.Failed)
				{
					return string.Empty;
				}
				for (Exception ex = fromHandle.OperationException; ex != null; ex = ex.InnerException)
				{
					if (ex is RemoteProviderException ex2)
					{
						return (ex2.WebRequestResult == null) ? ex2.Message : ex2.WebRequestResult.Error;
					}
				}
			}
			catch (Exception ex3)
			{
				return ex3.ToString();
			}
			return string.Empty;
		}

		public static async UniTask<bool> CheckRemoteCatalog(string remoteCatalogUrl, bool forceTest)
		{
			if (!forceTest && IEditor.Instance.IsAssetSimulationMode())
			{
				Log.Debug("[CheckRemoteCatalog] Asset Simulation Mode", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 132);
				return true;
			}
			Log.Debug("Catalog URL : " + remoteCatalogUrl, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 136);
			using UnityWebRequest webRequest = UnityWebRequest.Head(remoteCatalogUrl);
			try
			{
				await webRequest.SendWebRequest();
			}
			catch
			{
				Log.Debug("카탈로그가 없습니다. url:" + remoteCatalogUrl + " error:" + webRequest.error, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 145);
				return false;
			}
			return true;
		}

		public static void GarbageCollect()
		{
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}

		public static async UniTask UnloadUnusedAssets()
		{
			Stopwatch sw = Stopwatch.StartNew();
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
			await Resources.UnloadUnusedAssets();
			Debug.Log($"DoUnloadUnusedAssets - done. {sw.ElapsedMilliseconds}ms");
		}

		public static async UniTask UnloadUnusedAssetsAndGC()
		{
			Stopwatch sw = Stopwatch.StartNew();
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
			await Resources.UnloadUnusedAssets();
			GarbageCollect();
			Debug.Log($"DoUnloadUnusedAssetsAndGC - done. {sw.ElapsedMilliseconds}ms");
		}

		public async UniTask<long> GetDownloadSizeAsync(List<string> keys)
		{
			if (IEditor.Instance.IsAssetSimulationMode())
			{
				return 0L;
			}
			return await Addressables.GetDownloadSizeAsync(keys);
		}

		public async UniTask<bool> DownloadAddressable(List<string> keys, UnityAction<long, long> onSetDownloadStatus, UnityAction<double> onTryReconnection)
		{
			bool result = false;
			lastErrorMsg = string.Empty;
			int milisecond = 2000;
			int retryCount = 3;
			for (int i = 0; i <= retryCount; i++)
			{
				AsyncOperationHandle operation = Addressables.DownloadDependenciesAsync(keys, Addressables.MergeMode.Union);
				if (!operation.IsValid())
				{
					break;
				}
				while (!operation.IsDone)
				{
					DownloadStatus downloadStatus = operation.GetDownloadStatus();
					onSetDownloadStatus?.Invoke(downloadStatus.DownloadedBytes, downloadStatus.TotalBytes);
					await UniTask.Yield();
				}
				try
				{
					await operation.Convert<IList<IAssetBundleResource>>();
				}
				catch (Exception ex)
				{
					Log.Warn(ex.ToString(), "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 315);
					Log.Warn(GetDownloadError(operation), "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 316);
				}
				if (operation.Status == AsyncOperationStatus.Succeeded)
				{
					result = true;
					Addressables.Release(operation);
					break;
				}
				string downloadError = GetDownloadError(operation);
				Log.Warn("DownloadError : " + downloadError, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 328);
				Addressables.Release(operation);
				if (IsFatalError(downloadError))
				{
					lastErrorMsg = downloadError;
					return false;
				}
				int num = RandomGenerator.Range(-500, 500);
				TimeSpan delayTimeSpan = ((milisecond + num <= 0) ? TimeSpan.FromMilliseconds(0.0) : TimeSpan.FromMilliseconds(milisecond + num));
				onTryReconnection?.Invoke(delayTimeSpan.TotalSeconds);
				await UniTask.Delay(delayTimeSpan);
				milisecond *= 2;
			}
			return result;
		}

		public bool HasKey(string key)
		{
			foreach (IResourceLocator resourceLocator in Addressables.ResourceLocators)
			{
				if (resourceLocator.Keys.Contains(key))
				{
					return true;
				}
			}
			return false;
		}

		public async UniTask<bool> HasLocation(string key)
		{
			AsyncOperationHandle<IList<IResourceLocation>> handle = Addressables.LoadResourceLocationsAsync(key);
			bool result = (await handle).Count > 0;
			Addressables.ReleaseInstance(handle);
			return result;
		}

		public bool HasLocationSync(string key)
		{
			AsyncOperationHandle<IList<IResourceLocation>> asyncOperationHandle = Addressables.LoadResourceLocationsAsync(key);
			asyncOperationHandle.WaitForCompletion();
			bool result = asyncOperationHandle.Result.Count > 0;
			Addressables.ReleaseInstance(asyncOperationHandle);
			return result;
		}

		public void DumpCatalogInfo()
		{
			if (IEditor.Instance.IsAssetSimulationMode())
			{
				Log.Debug("[Addressable] DumpCatalogInfo Skipped in Asset Simulation Mode", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 393);
				return;
			}
			CatalogInfo currentCatalogInfo = Addressables.CurrentCatalogInfo;
			Log.Debug(" === CATALOG INFORMATION === ", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 399);
			Log.Debug("Catalog Revision = " + currentCatalogInfo.Revision, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 400);
			Log.Debug("Catalog Target = " + currentCatalogInfo.Target, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 401);
			Log.Debug("Catalog Date = " + currentCatalogInfo.Date, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 402);
			Log.Debug(" =========================== ", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 403);
		}

		public void DumpAddressableLoadedBundles()
		{
			if (IEditor.Instance.IsAssetSimulationMode())
			{
				Log.Debug("[Addressable] DumpAddressableLoadedBundles Skipped in Asset Simulation Mode", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 410);
				return;
			}
			List<AssetBundle> list = AssetBundle.GetAllLoadedAssetBundles().ToList();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("=== Loaded Asset Bundle List ===");
			stringBuilder.AppendLine($"Loaded Asset Bundle Count : {list.Count}");
			foreach (AssetBundle item in list)
			{
				string[] allAssetNames = item.GetAllAssetNames();
				stringBuilder.AppendLine($" - {item.name}, assets: {allAssetNames.Length}, main: {allAssetNames.FirstOrDefault()}");
			}
			stringBuilder.AppendLine("================================");
			Log.Debug(stringBuilder.ToString(), "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 429);
			Debug.Log($"Total Loaded Asset Bundle Count : {list.Count()}");
		}

		public async UniTask<bool> UpdateAddressable()
		{
			_ = 1;
			try
			{
				List<string> list = await Addressables.CheckForCatalogUpdates();
				if (list != null && list.Count > 0)
				{
					Log.Debug("[Addressable] Update Catalog...", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 474);
					await Addressables.UpdateCatalogs(autoCleanBundleCache: true, list);
				}
				else
				{
					Log.Debug("[Addressable] Catalog version is latest", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 480);
				}
				return true;
			}
			catch (Exception ex)
			{
				Log.Error("[Addressable] Update Catalog Failed, Logging Exception...", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 487);
				Log.Error(ex.ToString(), "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 488);
				return false;
			}
		}

		public async UniTask<bool> CheckCacheIntegrity(UnityAction<float> onChangeStatus)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			AsyncOperationHandle<bool> operation = Addressables.CheckBundleCacheIntegrity();
			if (!operation.IsValid())
			{
				return false;
			}
			while (!operation.IsDone)
			{
				onChangeStatus?.Invoke(operation.PercentComplete);
				await UniTask.Yield();
			}
			Log.Debug($"[CheckCacheIntegrity] Complete : {stopwatch.ElapsedMilliseconds} msec", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 509);
			onChangeStatus?.Invoke(1f);
			bool result = operation.Status == AsyncOperationStatus.Succeeded;
			Addressables.Release(operation);
			return result;
		}

		private static bool IsFatalError(string errorMsg)
		{
			if (errorMsg.Equals("Unable to write data", StringComparison.InvariantCulture))
			{
				return true;
			}
			return false;
		}

		private async UniTask InitializeAsync()
		{
			Log.Debug("[Addressable] Addressable initialize Start.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 537);
			if (!DefineCheck.UNITY_EDITOR())
			{
				AssetBundleResource.CleanIncompletedFiles();
			}
			await Addressables.InitializeAsync();
			Log.Debug("[Addressable] Addressable initialized.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\Bside\\Bs.Addressable\\NKCAddressableController.cs", 545);
		}
	}
	public sealed class SpriteContainer
	{
		private readonly Dictionary<string, NKCBundleResource<Sprite>?> spriteBundles = new Dictionary<string, NKCBundleResource<Sprite>>();

		private readonly Dictionary<string, AssetReferenceSprite> spriteAssetReferences = new Dictionary<string, AssetReferenceSprite>();

		public Sprite? GetSprite(string? assetName)
		{
			if (string.IsNullOrEmpty(assetName))
			{
				return null;
			}
			if (!spriteBundles.TryGetValue(assetName, out NKCBundleResource<Sprite> value))
			{
				lock (spriteBundles)
				{
					if (!spriteBundles.TryGetValue(assetName, out value))
					{
						value = NKCBundleResource<Sprite>.CreateSync(assetName);
						if (!spriteBundles.TryAdd(assetName, value))
						{
							Debug.LogWarning("[SpriteContainer] TryAdd is failed. " + assetName);
						}
					}
				}
			}
			return value?.Instance;
		}

		public Sprite? GetSprite(string? assetName, L10nCode localeCode)
		{
			if (string.IsNullOrEmpty(assetName))
			{
				return null;
			}
			string key = $"{assetName}_{localeCode}";
			if (!spriteBundles.TryGetValue(key, out NKCBundleResource<Sprite> value))
			{
				lock (spriteBundles)
				{
					if (!spriteBundles.TryGetValue(key, out value))
					{
						value = NKCBundleResource<Sprite>.CreateSync(assetName, localeCode);
						if (!spriteBundles.TryAdd(key, value))
						{
							Debug.LogWarning("[SpriteContainer] TryAdd is failed. " + assetName);
						}
					}
				}
			}
			return value?.Instance;
		}

		public Sprite? GetSprite(AssetReferenceSprite? assetReferenceSprite)
		{
			if (assetReferenceSprite == null)
			{
				return null;
			}
			if (!spriteAssetReferences.TryGetValue(assetReferenceSprite.AssetGUID, out AssetReferenceSprite value))
			{
				lock (spriteAssetReferences)
				{
					if (!spriteAssetReferences.TryGetValue(assetReferenceSprite.AssetGUID, out value))
					{
						assetReferenceSprite.LoadAssetAsync().WaitForCompletion();
						spriteAssetReferences.Add(assetReferenceSprite.AssetGUID, assetReferenceSprite);
						return assetReferenceSprite.Asset as Sprite;
					}
				}
			}
			return value.Asset as Sprite;
		}

		public void ResetCancelToken(CancellationToken cancelToken)
		{
		}

		public void AddRange(IEnumerable<NKCBundleResource<Sprite>> sprites)
		{
			lock (spriteBundles)
			{
				foreach (NKCBundleResource<Sprite> sprite in sprites)
				{
					if (sprite != null && !spriteBundles.TryAdd(sprite.Address, sprite))
					{
						sprite.Dispose();
					}
				}
			}
		}

		public void Clear()
		{
			foreach (NKCBundleResource<Sprite> value in spriteBundles.Values)
			{
				value?.Dispose();
			}
			spriteBundles.Clear();
			foreach (AssetReferenceSprite value2 in spriteAssetReferences.Values)
			{
				value2.ReleaseAsset();
			}
			spriteAssetReferences.Clear();
		}

		public void Release(Sprite? sprite)
		{
			foreach (KeyValuePair<string, NKCBundleResource<Sprite>> spriteBundle in spriteBundles)
			{
				if (spriteBundle.Value?.Instance == sprite)
				{
					spriteBundle.Value?.Dispose();
					spriteBundles.Remove(spriteBundle.Key);
					break;
				}
			}
			foreach (KeyValuePair<string, AssetReferenceSprite> spriteAssetReference in spriteAssetReferences)
			{
				if (spriteAssetReference.Value.Asset == sprite)
				{
					spriteAssetReference.Value.ReleaseAsset();
					spriteAssetReferences.Remove(spriteAssetReference.Key);
					break;
				}
			}
		}
	}
}
