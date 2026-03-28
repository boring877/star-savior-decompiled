using System;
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
using System.Threading.Tasks;
using Cs.ByteToolkit;
using Cs.ByteToolkit.BitBlending;
using Cs.ByteToolkit.BitBlending.Strategies;
using Cs.Core;
using Cs.Core.IoC;
using Cs.Core.Util;
using Cs.Engine.Network;
using Cs.GameLog.GameLog;
using Cs.Logging;
using Cs.Logging.DesignLoggers;
using Cs.Math;
using Cs.Math.Lottery;
using Cs.Messaging;
using Cs.Messaging.Actor;
using Cs.Messaging.ScopedActor;
using Cs.Protocol;
using Cs.Protocol.Handler;
using Microsoft.CodeAnalysis;
using Newtonsoft.Json;
using Newtonsoft.Json.Bson;
using Newtonsoft.Json.Linq;

[assembly: SuppressIldasm]
[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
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
	[CompilerGenerated]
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
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
	[Microsoft.CodeAnalysis.Embedded]
	[CompilerGenerated]
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			Flag = P_0;
		}
	}
}
public interface OBF_0819
{
}
public interface OBF_26361
{
	long OBF_11169 { get; }

	bool OBF_17525 => false;

	void OBF_24456<T>(T OBF_26566) where T : ISerializable, new();

	void OBF_24456<T>(T OBF_26566, long OBF_14564) where T : ISerializable, new();

	void OBF_7556(long OBF_7313, ISerializable OBF_26566);

	void OBF_13917(OBF_15856 OBF_4183);

	void OBF_2119(OBF_15856 OBF_4183, OBF_3981 OBF_5511)
	{
	}

	bool OBF_0138()
	{
		return false;
	}

	int OBF_24581(long OBF_7313)
	{
		return 1;
	}
}
public interface OBF_23416
{
	long OBF_33114 { get; }

	void OBF_23456(ISerializable OBF_26566);
}
public static class OBF_22674
{
	public static void OBF_4936(this OBF_23416 OBF_24331, Func<OBF_30145, ISerializable> OBF_28173, OBF_30145 OBF_24480, [CallerFilePath] string OBF_17969 = "", [CallerLineNumber] int OBF_29773 = 0)
	{
		ISerializable OBF_26566 = OBF_28173(OBF_24480);
		Log.Error($"[{ഊഊആഌഌആആഋഌഊഌഉഅഅഋ}] [senderUid:{ഊഉഌഌഇഈഈഉഇഈഊഈഈഅഊ.ഌഊഈഅഌഇഉഊഅഇഈആഇഉഉ}]", OBF_17969, OBF_29773);
		OBF_24331.OBF_23456(OBF_26566);
	}

	public static void OBF_4936(this OBF_23416 OBF_24331, Func<OBF_30145, ISerializable> OBF_28173, string OBF_26566, OBF_30145 OBF_24480, [CallerFilePath] string OBF_17969 = "", [CallerLineNumber] int OBF_29773 = 0)
	{
		ISerializable OBF_26567 = OBF_28173(OBF_24480);
		Log.Error($"[{ഊഊആഌഌആആഋഌഊഌഉഅഅഋ}] [senderUid:{ഊഉഌഌഇഈഈഉഇഈഊഈഈഅഊ.ഌഊഈഅഌഇഉഊഅഇഈആഇഉഉ}] {ഋആഇഈഊഉഊഇഇഌആഇഌഅഇ}", OBF_17969, OBF_29773);
		OBF_24331.OBF_23456(OBF_26567);
	}

	public static void OBF_5605(this OBF_23416 OBF_24331, Func<OBF_30145, ISerializable> OBF_28173, OBF_30145 OBF_24480, [CallerFilePath] string OBF_17969 = "", [CallerLineNumber] int OBF_29773 = 0)
	{
		ISerializable OBF_26566 = OBF_28173(OBF_24480);
		Log.Warn($"[{ഊഊആഌഌആആഋഌഊഌഉഅഅഋ}] [senderUid:{ഊഉഌഌഇഈഈഉഇഈഊഈഈഅഊ.ഌഊഈഅഌഇഉഊഅഇഈആഇഉഉ}]", OBF_17969, OBF_29773);
		OBF_24331.OBF_23456(OBF_26566);
	}
}
public interface OBF_5977
{
	OBF_15702 OBF_2376(OBF_15702 OBF_23004, OBF_15856 OBF_4183);
}
public interface OBF_17725
{
	OBF_3715 OBF_30294 { get; }

	OBF_11611.OBF_6635 OBF_22162 { get; }

	bool OBF_17317 { get; }

	bool OBF_13239 { get; }

	bool OBF_19427 { get; }

	int OBF_2758();

	int OBF_10131();

	bool OBF_8462();
}
public static class OBF_32782
{
	public static bool OBF_0197(this OBF_17725 OBF_5316)
	{
		return OBF_5316.OBF_30294 == OBF_3715.Ateam;
	}

	public static bool OBF_14659(this OBF_17725 OBF_5316)
	{
		return OBF_5316.OBF_30294 == OBF_3715.Bteam;
	}

	public static bool OBF_28122(this OBF_17725 OBF_5316, OBF_17725 OBF_11162)
	{
		return OBF_5316.OBF_30294 != OBF_11162.OBF_30294;
	}

	public static bool OBF_18697(this OBF_17725 OBF_5316, OBF_17725 OBF_11162)
	{
		return OBF_5316.OBF_30294 == OBF_11162.OBF_30294;
	}
}
public interface OBF_33503
{
	bool OBF_17525 { get; }

	OBF_4416 OBF_24929 { get; }
}
public static class OBF_10389
{
	public static bool OBF_15928(this OBF_33503 OBF_21806)
	{
		return OBF_21806.OBF_24929.OBF_15928();
	}

	public static bool OBF_15928(this OBF_4416 OBF_16916)
	{
		if (OBF_16916 != OBF_4416.NBT_PVP_PRIVATE && OBF_16916 != OBF_4416.NBT_PVP_ASYNC && OBF_16916 != OBF_4416.NBT_PVP_RANK_SINGLE)
		{
			return OBF_16916 == OBF_4416.NBT_PVP_RANK_DUAL;
		}
		return true;
	}

	public static bool OBF_0234(this OBF_4416 OBF_16916)
	{
		if (OBF_16916 != OBF_4416.NBT_PVP_RANK_SINGLE)
		{
			return OBF_16916 == OBF_4416.NBT_PVP_RANK_DUAL;
		}
		return true;
	}

	public static bool OBF_9216(this OBF_4416 OBF_16916)
	{
		if (OBF_16916 != OBF_4416.NBT_PVP_PRIVATE)
		{
			return OBF_16916 == OBF_4416.NBT_PVP_RANK_DUAL;
		}
		return true;
	}

	public static bool OBF_3408(this OBF_33503 OBF_21806)
	{
		if (OBF_21806 != null)
		{
			if (!OBF_21806.OBF_17525)
			{
				return OBF_21806.OBF_24929.OBF_3408();
			}
			return true;
		}
		return false;
	}

	public static bool OBF_3408(this OBF_4416 OBF_16916)
	{
		if (OBF_16916 != OBF_4416.NBT_PVE_JOURNEY && OBF_16916 != OBF_4416.NBT_PVE_NORMAL && OBF_16916 != OBF_4416.NBT_PVE_CLOISTER && OBF_16916 != OBF_4416.NBT_PVE_CUBE_PALACE && OBF_16916 != OBF_4416.NBT_PVE_RANKING_RAID && OBF_16916 != OBF_4416.NBT_PVE_GUILD_DUNGEON)
		{
			return OBF_16916 == OBF_4416.NBT_PVE_BOSS_RUSH;
		}
		return true;
	}
}
public interface OBF_14880 : OBF_17725
{
	short OBF_17789 { get; }

	OBF_24418 OBF_17447 { get; }

	int OBF_2853 => OBF_17447.OBF_2853;

	short OBF_20678 { get; }

	string OBF_26877 { get; }

	IEnumerable<short> OBF_14254 { get; }

	short OBF_14585 { get; }

	short OBF_4064 { get; }

	OBF_4283? OBF_30945 { get; }

	OBF_11611.OBF_20984 OBF_29888 { get; }

	OBF_19370? OBF_29795 { get; }

	OBF_23332? OBF_2308 { get; }

	OBF_25477? OBF_8846 { get; }

	List<OBF_23711> OBF_17330 { get; }

	OBF_22986 OBF_1956 { get; }

	IReadOnlyList<int> OBF_26344 { get; }

	void OBF_28396(OBF_11611.OBF_20984 OBF_18013);

	void OBF_29266(OBF_27177 OBF_30129);

	int OBF_14485();

	OBF_7558? OBF_14215();

	OBF_32242? OBF_17331();

	void OBF_9162(int OBF_33934);

	void OBF_9073(int OBF_12467);

	OBF_6825? OBF_7722();

	OBF_26401? OBF_5315();

	void OBF_19056(OBF_26401 OBF_7058);

	void OBF_32696(OBF_11611.OBF_9158 OBF_8053);

	bool OBF_21545();

	int OBF_14897(OBF_11611.OBF_27739 OBF_20499);

	IReadOnlyList<OBF_7296> OBF_13904();

	IReadOnlyList<OBF_7296> OBF_8774();

	IReadOnlyList<OBF_7296> OBF_0472();

	float OBF_1455();

	void OBF_18913(int OBF_23420);

	bool OBF_32206(OBF_11552 OBF_26324);

	void OBF_14350(short OBF_11841);

	void OBF_26934(int OBF_12467);
}
public interface OBF_13450
{
	OBF_11611.OBF_12314 OBF_2310 { get; }

	OBF_16965 OBF_22641 { get; }

	OBF_4283? OBF_13686 { get; }

	OBF_11611.OBF_20984 OBF_26301 { get; }

	int OBF_20716 { get; }

	OBF_14880? OBF_24205 { get; }

	OBF_26401 OBF_19432 { get; }
}
public sealed class OBF_20917
{
	private readonly OBF_15856 OBF_4183;

	internal OBF_20917(OBF_15856 OBF_4183)
	{
		this.OBF_4183 = OBF_4183 ?? throw new ArgumentNullException("host");
	}
}
public readonly struct OBF_13437
{
	public OBF_25259 OBF_13023 { get; }

	public int OBF_26375 { get; }

	public OBF_3750? OBF_8949 => OBF_13023.OBF_8949;

	public OBF_13437(OBF_25259 OBF_6313, int OBF_7762)
	{
		<OBF_9389>k__BackingField = OBF_6313;
		<OBF_8349>k__BackingField = OBF_7762;
	}
}
public static class OBF_7405
{
	public static OBF_8141 OBF_19397(IEnumerable<int> OBF_3499, OBF_26401 OBF_11162)
	{
		IEnumerable<OBF_13437> enumerable = OBF_9980(OBF_3499.Select((int e) => new OBF_7099
		{
			OBF_18220 = e,
			OBF_3389 = 1
		}), OBF_11162.OBF_30294, OBF_11162.OBF_17447, OBF_11162.OBF_26892, OBF_11162.OBF_17317, OBF_11162.OBF_13239);
		OBF_8141 OBF_8142 = new OBF_8141();
		foreach (OBF_13437 item in enumerable)
		{
			foreach (OBF_7296 item2 in item.OBF_13023.OBF_14934)
			{
				OBF_8142.OBF_6357(item2);
			}
			if (item.OBF_8949.HasValue)
			{
				OBF_8142.OBF_8949.OBF_20965(item.OBF_8949.Value.OBF_2310, item.OBF_8949.Value.OBF_2895);
			}
		}
		return OBF_8142;
	}

	public static IEnumerable<OBF_13437> OBF_9980(IEnumerable<OBF_7099> OBF_28428, OBF_3715 OBF_24415, OBF_24418 OBF_12034, bool OBF_4891, bool OBF_25819, bool OBF_0456)
	{
		global::OBF_23658<OBF_25259> compatible = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_25259>>();
		foreach (OBF_7099 item in OBF_28428)
		{
			if (item.OBF_3389 > 0)
			{
				OBF_25259 OBF_25260 = compatible.OBF_10454(item.OBF_18220);
				if (OBF_25260 != null && OBF_25260.OBF_33750.OBF_29971(OBF_24415, OBF_12034, OBF_4891, OBF_25819, OBF_0456))
				{
					yield return new OBF_13437(OBF_25260, item.OBF_3389);
				}
			}
		}
	}
}
public sealed class OBF_28062 : OBF_15856
{
	private readonly OBF_3981[] OBF_7635 = new OBF_3981[2];

	private readonly bool OBF_25689;

	private readonly List<int> OBF_27656 = new List<int>();

	private OBF_6567? OBF_1335;

	private OBF_5977? OBF_2051;

	private int OBF_7946;

	private short OBF_6622;

	private int OBF_11599;

	public OBF_33297? OBF_17447 { get; }

	public OBF_34261? OBF_8934 => OBF_17447?.OBF_8934;

	public override IReadOnlyList<OBF_3981> OBF_30466 => OBF_7635;

	public override int OBF_33897 => OBF_1335?.OBF_33897 ?? 1;

	public override int? OBF_22293 => OBF_8934?.OBF_22293;

	public override OBF_20633 OBF_8975 => OBF_17447?.OBF_8975 ?? OBF_20633.BM_ALL_KILL;

	public OBF_28062(JobDispatcher OBF_10944, OBF_29664 OBF_28957, OBF_26361 OBF_3648)
		: base(OBF_10944, OBF_28957.OBF_23695, OBF_3648)
	{
		<OBF_29357>k__BackingField = OBF_28957.OBF_17447;
		OBF_1335 = OBF_28957.OBF_17447?.OBF_8934?.OBF_9627[0];
		OBF_7635[0] = OBF_3981.OBF_21109.OBF_33596(this, OBF_28957.OBF_20791, OBF_3715.Ateam, OBF_23133: true);
		OBF_7635[1] = ((OBF_28957.OBF_22719 == null) ? OBF_3981.OBF_21109.OBF_12166(OBF_28957.OBF_20791, this) : OBF_3981.OBF_21109.OBF_33596(this, OBF_28957.OBF_22719, OBF_3715.Bteam, OBF_23133: false));
		OBF_7635[0].OBF_28573();
		OBF_7635[1].OBF_28573();
		OBF_25689 = OBF_28957.OBF_23695.OBF_9149;
		if (base.OBF_24929 == OBF_4416.NBT_PVP_RANK_SINGLE)
		{
			OBF_10315(OBF_26861: true);
		}
		if (!this.OBF_15928())
		{
			OBF_10731(OBF_28957.OBF_10764, OBF_28957.OBF_17618);
		}
	}

	public override OBF_30883 OBF_23089()
	{
		OBF_30883 obj = base.OBF_23089();
		obj.OBF_23731 = OBF_17447?.OBF_25114 ?? 0;
		obj.OBF_34108 = OBF_11599;
		return obj;
	}

	public override void OBF_14534(OBF_11611.OBF_3153 OBF_26968)
	{
		if (OBF_17447 == null || OBF_8934 == null || OBF_1335 == null)
		{
			return;
		}
		OBF_3981 OBF_3982 = OBF_2011(OBF_3715.Bteam);
		OBF_3981 OBF_3983 = OBF_2011(OBF_3715.Ateam);
		if (OBF_26968 == OBF_11611.OBF_3153.OnWaveStart)
		{
			foreach (OBF_24425 item in OBF_1335.OBF_10000)
			{
				OBF_10359 OBF_10360 = item.OBF_25883(base.OBF_14818.OBF_17693.FirstOrDefault((OBF_26401 x) => x.OBF_26892)?.OBF_2853 ?? 0);
				OBF_26401 OBF_26402 = new OBF_26401(this, OBF_10360, OBF_17447.OBF_8961, OBF_17058: true, OBF_3715.Bteam);
				if (!OBF_3982.OBF_26334(this, OBF_10360.OBF_4704, OBF_26402))
				{
					Log.Error($"spawnUnit failed. monster objectId:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\BattleHostSingle.cs", 87);
					return;
				}
			}
			foreach (OBF_24425 item2 in OBF_1335.OBF_2624)
			{
				OBF_10359 OBF_10361 = item2.OBF_25883(0);
				OBF_26401 OBF_26403 = new OBF_26401(this, OBF_10361, OBF_17447.OBF_8961, OBF_17058: false, OBF_3715.Ateam);
				if (!OBF_3983.OBF_26334(this, OBF_10361.OBF_4704, OBF_26403))
				{
					Log.Warn($"spawnUnit failed. Already unit exist at SpawnPosIndex[{ഇഈഅഋഊഉഅഈഅഊഈഊഊഊഌ3.ആഅഊഉഋഇഉഇഇഌഌഅഈഊഊ}] fail unit objectId:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ3.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\BattleHostSingle.cs", 99);
				}
			}
		}
		foreach (OBF_0424 item3 in OBF_8934.OBF_15029)
		{
			OBF_25014(item3, OBF_26968);
		}
		foreach (OBF_0424 item4 in OBF_1335.OBF_15029)
		{
			OBF_25014(item4, OBF_26968);
		}
	}

	public override bool OBF_18659(bool OBF_20751)
	{
		if (base.OBF_8643 != OBF_8099.Play)
		{
			return false;
		}
		OBF_15702? OBF_15703 = null;
		if (OBF_0366())
		{
			OBF_15703 = OBF_15702.BteamWin;
		}
		else if (OBF_0389())
		{
			OBF_15703 = OBF_15702.BteamWin;
		}
		else if (!base.OBF_14818.OBF_21903())
		{
			OBF_15703 = OBF_15702.BteamWin;
		}
		else if (OBF_33758())
		{
			int? num = OBF_8934?.OBF_22293;
			if (num.HasValue)
			{
				OBF_26401 OBF_26402 = base.OBF_31016.OBF_17693.FirstOrDefault((OBF_26401 x) => x.OBF_17317);
				if (OBF_26402 != null)
				{
					double num2 = num.Value.OBF_7259();
					int num3 = (int)Math.Ceiling((double)OBF_26402.OBF_2758() * num2 / 100.0);
					if (OBF_26402.OBF_10131() <= num3)
					{
						OBF_15703 = OBF_15702.AteamWin;
					}
				}
			}
			if (!base.OBF_31016.OBF_21903())
			{
				OBF_15703 = OBF_15702.AteamWin;
			}
		}
		if (base.OBF_24929 == OBF_4416.NBT_PVP_RANK_SINGLE && !base.OBF_14818.OBF_21903() && !base.OBF_31016.OBF_21903())
		{
			OBF_26401 OBF_26403 = OBF_21373(base.OBF_31536);
			OBF_15703 = ((OBF_26403 == null || OBF_26403.OBF_30294 != OBF_3715.Ateam) ? OBF_15702.BteamWin : OBF_15702.AteamWin);
		}
		if (OBF_15703.HasValue && !OBF_20751)
		{
			if (OBF_2051 != null)
			{
				OBF_15703 = OBF_2051.OBF_2376(OBF_15703.Value, this);
			}
			OBF_9343(OBF_15703.Value, OBF_1816.Normal);
			OBF_21041(OBF_8099.Result, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\BattleHostSingle.cs", 175);
		}
		return OBF_15703.HasValue;
	}

	public override Task OnZeroReferenceAsync()
	{
		throw new NotImplementedException();
	}

	public override OBF_25306 OBF_32958()
	{
		return new OBF_25306
		{
			OBF_27774 = base.OBF_12992,
			OBF_10634 = (short)OBF_33897,
			OBF_10958 = base.OBF_0173,
			OBF_6622 = OBF_6622,
			OBF_27265 = OBF_33730(),
			OBF_19253 = base.OBF_8813,
			OBF_20813 = base.OBF_31536,
			OBF_7946 = OBF_7946
		};
	}

	public override bool OBF_3340(int OBF_23581)
	{
		return OBF_17447?.OBF_4902 switch
		{
			OBF_8715.BATTLE_SLOT_1 => OBF_23581 == 0, 
			OBF_8715.BATTLE_SLOT_2 => OBF_23581 == 0 || OBF_23581 == 1, 
			OBF_8715.BATTLE_SLOT_3 => OBF_23581 == 1, 
			_ => base.OBF_3340(OBF_23581), 
		};
	}

	public override bool OBF_1393(int OBF_23581)
	{
		return OBF_17447?.OBF_4902 switch
		{
			OBF_8715.BATTLE_SLOT_1 => false, 
			OBF_8715.BATTLE_SLOT_2 => false, 
			OBF_8715.BATTLE_SLOT_3 => OBF_23581 == 0 || OBF_23581 == 2, 
			_ => base.OBF_1393(OBF_23581), 
		};
	}

	protected override void OBF_0019(out bool OBF_30259)
	{
		int num = OBF_6622;
		if (!OBF_7046())
		{
			OBF_6622++;
		}
		int num2 = OBF_33730();
		base.OBF_28167.WriteLine($"웨이브턴:{num} -> {ആഉഇഇഊഇഋഌഌഊഊഌആഈഉ} (limit:{num2})", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\BattleHostSingle.cs", 250);
		if (OBF_0366())
		{
			base.OBF_28167.WriteLine($"글로벌 턴 제한 초과. waveId:{ഌഋഋഊഈഌആഋഉഈആഋഌഉഈ} globalTurnCount:{ആഉഇഇഊഇഋഌഌഊഊഌആഈഉ} globalTurnLimit:{ഇഊഈഊഊഊഊഈഌഌഊഋഇഋആ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\BattleHostSingle.cs", 254);
			OBF_30259 = false;
			return;
		}
		if (OBF_0389())
		{
			base.OBF_28167.WriteLine($"웨이브 턴 제한 초과. waveId:{ഌഋഋഊഈഌആഋഉഈആഋഌഉഈ} waveTurnCount:{ആഉഇഇഊഇഋഌഌഊഊഌആഈഉ} waveTurnLimit:{ഌഋഉഇആഇഅഅഌഈആഊഋഉആ()}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\BattleHostSingle.cs", 260);
			OBF_30259 = false;
			return;
		}
		if (OBF_6622 != 1)
		{
			OBF_7946 = 0;
		}
		OBF_30259 = true;
	}

	protected override void OBF_0266()
	{
		foreach (OBF_26401 item in OBF_19136())
		{
			item.OBF_32696(OBF_11611.OBF_9158.NSEAT_WAVE_START);
		}
		OBF_10777(new OBF_18125
		{
			OBF_14338 = OBF_27413.WaveStart,
			OBF_34419 = new OBF_6837
			{
				OBF_21454 = OBF_32958(),
				OBF_33936 = base.OBF_14818.OBF_7722(),
				OBF_0011 = base.OBF_31016.OBF_7722()
			}
		});
	}

	private bool OBF_7046()
	{
		if (OBF_8934 == null)
		{
			return false;
		}
		if (OBF_33758() || base.OBF_31016.OBF_21903())
		{
			return false;
		}
		OBF_20721();
		OBF_23811();
		return true;
	}

	private bool OBF_33758()
	{
		if (OBF_8934 == null)
		{
			return true;
		}
		return OBF_33897 >= OBF_8934.OBF_1265;
	}

	private void OBF_25014(OBF_0424 OBF_14780, OBF_11611.OBF_3153 OBF_26968)
	{
		OBF_6096 OBF_6097 = OBF_14780.OBF_33750;
		if (!(OBF_6097 is OBF_21222))
		{
			if (!(OBF_6097 is OBF_6587))
			{
				if (!(OBF_6097 is OBF_22671 OBF_22672))
				{
					if (!(OBF_6097 is OBF_6283 OBF_6284))
					{
						if (OBF_6097 is OBF_27416 OBF_27417 && (OBF_26968 != OBF_11611.OBF_3153.OnAfterNovaBurstActive || OBF_27417.OBF_22632 != base.OBF_0173 || (!string.IsNullOrEmpty(OBF_27417.OBF_10583) && OBF_27417.OBF_10583 != OBF_26891().OBF_17447.OBF_6471) || OBF_27417.OBF_1295 != base.OBF_14818.OBF_8060()))
						{
							return;
						}
					}
					else if (OBF_26968 != OBF_11611.OBF_3153.OnAfterOrbitalSkill || OBF_6284.OBF_22632 != base.OBF_0173 || (!string.IsNullOrEmpty(OBF_6284.OBF_10583) && OBF_6284.OBF_10583 != OBF_26891().OBF_17447.OBF_6471))
					{
						return;
					}
				}
				else if (OBF_26968 != OBF_11611.OBF_3153.OnGlobalTurn || OBF_22672.OBF_22632 != base.OBF_0173 || (!string.IsNullOrEmpty(OBF_22672.OBF_10583) && OBF_22672.OBF_10583 != OBF_26891().OBF_17447.OBF_6471))
				{
					return;
				}
			}
			else if (OBF_26968 != OBF_11611.OBF_3153.OnWaveEnd)
			{
				return;
			}
		}
		else if (OBF_26968 != OBF_11611.OBF_3153.OnWaveStart)
		{
			return;
		}
		OBF_2313 OBF_2314 = OBF_14780.OBF_23209;
		if (!(OBF_2314 is OBF_8375 OBF_8376))
		{
			if (OBF_2314 is OBF_6874 OBF_6875 && !OBF_25689)
			{
				OBF_7946 = OBF_6875.OBF_1687;
				OBF_10777(new OBF_18125
				{
					OBF_14338 = OBF_27413.BattleProgress,
					OBF_1334 = new OBF_11221
					{
						OBF_12955 = OBF_6875.OBF_1687
					}
				});
				OBF_6230();
			}
		}
		else
		{
			OBF_10777(new OBF_18125
			{
				OBF_14338 = OBF_27413.BattleCutscene,
				OBF_24968 = new OBF_29391
				{
					OBF_3446 = OBF_8376.OBF_31959,
					OBF_4052 = OBF_8376.OBF_25593
				}
			});
		}
	}

	private int OBF_33730()
	{
		int num = OBF_33897 - 1;
		if (num < 0 || num >= OBF_27656.Count)
		{
			return 0;
		}
		return OBF_27656[num];
	}

	private bool OBF_0389()
	{
		int num = OBF_33730();
		if (num > 0)
		{
			return OBF_6622 > num;
		}
		return false;
	}

	private bool OBF_0366()
	{
		if (OBF_11599 > 0)
		{
			return base.OBF_0173 > OBF_11599;
		}
		return false;
	}

	[CompilerGenerated]
	private void OBF_20721()
	{
		OBF_14534(OBF_11611.OBF_3153.OnWaveEnd);
	}

	[CompilerGenerated]
	private void OBF_23811()
	{
		base.OBF_28167.WriteLine($"웨이브 전환. WaveId:{ഌഋഋഊഈഌആഋഉഈആഋഌഉഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\BattleHostSingle.cs", 316);
		OBF_1335 = OBF_8934.OBF_7771(OBF_33897 + 1);
		OBF_6622 = 1;
		OBF_14534(OBF_11611.OBF_3153.OnWaveStart);
		foreach (OBF_26401 item in base.OBF_14818.OBF_17693)
		{
			item.OBF_11509();
			item.OBF_29795.OBF_28002(0);
			item.OBF_2308.OBF_2626(base.OBF_0173, OBF_31761: false);
			item.OBF_2308.OBF_12047(OBF_5571: true, OBF_31761: false);
			item.OBF_2308.OBF_30536(OBF_6720: true);
			item.OBF_2308.OBF_20695.OBF_28479();
		}
		foreach (OBF_26401 item2 in OBF_19136())
		{
			item2.OBF_32696(OBF_11611.OBF_9158.NSEAT_WAVE_START);
		}
		OBF_10777(new OBF_18125
		{
			OBF_14338 = OBF_27413.WaveStart,
			OBF_34419 = new OBF_6837
			{
				OBF_21454 = OBF_32958(),
				OBF_33936 = base.OBF_14818.OBF_7722(),
				OBF_0011 = base.OBF_31016.OBF_7722()
			}
		});
	}
}
[DefaultMember("Item")]
public sealed class OBF_3981
{
	public static class OBF_21109
	{
		public static OBF_3981 OBF_12166(OBF_11801 OBF_13811, OBF_28062 OBF_4183)
		{
			OBF_30025 OBF_21072 = new OBF_25378
			{
				OBF_8870 = OBF_11611.OBF_16533.Korea,
				OBF_7313 = 0L,
				OBF_24289 = "Spawn",
				OBF_8117 = string.Empty,
				OBF_7007 = 0,
				OBF_23664 = 0,
				OBF_19127 = 0,
				OBF_33195 = 0,
				OBF_30572 = 0,
				OBF_22194 = ServiceTime.Recent
			}.OBF_18329();
			OBF_3981 OBF_3982 = new OBF_3981(OBF_4183, OBF_3715.Bteam, OBF_21072, OBF_23133: false);
			int OBF_20811 = OBF_13811.OBF_32505;
			if (OBF_4183.OBF_8934 != null)
			{
				foreach (OBF_6567 item in OBF_4183.OBF_8934.OBF_9627)
				{
					foreach (OBF_24425 item2 in item.OBF_10000)
					{
						OBF_10359 OBF_10360 = item2.OBF_25883(OBF_20811);
						OBF_3982.OBF_33033.Add(OBF_10360.OBF_15460.OBF_2853);
						OBF_3982.OBF_11544.AddRange(OBF_10360.OBF_15460.OBF_32594);
					}
				}
			}
			return OBF_3982;
		}

		public static OBF_3981 OBF_33596(OBF_15856 OBF_4183, OBF_11801 OBF_4227, OBF_3715 OBF_24415, bool OBF_23133)
		{
			OBF_3981 OBF_3982 = new OBF_3981(OBF_4183, OBF_24415, OBF_4227.OBF_3418, OBF_23133);
			for (int i = 0; i < 5; i++)
			{
				OBF_26401 OBF_26402 = OBF_4227.OBF_33653(OBF_4183, i, OBF_24415, OBF_23133);
				if (OBF_26402 != null)
				{
					OBF_3982.OBF_19106(i, OBF_26402);
					OBF_3982.OBF_33033.Add(OBF_26402.OBF_2853);
					OBF_3982.OBF_11544.AddRange(OBF_26402.OBF_17447.OBF_32594);
				}
			}
			OBF_26964 OBF_26965 = OBF_4227.OBF_11493(OBF_4183, OBF_24415);
			if (OBF_26965 != null)
			{
				OBF_3982.OBF_11586(OBF_26965);
				OBF_3982.OBF_33033.Add(OBF_26965.OBF_17447.OBF_24769.OBF_2853);
			}
			if (OBF_4183 is OBF_28062 { OBF_8934: not null } OBF_28063)
			{
				foreach (OBF_6567 item in OBF_28063.OBF_8934.OBF_9627)
				{
					foreach (OBF_24425 item2 in item.OBF_2624)
					{
						OBF_10359 OBF_10360 = item2.OBF_25883(0);
						OBF_3982.OBF_33033.Add(OBF_10360.OBF_15460.OBF_2853);
						OBF_3982.OBF_11544.AddRange(OBF_10360.OBF_15460.OBF_32594);
					}
				}
			}
			return OBF_3982;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_16292
	{
		public short objectId;

		internal bool OBF_7276(OBF_26401 x)
		{
			if (x != null)
			{
				return x.OBF_17789 == objectId;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_29146
	{
		public short objectId;

		internal bool OBF_30836(OBF_26401 x)
		{
			if (x != null)
			{
				return x.OBF_17789 == objectId;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_25602
	{
		public short objectId;

		internal bool OBF_20126(OBF_26401 x)
		{
			if (x != null && !x.OBF_8462())
			{
				return x.OBF_17789 == objectId;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_19411
	{
		public int singleTargetObjectId;

		public Func<OBF_26401, bool> <>9__0;

		internal bool OBF_15351(OBF_26401 x)
		{
			if (x.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_SHARE) > 0)
			{
				return x.OBF_17789 != singleTargetObjectId;
			}
			return false;
		}
	}

	private readonly OBF_15856 OBF_4183;

	private readonly OBF_26401[] OBF_21448 = new OBF_26401[5];

	private readonly List<OBF_26401> OBF_18803 = new List<OBF_26401>();

	private readonly List<int> OBF_33033 = new List<int>();

	private readonly List<int> OBF_11544 = new List<int>();

	private readonly OBF_30025 OBF_21072;

	private readonly bool OBF_23133;

	private readonly HashSet<OBF_11611.OBF_20984> OBF_31509 = new HashSet<OBF_11611.OBF_20984>();

	private OBF_26964 OBF_14677;

	private int OBF_7012;

	private bool OBF_23249;

	public long OBF_29413 => OBF_21072.OBF_11985.OBF_7313;

	public OBF_3715 OBF_12662 { get; }

	public bool OBF_5014 { get; private set; }

	public bool OBF_7970 { get; private set; }

	public bool OBF_13291 => !OBF_23133;

	public bool OBF_8190 { get; set; }

	public IEnumerable<OBF_26401> OBF_22794 => OBF_21448.Where((OBF_26401 x) => x?.OBF_8462() ?? false);

	public IEnumerable<OBF_26401> OBF_17693 => OBF_21448.Where((OBF_26401 x) => x != null && !x.OBF_8462());

	public IEnumerable<OBF_26401> OBF_3139 => OBF_21448.Where((OBF_26401 x) => x != null).Concat(OBF_18803);

	public IReadOnlyList<OBF_26401> OBF_15634 => OBF_18803;

	public int OBF_16044 => OBF_7012;

	public int OBF_28478 { get; private set; }

	public OBF_26964 OBF_5075 => OBF_14677;

	public int OBF_9425 => OBF_14677?.OBF_19488 ?? 0;

	public bool OBF_5682 => OBF_23249;

	public OBF_11611.OBF_28618 OBF_10434 { get; private set; }

	public OBF_26401 OBF_17398 => OBF_21448[OBF_23581];

	public OBF_3981(OBF_15856 OBF_4183, OBF_3715 OBF_24415, OBF_30025 OBF_21072, bool OBF_23133)
	{
		this.OBF_4183 = OBF_4183;
		<OBF_32550>k__BackingField = OBF_24415;
		this.OBF_21072 = OBF_21072;
		this.OBF_23133 = OBF_23133;
		if (OBF_13291)
		{
			OBF_5014 = true;
			OBF_7970 = true;
		}
		OBF_10434 = OBF_11611.OBF_28618.SKILL_START;
	}

	public static OBF_18294 OBF_16889()
	{
		return new OBF_18294
		{
			OBF_9822 = OBF_11611.OBF_28618.SKILL_START,
			OBF_21448 = Enumerable.Repeat<OBF_6825>(null, 5).ToList(),
			OBF_25811 = 0,
			OBF_7012 = 1,
			OBF_33828 = 0,
			OBF_13459 = 0,
			OBF_14677 = null
		};
	}

	public bool OBF_26453()
	{
		return OBF_17693.All((OBF_26401 x) => x.OBF_30043.OBF_18206(OBF_11552.Hide));
	}

	public void OBF_25772(bool OBF_20577)
	{
		if (OBF_13291)
		{
			OBF_7970 = true;
		}
		else
		{
			OBF_7970 = OBF_20577;
		}
	}

	public bool OBF_15812(short OBF_11841)
	{
		for (int i = 0; i < OBF_21448.Length; i++)
		{
			if (OBF_21448[i] != null && OBF_21448[i].OBF_17789 == OBF_11841)
			{
				if (OBF_21448[i].OBF_17789 == OBF_4183.OBF_31536)
				{
					OBF_11550(OBF_21448[i]);
				}
				OBF_18803.Add(OBF_21448[i]);
				OBF_21448[i] = null;
				return true;
			}
		}
		return false;
	}

	public OBF_18294 OBF_7722()
	{
		OBF_18294 OBF_18295 = new OBF_18294
		{
			OBF_9822 = OBF_10434,
			OBF_7012 = OBF_7012,
			OBF_33463 = OBF_4183.OBF_15940.OBF_24581(OBF_29413),
			OBF_33828 = OBF_28478,
			OBF_13459 = OBF_8060(),
			OBF_14677 = OBF_14677?.OBF_23089()
		};
		for (int i = 0; i < OBF_21448.Length; i++)
		{
			OBF_26401 OBF_26402 = OBF_21448[i];
			if (OBF_26402 == null)
			{
				OBF_18295.OBF_21448.Add(null);
				continue;
			}
			OBF_18295.OBF_21448.Add(OBF_26402.OBF_7722());
			OBF_18295.OBF_25811 += OBF_26402.OBF_10131();
		}
		return OBF_18295;
	}

	public bool OBF_21903()
	{
		return OBF_21448.Any((OBF_26401 x) => x != null && !x.OBF_8462());
	}

	public OBF_26401 OBF_11356(short OBF_11841)
	{
		return OBF_18803.FirstOrDefault((OBF_26401 x) => x != null && x.OBF_17789 == OBF_11841);
	}

	public OBF_26401 OBF_21373(short OBF_11841)
	{
		return OBF_21448.Concat(OBF_18803).FirstOrDefault((OBF_26401 x) => x != null && x.OBF_17789 == OBF_11841);
	}

	public OBF_26401 OBF_24661(short OBF_11841)
	{
		return OBF_21448.FirstOrDefault((OBF_26401 x) => x != null && !x.OBF_8462() && x.OBF_17789 == OBF_11841);
	}

	public OBF_1390 OBF_23089()
	{
		return new OBF_1390
		{
			OBF_24415 = OBF_12662,
			OBF_21072 = OBF_21072,
			OBF_3507 = OBF_17693.Select((OBF_26401 unit) => unit.OBF_23089()).ToList(),
			OBF_20497 = OBF_18803.Select((OBF_26401 unit) => unit.OBF_23089()).ToList(),
			OBF_33033 = OBF_33033,
			OBF_11544 = OBF_11544,
			OBF_33828 = OBF_28478,
			OBF_13459 = OBF_8060(),
			OBF_32982 = OBF_9425,
			OBF_14677 = OBF_14677?.OBF_23089(),
			OBF_31934 = OBF_8190
		};
	}

	public bool OBF_33864(OBF_15856 OBF_4183, OBF_26401 OBF_11162)
	{
		if (!OBF_19106(OBF_11162.OBF_21762, OBF_11162))
		{
			return false;
		}
		OBF_4710(OBF_4183, OBF_11162);
		OBF_33033.Add(OBF_11162.OBF_2853);
		return true;
	}

	public bool OBF_26334(OBF_15856 OBF_4183, int OBF_23581, OBF_26401 OBF_11162)
	{
		if (!OBF_19106(OBF_23581, OBF_11162))
		{
			return false;
		}
		OBF_4710(OBF_4183, OBF_11162);
		return true;
	}

	public bool OBF_23248(OBF_15856 OBF_4183, OBF_26401 OBF_11162)
	{
		if (OBF_11162.OBF_21762 < 0 || OBF_11162.OBF_21762 >= OBF_21448.Length)
		{
			return false;
		}
		if (OBF_21448[OBF_11162.OBF_21762] != null)
		{
			return false;
		}
		OBF_21448[OBF_11162.OBF_21762] = OBF_11162;
		OBF_11162.OBF_18170();
		OBF_7012 = OBF_21448.Sum((OBF_26401 x) => x?.OBF_2758() ?? 0);
		OBF_18803.Remove(OBF_11162);
		return true;
	}

	public bool OBF_1624(OBF_15856 OBF_4183, OBF_26401 OBF_11162)
	{
		if (OBF_11162.OBF_21762 < 0 || OBF_11162.OBF_21762 >= OBF_21448.Length)
		{
			return false;
		}
		if (OBF_21448[OBF_11162.OBF_21762] != null)
		{
			return false;
		}
		OBF_21448[OBF_11162.OBF_21762] = OBF_11162;
		OBF_11162.OBF_18170();
		OBF_11162.OBF_8663();
		OBF_7012 = OBF_21448.Sum((OBF_26401 x) => x?.OBF_2758() ?? 0);
		return true;
	}

	public void OBF_8207()
	{
		OBF_5014 = true;
	}

	public void OBF_28573()
	{
		OBF_26401[] array = OBF_21448;
		foreach (OBF_26401 OBF_26402 in array)
		{
			if (OBF_26402 != null)
			{
				OBF_4710(OBF_4183, OBF_26402);
			}
		}
	}

	public void OBF_14645(int OBF_20577)
	{
		OBF_28478 += OBF_20577;
		if (OBF_28478 > OBF_26925.OBF_20393.OBF_14359.OBF_27707)
		{
			OBF_28478 = OBF_26925.OBF_20393.OBF_14359.OBF_27707;
		}
	}

	public void OBF_3706(int OBF_20577)
	{
		OBF_28478 -= OBF_20577;
		if (OBF_28478 < 0)
		{
			OBF_28478 = 0;
		}
	}

	public int OBF_8060()
	{
		OBF_26401 OBF_26402 = OBF_24661(OBF_4183.OBF_31536);
		if (OBF_26402 == null)
		{
			return 0;
		}
		return OBF_26402.OBF_8846?.OBF_1295 ?? 0;
	}

	public OBF_26401 OBF_21445(int OBF_14900)
	{
		OBF_26401 OBF_26402 = null;
		foreach (OBF_26401 item in OBF_17693.Where((OBF_26401 x) => x.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_SHARE) > 0 && x.OBF_17789 != OBF_14900))
		{
			if (OBF_26402 == null)
			{
				OBF_26402 = item;
			}
			else if (OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_SHARE) < item.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_SHARE))
			{
				OBF_26402 = item;
			}
			else if (OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_SHARE) == item.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_SHARE))
			{
				OBF_26401 OBF_26403 = OBF_14603(OBF_26402, item);
				if (OBF_26403 != null)
				{
					OBF_26402 = OBF_26403;
				}
			}
		}
		return OBF_26402;
	}

	public OBF_26401 OBF_14603(OBF_26401 OBF_15069, OBF_26401 OBF_31136)
	{
		if (OBF_15069 == null || OBF_31136 == null)
		{
			return null;
		}
		if (OBF_4183.OBF_3340(OBF_15069.OBF_21762))
		{
			if (OBF_4183.OBF_3340(OBF_31136.OBF_21762))
			{
				if (OBF_15069.OBF_21762 > OBF_31136.OBF_21762)
				{
					return OBF_31136;
				}
				return OBF_15069;
			}
			return OBF_15069;
		}
		if (OBF_4183.OBF_3340(OBF_31136.OBF_21762))
		{
			return OBF_31136;
		}
		return null;
	}

	public void OBF_26025(int OBF_20577)
	{
		if (OBF_14677 != null && OBF_14677.OBF_17789 != 0 && OBF_20577 > 0)
		{
			OBF_14677.OBF_26931(OBF_20577);
		}
	}

	public void OBF_29245()
	{
		if (OBF_14677 != null && OBF_14677.OBF_17789 != 0)
		{
			OBF_14677.OBF_32728();
		}
	}

	public void OBF_5039(int OBF_20577)
	{
		if (OBF_20577 < 0)
		{
			Log.Error($"[SetNovaForceforDebug] novaForce 설정 값은 0 이상이어야 합니다. value:{ഉഋഅഌഉഅഈആഊഉഈഈഅഌഌ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\BattleTeams\\BattleTeam.cs", 390);
		}
		else
		{
			OBF_28478 = OBF_20577;
		}
	}

	public bool OBF_29300(int OBF_20577)
	{
		if (OBF_14677 == null || OBF_14677.OBF_17789 == 0)
		{
			return false;
		}
		OBF_26025(OBF_20577);
		return true;
	}

	public bool OBF_26188(int OBF_5708)
	{
		if (OBF_14677 == null || OBF_14677.OBF_17789 == 0)
		{
			return false;
		}
		OBF_14677.OBF_31716.OBF_5708 = Math.Clamp(OBF_5708, 1, 10);
		return true;
	}

	public OBF_30145 OBF_25057(int OBF_32351, int OBF_5708)
	{
		OBF_14677 = null;
		if (OBF_32351 == 0)
		{
			if (OBF_4183.OBF_1423.Any((OBF_26126 injector) => injector is OBF_2798))
			{
				OBF_4183.OBF_23612(typeof(OBF_2798));
			}
			return OBF_30145.NEC_OK;
		}
		OBF_33780 OBF_33781 = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_33780>>().OBF_10454(OBF_32351);
		if (OBF_33781 == null)
		{
			return OBF_30145.NEC_FAIL_BATTLE_INVALID_ORBITAL_SKILL_ID;
		}
		if (OBF_5708 < 1 || OBF_5708 > 10)
		{
			return OBF_30145.NEC_FAIL_BATTLE_INVALID_ORBITAL_SKILL_LEVEL;
		}
		OBF_14677 = new OBF_26964(OBF_4183, OBF_4183.OBF_8656(), OBF_33781, OBF_5708, OBF_12662);
		return OBF_30145.NEC_OK;
	}

	public void OBF_19513(bool OBF_2379)
	{
		OBF_23249 = OBF_2379;
	}

	public OBF_30145 OBF_9028(OBF_26401 OBF_0648)
	{
		if (OBF_14677 == null)
		{
			return OBF_30145.NEC_FAIL_BATTLE_NOT_HAVE_ORBITAL_SKILL_ID;
		}
		if (OBF_14677.OBF_31716.OBF_12884 == 0)
		{
			return OBF_30145.NEC_FAIL_BATTLE_NOT_HAVE_ORBITAL_SKILL_ID;
		}
		if (OBF_4183.OBF_24707)
		{
			return OBF_30145.NEC_FAIL_BATTLE_ALREADY_HAVE_BREAK_SKILL_INJECTOR;
		}
		if (OBF_14677.OBF_30945 == null)
		{
			return OBF_30145.NEC_FAIL_BATTLE_INVALID_ORBITAL_SKILL_TEMPLET;
		}
		if (OBF_14677.OBF_7899 > 0)
		{
			return OBF_30145.NEC_FAIL_BATTLE_ORBITAL_SKILL_COOLTURN;
		}
		if (OBF_9425 < OBF_14677.OBF_17447.OBF_10011)
		{
			return OBF_30145.NEC_FAIL_BATTLE_NOT_ENOUGH_ORBITAL_POINT;
		}
		if (OBF_0648.OBF_30294 != OBF_12662)
		{
			return OBF_30145.NEC_FAIL_BATTLE_INVALID_ORBITAL_TEAM_TYPE;
		}
		if (OBF_0648.OBF_30043.OBF_18206(OBF_11552.Aggro))
		{
			return OBF_30145.NEC_FAIL_BUFF_AGGRO;
		}
		if (OBF_0648.OBF_30043.OBF_18206(OBF_11552.Stun))
		{
			return OBF_30145.NEC_FAIL_BUFF_STUN;
		}
		if (OBF_0648.OBF_30043.OBF_18206(OBF_11552.Sleep))
		{
			return OBF_30145.NEC_FAIL_BUFF_SLEEP;
		}
		return OBF_30145.NEC_OK;
	}

	public void OBF_24290(OBF_11611.OBF_28618 OBF_26324)
	{
		OBF_10434 = OBF_26324;
	}

	public void OBF_16570(OBF_11611.OBF_20984 OBF_18013)
	{
		OBF_31509.Add(OBF_18013);
	}

	private bool OBF_19106(int OBF_23581, OBF_26401 OBF_11162)
	{
		if (OBF_23581 < 0 || OBF_23581 >= OBF_21448.Length)
		{
			return false;
		}
		if (OBF_21448[OBF_23581] != null)
		{
			return false;
		}
		OBF_21448[OBF_23581] = OBF_11162;
		return true;
	}

	private void OBF_11586(OBF_26964 OBF_11162)
	{
		OBF_14677 = OBF_11162;
	}

	private void OBF_4710(OBF_15856 OBF_4183, OBF_26401 OBF_11162)
	{
		OBF_11162.OBF_18170();
		OBF_4183.OBF_34218(OBF_11162);
		OBF_7012 = OBF_21448.Sum((OBF_26401 x) => x?.OBF_2758() ?? 0);
	}

	private void OBF_11550(OBF_26401 OBF_26377)
	{
		OBF_26377.OBF_29795.OBF_28002(0);
		OBF_26377.OBF_25618();
	}
}
public interface OBF_11801
{
	int OBF_32505 { get; }

	OBF_30025 OBF_3418 { get; }

	OBF_26401 OBF_33653(OBF_15856 OBF_4183, int OBF_23581, OBF_3715 OBF_24415, bool OBF_23133);

	OBF_26964 OBF_11493(OBF_15856 OBF_4183, OBF_3715 OBF_24415);
}
public sealed class OBF_26401 : OBF_14880, OBF_17725, OBF_11874
{
	[CompilerGenerated]
	private sealed class OBF_5807
	{
		public int sePotenId;

		internal bool OBF_4841(OBF_14766 e)
		{
			return e.OBF_17769 == sePotenId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_19378
	{
		public bool afterActiveSkillSe;

		public Func<OBF_7296, bool> <>9__0;

		internal bool OBF_30149(OBF_7296 e)
		{
			return e.OBF_12050 == afterActiveSkillSe;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OBF_11755
	{
		public OBF_26401 <>4__this;

		public OBF_27980 damageSyncData;
	}

	[CompilerGenerated]
	private sealed class OBF_14133
	{
		public OBF_7296 targetTemplet;

		internal bool OBF_21173(OBF_7296 e)
		{
			return e.OBF_28661 == targetTemplet.OBF_28661;
		}
	}

	private readonly OBF_15856 OBF_4183;

	private readonly OBF_10359? OBF_8442;

	private readonly OBF_33732? OBF_24873;

	private readonly int[] OBF_5708 = new int[EnumUtil<OBF_11611.OBF_20984>.Count];

	private readonly List<OBF_24507> OBF_14236 = new List<OBF_24507>();

	private readonly List<OBF_14766> OBF_16992 = new List<OBF_14766>();

	private readonly OBF_14243 OBF_2968 = new OBF_14243();

	private readonly List<OBF_13437> OBF_18391 = new List<OBF_13437>();

	private readonly OBF_14243 OBF_27882 = new OBF_14243();

	private readonly List<OBF_8254> OBF_26458 = new List<OBF_8254>();

	private readonly OBF_4283?[] OBF_31363 = new OBF_4283[EnumUtil<OBF_11611.OBF_20984>.Count];

	private readonly OBF_19370 OBF_28809 = new OBF_19370();

	private readonly List<int> OBF_27264 = new List<int>();

	private readonly HashSet<short> OBF_29865 = new HashSet<short>();

	private readonly List<OBF_23711> OBF_21232 = new List<OBF_23711>();

	private readonly List<OBF_7296> OBF_13570 = new List<OBF_7296>();

	private readonly OBF_14243 OBF_15177 = new OBF_14243();

	private OBF_14243 OBF_1830 = new OBF_14243();

	private OBF_11669 OBF_19050;

	private OBF_7558 OBF_3627 = new OBF_7558();

	private int OBF_29834;

	private List<double> OBF_29751 = new List<double>();

	private bool OBF_22203;

	private short OBF_16338;

	private short OBF_17208;

	public OBF_24418 OBF_17447 { get; private set; }

	public OBF_31851 OBF_9710 { get; }

	public OBF_31465 OBF_17149 => OBF_9710.OBF_17149;

	public short OBF_17789 { get; }

	public bool OBF_26892 { get; private set; }

	public bool OBF_16264 { get; }

	public bool OBF_17317 { get; }

	public bool OBF_13239 { get; }

	public int OBF_4699 { get; }

	public bool OBF_32844 => OBF_24873 != null;

	public bool OBF_19427 => OBF_29795.OBF_17403 > 0;

	public OBF_11611.OBF_27492 OBF_5793 => OBF_17447.OBF_5793;

	public OBF_11611.OBF_20984 OBF_29888 { get; private set; }

	public OBF_31445 OBF_30043 => OBF_2308.OBF_30043;

	public short OBF_20678 { get; private set; }

	public OBF_4283? OBF_30945 => OBF_31363[(int)OBF_29888];

	public int OBF_2853 => OBF_17447.OBF_2853;

	public int OBF_21762 { get; }

	public OBF_3715 OBF_30294 { get; }

	public IReadOnlyList<int> OBF_26344 => OBF_27264;

	public IEnumerable<short> OBF_14254 => OBF_29865;

	public List<OBF_23711> OBF_17330 => OBF_21232;

	public OBF_23711 OBF_28743 { get; private set; }

	public OBF_23332 OBF_2308 { get; }

	public OBF_25477? OBF_8846 { get; }

	public OBF_17939 OBF_22121 { get; }

	public OBF_19370 OBF_29795 => OBF_28809;

	public int OBF_26100 { get; private set; }

	public string OBF_26877 => $"{ഌഅആഇഇഊഋഌഉഅഋആഊഅആ.ToString()[0]}{ഊഅഇഈആഌഉഊഉഌഊഉഌഌഌ}";

	public OBF_31375 OBF_13679 { get; }

	public OBF_11611.OBF_6635 OBF_22162 { get; }

	public OBF_34504 OBF_4220 { get; }

	public int OBF_21963 { get; private set; }

	public int OBF_25277 { get; }

	public int OBF_3415 { get; }

	public int OBF_29454 { get; }

	public int OBF_5359 { get; }

	public IReadOnlyList<int> OBF_11564 => OBF_5708;

	public IReadOnlyList<OBF_24507> OBF_23895 => OBF_14236;

	public IEnumerable<OBF_14766> OBF_19490 => OBF_16992;

	public int OBF_11376 => OBF_29834;

	public IReadOnlyList<double> OBF_14365 => OBF_29751;

	public bool OBF_8962 => OBF_22203;

	public short OBF_14585 => OBF_16338;

	public short OBF_4064 => OBF_17208;

	public OBF_22986 OBF_1956 { get; }

	public OBF_26401(OBF_28062 OBF_4183, OBF_10359 OBF_8442, int OBF_25215, bool OBF_17058, OBF_3715 OBF_24415)
	{
		<OBF_29321>k__BackingField = -1;
		<OBF_15039>k__BackingField = new OBF_22986();
		base..ctor();
		this.OBF_4183 = OBF_4183;
		<OBF_26775>k__BackingField = OBF_4183.OBF_8656();
		OBF_17447 = OBF_8442.OBF_15460;
		<OBF_31903>k__BackingField = OBF_8442.OBF_15460.OBF_4382;
		<OBF_31943>k__BackingField = OBF_34504.Normal;
		OBF_21963 = ((OBF_8442.OBF_21963 > 0) ? OBF_8442.OBF_21963 : OBF_25215);
		<OBF_7108>k__BackingField = new OBF_31375();
		<OBF_17632>k__BackingField = OBF_8442.OBF_22162;
		<OBF_34426>k__BackingField = OBF_24415;
		<OBF_30532>k__BackingField = OBF_8442.OBF_4704;
		OBF_26892 = false;
		<OBF_14884>k__BackingField = OBF_17058;
		<OBF_29759>k__BackingField = OBF_8442.OBF_17317;
		<OBF_22605>k__BackingField = OBF_8442.OBF_13239;
		<OBF_1462>k__BackingField = OBF_8442.OBF_4699;
		this.OBF_8442 = OBF_8442;
		foreach (OBF_11611.OBF_20984 value in EnumUtil<OBF_11611.OBF_20984>.GetValues())
		{
			int num = (int)value;
			OBF_4283 OBF_4284 = OBF_17447.OBF_29680(value);
			OBF_31363[num] = OBF_4284;
			OBF_5708[num] = ((OBF_4284 != null) ? 1 : 0);
		}
		<OBF_26360>k__BackingField = new OBF_23332(this, OBF_4183);
		<OBF_25885>k__BackingField = new OBF_17939(this, OBF_4183.OBF_28167);
		if ((OBF_17447.OBF_3065 == OBF_33029.OBF_2010.NUT_SAVIOR || OBF_17447.OBF_3065 == OBF_33029.OBF_2010.NUT_MERCENARY) && OBF_17447.OBF_17136 != null && OBF_4183.OBF_16270.OBF_32529)
		{
			<OBF_13269>k__BackingField = new OBF_25477(this, OBF_17447.OBF_17136, OBF_4183.OBF_28167);
		}
	}

	public OBF_26401(OBF_15856 OBF_4183, OBF_24418 OBF_12034, OBF_31851 OBF_20044, OBF_8301 OBF_22398, OBF_3715 OBF_24415, int OBF_9755, bool OBF_4891, bool OBF_17058, bool OBF_25819, bool OBF_0456, int OBF_16556, IReadOnlyList<OBF_7099> OBF_28428)
	{
		<OBF_29321>k__BackingField = -1;
		<OBF_15039>k__BackingField = new OBF_22986();
		base..ctor();
		this.OBF_4183 = OBF_4183;
		<OBF_26775>k__BackingField = OBF_4183.OBF_8656();
		OBF_17447 = OBF_12034;
		<OBF_31903>k__BackingField = OBF_20044;
		<OBF_31943>k__BackingField = OBF_22398.OBF_21638;
		OBF_21963 = OBF_22398.OBF_9686;
		<OBF_21897>k__BackingField = OBF_22398.OBF_1675;
		<OBF_31980>k__BackingField = OBF_22398.OBF_7206;
		<OBF_26683>k__BackingField = OBF_22398.OBF_0883;
		<OBF_22139>k__BackingField = OBF_22398.OBF_30657;
		OBF_5708 = OBF_22398.OBF_5708.ToArray();
		<OBF_7108>k__BackingField = new OBF_31375(OBF_22398.OBF_23887);
		OBF_16992 = OBF_22398.OBF_16992;
		OBF_14236 = OBF_22398.OBF_14236;
		OBF_2968 = new OBF_14243(OBF_22398.OBF_2968);
		<OBF_17632>k__BackingField = OBF_17447.OBF_22162;
		<OBF_34426>k__BackingField = OBF_24415;
		<OBF_30532>k__BackingField = OBF_9755;
		OBF_26892 = OBF_4891;
		<OBF_14884>k__BackingField = OBF_17058;
		<OBF_29759>k__BackingField = OBF_25819;
		<OBF_22605>k__BackingField = OBF_0456;
		<OBF_1462>k__BackingField = OBF_16556;
		foreach (OBF_11611.OBF_20984 value in EnumUtil<OBF_11611.OBF_20984>.GetValues())
		{
			int num = (int)value;
			OBF_31363[num] = OBF_17447.OBF_29680(value);
		}
		<OBF_26360>k__BackingField = new OBF_23332(this, OBF_4183);
		<OBF_25885>k__BackingField = new OBF_17939(this, OBF_4183.OBF_28167);
		if ((OBF_17447.OBF_3065 == OBF_33029.OBF_2010.NUT_SAVIOR || OBF_17447.OBF_3065 == OBF_33029.OBF_2010.NUT_MERCENARY) && OBF_17447.OBF_17136 != null && OBF_4183.OBF_16270.OBF_32529)
		{
			<OBF_13269>k__BackingField = new OBF_25477(this, OBF_17447.OBF_17136, OBF_4183.OBF_28167);
		}
		OBF_2543(OBF_28428);
	}

	public OBF_26401(OBF_15856 OBF_4183, OBF_24418 OBF_12034, OBF_31851 OBF_20044, OBF_8301 OBF_22398, OBF_3715 OBF_24415, int OBF_9755, bool OBF_4891, bool OBF_17058, bool OBF_25819, bool OBF_0456, int OBF_16556, IReadOnlyList<OBF_7099> OBF_28428, OBF_22986 OBF_26577)
		: this(OBF_4183, OBF_12034, OBF_20044, OBF_22398, OBF_24415, OBF_9755, OBF_4891, OBF_17058, OBF_25819, OBF_0456, OBF_16556, OBF_28428)
	{
		<OBF_15039>k__BackingField = OBF_26577;
	}

	public OBF_26401(OBF_15856 OBF_4183, OBF_33732 OBF_24873, int OBF_25215, bool OBF_17058, OBF_3715 OBF_24415)
	{
		<OBF_29321>k__BackingField = -1;
		<OBF_15039>k__BackingField = new OBF_22986();
		base..ctor();
		this.OBF_4183 = OBF_4183;
		<OBF_26775>k__BackingField = OBF_4183.OBF_8656();
		OBF_17447 = OBF_24873.OBF_15460;
		<OBF_31903>k__BackingField = OBF_24873.OBF_15460.OBF_4382;
		<OBF_31943>k__BackingField = OBF_34504.Normal;
		OBF_21963 = ((OBF_24873.OBF_21963 > 0) ? OBF_24873.OBF_21963 : OBF_25215);
		<OBF_7108>k__BackingField = new OBF_31375();
		<OBF_17632>k__BackingField = OBF_24873.OBF_22162;
		<OBF_34426>k__BackingField = OBF_24415;
		<OBF_30532>k__BackingField = OBF_24873.OBF_4704;
		OBF_26892 = false;
		<OBF_14884>k__BackingField = OBF_17058;
		<OBF_29759>k__BackingField = false;
		OBF_8442 = null;
		this.OBF_24873 = OBF_24873;
		foreach (OBF_11611.OBF_20984 value in EnumUtil<OBF_11611.OBF_20984>.GetValues())
		{
			int num = (int)value;
			OBF_4283 OBF_4284 = OBF_17447.OBF_29680(value);
			OBF_31363[num] = OBF_4284;
			OBF_5708[num] = ((OBF_4284 != null) ? 1 : 0);
		}
		<OBF_26360>k__BackingField = new OBF_23332(this, OBF_4183);
		<OBF_25885>k__BackingField = new OBF_17939(this, OBF_4183.OBF_28167);
		if ((OBF_17447.OBF_3065 == OBF_33029.OBF_2010.NUT_SAVIOR || OBF_17447.OBF_3065 == OBF_33029.OBF_2010.NUT_MERCENARY) && OBF_17447.OBF_17136 != null && OBF_4183.OBF_16270.OBF_32529)
		{
			<OBF_13269>k__BackingField = new OBF_25477(this, OBF_17447.OBF_17136, OBF_4183.OBF_28167);
		}
	}

	public void OBF_18913(int OBF_23420)
	{
		OBF_27264.Add(OBF_23420);
	}

	public void OBF_18170()
	{
		OBF_16123(OBF_11611.OBF_20984.NSI_INVALID);
		OBF_29795.OBF_6346();
		OBF_1654();
		foreach (OBF_8141 item in from OBF_31323 in OBF_4183.OBF_21605.Concat(OBF_4183.OBF_1423)
			select OBF_31323.OBF_24995(this))
		{
			if (item != null)
			{
				OBF_3797(item);
			}
		}
		if (OBF_8442 != null)
		{
			if (OBF_8442.OBF_10146)
			{
				OBF_3640();
			}
			else
			{
				OBF_29020();
			}
			if (OBF_8442.OBF_4614)
			{
				OBF_28809.OBF_9378(OBF_11611.OBF_20984.NSI_SKILL_2_SPECIAL, 0);
			}
			if (OBF_8442.OBF_9138)
			{
				OBF_28809.OBF_9378(OBF_11611.OBF_20984.NSI_SKILL_3_HYPER, 0);
			}
		}
		OBF_32696(OBF_11611.OBF_9158.NSEAT_AFTER_SPAWN);
		OBF_16555();
		OBF_11509();
		OBF_26100 = RandomGenerator.Next(10000);
		OBF_4183.OBF_14776.OBF_8357(OBF_4183, this);
	}

	public void OBF_8663()
	{
		if (OBF_24873 != null)
		{
			if (OBF_24873.OBF_10146)
			{
				OBF_3640();
			}
			else
			{
				OBF_29020();
			}
			if (OBF_24873.OBF_4614)
			{
				OBF_28809.OBF_9378(OBF_11611.OBF_20984.NSI_SKILL_2_SPECIAL, 0);
			}
			if (OBF_24873.OBF_9138)
			{
				OBF_28809.OBF_9378(OBF_11611.OBF_20984.NSI_SKILL_3_HYPER, 0);
			}
		}
	}

	public OBF_7558 OBF_14215()
	{
		return OBF_3627.DeepCopy();
	}

	public int OBF_14897(OBF_11611.OBF_27739 OBF_20499)
	{
		return OBF_1830.OBF_18206(OBF_20499);
	}

	public void OBF_13352()
	{
		OBF_29865.Clear();
		OBF_21232.Clear();
		OBF_28743 = OBF_23711.Evade;
		OBF_27264.Clear();
		OBF_2308.OBF_25524();
	}

	public void OBF_4523()
	{
		OBF_32696(OBF_11611.OBF_9158.NSEAT_TURN_START);
	}

	public void OBF_29218(int OBF_10958)
	{
		if (OBF_29795.OBF_15541 > 10000)
		{
			OBF_29795.OBF_28002(OBF_29795.OBF_15541 - 10000);
		}
		OBF_2308.OBF_2626(OBF_10958, OBF_31761: false);
		OBF_25618();
		OBF_32696(OBF_11611.OBF_9158.NSEAT_TURN_END);
	}

	public void OBF_29266(OBF_27177 OBF_30129)
	{
		OBF_32696(OBF_11611.OBF_9158.NSEAT_SKILL_START);
		if (OBF_30129 != null)
		{
			OBF_4183.OBF_20837(OBF_11611.OBF_28618.SKILL_START, OBF_30129, null, null);
		}
	}

	public void OBF_32696(OBF_11611.OBF_9158 OBF_8053)
	{
		OBF_4183.OBF_20607(this, OBF_8053);
	}

	public void OBF_25618()
	{
		OBF_29795.OBF_25618();
	}

	public void OBF_10177(int OBF_20577, OBF_11611.OBF_20984 OBF_32146)
	{
		if (OBF_20577 < 0)
		{
			return;
		}
		if (OBF_32146 >= OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK && OBF_32146 <= OBF_11611.OBF_20984.NSI_SKILL_4)
		{
			OBF_33208(OBF_20577, OBF_32146);
		}
		else if (OBF_32146 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			for (int i = 1; i <= 4; i++)
			{
				OBF_11611.OBF_20984 OBF_32147 = (OBF_11611.OBF_20984)i;
				OBF_33208(OBF_20577, OBF_32147);
			}
		}
	}

	public void OBF_26555(int OBF_20577, OBF_11611.OBF_20984 OBF_32146)
	{
		if (OBF_20577 < 0)
		{
			return;
		}
		if (OBF_32146 >= OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK && OBF_32146 <= OBF_11611.OBF_20984.NSI_SKILL_4)
		{
			OBF_21751(OBF_20577, OBF_32146);
		}
		else if (OBF_32146 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			for (int i = 1; i <= 4; i++)
			{
				OBF_11611.OBF_20984 OBF_32147 = (OBF_11611.OBF_20984)i;
				OBF_21751(OBF_20577, OBF_32147);
			}
		}
	}

	public bool OBF_21545()
	{
		if (OBF_10131() > 0)
		{
			return OBF_29795.OBF_0728 != OBF_11611.OBF_14669.NUPS_DIE;
		}
		return false;
	}

	public bool OBF_16098()
	{
		if (OBF_10131() <= 0 && !OBF_2308.OBF_29351.Any((OBF_17715 e) => e is OBF_3518 OBF_3519 && OBF_3519.OBF_33714 > 0) && OBF_29795.OBF_0728 != OBF_11611.OBF_14669.NUPS_DIE)
		{
			return true;
		}
		return false;
	}

	public bool OBF_8462()
	{
		if (OBF_10131() <= 0)
		{
			return OBF_29795.OBF_0728 == OBF_11611.OBF_14669.NUPS_DIE;
		}
		return false;
	}

	public void OBF_19056(OBF_26401 OBF_7058)
	{
		OBF_29865.Add(OBF_7058.OBF_17789);
	}

	public OBF_26401 OBF_5315()
	{
		return OBF_4183.OBF_24661(OBF_20678);
	}

	public OBF_31908 OBF_26082()
	{
		return new OBF_31908
		{
			OBF_9755 = OBF_21762,
			OBF_11841 = OBF_17789,
			OBF_24951 = OBF_17447.OBF_2853,
			OBF_9686 = OBF_21963,
			OBF_5733 = OBF_10131(),
			OBF_15570 = OBF_2758(),
			OBF_21529 = OBF_8462(),
			OBF_0723 = OBF_26458,
			OBF_27296 = OBF_22162
		};
	}

	public void OBF_9073(int OBF_12467)
	{
		OBF_22345().OBF_12467 += OBF_12467;
	}

	public OBF_6825 OBF_7722()
	{
		return OBF_29795.OBF_23089(OBF_17789, OBF_21762, OBF_2308, OBF_8846, OBF_1830, OBF_31363);
	}

	public OBF_17017 OBF_23089()
	{
		return new OBF_17017
		{
			OBF_21638 = OBF_4220,
			OBF_24951 = OBF_2853,
			OBF_9686 = OBF_21963,
			OBF_1675 = OBF_25277,
			OBF_7206 = OBF_3415,
			OBF_0883 = OBF_29454,
			OBF_30657 = OBF_5359,
			OBF_5708 = OBF_11564.ToList(),
			OBF_14236 = OBF_23895.ToList(),
			OBF_23887 = OBF_13679.OBF_23089(),
			OBF_16992 = OBF_19490.ToList(),
			OBF_11841 = OBF_17789,
			OBF_4891 = OBF_26892,
			OBF_25819 = OBF_17317,
			OBF_0456 = OBF_13239,
			OBF_17058 = OBF_16264,
			OBF_31624 = OBF_30294,
			OBF_20741 = OBF_27882.OBF_23089(),
			OBF_2968 = OBF_2968.OBF_23089(),
			OBF_26577 = OBF_1956,
			OBF_27296 = OBF_22162,
			OBF_16556 = OBF_4699,
			OBF_24867 = OBF_32844,
			OBF_20072 = OBF_9710.OBF_8328
		};
	}

	public bool OBF_16165()
	{
		return OBF_2308.OBF_21146(OBF_11552.Aggro) != null;
	}

	public int OBF_2758()
	{
		return OBF_14897(OBF_11611.OBF_27739.NST_HP);
	}

	public float OBF_1455()
	{
		float num = OBF_2758();
		if (num.IsNearlyZero())
		{
			return 0f;
		}
		return (float)OBF_10131() / num;
	}

	public void OBF_26934(int OBF_12467)
	{
		int num = OBF_10131();
		num += OBF_12467;
		if (num > OBF_2758())
		{
			num = OBF_2758();
		}
		OBF_29795.OBF_6552(num);
	}

	public void OBF_1654()
	{
		bool OBF_20116 = OBF_4183.OBF_24929 == OBF_4416.NBT_PVE_JOURNEY && OBF_30294 == OBF_3715.Ateam;
		OBF_11669 OBF_11670 = OBF_11669.OBF_33596(this, OBF_20116);
		if (OBF_11670 == null)
		{
			Log.Error($"UpdateFinalStat: 스텟 계산에 필요한 값을 생성하지 못했\ufffd\ufffd\ufffd니다. unitId:{അഊഇഉഋആആഇഊഈഅഊഈഇഇ} objectId:{ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\BattleUnit\\NKMBattleUnit.cs", 647);
			return;
		}
		OBF_19050 = OBF_11670;
		OBF_11442();
	}

	public bool OBF_18862()
	{
		if (!OBF_30043.OBF_0944())
		{
			return OBF_28809.OBF_0728 == OBF_11611.OBF_14669.NUPS_DIE;
		}
		return true;
	}

	public int OBF_10131()
	{
		return OBF_28809.OBF_11883;
	}

	public int OBF_26149(OBF_11611.OBF_20984 OBF_18013)
	{
		return OBF_28809.OBF_7899[(int)OBF_18013];
	}

	public override string ToString()
	{
		return $"[{ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ}/{ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}] {ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ}";
	}

	public OBF_30145 OBF_10902(OBF_11611.OBF_20984 OBF_18013)
	{
		OBF_4283 OBF_4284 = OBF_31363[(int)OBF_18013];
		if (OBF_4284 == null)
		{
			return OBF_30145.NEC_FAIL_BATTLE_SKILL_TEMPLET_INVALID;
		}
		if (OBF_4284.OBF_29878 != OBF_11611.OBF_22077.NST_ACTIVE)
		{
			return OBF_30145.NEC_FAIL_BATTLE_SKILL_NOT_ACTIVE;
		}
		if (OBF_30043.OBF_18206(OBF_11552.Silence) && OBF_18013 != OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK)
		{
			return OBF_30145.NEC_FAIL_BUFF_SILENCE;
		}
		return OBF_12752(OBF_18013);
	}

	public OBF_30145 OBF_19382(OBF_11611.OBF_20984 OBF_18013)
	{
		OBF_4283 OBF_4284 = OBF_31363[(int)OBF_18013];
		if (OBF_4284 == null)
		{
			return OBF_30145.NEC_FAIL_BATTLE_SKILL_TEMPLET_INVALID;
		}
		if (OBF_4284.OBF_29878 != OBF_11611.OBF_22077.NST_REACT)
		{
			return OBF_30145.NEC_FAIL_BATTLE_SKILL_NOT_REACT;
		}
		if (OBF_30043.OBF_18206(OBF_11552.DisableReactSkill))
		{
			return OBF_30145.NEC_FAIL_BUFF_DISABLE_REACT_SKILL;
		}
		OBF_30145 OBF_30146 = OBF_12752(OBF_18013);
		if (OBF_30146 != OBF_30145.NEC_OK)
		{
			return OBF_30146;
		}
		return OBF_30145.NEC_OK;
	}

	public OBF_30145 OBF_22543(OBF_11611.OBF_20984 OBF_18013)
	{
		OBF_4283 OBF_4284 = OBF_31363[(int)OBF_18013];
		if (OBF_4284 == null)
		{
			return OBF_30145.NEC_FAIL_BATTLE_SKILL_TEMPLET_INVALID;
		}
		if (OBF_4284.OBF_29878 == OBF_11611.OBF_22077.NST_PASSIVE || OBF_4284.OBF_29878 == OBF_11611.OBF_22077.NST_UNIQUE_PASSIVE)
		{
			return OBF_30145.NEC_FAIL_BATTLE_SKILL_NOT_ENFORCE;
		}
		OBF_30145 OBF_30146 = OBF_12752(OBF_18013);
		if (OBF_30146 != OBF_30145.NEC_FAIL_SKILL_IN_COOL_DOWN && OBF_30146 != OBF_30145.NEC_OK)
		{
			return OBF_30146;
		}
		return OBF_30145.NEC_OK;
	}

	public OBF_30145 OBF_32529()
	{
		if (OBF_30043.OBF_18206(OBF_11552.Aggro))
		{
			return OBF_30145.NEC_FAIL_BUFF_AGGRO;
		}
		if (OBF_30043.OBF_18206(OBF_11552.Stun))
		{
			return OBF_30145.NEC_FAIL_BUFF_STUN;
		}
		if (OBF_30043.OBF_18206(OBF_11552.Sleep))
		{
			return OBF_30145.NEC_FAIL_BUFF_SLEEP;
		}
		return OBF_30145.NEC_OK;
	}

	public OBF_30145 OBF_19428()
	{
		if (OBF_30043.OBF_18206(OBF_11552.Stun))
		{
			return OBF_30145.NEC_FAIL_BUFF_STUN;
		}
		if (OBF_30043.OBF_18206(OBF_11552.Sleep))
		{
			return OBF_30145.NEC_FAIL_BUFF_SLEEP;
		}
		if (OBF_22121.OBF_21481())
		{
			return OBF_30145.NEC_FAIL_SUPER_ARMOR_BREAK_STATE;
		}
		return OBF_30145.NEC_OK;
	}

	public OBF_11611.OBF_20984 OBF_5457()
	{
		return OBF_1956.OBF_1564;
	}

	public void OBF_11442()
	{
		OBF_18799 OBF_18800 = new OBF_18799();
		OBF_18800.OBF_6272(OBF_27882);
		OBF_18800.OBF_23028(OBF_15177);
		if (!OBF_4183.OBF_18717)
		{
			OBF_18800.OBF_3059(OBF_2968);
		}
		OBF_18800.OBF_34518(OBF_4183.OBF_8381);
		if (OBF_8442 != null)
		{
			OBF_18800.OBF_6083(OBF_8442.OBF_5176);
		}
		if (OBF_24873 != null)
		{
			OBF_18800.OBF_1057(OBF_24873.OBF_5176);
		}
		if (OBF_4183.OBF_24929 == OBF_4416.NBT_PVE_JOURNEY && OBF_30294 == OBF_3715.Ateam && OBF_26892)
		{
			OBF_18800.OBF_28676();
		}
		OBF_18800.OBF_2105(OBF_2308.OBF_5781());
		OBF_18800.OBF_1928(OBF_8885());
		OBF_18800.OBF_31268(OBF_2308.OBF_30043.OBF_18206(OBF_11552.DisablePassiveSkill));
		OBF_18800.OBF_18564(OBF_1956.OBF_18930);
		OBF_18800.OBF_23299(OBF_4183.OBF_11211);
		OBF_18800.OBF_1302(OBF_2308.OBF_29216());
		OBF_1830 = OBF_18800.OBF_9980(OBF_19050, out OBF_7558 OBF_29334);
		OBF_3627 = OBF_29334;
	}

	public void OBF_16555()
	{
		OBF_1654();
		OBF_29795.OBF_6552(OBF_2758());
		OBF_29795.OBF_1151(OBF_2758());
		OBF_29795.OBF_19657(OBF_25822());
	}

	public void OBF_29020()
	{
		foreach (OBF_11611.OBF_20984 value in EnumUtil<OBF_11611.OBF_20984>.GetValues())
		{
			OBF_28396(value);
		}
	}

	public void OBF_3640()
	{
		foreach (OBF_11611.OBF_20984 value in EnumUtil<OBF_11611.OBF_20984>.GetValues())
		{
			OBF_12774(value);
		}
	}

	public void OBF_28396(OBF_11611.OBF_20984 OBF_18013)
	{
		OBF_28809.OBF_9378(OBF_18013, OBF_19363(OBF_18013));
	}

	public void OBF_12774(OBF_11611.OBF_20984 OBF_18013)
	{
		OBF_28809.OBF_9378(OBF_18013, 0);
	}

	public IEnumerable<OBF_23050> OBF_24080()
	{
		for (int i = 0; i < OBF_31363.Length; i++)
		{
			OBF_4283 OBF_4284 = OBF_31363[i];
			if (OBF_4284 != null)
			{
				yield return new OBF_23050((OBF_11611.OBF_20984)i, OBF_4284);
			}
		}
	}

	public void OBF_16123(OBF_11611.OBF_20984 OBF_34269)
	{
		OBF_29888 = OBF_34269;
	}

	public void OBF_32095(short OBF_12733)
	{
		OBF_20678 = OBF_12733;
	}

	public int OBF_20040(OBF_11611.OBF_20984 OBF_18013)
	{
		return OBF_5708.ElementAtOrDefault((int)OBF_18013);
	}

	public int OBF_14485()
	{
		return OBF_20040(OBF_29888);
	}

	public OBF_32242? OBF_17331()
	{
		return OBF_18087(OBF_29888);
	}

	public OBF_4283? OBF_29311(OBF_11611.OBF_20984 OBF_18013)
	{
		return OBF_31363[(int)OBF_18013];
	}

	public OBF_32242? OBF_18087(OBF_11611.OBF_20984 OBF_18013)
	{
		OBF_4283 OBF_4284 = OBF_31363[(int)OBF_18013];
		if (OBF_4284 == null)
		{
			return null;
		}
		return OBF_17149.OBF_4920(OBF_4284.OBF_17075);
	}

	public int OBF_19363(OBF_11611.OBF_20984 OBF_18013)
	{
		return OBF_31363[(int)OBF_18013]?.OBF_19574(OBF_20040(OBF_18013)) ?? 0;
	}

	public OBF_14243? OBF_8885()
	{
		if (OBF_4183 == null)
		{
			return null;
		}
		if (!this.OBF_0197())
		{
			return null;
		}
		return OBF_4183.OBF_4149;
	}

	public void OBF_31603(bool OBF_18930)
	{
		OBF_1956.OBF_18930 = OBF_18930;
	}

	public OBF_29670 OBF_16484()
	{
		return new OBF_29670
		{
			OBF_11841 = OBF_17789,
			OBF_6208 = OBF_29795.OBF_15541,
			OBF_32621 = OBF_14215(),
			OBF_33992 = OBF_29795.OBF_0728,
			OBF_24951 = OBF_2853,
			OBF_9686 = OBF_21963,
			OBF_24415 = OBF_30294,
			OBF_16459 = OBF_26344.ToList(),
			OBF_0276 = OBF_2308.OBF_29351.Select((OBF_17715 e) => e.OBF_23089()).ToList()
		};
	}

	public void OBF_18324(int OBF_29407)
	{
		OBF_33548(0);
		OBF_28809.OBF_18324(OBF_29407);
	}

	public void OBF_11509()
	{
		OBF_22345();
	}

	public void OBF_23839(int OBF_10634)
	{
		OBF_33548(OBF_10634);
		OBF_28809.OBF_21729();
	}

	public void OBF_18214()
	{
		if (!OBF_4183.OBF_17525)
		{
			return;
		}
		OBF_24418 OBF_24419 = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_24418>>().OBF_10454(OBF_2853);
		if (OBF_24419 == null)
		{
			Log.ErrorAndExit($"템플릿 리로드 중 유닛 템플릿을 찾지 못했습니다. unitId:{അഊഇഉഋആആഇഊഈഅഊഈഇഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\BattleUnit\\NKMBattleUnit.cs", 1013);
		}
		OBF_17447 = OBF_24419;
		foreach (OBF_11611.OBF_20984 value in EnumUtil<OBF_11611.OBF_20984>.GetValues())
		{
			int num = (int)value;
			OBF_31363[num] = OBF_17447.OBF_29680(value);
		}
	}

	public void OBF_2543(IReadOnlyList<OBF_7099> OBF_28428)
	{
		OBF_18391.Clear();
		OBF_18391.AddRange(OBF_7405.OBF_9980(OBF_28428, OBF_30294, OBF_17447, OBF_26892, OBF_17317, OBF_13239));
		OBF_14243 OBF_14244 = new OBF_14243();
		foreach (OBF_13437 item in OBF_18391)
		{
			if (item.OBF_8949.HasValue)
			{
				OBF_14244.OBF_20965(item.OBF_8949.Value.OBF_2310, item.OBF_8949.Value.OBF_2895 * item.OBF_26375);
			}
		}
		OBF_27882.OBF_1215(OBF_14244);
	}

	public void OBF_23648(OBF_14766 OBF_27137)
	{
		OBF_23010(OBF_27137.OBF_17769);
		OBF_16992.Add(OBF_27137);
	}

	public void OBF_23010(int OBF_19796)
	{
		OBF_14766 OBF_14767 = OBF_16992.FirstOrDefault((OBF_14766 e) => e.OBF_17769 == OBF_19796);
		if (OBF_14767 != null)
		{
			OBF_16992.Remove(OBF_14767);
		}
	}

	public void OBF_2732(OBF_11611.OBF_20984 OBF_18013, int OBF_11558)
	{
		OBF_11558 = Math.Clamp(OBF_11558, 1, 10);
		OBF_5708[(int)OBF_18013] = OBF_11558;
	}

	public void OBF_4929(int OBF_11558)
	{
		OBF_11558 = Math.Clamp(OBF_11558, 1, 200);
		OBF_21963 = OBF_11558;
	}

	public IReadOnlyList<OBF_7296> OBF_0472()
	{
		if (OBF_29888 < OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK || OBF_29888 > OBF_11611.OBF_20984.NSI_SKILL_9)
		{
			return Array.Empty<OBF_7296>();
		}
		OBF_4283 OBF_4284 = OBF_31363[(int)OBF_29888];
		if (OBF_4284 == null)
		{
			return Array.Empty<OBF_7296>();
		}
		if (OBF_4284.OBF_29878 == OBF_11611.OBF_22077.NST_PASSIVE || OBF_4284.OBF_29878 == OBF_11611.OBF_22077.NST_UNIQUE_PASSIVE)
		{
			return Array.Empty<OBF_7296>();
		}
		int num = OBF_20040(OBF_29888);
		List<OBF_7296> list = OBF_4284.OBF_5100(num).ToList();
		OBF_25477? obj = OBF_8846;
		if (obj != null && obj.OBF_1295 > 0)
		{
			List<OBF_7296> OBF_25436 = OBF_8846.OBF_0472(OBF_29888).ToList();
			list = OBF_34041(list, OBF_25436);
		}
		return list;
	}

	public IReadOnlyList<OBF_7296> OBF_31144(bool OBF_5919)
	{
		List<OBF_7296> list = new List<OBF_7296>();
		foreach (OBF_11611.OBF_20984 value in EnumUtil<OBF_11611.OBF_20984>.GetValues())
		{
			OBF_4283 OBF_4284 = OBF_31363[(int)value];
			if (OBF_4284 != null && (OBF_4284.OBF_29878 == OBF_11611.OBF_22077.NST_PASSIVE || OBF_4284.OBF_29878 == OBF_11611.OBF_22077.NST_UNIQUE_PASSIVE) && (!OBF_2308.OBF_30043.OBF_18206(OBF_11552.DisablePassiveSkill) || OBF_4284.OBF_29878 != OBF_11611.OBF_22077.NST_PASSIVE))
			{
				list.AddRange(from e in OBF_4284.OBF_5100(OBF_20040(value))
					where e.OBF_12050 == OBF_5919
					select e);
			}
		}
		return list;
	}

	public IEnumerable<OBF_7296> OBF_27110()
	{
		foreach (OBF_13437 charm in OBF_18391)
		{
			foreach (OBF_7296 seTemplet in charm.OBF_13023.OBF_14934)
			{
				OBF_29795.OBF_23341(seTemplet.OBF_1446, charm.OBF_13023.OBF_18006, OBF_11611.OBF_7719.CharmItem);
				int i = 0;
				while (i < charm.OBF_26375)
				{
					yield return seTemplet;
					int num = i + 1;
					i = num;
				}
			}
		}
		foreach (OBF_7296 item in OBF_13570)
		{
			yield return item;
		}
	}

	public IReadOnlyList<OBF_7296> OBF_13151()
	{
		global::OBF_23658<OBF_24451> instance = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_24451>>();
		List<OBF_7296> list = new List<OBF_7296>();
		foreach (OBF_14766 item in OBF_16992)
		{
			OBF_24451 OBF_24452 = instance.OBF_10454(item.OBF_17769);
			if (OBF_24452 == null)
			{
				continue;
			}
			foreach (OBF_7296 item2 in OBF_24452.OBF_23483(item.OBF_11558))
			{
				list.Add(item2);
				OBF_29795.OBF_23341(item2.OBF_1446, item.OBF_17769, OBF_11611.OBF_7719.Poten);
			}
		}
		return list;
	}

	public void OBF_9162(int OBF_33934)
	{
		OBF_22345().OBF_33934 += OBF_33934;
	}

	public void OBF_19595(int OBF_28206)
	{
		OBF_22345().OBF_28206 += OBF_28206;
	}

	public int OBF_25469(OBF_27980 OBF_24681, bool OBF_11097, bool OBF_29678, OBF_11611.OBF_6353 OBF_12860)
	{
		OBF_11755 OBF_11755 = default(OBF_11755);
		OBF_11755.<>4__this = this;
		OBF_11755.damageSyncData = OBF_24681;
		if (OBF_30043.OBF_18206(OBF_11552.Invincible) || OBF_1956.OBF_17029)
		{
			return 0;
		}
		int num = OBF_11755.damageSyncData.OBF_21518;
		if (OBF_29678 && OBF_12860 != OBF_11611.OBF_6353.DAMAGE_DOT)
		{
			OBF_5738 OBF_5739 = OBF_2308.OBF_19718<OBF_5738>();
			if (OBF_5739 != null)
			{
				OBF_5739.OBF_25469(OBF_4183, num, OBF_11097);
				OBF_11755.damageSyncData.OBF_20824 = OBF_23711.Immune;
				if (OBF_5739.OBF_26750 <= 0)
				{
					OBF_2308.OBF_14297(OBF_5739.OBF_20047, OBF_6720: false);
				}
				OBF_11755.damageSyncData.OBF_7219 = 0.0;
				OBF_11755.damageSyncData.OBF_21225 = 0;
				return 0;
			}
		}
		List<int> list = new List<int>();
		IEnumerable<OBF_22133> enumerable = OBF_2308.OBF_31780<OBF_22133>();
		if (enumerable != null && enumerable.Any() && OBF_12860 != OBF_11611.OBF_6353.DAMAGE_DOT)
		{
			foreach (OBF_22133 item in enumerable)
			{
				num = item.OBF_25469(OBF_4183.OBF_28167, num);
				if (item.OBF_16851 <= 0)
				{
					num = 0;
					if (OBF_12860 == OBF_11611.OBF_6353.DAMAGE_SKILL)
					{
						item.OBF_14333 = true;
					}
					else
					{
						list.Add(item.OBF_20047);
					}
				}
				if (num <= 0)
				{
					break;
				}
			}
			foreach (int item2 in list)
			{
				OBF_2308.OBF_14297(item2, OBF_6720: false);
			}
			if (num <= 0)
			{
				return 0;
			}
		}
		List<int> list2 = new List<int>();
		IEnumerable<OBF_28368> enumerable2 = OBF_2308.OBF_31780<OBF_28368>();
		if (enumerable2 != null && enumerable2.Any() && OBF_12860 != OBF_11611.OBF_6353.DAMAGE_DOT)
		{
			foreach (OBF_28368 item3 in enumerable2)
			{
				num = item3.OBF_25469(OBF_4183.OBF_28167, num);
				if (item3.OBF_16851 <= 0)
				{
					list2.Add(item3.OBF_20047);
				}
				if (num <= 0)
				{
					break;
				}
			}
			foreach (int item4 in list2)
			{
				OBF_2308.OBF_14297(item4, OBF_6720: false);
			}
			if (num <= 0)
			{
				return 0;
			}
		}
		if (OBF_2308.OBF_19718<OBF_3518>() != null)
		{
			int num2 = OBF_2308.OBF_16440(num, OBF_30043.OBF_18206(OBF_11552.Immortal));
			if (num2 >= 0)
			{
				num = OBF_10131() - num2;
				OBF_13921(num2, ref OBF_11755);
				return num;
			}
		}
		if ((OBF_30043.OBF_18206(OBF_11552.Immortal) || OBF_1956.OBF_23024) && OBF_10131() - num <= 0)
		{
			num = OBF_10131();
			OBF_13921(1, ref OBF_11755);
			return num;
		}
		int num3 = OBF_10131();
		num3 -= Math.Min(num3, num);
		OBF_13921(num3, ref OBF_11755);
		return num;
	}

	public void OBF_7611(double OBF_7219, int OBF_24075, int OBF_2318)
	{
		if (OBF_29751.Count <= OBF_24075)
		{
			OBF_29751.Add(OBF_7219);
		}
		else
		{
			OBF_29751[OBF_24075] += OBF_7219;
		}
	}

	public void OBF_30913(bool OBF_20577)
	{
		OBF_22203 = OBF_20577;
	}

	public void OBF_13589()
	{
		OBF_29751.Clear();
		OBF_22203 = false;
	}

	public IReadOnlyList<OBF_7296> OBF_13904()
	{
		List<OBF_7296> list = new List<OBF_7296>();
		list.AddRange(OBF_27110());
		list.AddRange(OBF_31144(OBF_5919: false));
		list.AddRange(OBF_0472());
		list.AddRange(OBF_31144(OBF_5919: true));
		list.AddRange(OBF_13151());
		OBF_14232(list);
		return list;
	}

	public IReadOnlyList<OBF_7296> OBF_8774()
	{
		List<OBF_7296> list = new List<OBF_7296>();
		list.AddRange(OBF_27110());
		list.AddRange(OBF_31144(OBF_5919: false));
		list.AddRange(OBF_31144(OBF_5919: true));
		list.AddRange(OBF_13151());
		return list;
	}

	public bool OBF_32206(OBF_11552 OBF_26324)
	{
		return OBF_30043.OBF_18206(OBF_26324);
	}

	public OBF_4283? OBF_29680(OBF_11611.OBF_20984 OBF_18013)
	{
		return OBF_31363[(int)OBF_18013];
	}

	public void OBF_14350(short OBF_12733)
	{
		OBF_16338 = OBF_12733;
	}

	public void OBF_33647(short OBF_21118)
	{
		OBF_17208 = OBF_21118;
	}

	public void OBF_12313(OBF_23711 OBF_20577)
	{
		OBF_28743 = OBF_20577;
	}

	public void OBF_3797(OBF_8141 OBF_20165)
	{
		foreach (OBF_3025 item in OBF_20165.OBF_23785)
		{
			OBF_29274 OBF_7939 = new OBF_29274(item);
			OBF_2308.OBF_32642(this, OBF_7939);
		}
		foreach (OBF_29274 item2 in OBF_20165.OBF_12769)
		{
			OBF_2308.OBF_32642(this, item2);
		}
		foreach (OBF_7296 item3 in OBF_20165.OBF_0508)
		{
			OBF_13570.Add(item3);
		}
		OBF_15177.OBF_20965(OBF_20165.OBF_8949);
		OBF_1654();
		OBF_11878(OBF_11611.OBF_9158.NSEAT_INVALID);
	}

	public void OBF_7955(OBF_8141 OBF_20165)
	{
		foreach (OBF_3025 item in OBF_20165.OBF_23785)
		{
			OBF_2308.OBF_18897(item.OBF_1446);
		}
		foreach (OBF_29274 item2 in OBF_20165.OBF_12769)
		{
			OBF_2308.OBF_18897(item2.OBF_17447.OBF_1446);
		}
		foreach (OBF_7296 item3 in OBF_20165.OBF_0508)
		{
			OBF_13570.Remove(item3);
		}
		foreach (OBF_11611.OBF_27739 value in Enum.GetValues(typeof(OBF_11611.OBF_27739)))
		{
			OBF_15177.OBF_20965(value, -OBF_20165.OBF_8949.OBF_18206(value));
		}
		OBF_1654();
		OBF_11878(OBF_11611.OBF_9158.NSEAT_INVALID);
	}

	public int OBF_25822()
	{
		return OBF_14897(OBF_11611.OBF_27739.NST_SUPER_ARMOR);
	}

	public void OBF_11878(OBF_11611.OBF_9158 OBF_8680)
	{
		OBF_32131();
		OBF_0616(OBF_8680);
	}

	public OBF_4283? OBF_15578(OBF_4283 OBF_24131, OBF_4283 OBF_26178)
	{
		for (int i = 1; i <= 3; i++)
		{
			OBF_4283 OBF_4284 = OBF_31363[i];
			if (OBF_4284 != null && OBF_4284.OBF_1446 == OBF_24131.OBF_1446)
			{
				OBF_31363[i] = OBF_26178;
				if (OBF_26178.OBF_16005)
				{
					OBF_12774((OBF_11611.OBF_20984)i);
				}
				return OBF_31363[i];
			}
		}
		return null;
	}

	public void OBF_1206(bool OBF_4891)
	{
		OBF_26892 = OBF_4891;
	}

	private static void OBF_14232(List<OBF_7296> OBF_18786)
	{
		OBF_18786.RemoveAll((OBF_7296 e) => e.OBF_33750.OBF_1413 is OBF_3893);
	}

	private OBF_30145 OBF_12752(OBF_11611.OBF_20984 OBF_18013)
	{
		if (OBF_26149(OBF_18013) > 0)
		{
			return OBF_30145.NEC_FAIL_SKILL_IN_COOL_DOWN;
		}
		if (OBF_30043.OBF_18206(OBF_11552.Stun))
		{
			return OBF_30145.NEC_FAIL_BUFF_STUN;
		}
		if (OBF_30043.OBF_18206(OBF_11552.Sleep))
		{
			return OBF_30145.NEC_FAIL_BUFF_SLEEP;
		}
		return OBF_30145.NEC_OK;
	}

	private OBF_8254 OBF_22345()
	{
		OBF_8254 OBF_8255 = OBF_26458.FirstOrDefault((OBF_8254 OBF_31323) => OBF_31323.OBF_10634 == OBF_4183.OBF_33897);
		if (OBF_8255 == null)
		{
			OBF_8255 = new OBF_8254
			{
				OBF_10634 = OBF_4183.OBF_33897,
				OBF_33934 = 0,
				OBF_28206 = 0,
				OBF_12467 = 0
			};
			OBF_26458.Add(OBF_8255);
		}
		return OBF_8255;
	}

	private List<OBF_7296> OBF_34041(List<OBF_7296> OBF_14764, List<OBF_7296> OBF_25436)
	{
		foreach (OBF_7296 targetTemplet in OBF_25436)
		{
			if (targetTemplet.OBF_28661 == 0)
			{
				OBF_14764.Add(targetTemplet);
				continue;
			}
			OBF_7296 OBF_7297 = OBF_14764.Find((OBF_7296 e) => e.OBF_28661 == targetTemplet.OBF_28661);
			if (OBF_7297 == null)
			{
				OBF_14764.Add(targetTemplet);
			}
			else if (OBF_7297.OBF_29415 < targetTemplet.OBF_29415)
			{
				OBF_14764.Remove(OBF_7297);
				OBF_14764.Add(targetTemplet);
			}
		}
		return OBF_14764;
	}

	private void OBF_0616(OBF_11611.OBF_9158 OBF_8053)
	{
		int num = OBF_25822();
		int num2 = OBF_29795.OBF_4661;
		if (num2 > num)
		{
			OBF_29795.OBF_19657(num);
		}
		else if (num2 < num && (OBF_8053 == OBF_11611.OBF_9158.NSEAT_BATTLE_START || OBF_8053 == OBF_11611.OBF_9158.NSEAT_AFTER_SPAWN))
		{
			OBF_29795.OBF_19657(num);
		}
	}

	private void OBF_32131()
	{
		int num = OBF_2758();
		int num2 = OBF_10131();
		if (num2 > num)
		{
			OBF_29795.OBF_6552(num);
		}
		else if (num2 < num && (int)OBF_4183.OBF_8643 <= 1)
		{
			OBF_29795.OBF_6552(num);
		}
	}

	private void OBF_33548(int OBF_10634)
	{
		OBF_29834 = OBF_10634;
	}

	[CompilerGenerated]
	private OBF_8141 OBF_20642(OBF_26126 OBF_31323)
	{
		return OBF_31323.OBF_24995(this);
	}

	[CompilerGenerated]
	private void OBF_33208(int OBF_20577, OBF_11611.OBF_20984 OBF_32146)
	{
		int num = 0;
		if (OBF_20577 > 0)
		{
			int num2 = OBF_19363(OBF_32146);
			num = OBF_20577 + OBF_29795.OBF_7899[(int)OBF_32146];
			if (num > num2)
			{
				num = num2;
			}
		}
		else
		{
			num = OBF_19363(OBF_32146);
		}
		OBF_28809.OBF_9378(OBF_32146, num);
	}

	[CompilerGenerated]
	private void OBF_21751(int OBF_20577, OBF_11611.OBF_20984 OBF_32146)
	{
		int num = 0;
		if (OBF_20577 > 0)
		{
			num = OBF_29795.OBF_7899[(int)OBF_32146] - OBF_20577;
			if (num < 0)
			{
				num = 0;
			}
		}
		OBF_28809.OBF_9378(OBF_32146, num);
	}

	[CompilerGenerated]
	private void OBF_13921(int OBF_8610, ref OBF_11755 P_1)
	{
		OBF_28809.OBF_6552(OBF_8610);
		OBF_3981 OBF_3982 = OBF_4183.OBF_2011(OBF_30294);
		P_1.damageSyncData.OBF_7012 = OBF_3982.OBF_16044;
		P_1.damageSyncData.OBF_25811 = OBF_3982.OBF_17693.Where((OBF_26401 e) => e != null).Sum((OBF_26401 e) => e.OBF_10131());
	}

	[CompilerGenerated]
	private bool OBF_24917(OBF_8254 OBF_31323)
	{
		return OBF_31323.OBF_10634 == OBF_4183.OBF_33897;
	}
}
public class OBF_26964 : OBF_14880, OBF_17725
{
	private readonly OBF_15856 OBF_4183;

	private readonly HashSet<short> OBF_29865 = new HashSet<short>();

	private readonly List<int> OBF_27264 = new List<int>();

	private readonly OBF_30599 OBF_32211 = new OBF_30599();

	private short OBF_16338;

	private int OBF_34289;

	private int OBF_11735;

	private int OBF_4877;

	private int OBF_16288;

	public short OBF_17789 { get; }

	public OBF_33780 OBF_17447 { get; }

	public OBF_3715 OBF_30294 { get; }

	public short OBF_20678 { get; private set; }

	public string OBF_26877 { get; }

	public IEnumerable<short> OBF_14254 => OBF_29865;

	public short OBF_14585 => OBF_16338;

	public short OBF_4064 => 0;

	public OBF_11611.OBF_6635 OBF_22162 { get; }

	public bool OBF_17317 => false;

	public bool OBF_13239 => false;

	public OBF_4283? OBF_30945 => OBF_17447;

	public OBF_11611.OBF_20984 OBF_29888 { get; private set; }

	public OBF_19370? OBF_29795 { get; }

	public OBF_23332? OBF_2308 { get; }

	public OBF_25477? OBF_8846 { get; }

	public List<OBF_23711> OBF_17330 { get; }

	public OBF_22986 OBF_1956 { get; }

	public IReadOnlyList<int> OBF_26344 => OBF_27264;

	public OBF_30599 OBF_31716 => OBF_32211;

	public int OBF_7899 => OBF_34289;

	public int OBF_19488 => OBF_11735;

	public int OBF_21550 => OBF_4877;

	public bool OBF_19427 => false;

	private OBF_24418 OBF_28883 => OBF_17447.OBF_24769;

	public OBF_26964(OBF_15856 OBF_4183, short OBF_11841, OBF_33780 OBF_12034, int OBF_5519, OBF_3715 OBF_24415)
	{
		this.OBF_4183 = OBF_4183;
		<OBF_26775>k__BackingField = OBF_11841;
		<OBF_29357>k__BackingField = OBF_12034;
		OBF_32211.OBF_12884 = OBF_12034.OBF_1446;
		OBF_32211.OBF_5708 = OBF_5519;
		<OBF_34426>k__BackingField = OBF_24415;
		<OBF_8216>k__BackingField = new List<OBF_23711>();
		OBF_29888 = OBF_11611.OBF_20984.NSI_SKILL_ORBITAL;
		OBF_20678 = 0;
		<OBF_27458>k__BackingField = string.Empty;
		<OBF_15039>k__BackingField = new OBF_22986();
		OBF_27264 = new List<int>();
		<OBF_26360>k__BackingField = null;
		<OBF_13269>k__BackingField = null;
	}

	public void OBF_28396(OBF_11611.OBF_20984 OBF_18013)
	{
		OBF_34289 = OBF_17447.OBF_19574(OBF_20040(OBF_18013));
	}

	public void OBF_12144()
	{
		OBF_34289--;
	}

	public void OBF_29266(OBF_27177 OBF_30129)
	{
		OBF_29865.Clear();
		OBF_4183.OBF_20607(this, OBF_11611.OBF_9158.NSEAT_SKILL_START);
		if (OBF_30129 != null)
		{
			OBF_4183.OBF_20837(OBF_11611.OBF_28618.SKILL_START, OBF_30129, null, null);
		}
	}

	public int OBF_20040(OBF_11611.OBF_20984 OBF_18013)
	{
		return OBF_32211.OBF_5708;
	}

	public int OBF_14485()
	{
		return OBF_20040(OBF_29888);
	}

	public OBF_32242? OBF_17331()
	{
		return OBF_18087(OBF_29888);
	}

	public OBF_32242? OBF_18087(OBF_11611.OBF_20984 OBF_18013)
	{
		return OBF_17447.OBF_24769.OBF_4382.OBF_17149.OBF_4920(OBF_17447.OBF_17075);
	}

	public OBF_7558? OBF_14215()
	{
		return null;
	}

	public void OBF_9162(int OBF_33934)
	{
	}

	public void OBF_9073(int OBF_12467)
	{
	}

	public OBF_6825? OBF_7722()
	{
		return null;
	}

	public OBF_26401? OBF_5315()
	{
		return null;
	}

	public void OBF_19056(OBF_26401 OBF_7058)
	{
		OBF_29865.Add(OBF_7058.OBF_17789);
	}

	public void OBF_32696(OBF_11611.OBF_9158 OBF_8053)
	{
		OBF_4183.OBF_20607(this, OBF_8053);
	}

	public bool OBF_8462()
	{
		return true;
	}

	public bool OBF_21545()
	{
		return false;
	}

	public int OBF_14897(OBF_11611.OBF_27739 OBF_20499)
	{
		return 0;
	}

	public IReadOnlyList<OBF_7296> OBF_0472()
	{
		OBF_33780 OBF_33781 = OBF_17447;
		int num = OBF_20040(OBF_11611.OBF_20984.NSI_INVALID);
		if (num < 1)
		{
			return Array.Empty<OBF_7296>();
		}
		return OBF_33781.OBF_5100(num);
	}

	public IReadOnlyList<OBF_7296> OBF_13904()
	{
		List<OBF_7296> list = new List<OBF_7296>();
		list.AddRange(OBF_0472());
		return list;
	}

	public IReadOnlyList<OBF_7296> OBF_8774()
	{
		return Array.Empty<OBF_7296>();
	}

	public float OBF_1455()
	{
		return 0f;
	}

	public int OBF_10131()
	{
		return 0;
	}

	public int OBF_2758()
	{
		return 0;
	}

	public void OBF_18913(int OBF_23420)
	{
		OBF_27264.Add(OBF_23420);
	}

	public bool OBF_32206(OBF_11552 OBF_26324)
	{
		return false;
	}

	public OBF_16409 OBF_23089()
	{
		return new OBF_16409
		{
			OBF_24951 = OBF_17447.OBF_24769.OBF_2853,
			OBF_11841 = OBF_17789,
			OBF_24415 = OBF_30294,
			OBF_12884 = OBF_32211.OBF_12884,
			OBF_5708 = OBF_32211.OBF_5708,
			OBF_34289 = OBF_34289,
			OBF_11735 = OBF_11735,
			OBF_4877 = OBF_4877,
			OBF_16288 = OBF_16288
		};
	}

	public void OBF_14350(short OBF_11841)
	{
		OBF_16338 = OBF_11841;
	}

	public void OBF_26931(int OBF_20577)
	{
		if (OBF_20577 >= 0)
		{
			OBF_11735 += OBF_20577;
			if (OBF_11735 > OBF_17447.OBF_10011)
			{
				OBF_11735 = OBF_17447.OBF_10011;
			}
		}
	}

	public void OBF_32728()
	{
		OBF_11735 = 0;
	}

	public void OBF_26934(int OBF_12467)
	{
	}

	public void OBF_31660(int OBF_4877, int OBF_4963)
	{
		this.OBF_4877 = OBF_4877;
		OBF_16288 = OBF_4963;
	}

	public void OBF_5437()
	{
		OBF_16288--;
		if (OBF_16288 <= 0)
		{
			OBF_16288 = 0;
			OBF_4877 = 0;
		}
	}
}
public sealed class OBF_10924
{
	public OBF_11611.OBF_7719 OBF_25026;

	public int OBF_27106;

	public bool OBF_15746;
}
public sealed class OBF_19370
{
	[CompilerGenerated]
	private sealed class OBF_17376
	{
		public KeyValuePair<int, OBF_10924> data;

		internal bool OBF_1601(OBF_13562 e)
		{
			return e.OBF_27106 == data.Value.OBF_27106;
		}
	}

	private readonly int[] OBF_34289 = new int[EnumUtil<OBF_11611.OBF_20984>.Count];

	private readonly Dictionary<int, OBF_24177> OBF_28123 = new Dictionary<int, OBF_24177>();

	private readonly Dictionary<int, OBF_10924> OBF_24263 = new Dictionary<int, OBF_10924>();

	private int OBF_11053 = 10000;

	public OBF_11611.OBF_14669 OBF_0728 { get; private set; }

	public OBF_11611.OBF_20984 OBF_27599 { get; private set; }

	public IReadOnlyList<int> OBF_7899 => OBF_34289;

	public int OBF_22369 { get; private set; }

	public int OBF_11883 { get; private set; }

	public int OBF_15541 { get; private set; }

	public int OBF_23287 { get; private set; }

	public int OBF_10798 { get; private set; }

	public int OBF_32919 { get; private set; }

	public int OBF_32380 { get; private set; }

	public int OBF_4661 { get; private set; }

	public int OBF_17403 { get; private set; }

	public void OBF_6346()
	{
		OBF_0728 = OBF_11611.OBF_14669.NUPS_PLAY;
		OBF_27599 = OBF_11611.OBF_20984.NSI_INVALID;
		OBF_28002(0);
		OBF_28123.Clear();
	}

	public OBF_6825 OBF_23089(short OBF_11841, int OBF_9755, OBF_23332 OBF_32091, OBF_25477? OBF_24572, OBF_14243 OBF_32827, OBF_4283?[] OBF_31363)
	{
		OBF_6825 source = new OBF_6825
		{
			OBF_33992 = OBF_0728,
			OBF_11841 = OBF_11841,
			OBF_9755 = OBF_9755,
			OBF_6444 = OBF_22369,
			OBF_8610 = OBF_11883,
			OBF_21451 = OBF_23287,
			OBF_23436 = OBF_32919,
			OBF_18422 = OBF_32380,
			OBF_8524 = OBF_10798,
			OBF_6208 = OBF_15541,
			OBF_5742 = OBF_27599,
			OBF_34289 = OBF_34289,
			OBF_12884 = OBF_31363.Select((OBF_4283 e) => e?.OBF_1446 ?? 0).ToArray(),
			OBF_1300 = OBF_32091.OBF_29351.Select((OBF_17715 e) => e.OBF_23089()).ToList(),
			OBF_12224 = OBF_32091.OBF_2803(),
			OBF_11053 = OBF_11053,
			OBF_2362 = OBF_32091.OBF_20695.OBF_23089(),
			OBF_32827 = OBF_32827.OBF_23089(),
			OBF_20131 = OBF_4661,
			OBF_13459 = (OBF_24572?.OBF_1295 ?? 0),
			OBF_33649 = OBF_33303(),
			OBF_4014 = OBF_17403
		};
		OBF_27905();
		return source.DeepCopy();
	}

	public void OBF_5191(OBF_7296 OBF_32014)
	{
		if (OBF_32014.OBF_26695 || OBF_32014.OBF_17520 > 0)
		{
			if (!OBF_28123.TryGetValue(OBF_32014.OBF_1446, out OBF_24177 value))
			{
				value = new OBF_24177
				{
					OBF_23420 = OBF_32014.OBF_1446
				};
				OBF_28123.Add(OBF_32014.OBF_1446, value);
			}
			value.OBF_19953 = OBF_32014.OBF_26695;
			value.OBF_22064 = OBF_32014.OBF_17520;
		}
	}

	public bool OBF_23467(int OBF_23420)
	{
		if (!OBF_28123.TryGetValue(OBF_23420, out OBF_24177 value))
		{
			return true;
		}
		if (!value.OBF_19953)
		{
			return value.OBF_22064 <= 0;
		}
		return false;
	}

	public int OBF_6552(int OBF_8610)
	{
		int result = OBF_11883;
		OBF_11883 = OBF_8610;
		return result;
	}

	public void OBF_1151(int OBF_15570)
	{
		if (OBF_11883 > OBF_15570)
		{
			OBF_11883 = OBF_15570;
		}
		OBF_22369 = OBF_15570;
	}

	public void OBF_28002(int OBF_6208)
	{
		if (OBF_6208 < 0)
		{
			OBF_6208 = 0;
		}
		OBF_15541 = OBF_6208;
	}

	public void OBF_4067(int OBF_11053)
	{
		this.OBF_11053 = OBF_11053;
	}

	public void OBF_21729()
	{
		OBF_11883 = 0;
		OBF_0728 = OBF_11611.OBF_14669.NUPS_DIE;
	}

	public void OBF_27344(OBF_11611.OBF_20984 OBF_18013)
	{
		OBF_27599 = OBF_18013;
	}

	public void OBF_25618()
	{
		for (int i = 0; i < OBF_34289.Length; i++)
		{
			if (OBF_34289[i] > 0)
			{
				OBF_34289[i]--;
			}
		}
		foreach (OBF_24177 item in OBF_28123.Values.Where((OBF_24177 e) => !e.OBF_19953 && e.OBF_22064 > 0))
		{
			item.OBF_22064--;
		}
	}

	public void OBF_9378(OBF_11611.OBF_20984 OBF_18013, int OBF_15771)
	{
		OBF_34289[(int)OBF_18013] = OBF_15771;
	}

	public void OBF_17461(int OBF_8610)
	{
		OBF_23287 += OBF_8610;
	}

	public void OBF_29590(int OBF_20703)
	{
		OBF_10798 += OBF_20703;
	}

	public void OBF_28931(int OBF_8610)
	{
		OBF_32919 += OBF_8610;
	}

	public void OBF_15918(int OBF_8610)
	{
		OBF_32380 += OBF_8610;
	}

	public void OBF_19657(int OBF_20577)
	{
		OBF_4661 = OBF_20577;
	}

	public void OBF_23341(int OBF_23420, int OBF_3086, OBF_11611.OBF_7719 OBF_7870)
	{
		if (!OBF_24263.TryGetValue(OBF_23420, out OBF_10924 value))
		{
			value = new OBF_10924();
			value.OBF_25026 = OBF_7870;
			value.OBF_27106 = OBF_3086;
			value.OBF_15746 = false;
			OBF_24263.Add(OBF_23420, value);
		}
	}

	public void OBF_12915(int OBF_23420)
	{
		if (OBF_24263.TryGetValue(OBF_23420, out OBF_10924 value))
		{
			value.OBF_15746 = true;
		}
	}

	public void OBF_18324(int OBF_29407)
	{
		OBF_6552(OBF_29407);
		OBF_17403++;
	}

	private OBF_25472? OBF_33303()
	{
		List<OBF_13562> list = new List<OBF_13562>();
		foreach (KeyValuePair<int, OBF_10924> data in OBF_24263.Where<KeyValuePair<int, OBF_10924>>((KeyValuePair<int, OBF_10924> e) => e.Value.OBF_15746))
		{
			OBF_13562 OBF_13563 = list.FirstOrDefault((OBF_13562 e) => e.OBF_27106 == data.Value.OBF_27106);
			if (OBF_13563 != null)
			{
				OBF_13563.OBF_17200.Add(data.Key);
				continue;
			}
			list.Add(new OBF_13562
			{
				OBF_26324 = data.Value.OBF_25026,
				OBF_27106 = data.Value.OBF_27106,
				OBF_17200 = new List<int> { data.Key }
			});
		}
		OBF_24263.Clear();
		if (list.Count > 0)
		{
			return new OBF_25472
			{
				OBF_12694 = list
			};
		}
		return null;
	}

	[CompilerGenerated]
	private void OBF_27905()
	{
		OBF_23287 = 0;
		OBF_10798 = 0;
		OBF_32919 = 0;
		OBF_32380 = 0;
	}
}
public sealed class OBF_23332
{
	[CompilerGenerated]
	private sealed class OBF_8187
	{
		public OBF_3750 fixedStat;

		internal bool OBF_26497(OBF_3750 e)
		{
			return e.OBF_2310 == fixedStat.OBF_2310;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_18881
	{
		public int buffId;

		internal bool OBF_18999(OBF_17715 e)
		{
			return e.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_16498
	{
		public int buffStepGroupId;

		internal bool OBF_29798(OBF_17715 e)
		{
			return e.OBF_17447.OBF_22485 == buffStepGroupId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_19878
	{
		public int buffId;

		internal bool OBF_6600(OBF_17715 e)
		{
			if (e.OBF_20047 == buffId)
			{
				return e.OBF_26151 <= 0;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_20803
	{
		public OBF_11552 buffType;

		internal bool OBF_18999(OBF_17715 e)
		{
			return e.OBF_17447.OBF_18206(buffType);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_8172
	{
		public OBF_11552 buffType;

		internal bool OBF_18772(OBF_17715 buff)
		{
			return buff.OBF_17447.OBF_18206(buffType);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_21228
	{
		public short globalTurnCount;

		internal bool OBF_1061(OBF_17715 buff)
		{
			if (buff.OBF_3835.OBF_4989 == globalTurnCount && buff.OBF_26151 <= 0)
			{
				return true;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_2734
	{
		public int buffId;

		internal bool OBF_17470(OBF_17715 e)
		{
			return e.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_25094
	{
		public int buffId;

		internal bool OBF_8995(OBF_17715 e)
		{
			return e.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_1863
	{
		public int buffId;

		public OBF_11611.OBF_11591 type;

		internal bool OBF_2238(OBF_28624 e)
		{
			if (e.OBF_15830 == buffId)
			{
				return e.OBF_26324 == type;
			}
			return false;
		}
	}

	private readonly OBF_26401 OBF_11162;

	private readonly OBF_15856 OBF_4183;

	private readonly List<OBF_17715> OBF_16224 = new List<OBF_17715>();

	private readonly HashSet<int> OBF_18511 = new HashSet<int>();

	private readonly OBF_29685 OBF_6590 = new OBF_29685();

	private readonly OBF_17974 OBF_2362 = new OBF_17974();

	private readonly List<OBF_28624> OBF_12224 = new List<OBF_28624>();

	public OBF_31445 OBF_30043 => OBF_6590;

	public IEnumerable<OBF_17715> OBF_29351 => OBF_16224;

	public OBF_17974 OBF_20695 => OBF_2362;

	private IDesignLogger OBF_31787 => OBF_4183.OBF_28167;

	public OBF_23332(OBF_26401 OBF_11162, OBF_15856 OBF_4183)
	{
		this.OBF_11162 = OBF_11162;
		this.OBF_4183 = OBF_4183;
	}

	public OBF_14243 OBF_5781()
	{
		OBF_14243 OBF_14244 = new OBF_14243();
		foreach (OBF_3750 item in OBF_16224.SelectMany((OBF_17715 e) => e.OBF_4580))
		{
			OBF_14244.OBF_20965(item.OBF_2310, item.OBF_2895);
		}
		return OBF_14244;
	}

	public List<OBF_3750> OBF_29216()
	{
		List<OBF_3750> list = new List<OBF_3750>();
		foreach (OBF_3750 fixedStat in OBF_16224.SelectMany((OBF_17715 e) => e.OBF_22836))
		{
			if (!list.Any((OBF_3750 e) => e.OBF_2310 == fixedStat.OBF_2310))
			{
				list.Add(fixedStat);
			}
		}
		return list;
	}

	public void OBF_14297(int OBF_15830, bool OBF_6720)
	{
		List<OBF_17715> list = OBF_16224.Where((OBF_17715 e) => e.OBF_20047 == OBF_15830).ToList();
		if (list.Count == 0)
		{
			return;
		}
		List<OBF_17715> list2 = list.Where((OBF_17715 e) => e.OBF_9489).ToList();
		if (list2.Count > 1)
		{
			list2.Remove(list2.Where((OBF_17715 e) => e.OBF_3070 > 0).Min());
			list = list.Except(list2).ToList();
		}
		OBF_5900(list, OBF_6720);
	}

	public void OBF_22407(int OBF_24752)
	{
		List<OBF_17715> list = OBF_16224.Where((OBF_17715 e) => e.OBF_17447.OBF_22485 == OBF_24752).ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (OBF_17715 item in list)
		{
			OBF_22666(OBF_11611.OBF_11591.ADD, item.OBF_20047);
		}
		OBF_5900(list, OBF_6720: false);
	}

	public void OBF_5203(int OBF_15830)
	{
		List<OBF_17715> list = OBF_16224.Where((OBF_17715 e) => e.OBF_20047 == OBF_15830 && e.OBF_26151 <= 0).ToList();
		if (list.Count != 0)
		{
			OBF_5900(list, OBF_6720: false);
		}
	}

	public bool OBF_32642(OBF_14880 OBF_4462, OBF_29274 OBF_7939)
	{
		return OBF_26468(OBF_4462, OBF_7939);
	}

	public void OBF_14297(OBF_11552 OBF_29359, bool OBF_6720)
	{
		List<OBF_17715> list = OBF_16224.Where((OBF_17715 e) => e.OBF_17447.OBF_18206(OBF_29359)).ToList();
		if (list.Count > 0)
		{
			OBF_5900(list, OBF_6720);
		}
	}

	public void OBF_30536(bool OBF_6720)
	{
		List<OBF_17715> list = OBF_16224.Where(delegate(OBF_17715 OBF_6150)
		{
			if (!OBF_6150.OBF_17447.OBF_18206(OBF_11552.Aggro))
			{
				return false;
			}
			return (OBF_6150.OBF_24205 == null || !OBF_6150.OBF_24205.OBF_21545()) ? true : false;
		}).ToList();
		if (list.Count > 0)
		{
			OBF_5900(list, OBF_6720);
		}
	}

	public void OBF_25524()
	{
		OBF_6590.OBF_0307();
		foreach (OBF_17715 item in OBF_16224)
		{
			foreach (OBF_11552 value in EnumUtil<OBF_11552>.GetValues())
			{
				if (item.OBF_17447.OBF_18206(value))
				{
					OBF_6590.OBF_31731(value, OBF_20577: true);
				}
			}
		}
	}

	public void OBF_2626(int OBF_10958, bool OBF_31761)
	{
		List<int> list = new List<int>();
		foreach (OBF_17715 item in OBF_16224)
		{
			if (item != null && !item.OBF_17447.OBF_28441 && (item.OBF_3835.OBF_4989 != OBF_10958 || OBF_4424(item)) && item.OBF_17447.OBF_23789 == null && item.OBF_17447.OBF_34355 == null && (!OBF_31761 || item.OBF_17447.OBF_6677) && !item.OBF_8064(1))
			{
				list.Add(item.OBF_20047);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			OBF_5203(list[i]);
		}
		list.Clear();
	}

	public T OBF_19718<T>() where T : OBF_17715
	{
		return OBF_16224.FirstOrDefault((OBF_17715 e) => e is T) as T;
	}

	public IEnumerable<T> OBF_31780<T>() where T : OBF_17715
	{
		foreach (OBF_17715 item in OBF_16224)
		{
			if (item is T val)
			{
				yield return val;
			}
		}
	}

	public OBF_26401 OBF_21146(OBF_11552 OBF_29359)
	{
		OBF_17715 OBF_17716 = OBF_16224.Where((OBF_17715 buff) => buff.OBF_17447.OBF_18206(OBF_29359)).FirstOrDefault((OBF_17715 e) => e.OBF_24205 != null && e.OBF_24205.OBF_21545());
		if (OBF_17716 == null)
		{
			return null;
		}
		if (!(OBF_17716.OBF_24205 is OBF_26401 result))
		{
			return null;
		}
		return result;
	}

	public void OBF_31878(short OBF_10958)
	{
		List<OBF_17715> list = OBF_16224.Where((OBF_17715 buff) => (buff.OBF_3835.OBF_4989 == OBF_10958 && buff.OBF_26151 <= 0) ? true : false).ToList();
		if (list.Count > 0)
		{
			OBF_5900(list, OBF_6720: false);
		}
	}

	public void OBF_12047(bool OBF_5571, bool OBF_31761)
	{
		List<int> list = new List<int>();
		foreach (OBF_17715 item in OBF_16224)
		{
			if (item != null && item.OBF_17447 != null && !item.OBF_17447.OBF_28441 && (item.OBF_17447.OBF_23789 != null || item.OBF_17447.OBF_34355 != null))
			{
				if (OBF_5571)
				{
					item.OBF_8064(1);
				}
				else if (OBF_31761 && item.OBF_17447.OBF_6677)
				{
					item.OBF_8064(1);
				}
				if (item.OBF_26151 <= 0)
				{
					list.Add(item.OBF_20047);
				}
			}
		}
		foreach (int item2 in list)
		{
			OBF_5203(item2);
		}
		list.Clear();
	}

	public void OBF_19234(OBF_18892 OBF_26324)
	{
		List<int> list = new List<int>();
		foreach (OBF_17715 item in OBF_16224)
		{
			if (item != null && item.OBF_17447 != null && item.OBF_17447.OBF_7794 == OBF_26324)
			{
				list.Add(item.OBF_20047);
			}
		}
		foreach (int item2 in list)
		{
			OBF_14297(item2, OBF_6720: true);
		}
		list.Clear();
	}

	public int OBF_33231(int OBF_15830)
	{
		List<int> list = (from e in OBF_16224
			where e.OBF_20047 == OBF_15830
			select e.OBF_3070).ToList();
		if (list.Count == 0)
		{
			return 1;
		}
		return list.Max() + 1;
	}

	public int OBF_16440(int OBF_1890, bool OBF_4931)
	{
		List<OBF_3518> list = OBF_16224.Where((OBF_17715 e) => e.OBF_17447.OBF_18206(OBF_11552.DamageBreak)).Cast<OBF_3518>().ToList();
		if (list.Count == 0)
		{
			return -1;
		}
		OBF_3518 OBF_3519 = null;
		int num = -1;
		foreach (OBF_3518 item in list)
		{
			int num2 = ((item.OBF_3835.OBF_13572 >= 0) ? item.OBF_3835.OBF_13572 : ((int)((double)OBF_11162.OBF_2758() * item.OBF_3835.OBF_0282.OBF_28933())));
			if (num2 <= OBF_11162.OBF_10131() && num2 > num)
			{
				num = num2;
				OBF_3519 = item;
			}
		}
		if (num <= 1 && OBF_4931)
		{
			return -1;
		}
		if (num != -1 && OBF_3519 != null && num > OBF_11162.OBF_10131() - OBF_1890)
		{
			OBF_3519.OBF_12801();
			OBF_31787.WriteLine($"[DamageBreak] {അഋഊഅഈഅഉഈഌഈഇഊഅഊഅ2.ഉഊഅഋഊഅഈഌഇഉഅഌഌഈഊ} - HpRecovery:{അഋഊഅഈഅഉഈഌഈഇഊഅഊഅ2.ഌഋഉഅഇഌഉഈഋആഌഋആഈആ} 데미지브레이크 설정HP:{num} 현재HP:{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഇഇഊഋഊഅഊഊഈആഉഊഈഅഋ()} realDamage:{അഈഈഉആഉഉഇഋഈഌഊഌഋഉ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BattleBuffController.cs", 493);
			return num;
		}
		return -1;
	}

	public void OBF_10144()
	{
		List<OBF_3518> list = OBF_16224.Where((OBF_17715 e) => e.OBF_17447.OBF_18206(OBF_11552.DamageBreak) && !((OBF_3518)e).OBF_27716).Cast<OBF_3518>().ToList();
		foreach (OBF_3518 item in list)
		{
			if (item.OBF_33714 > 0)
			{
				int num = OBF_11162.OBF_10131() + item.OBF_33714;
				if (num > OBF_11162.OBF_2758())
				{
					num = OBF_11162.OBF_2758();
				}
				OBF_11162.OBF_29795.OBF_6552(num);
				OBF_11162.OBF_29795.OBF_15918(item.OBF_33714);
			}
			OBF_5900(list, OBF_6720: false);
			OBF_25664(OBF_11611.OBF_11591.DAMAGE_BREAK, item.OBF_20047);
		}
	}

	public void OBF_18897(int OBF_15830)
	{
		List<OBF_17715> list = OBF_16224.Where((OBF_17715 e) => e.OBF_20047 == OBF_15830).ToList();
		if (list.Count != 0)
		{
			OBF_5900(list, OBF_6720: false);
		}
	}

	public void OBF_28164()
	{
		List<OBF_17715> list = OBF_16224.Where((OBF_17715 e) => e.OBF_17447.OBF_18206(OBF_11552.ReactiveBarrier) && e is OBF_22133 OBF_22134 && OBF_22134.OBF_14333).ToList();
		if (list.Count != 0)
		{
			OBF_5900(list, OBF_6720: false);
		}
	}

	public List<OBF_28624> OBF_2803()
	{
		if (OBF_12224.Count > 0)
		{
			List<OBF_28624> result = new List<OBF_28624>(OBF_12224);
			OBF_12224.Clear();
			return result;
		}
		return null;
	}

	private IReadOnlyList<OBF_17715> OBF_8530(OBF_3025 OBF_8111, OBF_29274 OBF_7939, in OBF_25919 OBF_32528)
	{
		List<OBF_17715> list = new List<OBF_17715>();
		int num = 0;
		foreach (OBF_17715 item in OBF_16224)
		{
			if ((!item.OBF_17447.OBF_25566 || !OBF_8111.OBF_28673) && (!item.OBF_17447.OBF_27420 || !OBF_8111.OBF_13569) && (!string.Equals(OBF_7939.OBF_31357, item.OBF_17447.OBF_8402) || !OBF_8111.OBF_18206(OBF_11552.DeleteSpecificBuff)))
			{
				continue;
			}
			if (!OBF_8111.OBF_18206(OBF_11552.DeleteSpecificBuff) && item.OBF_17447.OBF_12972)
			{
				OBF_31787.WriteLine($"{ആഌഅഉഅഊഈഉഅഉഋഋഈഊഇ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} CanNotDispel 속성이 있어 삭제가 불가합니다. target:{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ} 제거 대상 버프:{item.ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BattleBuffController.cs", 596);
				continue;
			}
			num++;
			list.Add(item);
			if (OBF_7939.OBF_8754 > 0 && num >= OBF_7939.OBF_8754)
			{
				break;
			}
		}
		return list;
	}

	private void OBF_12802()
	{
		OBF_25524();
		OBF_11162.OBF_11442();
	}

	private OBF_17715 OBF_19718(int OBF_15830)
	{
		foreach (OBF_17715 item in OBF_16224)
		{
			if (item != null && OBF_15830 == item.OBF_20047)
			{
				return item;
			}
		}
		return null;
	}

	private OBF_17715 OBF_25382(int OBF_16020)
	{
		foreach (OBF_17715 item in OBF_16224)
		{
			if (item != null && OBF_16020 == item.OBF_17447.OBF_22485)
			{
				return item;
			}
		}
		return null;
	}

	private void OBF_5900(IEnumerable<OBF_17715> OBF_30808, bool OBF_6720)
	{
		foreach (OBF_17715 item in OBF_30808)
		{
			OBF_16224.Remove(item);
			if (OBF_6720 && item.OBF_17447.OBF_3108)
			{
				OBF_25664(OBF_11611.OBF_11591.DELETE, item.OBF_20047, item.OBF_8346, item.OBF_26151);
			}
		}
		OBF_12802();
	}

	private bool OBF_26468(OBF_14880 OBF_4462, OBF_29274 OBF_7939)
	{
		OBF_3025 OBF_3026 = OBF_7939.OBF_17447;
		if (OBF_4462 == null)
		{
			return false;
		}
		if (!OBF_4462.OBF_17317 && OBF_4462.OBF_32206(OBF_11552.BuffNotCast))
		{
			return false;
		}
		if (!OBF_3026.OBF_20374 && OBF_11162.OBF_17317)
		{
			return false;
		}
		if (OBF_18511.Contains(OBF_3026.OBF_1446))
		{
			return false;
		}
		if (OBF_11162.OBF_17447.OBF_15538.Contains<OBF_3025>(OBF_3026) && !OBF_3026.OBF_18206(OBF_11552.ForceApplyEffect))
		{
			OBF_25664(OBF_11611.OBF_11591.IMMUNE, OBF_3026.OBF_1446);
			return false;
		}
		if (OBF_5832(OBF_4462, OBF_7939))
		{
			OBF_25664(OBF_11611.OBF_11591.EVADE, OBF_3026.OBF_1446);
			return false;
		}
		OBF_17715 OBF_17716 = OBF_19718(OBF_3026.OBF_1446);
		if (OBF_17716 != null && !OBF_17716.OBF_9489 && !OBF_17716.OBF_21097(in OBF_7939))
		{
			return false;
		}
		if (OBF_3026.OBF_22485 > 0)
		{
			OBF_17715 OBF_17717 = OBF_25382(OBF_3026.OBF_22485);
			if (OBF_17717 != null)
			{
				bool flag = OBF_17717.OBF_17447.OBF_14354 > OBF_3026.OBF_14354;
				if (flag && !OBF_17717.OBF_21097(in OBF_7939))
				{
					return false;
				}
				OBF_17716 = (flag ? OBF_17717 : null);
				OBF_7939.OBF_31430(Math.Max(OBF_17717.OBF_26151, OBF_7939.OBF_26151));
			}
		}
		OBF_25919 OBF_32528 = new OBF_25919(OBF_3026, OBF_4462, OBF_11162, OBF_31787);
		if (!OBF_7939.OBF_8745)
		{
			using (new IDesignLogger.Indentation(OBF_31787))
			{
				OBF_31787.WriteHead($"{അഊഊഇഌഈഇഈഉഅഅആഅഋഅ2.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 효과적중 계산 target:{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BattleBuffController.cs", 745);
				OBF_30145 num = OBF_32528.OBF_29971(OBF_7939);
				if (num == OBF_30145.NEC_EFFECT_HIT_DICE_FAILED)
				{
					OBF_25664(OBF_11611.OBF_11591.RESIST, OBF_3026.OBF_1446);
				}
				if (num.OBF_6806())
				{
					return false;
				}
			}
		}
		if (OBF_3026.OBF_13569 || OBF_3026.OBF_28673 || OBF_3026.OBF_18206(OBF_11552.DeleteSpecificBuff))
		{
			IReadOnlyList<OBF_17715> readOnlyList = OBF_8530(OBF_3026, OBF_7939, in OBF_32528);
			if (readOnlyList.Count == 0)
			{
				return false;
			}
			OBF_5900(readOnlyList, OBF_6720: true);
		}
		if (OBF_6590.OBF_18206(OBF_11552.CantGetMoreBuff) && OBF_3026.OBF_27420 && !OBF_3026.OBF_18206(OBF_11552.ForceApplyEffect))
		{
			OBF_25664(OBF_11611.OBF_11591.IMPOSSIBLE, OBF_3026.OBF_1446);
			return false;
		}
		if (OBF_6590.OBF_18206(OBF_11552.CantGetMoreDebuff) && !OBF_3026.OBF_14228 && !OBF_3026.OBF_13569 && !OBF_3026.OBF_18206(OBF_11552.ForceApplyEffect))
		{
			OBF_25664(OBF_11611.OBF_11591.IMMUNE, OBF_3026.OBF_1446);
			return false;
		}
		if (OBF_3026.OBF_4885.Count > 0 && !OBF_3026.OBF_4885.Any((OBF_11611.OBF_27492 OBF_31323) => OBF_31323 == OBF_11162.OBF_17447.OBF_5793))
		{
			return false;
		}
		if (OBF_3026.OBF_7563.Any((OBF_11611.OBF_27492 OBF_31323) => OBF_31323 == OBF_11162.OBF_17447.OBF_5793))
		{
			return false;
		}
		if (((OBF_3026.OBF_18206(OBF_11552.Stun) && OBF_6590.OBF_18206(OBF_11552.ImmuneStun)) || (OBF_3026.OBF_18206(OBF_11552.Sleep) && OBF_6590.OBF_18206(OBF_11552.ImmuneSleep)) || (OBF_3026.OBF_18206(OBF_11552.Silence) && OBF_6590.OBF_18206(OBF_11552.ImmuneSilence)) || (OBF_3026.OBF_18206(OBF_11552.Aggro) && OBF_6590.OBF_18206(OBF_11552.ImmuneAggro))) && !OBF_3026.OBF_18206(OBF_11552.ForceApplyEffect))
		{
			OBF_25664(OBF_11611.OBF_11591.IMMUNE, OBF_3026.OBF_1446);
			return false;
		}
		if (OBF_3026.OBF_32554)
		{
			OBF_18511.Add(OBF_3026.OBF_1446);
		}
		if (OBF_3026.OBF_18206(OBF_11552.ExtraTurn))
		{
			if (OBF_11162.OBF_2308.OBF_20695.OBF_33868() && OBF_11162.OBF_2308.OBF_20695.OBF_33362 > OBF_4183.OBF_0173)
			{
				return false;
			}
			if (OBF_4183.OBF_31536 != OBF_11162.OBF_17789)
			{
				return false;
			}
		}
		if (OBF_3026.OBF_18206(OBF_11552.Resurrection))
		{
			if (OBF_11162.OBF_30294 != OBF_4462.OBF_30294)
			{
				return false;
			}
			if (OBF_11162.OBF_30294 == OBF_3715.Bteam && OBF_11162.OBF_11376 != OBF_4183.OBF_33897)
			{
				return false;
			}
		}
		if (OBF_17716 != null && OBF_3026.OBF_31627 && OBF_7939.OBF_17447.OBF_29295 != 0 && OBF_17716.OBF_8346 >= OBF_7939.OBF_17447.OBF_29295)
		{
			return false;
		}
		if (OBF_3750.OBF_1627(OBF_3026.OBF_4580, OBF_11611.OBF_27739.NST_RATE_DAMAGE_SHARE, out var OBF_0945))
		{
			foreach (OBF_17715 item in OBF_16224)
			{
				if (OBF_3750.OBF_1627(item.OBF_4580, OBF_11611.OBF_27739.NST_RATE_DAMAGE_SHARE, out var OBF_0947))
				{
					if (OBF_0945.OBF_2895 >= OBF_0947.OBF_2895)
					{
						OBF_5900(new List<OBF_17715> { item }, OBF_6720: false);
						break;
					}
					return false;
				}
			}
		}
		OBF_17715 OBF_17718 = OBF_28948.OBF_33596(OBF_4462, OBF_11162, OBF_17716, OBF_7939, OBF_4183);
		OBF_17718.OBF_5210(OBF_11162, OBF_4183);
		if (!OBF_17718.OBF_9489)
		{
			if (OBF_3026.OBF_14354 > 0)
			{
				OBF_22407(OBF_3026.OBF_22485);
			}
			else
			{
				OBF_14297(OBF_3026.OBF_1446, OBF_6720: false);
				OBF_22666(OBF_11611.OBF_11591.ADD, OBF_17718.OBF_20047);
			}
		}
		else
		{
			OBF_17718.OBF_7006(OBF_33231(OBF_17718.OBF_20047));
		}
		OBF_16224.Add(OBF_17718);
		OBF_16224.Sort();
		OBF_25664(OBF_11611.OBF_11591.ADD, OBF_17718.OBF_20047, OBF_17718.OBF_8346, OBF_17718.OBF_26151);
		OBF_12802();
		OBF_11162.OBF_11878(OBF_17718.OBF_3835.OBF_7166);
		foreach (OBF_11552 value in EnumUtil<OBF_11552>.GetValues())
		{
			if (OBF_17718.OBF_17447.OBF_18206(value))
			{
				OBF_4183.OBF_33128.OBF_14994(value);
			}
		}
		return true;
	}

	private bool OBF_5832(OBF_14880 OBF_4462, OBF_29274 OBF_7939)
	{
		if (OBF_4462.OBF_30945 == null || OBF_11162 == OBF_4462 || OBF_11162.OBF_30294 == OBF_4462.OBF_30294)
		{
			return false;
		}
		if (OBF_7939.OBF_7166 != OBF_11611.OBF_9158.NSEAT_HIT && OBF_7939.OBF_7166 != OBF_11611.OBF_9158.NSEAT_SKILL_END)
		{
			return false;
		}
		if (OBF_7939.OBF_18910 != OBF_11611.OBF_19967.NSETT_TARGET && OBF_7939.OBF_18910 != OBF_11611.OBF_19967.NSETT_ENEMY_ALL)
		{
			return false;
		}
		if (OBF_7939.OBF_17447.OBF_18206(OBF_11552.ForceApplyEffect))
		{
			return false;
		}
		OBF_4283? obj = OBF_4462.OBF_30945;
		if (obj != null && obj.OBF_6025 == OBF_11611.OBF_12139.NSTT_ENEMY_ONE && OBF_4462.OBF_5315()?.OBF_17789 == OBF_11162.OBF_17789 && OBF_11162.OBF_28743 == OBF_23711.Evade)
		{
			return true;
		}
		OBF_4283? obj2 = OBF_4462.OBF_30945;
		if (obj2 != null && obj2.OBF_6025 == OBF_11611.OBF_12139.NSTT_ENEMY_ALL && OBF_11162.OBF_28743 == OBF_23711.Evade)
		{
			return true;
		}
		return false;
	}

	private void OBF_25664(OBF_11611.OBF_11591 OBF_26324, int OBF_15830)
	{
		OBF_12224.Add(new OBF_28624
		{
			OBF_26324 = OBF_26324,
			OBF_15830 = OBF_15830
		});
	}

	private void OBF_25664(OBF_11611.OBF_11591 OBF_26324, int OBF_15830, int OBF_11031, int OBF_2903)
	{
		OBF_12224.Add(new OBF_28624
		{
			OBF_26324 = OBF_26324,
			OBF_15830 = OBF_15830,
			OBF_11031 = OBF_11031,
			OBF_26151 = OBF_2903
		});
		List<OBF_28624> list = (from buff in OBF_12224
			where buff.OBF_11031 > 0
			group buff by buff.OBF_15830 into @group
			select @group.OrderByDescending((OBF_28624 buff) => buff.OBF_11031).First()).ToList();
		if (list.Count > 0)
		{
			OBF_12224.RemoveAll((OBF_28624 buff) => buff.OBF_11031 > 0);
			OBF_12224.AddRange(list);
		}
	}

	private void OBF_22666(OBF_11611.OBF_11591 OBF_26324, int OBF_15830)
	{
		OBF_12224.RemoveAll((OBF_28624 e) => e.OBF_15830 == OBF_15830 && e.OBF_26324 == OBF_26324);
	}

	[CompilerGenerated]
	internal static bool OBF_24241(OBF_17715 OBF_6150)
	{
		if (!OBF_6150.OBF_17447.OBF_18206(OBF_11552.Aggro))
		{
			return false;
		}
		if (OBF_6150.OBF_24205 != null && OBF_6150.OBF_24205.OBF_21545())
		{
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	internal static bool OBF_4424(OBF_17715 OBF_6150)
	{
		if (OBF_6150.OBF_24205 is OBF_26964)
		{
			return true;
		}
		if (OBF_6150.OBF_17447.OBF_6677)
		{
			return true;
		}
		return OBF_6150.OBF_3835.OBF_7166 switch
		{
			OBF_11611.OBF_9158.NSEAT_SKILL_START => true, 
			OBF_11611.OBF_9158.NSEAT_TURN_START => true, 
			OBF_11611.OBF_9158.NSEAT_AFTER_SPAWN => true, 
			OBF_11611.OBF_9158.NSEAT_WAVE_START => true, 
			OBF_11611.OBF_9158.NSEAT_BATTLE_START => true, 
			_ => false, 
		};
	}

	[CompilerGenerated]
	private bool OBF_24562(OBF_11611.OBF_27492 OBF_31323)
	{
		return OBF_31323 == OBF_11162.OBF_17447.OBF_5793;
	}

	[CompilerGenerated]
	private bool OBF_19422(OBF_11611.OBF_27492 OBF_31323)
	{
		return OBF_31323 == OBF_11162.OBF_17447.OBF_5793;
	}
}
public sealed class OBF_8141
{
	private readonly List<OBF_3025> OBF_13029 = new List<OBF_3025>();

	private readonly List<OBF_7296> OBF_10544 = new List<OBF_7296>();

	private readonly OBF_14243 OBF_1830 = new OBF_14243();

	private readonly List<OBF_29274> OBF_15533 = new List<OBF_29274>();

	public IEnumerable<OBF_3025> OBF_23785 => OBF_13029;

	public IEnumerable<OBF_7296> OBF_0508 => OBF_10544;

	public OBF_14243 OBF_8949 => OBF_1830;

	public IEnumerable<OBF_29274> OBF_12769 => OBF_15533;

	public void OBF_6357(OBF_7296 OBF_19265)
	{
		if (OBF_19265.OBF_33750.OBF_22090 == OBF_11611.OBF_9158.NSEAT_INSTANT)
		{
			OBF_29274 item = new OBF_29274(OBF_19265);
			OBF_15533.Add(item);
		}
		else
		{
			OBF_10544.Add(OBF_19265);
		}
	}
}
internal sealed class OBF_9197 : OBF_17715
{
	public OBF_9197(OBF_14880 OBF_4462, OBF_29274 OBF_4227)
		: base(OBF_4462, OBF_4227)
	{
	}

	public override void OBF_5210(OBF_26401 OBF_29694, OBF_15856 OBF_4183)
	{
		bool flag = false;
		double num = 0.0;
		int num2 = 0;
		if (base.OBF_3835.OBF_30844 > 0)
		{
			num2 = base.OBF_3835.OBF_30844;
			flag = true;
		}
		else
		{
			if (base.OBF_3835.OBF_6211 == OBF_11611.OBF_19967.NSETT_SELF)
			{
				num = (double)base.OBF_24205.OBF_14897(base.OBF_3835.OBF_22758) * base.OBF_3835.OBF_16589.OBF_28933();
			}
			else if (base.OBF_3835.OBF_6211 == OBF_11611.OBF_19967.NSETT_TARGET)
			{
				num = (double)OBF_29694.OBF_14897(base.OBF_3835.OBF_22758) * base.OBF_3835.OBF_16589.OBF_28933();
			}
			if (base.OBF_24205 is OBF_26401 OBF_4462)
			{
				num2 = OBF_27127.OBF_28899(OBF_4462, OBF_29694, num);
			}
		}
		OBF_4183.OBF_29516.OBF_26884(new OBF_31413(base.OBF_20047, num2, OBF_29694, flag, base.OBF_24205.OBF_30294, num, base.OBF_3835.OBF_6211, base.OBF_24205, OBF_29694.OBF_30294, base.OBF_3835.OBF_13228));
		OBF_4183.OBF_28167.WriteLine($"[AddDamage] {base.ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ}의 AddDamage 버프로 {ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}에게 {num2}만큼의 추가데미지(공격력)가 생성 되었습니다. TruDamage:{flag} AttackerStatDamage:{num}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\AddDamage.cs", 55);
	}
}
internal sealed class OBF_28368 : OBF_17715
{
	private int OBF_22528;

	public int OBF_16851 => OBF_22528;

	private OBF_28368(OBF_14880 OBF_4462, OBF_29274 OBF_10885, int OBF_22528)
		: base(OBF_4462, OBF_10885)
	{
		this.OBF_22528 = OBF_22528;
	}

	public static OBF_17715 OBF_33596(OBF_14880 OBF_4462, OBF_26401 OBF_29694, OBF_29274 OBF_4227, OBF_17715 OBF_16626, IDesignLogger OBF_24864)
	{
		object obj;
		if (OBF_4227.OBF_31907 != OBF_11611.OBF_19967.NSETT_SELF)
		{
			obj = OBF_29694;
		}
		else
		{
			obj = OBF_4462;
		}
		int num = ((OBF_14880)obj).OBF_14897(OBF_4227.OBF_24716);
		int num2 = (int)((double)num * OBF_4227.OBF_28287.ToDouble());
		OBF_24864.WriteLine($"배리어 hp 계산. 기준 유닛:{അഌഋഈഋഉഊഈഌഌഋഈഅഅഇ.ഌഈആആഊഉഅഉഉഊആഅആഅഋ} 기준 스탯:{അഌഋഈഋഉഊഈഌഌഋഈഅഅഇ.ഊഊഊഈഈഋഌഋആഉഋആഌഅഉ} 적용 비율:{അഌഋഈഋഉഊഈഌഌഋഈഅഅഇ.ഋഉഉഈഋഇഇഅഇഌഅഈഌഉഌ} 최종값:{num} * {അഌഋഈഋഉഊഈഌഌഋഈഅഅഇ.ഋഉഉഈഋഇഇഅഇഌഅഈഌഉഌ.ToPercentString()} = {num2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\Barrier.cs", 37);
		OBF_28368 OBF_28369 = new OBF_28368(OBF_4462, OBF_4227, num2);
		if (OBF_16626 is OBF_28368 OBF_28370)
		{
			OBF_28369.OBF_22528 += OBF_28370.OBF_22528;
			OBF_24864.WriteLine($"기존 배리어의 HP와 합산. 기존:{ഋഉഊഈഉഉഉഋഉഉഊഋഈഊഈ3.ഊആഊആഇഇഌഋഈഋആആഇഌഌ} + 신규:{num2} = {ഋഉഊഈഉഉഉഋഉഉഊഋഈഊഈ2.ഊആഊആഇഇഌഋഈഋആആഇഌഌ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\Barrier.cs", 43);
			sbyte b = Math.Max(OBF_28370.OBF_26151, OBF_4227.OBF_26151);
			OBF_24864.WriteLine($"배리어 수명 선택. 기존:{ഈഋഋആഅആഈആആഋഋഋഊഈഈ.ഋഅഈഉഊആഊഊഇഅഉഋഉഊഇ} 신규:{ഋഉഊഈഉഉഉഋഉഉഊഋഈഊഈ2.ഋഅഈഉഊആഊഊഇഅഉഋഉഊഇ} 최종:{b}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\Barrier.cs", 46);
			OBF_28369.OBF_26151 = b;
		}
		return OBF_28369;
	}

	public override OBF_21847 OBF_23089()
	{
		OBF_21847 obj = base.OBF_23089();
		obj.OBF_9306 = OBF_22528;
		return obj;
	}

	public int OBF_25469(IDesignLogger OBF_24864, int OBF_20703)
	{
		int num = Math.Min(OBF_22528, OBF_20703);
		int num2 = OBF_22528;
		OBF_22528 -= num;
		OBF_24864.WriteLine($"발생 데미지 {ഉഋഇഊഌഈഇഌഋഈആഉഉഊഊ} 중 배리어에서 {num} 방어. 배리어hp:{num2} - {num} = {ഊആഊആഇഇഌഋഈഋആആഇഌഌ} 잔여데미지:{ഉഋഇഊഌഈഇഌഋഈആഉഉഊഊ - num}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\Barrier.cs", 69);
		int num3 = OBF_20703 - num;
		if (num3 <= 0)
		{
			OBF_24864.WriteLine("배리어 방어로 유닛은 피해를 입지 않습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\Barrier.cs", 74);
		}
		else
		{
			OBF_24864.WriteLine($"배리어 방어 후 남은 데미지 {num3}가 유닛에 적용됩니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\Barrier.cs", 78);
		}
		return num3;
	}

	public override bool OBF_21097(in OBF_29274 OBF_11161)
	{
		return true;
	}
}
public class OBF_17715 : IComparable<OBF_17715>
{
	[CompilerGenerated]
	private sealed class OBF_23354
	{
		public OBF_3750 fixedStat;

		internal bool OBF_25096(OBF_30005 e)
		{
			return e.OBF_26324 == fixedStat.OBF_2310;
		}
	}

	private readonly List<OBF_3750> OBF_15017 = new List<OBF_3750>();

	private readonly List<OBF_3750> OBF_30039 = new List<OBF_3750>();

	private readonly bool OBF_20402;

	private int OBF_33422;

	private int OBF_11031;

	public OBF_3025 OBF_17447 => OBF_3835.OBF_17447;

	public OBF_14880 OBF_24205 { get; }

	public int OBF_20047 => OBF_17447.OBF_1446;

	public sbyte OBF_26151 { get; protected set; }

	public IEnumerable<OBF_3750> OBF_4580 => OBF_15017;

	public IEnumerable<OBF_3750> OBF_22836 => OBF_30039;

	public OBF_29274 OBF_3835 { get; }

	public bool OBF_9489 => OBF_20402;

	public int OBF_3070 => OBF_33422;

	public int OBF_8346 => OBF_11031;

	public OBF_17715(OBF_14880 OBF_4462, OBF_29274 OBF_4227)
	{
		<OBF_5858>k__BackingField = OBF_4462;
		<OBF_22340>k__BackingField = OBF_4227;
		OBF_26151 = OBF_4227.OBF_26151;
		OBF_15017.AddRange(OBF_4227.OBF_17447.OBF_4580);
		int num = 0;
		foreach (int item in OBF_4227.OBF_12376)
		{
			if (item != 0)
			{
				OBF_15017[num] = OBF_15017[num].OBF_31805(item);
			}
			num++;
		}
		OBF_30039.AddRange(OBF_4227.OBF_17447.OBF_22836);
		if (OBF_17447.OBF_9489)
		{
			OBF_20402 = true;
		}
		if (OBF_17447.OBF_31627)
		{
			OBF_11031 = 1;
		}
	}

	public virtual OBF_21847 OBF_23089()
	{
		OBF_21847 OBF_21848 = new OBF_21847
		{
			OBF_15830 = OBF_20047,
			OBF_10083 = OBF_3835.OBF_28138,
			OBF_32577 = OBF_3835.OBF_4989,
			OBF_25531 = (OBF_24205?.OBF_17789 ?? 0),
			OBF_0959 = OBF_26151,
			OBF_9306 = 0,
			OBF_15017 = OBF_1082(),
			OBF_33422 = OBF_33422,
			OBF_11031 = OBF_11031
		};
		if (OBF_17447.OBF_18206(OBF_11552.SpeedGaugeUp) || OBF_17447.OBF_18206(OBF_11552.SpeedGaugeDown) || OBF_17447.OBF_18206(OBF_11552.SpeedGaugeChangeDown) || OBF_17447.OBF_18206(OBF_11552.SpeedGaugeChangeFix))
		{
			OBF_21848.OBF_9306 = OBF_3835.OBF_26239.Value;
		}
		return OBF_21848;
	}

	public bool OBF_8064(int OBF_20577)
	{
		int num = OBF_26151 - OBF_20577;
		if (num < 0)
		{
			num = 0;
		}
		OBF_26151 = (sbyte)num;
		return OBF_26151 > 0;
	}

	public bool OBF_27673(int OBF_20577)
	{
		int num = OBF_26151 + OBF_20577;
		if (num > 127)
		{
			num = 127;
		}
		OBF_26151 = (sbyte)num;
		return OBF_26151 > 0;
	}

	int IComparable<OBF_17715>.CompareTo(OBF_17715 OBF_20822)
	{
		int num = OBF_20822.OBF_17447.OBF_20418.CompareTo(OBF_17447.OBF_20418);
		if (num != 0)
		{
			return num;
		}
		return OBF_20822.OBF_17447.OBF_14228.CompareTo(OBF_17447.OBF_14228);
	}

	public virtual bool OBF_21097(in OBF_29274 OBF_11161)
	{
		return OBF_11161.OBF_26151 >= OBF_26151;
	}

	public virtual void OBF_5210(OBF_26401 OBF_29694, OBF_15856 OBF_4183)
	{
		IDesignLogger designLogger = OBF_4183.OBF_28167;
		if (OBF_25097() && OBF_3835.OBF_26239 >= BasisPointOld.Zero)
		{
			OBF_1150(OBF_4183, OBF_29694, OBF_3835.OBF_26239.ToDouble(), designLogger);
			return;
		}
		if (OBF_3835.OBF_17447.OBF_18206(OBF_11552.ExtraTurn))
		{
			OBF_29694.OBF_2308.OBF_20695.OBF_15635(OBF_29694.OBF_17789, OBF_3835.OBF_4989 + 1);
			designLogger.WriteHead($"{ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 추가 턴 부여:{അഌആആഈഇഌഋഅഈഉഇഋഋആ.ആആആഉഇആഌഌഇഉഈഈഊഌഅ + 1} unit:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\BattleBuff.cs", 156);
			return;
		}
		if (OBF_3835.OBF_17447.OBF_18206(OBF_11552.SkillCoolturnUp))
		{
			OBF_29694.OBF_10177(OBF_3835.OBF_18148, OBF_17447.OBF_1837);
			designLogger.WriteLine($"{ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 쿨타임 증가: upValue:{അഌആആഈഇഌഋഅഈഉഇഋഋആ.ഉആഉആഋഌഉഊആഈഅഅഈഊഅ} unit:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\BattleBuff.cs", 163);
			return;
		}
		if (OBF_3835.OBF_17447.OBF_18206(OBF_11552.SkillCoolturnDown))
		{
			OBF_29694.OBF_26555(OBF_3835.OBF_33201, OBF_17447.OBF_1837);
			designLogger.WriteLine($"{ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 쿨타임 감소: downValue:{അഌആആഈഇഌഋഅഈഉഇഋഋആ.ഌഊഉആഋഅഇഊഋഌഇഋഉഉഋ} unit:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\BattleBuff.cs", 170);
			return;
		}
		if (OBF_3835.OBF_17447.OBF_18206(OBF_11552.EnforceSkill))
		{
			int num = OBF_3835.OBF_9633;
			if (num == 0)
			{
				num = OBF_29694.OBF_17447.OBF_3065 switch
				{
					OBF_33029.OBF_2010.NUT_SAVIOR => 1, 
					OBF_33029.OBF_2010.NUT_MERCENARY => 1, 
					_ => 1001, 
				};
			}
			if (!OBF_4183.OBF_28610(OBF_24205, OBF_29694, OBF_3835.OBF_5184, num))
			{
				designLogger.WriteLine($"{ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 추가 행동 버프 등록 실패: skillIndex:{അഌആആഈഇഌഋഅഈഉഇഋഋആ.ആആഉആഌഌആആഈഈഋഅഅആഅ} autoSkillId:{num} unit:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\BattleBuff.cs", 189);
			}
			designLogger.WriteLine($"{ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 추가 행동 버프로 스킬 등록: skillIndex:{അഌആആഈഇഌഋഅഈഉഇഋഋആ.ആആഉആഌഌആആഈഈഋഅഅആഅ} autoSkillId:{num} unit:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\BattleBuff.cs", 192);
			return;
		}
		OBF_3981 OBF_3982 = OBF_4183.OBF_2011(OBF_29694.OBF_30294);
		if (OBF_3835.OBF_17447.OBF_18206(OBF_11552.NovaForceUp) && OBF_3835.OBF_20941 > 0)
		{
			OBF_3982.OBF_14645(OBF_3835.OBF_20941);
		}
		else if (OBF_3835.OBF_17447.OBF_18206(OBF_11552.NovaForceDown) && OBF_3835.OBF_20941 > 0)
		{
			OBF_3982.OBF_3706(OBF_3835.OBF_20941);
		}
		else if (OBF_3835.OBF_17447.OBF_18206(OBF_11552.SuperArmorUp))
		{
			int num2 = OBF_3835.OBF_0326;
			if (OBF_29694.OBF_22121.OBF_21481() || num2 <= 0)
			{
				designLogger.WriteLine($"{ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 강인도 증가 실패: target 이 브레이크 상태 or 증가값 오류. target:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ} superArmor:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ.ഋഌഇഅഅഊഌഌആഇഇഈഊഌആ.ആഅഉഌഈഅഅഉആഊഅആആഊഉ}/{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ.ഊഌഋഊഌഈആഋആഊഊഌഊആഈ()} superArmorUpValue:{num2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\BattleBuff.cs", 217);
			}
			else
			{
				OBF_29694.OBF_22121.OBF_20850(num2);
			}
		}
	}

	public void OBF_7006(int OBF_2822)
	{
		OBF_33422 = OBF_2822;
	}

	public bool OBF_27660(OBF_17715 OBF_16626)
	{
		if (!OBF_3835.OBF_17447.OBF_31627)
		{
			return false;
		}
		if (OBF_3835.OBF_17447.OBF_29295 != 0 && OBF_16626.OBF_8346 >= OBF_3835.OBF_17447.OBF_29295)
		{
			return false;
		}
		int num = 0;
		foreach (OBF_3750 item in OBF_16626.OBF_15017)
		{
			if (OBF_15017[num].OBF_2310 == item.OBF_2310)
			{
				OBF_15017[num] = OBF_15017[num].OBF_31805(OBF_15017[num].OBF_2895 + item.OBF_2895);
			}
			num++;
		}
		OBF_11031 = OBF_16626.OBF_11031 + OBF_11031;
		return true;
	}

	public void OBF_31430(sbyte OBF_0959)
	{
		OBF_26151 = OBF_0959;
	}

	public List<OBF_30005> OBF_1082()
	{
		List<OBF_30005> list = OBF_15017.Select((OBF_3750 e) => e.OBF_23089()).ToList();
		foreach (OBF_3750 fixedStat in OBF_30039)
		{
			int num = list.FindIndex((OBF_30005 e) => e.OBF_26324 == fixedStat.OBF_2310);
			if (num >= 0)
			{
				list[num].OBF_20577 = fixedStat.OBF_2895;
			}
			else
			{
				list.Add(fixedStat.OBF_23089());
			}
		}
		return list;
	}

	private void OBF_1150(OBF_15856 OBF_4183, OBF_26401 OBF_29694, double OBF_1970, IDesignLogger OBF_24864)
	{
		int num = OBF_29694.OBF_29795.OBF_15541;
		if (OBF_17447.OBF_18206(OBF_11552.SpeedGaugeUp) && !OBF_1970.IsNearlyZero())
		{
			double num2 = OBF_1970 * 10000.0;
			int OBF_6208 = (int)((double)num + num2);
			OBF_29694.OBF_29795.OBF_28002(OBF_6208);
		}
		if (OBF_17447.OBF_18206(OBF_11552.SpeedGaugeDown) && !OBF_1970.IsNearlyZero())
		{
			double num3 = OBF_1970 * 10000.0;
			int OBF_6209 = (int)((double)num - num3);
			OBF_29694.OBF_29795.OBF_28002(OBF_6209);
		}
		if (OBF_17447.OBF_18206(OBF_11552.SpeedGaugeChangeDown))
		{
			int num4 = (int)(OBF_1970 * 10000.0);
			if (num > num4)
			{
				OBF_29694.OBF_29795.OBF_28002(num4);
			}
		}
		if (OBF_17447.OBF_18206(OBF_11552.SpeedGaugeChangeFix))
		{
			int OBF_6210 = (int)(OBF_1970 * 10000.0);
			OBF_29694.OBF_29795.OBF_28002(OBF_6210);
		}
		using (OBF_10140 OBF_10141 = new OBF_10140(OBF_4183, OBF_1196: false))
		{
			OBF_10141.OBF_9980();
		}
		OBF_24864.WriteLine($"{ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 행동게이지 변경:{num} -> {ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ.ഋഌഇഅഅഊഌഌആഇഇഈഊഌആ.ഈഉഋഅഌഈഈഋഊഇഅഊആആഊ} unit:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\BattleBuff.cs", 337);
	}

	[CompilerGenerated]
	private bool OBF_25097()
	{
		if (!OBF_3835.OBF_17447.OBF_18206(OBF_11552.SpeedGaugeUp) && !OBF_3835.OBF_17447.OBF_18206(OBF_11552.SpeedGaugeDown) && !OBF_3835.OBF_17447.OBF_18206(OBF_11552.SpeedGaugeChangeDown))
		{
			return OBF_3835.OBF_17447.OBF_18206(OBF_11552.SpeedGaugeChangeFix);
		}
		return true;
	}
}
internal sealed class OBF_27275 : OBF_17715
{
	public OBF_27275(OBF_14880 OBF_4462, OBF_29274 OBF_4227)
		: base(OBF_4462, OBF_4227)
	{
	}

	public override OBF_21847 OBF_23089()
	{
		return base.OBF_23089();
	}

	public override void OBF_5210(OBF_26401 OBF_29694, OBF_15856 OBF_4183)
	{
		List<int> list = new List<int>();
		foreach (OBF_17715 item in OBF_29694.OBF_2308.OBF_29351)
		{
			if (!item.OBF_17447.OBF_28441 && item.OBF_17447.OBF_3108 && (!base.OBF_3835.OBF_31565 || item.OBF_17447.OBF_14228) && (base.OBF_3835.OBF_31565 || !item.OBF_17447.OBF_14228))
			{
				if (base.OBF_3835.OBF_15160)
				{
					item.OBF_27673(base.OBF_3835.OBF_28585);
				}
				else if (!item.OBF_8064(base.OBF_3835.OBF_28585))
				{
					list.Add(item.OBF_20047);
				}
			}
		}
		foreach (int item2 in list)
		{
			OBF_29694.OBF_2308.OBF_5203(item2);
		}
	}
}
internal sealed class OBF_2562 : OBF_17715
{
	public OBF_2562(OBF_14880 OBF_4462, OBF_29274 OBF_4227)
		: base(OBF_4462, OBF_4227)
	{
	}

	public override void OBF_5210(OBF_26401 OBF_29694, OBF_15856 OBF_4183)
	{
		IDesignLogger designLogger = OBF_4183.OBF_28167;
		if (base.OBF_3835.OBF_2969 == null || base.OBF_3835.OBF_17612 == null)
		{
			designLogger.WriteLine("[ChangeSkill] 변경할 스킬 템플릿이 없습니다. BeforeChangeSkillTemplet:" + base.OBF_3835.OBF_2969?.OBF_6032 + ", AfterChangeSkillTemplet:" + base.OBF_3835.OBF_17612?.OBF_6032, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\ChangeSkill.cs", 22);
		}
		else if (OBF_29694.OBF_15578(base.OBF_3835.OBF_2969, base.OBF_3835.OBF_17612) == null)
		{
			designLogger.WriteLine("[ChangeSkill] 스킬 템플릿 변경에 실패했습니다. BeforeChangeSkillTemplet:" + base.OBF_3835.OBF_2969.OBF_6032 + ", AfterChangeSkillTemplet:" + base.OBF_3835.OBF_17612.OBF_6032, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\ChangeSkill.cs", 29);
		}
	}
}
internal sealed class OBF_3518 : OBF_17715
{
	private bool OBF_26861;

	private int OBF_28380;

	public bool OBF_27716 => OBF_26861;

	public int OBF_33714 => OBF_28380;

	public OBF_3518(OBF_14880 OBF_4462, OBF_29274 OBF_4227)
		: base(OBF_4462, OBF_4227)
	{
		OBF_26861 = true;
		OBF_28380 = 0;
	}

	public override OBF_21847 OBF_23089()
	{
		return base.OBF_23089();
	}

	public override void OBF_5210(OBF_26401 OBF_29694, OBF_15856 OBF_4183)
	{
		OBF_26861 = true;
		OBF_4183.OBF_28167.WriteLine($"{base.ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ}의 DamageBreak 버프가 {ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}에게 생성 되었습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\DamageBreak.cs", 29);
	}

	public override bool OBF_21097(in OBF_29274 OBF_11161)
	{
		return false;
	}

	public void OBF_12801()
	{
		OBF_26861 = false;
		if (base.OBF_3835.OBF_13572 == 0)
		{
			OBF_28380 = 1;
		}
		else if (base.OBF_3835.OBF_0282 == 0)
		{
			OBF_28380 = Math.Max((int)((double)base.OBF_24205.OBF_2758() * 100.OBF_28933()), 1);
		}
	}
}
internal sealed class OBF_18915 : OBF_17715
{
	private readonly OBF_11611.OBF_9158[] OBF_1033 = new OBF_11611.OBF_9158[3]
	{
		OBF_11611.OBF_9158.NSEAT_HIT,
		OBF_11611.OBF_9158.NSEAT_DAMAGE_END,
		OBF_11611.OBF_9158.NSEAT_SKILL_END
	};

	public OBF_18915(OBF_14880 OBF_4462, OBF_29274 OBF_4227)
		: base(OBF_4462, OBF_4227)
	{
	}

	public override void OBF_5210(OBF_26401 OBF_29694, OBF_15856 OBF_4183)
	{
		if (!OBF_1033.Contains(base.OBF_3835.OBF_7166))
		{
			OBF_4183.OBF_28167.WriteLine($"[InstantDamage]{base.അഌആആഈഇഌഋഅഈഉഇഋഋആ.ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ഊഈഌഋഊഉഌഉആഅഇഇഌആഌ?.ആഌഉഊഈഇഈആഋഊഋഌഈഊഅ}. 지원하지 않는 seActiveType입니다. seActiveType:{base.അഌആആഈഇഌഋഅഈഉഇഋഋആ.ആഊആഌഅഇഇഊഅഋഅഉഉഇഊ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\InstantDamage.cs", 26);
			return;
		}
		OBF_27980 OBF_27981 = OBF_4183.OBF_30385.OBF_29043(base.OBF_24205, OBF_29694, base.OBF_3835.OBF_17447.OBF_23789);
		if (OBF_27981 != null)
		{
			OBF_4183.OBF_28167.WriteLine($"[InstantDamage]{base.അഌആആഈഇഌഋഅഈഉഇഋഋആ.ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ഊഈഌഋഊഉഌഉആഅഇഇഌആഌ?.ആഌഉഊഈഇഈആഋഊഋഌഈഊഅ}. {base.ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ}의 Se데미지 효과로 {ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}에게 {ഋഉഅഇഅഇആഌഌആഌഉഇആഌ2.ഉഌഋആഌഇഌഈഊഅഊഊഊഉഉ}만큼의 데미지가 적용되었습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\InstantDamage.cs", 33);
		}
	}
}
internal sealed class OBF_22133 : OBF_17715
{
	private int OBF_22528;

	public int OBF_16851 => OBF_22528;

	public bool OBF_14333 { get; set; }

	private OBF_22133(OBF_14880 OBF_4462, OBF_29274 OBF_10885, int OBF_22528)
		: base(OBF_4462, OBF_10885)
	{
		this.OBF_22528 = OBF_22528;
	}

	public static OBF_17715 OBF_33596(OBF_14880 OBF_4462, OBF_26401 OBF_29694, OBF_29274 OBF_4227, OBF_17715 OBF_16626, IDesignLogger OBF_24864)
	{
		object obj;
		if (OBF_4227.OBF_31907 != OBF_11611.OBF_19967.NSETT_SELF)
		{
			obj = OBF_29694;
		}
		else
		{
			obj = OBF_4462;
		}
		int num = ((OBF_14880)obj).OBF_14897(OBF_4227.OBF_24716);
		int num2 = (int)((double)num * OBF_4227.OBF_28287.ToDouble());
		OBF_24864.WriteLine($"리액티브배리어 hp 계산. 기준 유닛:{അഌഋഈഋഉഊഈഌഌഋഈഅഅഇ.ഌഈആആഊഉഅഉഉഊആഅആഅഋ} 기준 스탯:{അഌഋഈഋഉഊഈഌഌഋഈഅഅഇ.ഊഊഊഈഈഋഌഋആഉഋആഌഅഉ} 적용 비율:{അഌഋഈഋഉഊഈഌഌഋഈഅഅഇ.ഋഉഉഈഋഇഇഅഇഌഅഈഌഉഌ} 최종값:{num} * {അഌഋഈഋഉഊഈഌഌഋഈഅഅഇ.ഋഉഉഈഋഇഇഅഇഌഅഈഌഉഌ.ToPercentString()} = {num2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\ReactiveBarrier.cs", 34);
		OBF_22133 OBF_22134 = new OBF_22133(OBF_4462, OBF_4227, num2);
		if (OBF_16626 is OBF_22133 OBF_22135)
		{
			OBF_22134.OBF_22528 += OBF_22135.OBF_22528;
			OBF_24864.WriteLine($"기존 리액티브배리어의 HP와 합산. 기존:{ഊഅഌഌഌആഉഋഇഉആഅആഈഊ3.ഊആഊആഇഇഌഋഈഋആആഇഌഌ} + 신규:{num2} = {ഊഅഌഌഌആഉഋഇഉആഅആഈഊ2.ഊആഊആഇഇഌഋഈഋആആഇഌഌ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\ReactiveBarrier.cs", 40);
			sbyte b = Math.Max(OBF_22135.OBF_26151, OBF_4227.OBF_26151);
			OBF_24864.WriteLine($"리액티브배리어 수명 선택. 기존:{ഈഋഋആഅആഈആആഋഋഋഊഈഈ.ഋഅഈഉഊആഊഊഇഅഉഋഉഊഇ} 신규:{ഊഅഌഌഌആഉഋഇഉആഅആഈഊ2.ഋഅഈഉഊആഊഊഇഅഉഋഉഊഇ} 최종:{b}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\ReactiveBarrier.cs", 43);
			OBF_22134.OBF_26151 = b;
		}
		return OBF_22134;
	}

	public override OBF_21847 OBF_23089()
	{
		OBF_21847 obj = base.OBF_23089();
		obj.OBF_9306 = OBF_22528;
		return obj;
	}

	public int OBF_25469(IDesignLogger OBF_24864, int OBF_20703)
	{
		int num = Math.Min(OBF_22528, OBF_20703);
		int num2 = OBF_22528;
		OBF_22528 -= num;
		OBF_24864.WriteLine($"발생 데미지 {ഉഋഇഊഌഈഇഌഋഈആഉഉഊഊ} 중 리액티브배리어에서 {num} 방어. 배리어hp:{num2} - {num} = {ഊആഊആഇഇഌഋഈഋആആഇഌഌ} 잔여데미지:{ഉഋഇഊഌഈഇഌഋഈആഉഉഊഊ - num}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\ReactiveBarrier.cs", 65);
		int num3 = OBF_20703 - num;
		if (num3 <= 0)
		{
			OBF_24864.WriteLine("리액티브배리어 방어로 유닛은 피해를 입지 않습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\ReactiveBarrier.cs", 70);
		}
		else
		{
			OBF_24864.WriteLine($"리액티브배리어 방어 후 남은 데미지 {num3}가 유닛에 적용됩니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\ReactiveBarrier.cs", 74);
		}
		return num3;
	}

	public override bool OBF_21097(in OBF_29274 OBF_11161)
	{
		return true;
	}
}
internal sealed class OBF_19457 : OBF_17715
{
	private int OBF_0411;

	public OBF_19457(OBF_14880 OBF_4462, OBF_29274 OBF_4227)
		: base(OBF_4462, OBF_4227)
	{
	}

	public override OBF_21847 OBF_23089()
	{
		OBF_21847 obj = base.OBF_23089();
		obj.OBF_9306 = OBF_0411;
		return obj;
	}

	public override void OBF_5210(OBF_26401 OBF_21678, OBF_15856 OBF_4183)
	{
		OBF_3981 OBF_3982 = OBF_4183.OBF_2011(OBF_21678.OBF_30294);
		if (OBF_3982.OBF_18206(OBF_21678.OBF_21762) != null)
		{
			Log.Warn($"[Resurrection] PositionIndex{ഊഅആഅഋആആഈഈഅഈഇഉഊഌ.ഊഅഇഈആഌഉഊഉഌഊഉഌഌഌ} is not null", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\Resurrection.cs", 31);
			return;
		}
		foreach (int item in (from e in OBF_21678.OBF_2308.OBF_29351.Where(delegate(OBF_17715 OBF_6150)
			{
				if (OBF_6150.OBF_17447.OBF_18206(OBF_11552.Aggro) && (OBF_6150.OBF_24205 == null || OBF_6150.OBF_24205.OBF_8462()))
				{
					return true;
				}
				return !OBF_6150.OBF_17447.OBF_29986;
			})
			select e.OBF_20047).ToList())
		{
			OBF_21678.OBF_2308.OBF_14297(item, OBF_6720: false);
		}
		if (OBF_21678.OBF_8846 != null)
		{
			OBF_21678.OBF_8846.OBF_21815();
		}
		if (!OBF_3982.OBF_23248(OBF_4183, OBF_21678))
		{
			Log.Error($"[Resurrection] SetResurrectionUnit failed. PositionIndex:{ഊഅആഅഋആആഈഈഅഈഇഉഊഌ.ഊഅഇഈആഌഉഊഉഌഊഉഌഌഌ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\Resurrection.cs", 52);
			return;
		}
		OBF_0411 = base.OBF_3835.OBF_5815 switch
		{
			OBF_11611.OBF_19967.NSETT_SELF => OBF_29012(base.OBF_24205), 
			OBF_11611.OBF_19967.NSETT_TARGET => OBF_29012(OBF_21678), 
			_ => OBF_29012(OBF_21678), 
		};
		OBF_21678.OBF_22121.OBF_33082();
		OBF_21678.OBF_18324(OBF_0411);
		using (OBF_10140 OBF_10141 = new OBF_10140(OBF_4183, OBF_1196: false))
		{
			OBF_10141.OBF_9980();
		}
		OBF_4183.OBF_5833(OBF_21678);
		OBF_4183.OBF_33128.OBF_30074(new OBF_11875
		{
			OBF_20716 = OBF_4183.OBF_0173,
			OBF_24205 = base.OBF_24205,
			OBF_19432 = OBF_21678
		});
	}

	private int OBF_29012(OBF_14880 OBF_30045)
	{
		return (int)((double)OBF_30045.OBF_14897(OBF_11611.OBF_27739.NST_HP) * ((double)base.OBF_3835.OBF_7567 / 10000.0));
	}

	[CompilerGenerated]
	internal static bool OBF_32797(OBF_17715 OBF_6150)
	{
		if (OBF_6150.OBF_17447.OBF_18206(OBF_11552.Aggro) && (OBF_6150.OBF_24205 == null || OBF_6150.OBF_24205.OBF_8462()))
		{
			return true;
		}
		if (OBF_6150.OBF_17447.OBF_29986)
		{
			return false;
		}
		return true;
	}
}
internal sealed class OBF_23872 : OBF_17715
{
	public OBF_23872(OBF_14880 OBF_4462, OBF_29274 OBF_4227)
		: base(OBF_4462, OBF_4227)
	{
	}

	public override OBF_21847 OBF_23089()
	{
		return base.OBF_23089();
	}

	public override void OBF_5210(OBF_26401 OBF_29694, OBF_15856 OBF_4183)
	{
		double num = 0.0;
		if (base.OBF_3835.OBF_9592 < OBF_11611.OBF_27739.NST_HP)
		{
			OBF_4183.OBF_28167.WriteLine($"{base.ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ}의 Se힐 효과가 {ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}에게 발동되지 않았습니다. 잘못된 statType:{base.അഌആആഈഇഌഋഅഈഉഇഋഋആ.ഇആഋഇഉഈഈഇഇഊഋഉഈഋഋ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\SkillEffectHeal.cs", 26);
			return;
		}
		if (base.OBF_3835.OBF_4549 == OBF_11611.OBF_19967.NSETT_SELF)
		{
			num = (double)base.OBF_24205.OBF_14897(base.OBF_3835.OBF_9592) * base.OBF_3835.OBF_15909.OBF_28933();
		}
		else if (base.OBF_3835.OBF_4549 == OBF_11611.OBF_19967.NSETT_TARGET)
		{
			num = (double)OBF_29694.OBF_14897(base.OBF_3835.OBF_9592) * base.OBF_3835.OBF_15909.OBF_28933();
		}
		int num2 = 10000;
		num2 += base.OBF_24205.OBF_14897(OBF_11611.OBF_27739.NST_RATE_HEAL_GIVE);
		num2 += OBF_29694.OBF_14897(OBF_11611.OBF_27739.NST_RATE_HEAL_RECEIVE);
		int num3 = (int)(num * num2.OBF_28933());
		if (num3 > 0)
		{
			OBF_29694.OBF_26934(num3);
			OBF_29694.OBF_29795.OBF_17461(num3);
			if (base.OBF_24205 is OBF_26401 OBF_26402)
			{
				OBF_26402.OBF_9073(num3);
			}
			OBF_4183.OBF_28167.WriteLine($"{base.ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ}의 Se힐 효과로 {ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}에게 {num3}만큼의 힐이 적용되었습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\SkillEffectHeal.cs", 55);
		}
	}
}
internal sealed class OBF_5738 : OBF_17715
{
	private int OBF_6181;

	public int OBF_26750 => OBF_6181;

	public OBF_5738(OBF_14880 OBF_4462, OBF_29274 OBF_4227)
		: base(OBF_4462, OBF_4227)
	{
		OBF_6181 = OBF_4227.OBF_1134;
	}

	public override OBF_21847 OBF_23089()
	{
		OBF_21847 obj = base.OBF_23089();
		obj.OBF_9306 = OBF_6181;
		return obj;
	}

	public void OBF_25469(OBF_15856 OBF_4183, int OBF_20703, bool OBF_11097)
	{
		IDesignLogger designLogger = OBF_4183.OBF_28167;
		if (!OBF_11097)
		{
			designLogger.WriteLine($"{base.ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 발생 데미지 {ഉഋഇഊഌഈഇഌഋഈആഉഉഊഊ} 무효. 카운트 차감 없음", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\SkillNullifier.cs", 32);
			return;
		}
		int num = OBF_6181;
		OBF_6181--;
		designLogger.WriteLine($"{base.ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 발생 데미지 {ഉഋഇഊഌഈഇഌഋഈആഉഉഊഊ} 무효. 카운트 변화:{num} -> {ആഈഈഌഊഊഈഇഋആഌഋഈആഅ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\SkillNullifier.cs", 39);
	}

	public override bool OBF_21097(in OBF_29274 OBF_11161)
	{
		if (OBF_11161.OBF_17447.OBF_18206(OBF_11552.SkillNullifier))
		{
			return OBF_11161.OBF_1134 > OBF_6181;
		}
		return false;
	}
}
public class OBF_1809 : OBF_17715
{
	[CompilerGenerated]
	private sealed class OBF_2787
	{
		public OBF_14880 caster;

		public OBF_3025 buffTemplet;

		internal bool OBF_24278(OBF_26401 unit)
		{
			return unit.OBF_17789 != caster.OBF_17789;
		}

		internal bool OBF_11375(OBF_17715 b)
		{
			return string.Equals(b.OBF_17447.OBF_8402, buffTemplet.OBF_8861);
		}
	}

	public OBF_1809(OBF_14880 OBF_4462, OBF_29274 OBF_10885, int OBF_6168)
		: base(OBF_4462, OBF_10885)
	{
		if (base.OBF_4580 is List<OBF_3750> list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				OBF_3750 OBF_3751 = list[i];
				list[i] = OBF_3751.OBF_31805(OBF_3751.OBF_2895 * OBF_6168);
			}
		}
	}

	public static OBF_1809 OBF_33596(OBF_14880 OBF_4462, OBF_29274 OBF_7939, OBF_15856 OBF_4183)
	{
		OBF_3025 buffTemplet = OBF_7939.OBF_17447;
		int num = 0;
		IDesignLogger designLogger = OBF_4183.OBF_28167;
		using (new IDesignLogger.Indentation(designLogger))
		{
			designLogger.WriteHead($"{buffTemplet.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 효과 개수에 따른 스탯 팩터 계산. 이로운 효과: {buffTemplet.ഉഈഋഅഇഈആഅഌഇഈഋഌഅഇ}, 해로운 효과: {buffTemplet.ആഈഈഋഋഉഉഌഅഈഇഈഋഋഌ}, 대상: {buffTemplet.ഌഋഈആആഇഌആഊഋഊഊആഋഊ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\StatMultiplierBuff.cs", 30);
			List<OBF_26401> list = new List<OBF_26401>();
			switch (buffTemplet.OBF_33656)
			{
			case OBF_11611.OBF_19967.NSETT_SELF:
				if (OBF_4462 is OBF_26401 item)
				{
					list.Add(item);
				}
				break;
			case OBF_11611.OBF_19967.NSETT_TARGET:
			{
				OBF_26401 OBF_26402 = OBF_4462.OBF_5315();
				if (OBF_26402 != null)
				{
					list.Add(OBF_26402);
				}
				else
				{
					designLogger.WriteLine("  " + buffTemplet.OBF_6032 + " - 스킬 대상을 지정할 수 없습니다..", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\StatMultiplierBuff.cs", 50);
				}
				break;
			}
			case OBF_11611.OBF_19967.NSETT_MYTEAM_ALL:
				list.AddRange(OBF_4183.OBF_31901(OBF_4462.OBF_30294).OBF_17693);
				break;
			case OBF_11611.OBF_19967.NSETT_MYTEAM_ALL_NOT_SELF:
				list.AddRange(OBF_4183.OBF_31901(OBF_4462.OBF_30294).OBF_17693.Where((OBF_26401 unit) => unit.OBF_17789 != OBF_4462.OBF_17789));
				break;
			case OBF_11611.OBF_19967.NSETT_ENEMY_ALL:
				list.AddRange(OBF_4183.OBF_13446(OBF_4462.OBF_30294).OBF_17693);
				break;
			}
			foreach (OBF_26401 item2 in list)
			{
				designLogger.WriteLine($"  {buffTemplet.ആഈആഈഋഉഇആഈആഋആഈഋഅ} - 대상 지정: {item2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\StatMultiplierBuff.cs", 67);
			}
			if (!string.IsNullOrEmpty(buffTemplet.OBF_8861))
			{
				int num2 = list.SelectMany((OBF_26401 u) => u.OBF_2308.OBF_29351).Count((OBF_17715 b) => string.Equals(b.OBF_17447.OBF_8402, buffTemplet.OBF_8861));
				if (buffTemplet.OBF_3175 > 0 && buffTemplet.OBF_3175 < num2)
				{
					num2 = buffTemplet.OBF_3175;
				}
				num += num2;
				designLogger.WriteLine($"  {buffTemplet.ആഈആഈഋഉഇആഈആഋആഈഋഅ} - 특정 버프이로운 효과 총 수량: {num2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\StatMultiplierBuff.cs", 80);
				return new OBF_1809(OBF_4462, OBF_7939, num);
			}
			if (buffTemplet.OBF_19320)
			{
				int num3 = list.SelectMany((OBF_26401 u) => u.OBF_2308.OBF_29351).Count((OBF_17715 b) => b.OBF_17447.OBF_27420);
				if (buffTemplet.OBF_3175 > 0 && buffTemplet.OBF_3175 < num3)
				{
					num3 = buffTemplet.OBF_3175;
				}
				num += num3;
				designLogger.WriteLine($"  {buffTemplet.ആഈആഈഋഉഇആഈആഋആഈഋഅ} - 이로운 효과 총 수량: {num3}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\StatMultiplierBuff.cs", 96);
			}
			if (buffTemplet.OBF_6176)
			{
				int num4 = list.SelectMany((OBF_26401 u) => u.OBF_2308.OBF_29351).Count((OBF_17715 b) => b.OBF_17447.OBF_25566);
				if (buffTemplet.OBF_3175 > 0 && buffTemplet.OBF_3175 < num4)
				{
					num4 = buffTemplet.OBF_3175;
				}
				num += num4;
				designLogger.WriteLine($"  {buffTemplet.ആഈആഈഋഉഇആഈആഋആഈഋഅ} - 해로운 효과 총 수량: {num4}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\StatMultiplierBuff.cs", 109);
			}
			return new OBF_1809(OBF_4462, OBF_7939, num);
		}
	}
}
internal sealed class OBF_0855 : OBF_17715
{
	public OBF_0855(OBF_14880 OBF_4462, OBF_29274 OBF_4227)
		: base(OBF_4462, OBF_4227)
	{
	}

	public override void OBF_5210(OBF_26401 OBF_29694, OBF_15856 OBF_4183)
	{
		OBF_30471 OBF_30472 = OBF_30471.OBF_10454(base.OBF_3835.OBF_30386);
		if (OBF_30472 == null)
		{
			OBF_4183.OBF_28167.WriteLine($"[Summon]{base.അഌആആഈഇഌഋഅഈഉഇഋഋആ.ഌഅഇഊഇഊഊആഊആഌഅഉഈഊ}. 소환 템플릿을 찾을 수 없습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\BuffTypes\\Summon.cs", 20);
			return;
		}
		int OBF_25215 = 1;
		if (OBF_4183 is OBF_28062 OBF_28063)
		{
			OBF_25215 = OBF_28063.OBF_17447?.OBF_8961 ?? 1;
		}
		OBF_3981 OBF_3982 = OBF_4183.OBF_2011(OBF_29694.OBF_30294);
		List<OBF_26401> list = new List<OBF_26401>();
		foreach (OBF_33732 item in OBF_30472.OBF_33368)
		{
			OBF_26401 OBF_26402 = new OBF_26401(OBF_4183, item, OBF_25215, OBF_29694.OBF_16264, OBF_29694.OBF_30294);
			if (OBF_3982.OBF_1624(OBF_4183, OBF_26402))
			{
				list.Add(OBF_26402);
				OBF_4183.OBF_33128.OBF_30074(new OBF_0649
				{
					OBF_20716 = OBF_4183.OBF_0173,
					OBF_24205 = base.OBF_24205,
					OBF_19432 = OBF_26402
				});
			}
		}
		if (list.Count > 0)
		{
			OBF_4183.OBF_27643(list);
		}
		using OBF_10140 OBF_10141 = new OBF_10140(OBF_4183, OBF_1196: false);
		OBF_10141.OBF_9980();
	}
}
[DefaultMember("Item")]
public sealed class OBF_29685 : OBF_31445
{
	private readonly bool[] OBF_17043 = new bool[EnumUtil<OBF_11552>.Count];

	public bool OBF_17398
	{
		get
		{
			return OBF_17043[(int)OBF_29359];
		}
		set
		{
			OBF_17043[(int)OBF_29359] = value;
		}
	}

	public void OBF_0307()
	{
		Array.Clear(OBF_17043, 0, OBF_17043.Length);
	}
}
public sealed class OBF_17974
{
	public int OBF_2748 { get; private set; }

	public int OBF_33362 { get; private set; }

	public void OBF_28479()
	{
		OBF_2748 = 0;
		OBF_33362 = 0;
	}

	public void OBF_15635(int OBF_11841, int OBF_7373)
	{
		OBF_2748 = OBF_11841;
		OBF_33362 = OBF_7373;
	}

	public bool OBF_33868()
	{
		if (OBF_2748 == 0)
		{
			return false;
		}
		return true;
	}

	public void OBF_23618(int OBF_15196)
	{
		if (OBF_33362 <= OBF_15196)
		{
			OBF_28479();
		}
	}

	public OBF_28991 OBF_23089()
	{
		return new OBF_28991
		{
			OBF_10566 = OBF_2748,
			OBF_20151 = OBF_33362
		};
	}
}
internal static class OBF_28948
{
	public static OBF_17715 OBF_33596(OBF_14880 OBF_4462, OBF_26401 OBF_29694, OBF_17715 OBF_16626, OBF_29274 OBF_7939, OBF_15856 OBF_4183)
	{
		OBF_7939.OBF_18091(OBF_4183.OBF_0173);
		OBF_3025 OBF_3026 = OBF_7939.OBF_17447;
		if (OBF_3026.OBF_18206(OBF_11552.Barrier))
		{
			return OBF_28368.OBF_33596(OBF_4462, OBF_29694, OBF_7939, OBF_16626, OBF_4183.OBF_28167);
		}
		if (OBF_3026.OBF_18206(OBF_11552.ReactiveBarrier))
		{
			return OBF_22133.OBF_33596(OBF_4462, OBF_29694, OBF_7939, OBF_16626, OBF_4183.OBF_28167);
		}
		if (OBF_3026.OBF_18206(OBF_11552.SkillNullifier))
		{
			return new OBF_5738(OBF_4462, OBF_7939);
		}
		if (OBF_3026.OBF_19320 || OBF_3026.OBF_6176)
		{
			return OBF_1809.OBF_33596(OBF_4462, OBF_7939, OBF_4183);
		}
		if (!string.IsNullOrEmpty(OBF_3026.OBF_8861))
		{
			return OBF_1809.OBF_33596(OBF_4462, OBF_7939, OBF_4183);
		}
		if (OBF_3026.OBF_18206(OBF_11552.Resurrection))
		{
			return new OBF_19457(OBF_29694, OBF_7939);
		}
		if (OBF_7939.OBF_17447.OBF_31627 && OBF_16626 != null)
		{
			OBF_17715 OBF_17716 = new OBF_17715(OBF_4462, OBF_7939);
			if (!OBF_17716.OBF_27660(OBF_16626))
			{
				return OBF_16626;
			}
			return OBF_17716;
		}
		if (OBF_7939.OBF_28585 > 0)
		{
			return new OBF_27275(OBF_4462, OBF_7939);
		}
		if (OBF_3026.OBF_18206(OBF_11552.SkillEffectHeal))
		{
			return new OBF_23872(OBF_4462, OBF_7939);
		}
		if (OBF_3026.OBF_18206(OBF_11552.InstantDamage))
		{
			return new OBF_18915(OBF_4462, OBF_7939);
		}
		if (OBF_3026.OBF_18206(OBF_11552.AddDamage))
		{
			return new OBF_9197(OBF_4462, OBF_7939);
		}
		if (OBF_3026.OBF_18206(OBF_11552.Summon))
		{
			return new OBF_0855(OBF_4462, OBF_7939);
		}
		if (OBF_3026.OBF_18206(OBF_11552.DamageBreak))
		{
			return new OBF_3518(OBF_4462, OBF_7939);
		}
		if (OBF_3026.OBF_18206(OBF_11552.ChangeSkill))
		{
			return new OBF_2562(OBF_4462, OBF_7939);
		}
		if (OBF_7939.OBF_17447.OBF_22485 > 0 && OBF_16626 != null)
		{
			OBF_16626.OBF_31430(OBF_7939.OBF_26151);
			return OBF_16626;
		}
		return new OBF_17715(OBF_4462, OBF_7939);
	}
}
public sealed class OBF_29274
{
	public int OBF_28138 { get; }

	public OBF_3025 OBF_17447 { get; private set; }

	public int OBF_4989 { get; private set; }

	public OBF_11611.OBF_9158 OBF_7166 { get; private set; }

	public BasisPointOld OBF_26239 { get; }

	public sbyte OBF_26151 { get; private set; }

	public IEnumerable<int> OBF_12376 { get; }

	public int OBF_1134 { get; }

	public int OBF_8754 { get; }

	public string OBF_31357 { get; }

	public BasisPointOld OBF_28287 { get; }

	public OBF_11611.OBF_19967 OBF_31907 { get; }

	public OBF_11611.OBF_27739 OBF_24716 { get; }

	public OBF_11611.OBF_19967 OBF_18910 { get; }

	public bool OBF_8745 { get; private set; }

	public OBF_11611.OBF_19967 OBF_5815 { get; }

	public int OBF_7567 { get; }

	public int OBF_18148 { get; }

	public int OBF_33201 { get; }

	public int OBF_28585 { get; }

	public bool OBF_15160 => OBF_17447.OBF_15160;

	public bool OBF_31565 => OBF_17447.OBF_31565;

	public OBF_11611.OBF_20984 OBF_5184 { get; }

	public int OBF_9633 { get; }

	public int OBF_20941 { get; }

	public OBF_11611.OBF_19967 OBF_4549 { get; }

	public OBF_11611.OBF_27739 OBF_9592 { get; }

	public int OBF_15909 { get; }

	public int OBF_0326 { get; }

	public OBF_11611.OBF_19967 OBF_6211 { get; }

	public OBF_11611.OBF_27739 OBF_22758 { get; }

	public int OBF_16589 { get; }

	public int OBF_30844 { get; }

	public int OBF_30386 { get; }

	public int OBF_13572 { get; }

	public int OBF_0282 { get; }

	public bool OBF_6192 { get; }

	public bool OBF_10450 { get; }

	public OBF_4283 OBF_2969 { get; }

	public OBF_4283 OBF_17612 { get; }

	public bool OBF_13228 { get; private set; }

	public OBF_29274(OBF_3025 OBF_8111)
	{
		<OBF_8154>k__BackingField = 0;
		OBF_17447 = OBF_8111;
		OBF_7166 = OBF_11611.OBF_9158.NSEAT_INSTANT;
		<OBF_33689>k__BackingField = BasisPointOld.Zero;
		OBF_26151 = 1;
		<OBF_24733>k__BackingField = Enumerable.Empty<int>();
		<OBF_7737>k__BackingField = 0;
		<OBF_21766>k__BackingField = 0;
		<OBF_15421>k__BackingField = string.Empty;
		<OBF_3644>k__BackingField = BasisPointOld.Zero;
		<OBF_28771>k__BackingField = OBF_11611.OBF_19967.Invalid;
		<OBF_23314>k__BackingField = OBF_11611.OBF_27739.NST_HP;
		<OBF_11186>k__BackingField = OBF_8111.OBF_33656;
		OBF_8745 = false;
		<OBF_27549>k__BackingField = OBF_11611.OBF_19967.Invalid;
		<OBF_15267>k__BackingField = 0;
		<OBF_10163>k__BackingField = 0;
		<OBF_5607>k__BackingField = 0;
		<OBF_20314>k__BackingField = 0;
		<OBF_22003>k__BackingField = OBF_11611.OBF_20984.NSI_INVALID;
		<OBF_34331>k__BackingField = 0;
		<OBF_31668>k__BackingField = 0;
		<OBF_29286>k__BackingField = OBF_11611.OBF_19967.Invalid;
		<OBF_22565>k__BackingField = (OBF_11611.OBF_27739)(-1);
		<OBF_12219>k__BackingField = 0;
		<OBF_31102>k__BackingField = 0;
		<OBF_10252>k__BackingField = OBF_11611.OBF_19967.Invalid;
		<OBF_5543>k__BackingField = (OBF_11611.OBF_27739)(-1);
		<OBF_21151>k__BackingField = 0;
		<OBF_9107>k__BackingField = 0;
		<OBF_17973>k__BackingField = 0;
		<OBF_28570>k__BackingField = -1;
		<OBF_4732>k__BackingField = -1;
		<OBF_10070>k__BackingField = false;
		<OBF_2954>k__BackingField = false;
		<OBF_7288>k__BackingField = null;
		<OBF_6178>k__BackingField = null;
		OBF_13228 = false;
	}

	public OBF_29274(OBF_7296 OBF_32014)
	{
		OBF_17447 = OBF_32014.OBF_30131;
		<OBF_8154>k__BackingField = OBF_32014.OBF_1446;
		OBF_7166 = OBF_32014.OBF_33750.OBF_22090;
		<OBF_33689>k__BackingField = OBF_32014.OBF_26239;
		OBF_26151 = OBF_32014.OBF_18246;
		<OBF_24733>k__BackingField = OBF_32014.OBF_12376;
		<OBF_7737>k__BackingField = OBF_32014.OBF_1134;
		<OBF_21766>k__BackingField = OBF_32014.OBF_8754;
		<OBF_15421>k__BackingField = OBF_32014.OBF_23322;
		<OBF_3644>k__BackingField = OBF_32014.OBF_28287;
		<OBF_28771>k__BackingField = OBF_32014.OBF_31907;
		<OBF_23314>k__BackingField = OBF_32014.OBF_24716;
		<OBF_11186>k__BackingField = OBF_32014.OBF_18910;
		<OBF_27549>k__BackingField = OBF_32014.OBF_5815;
		<OBF_15267>k__BackingField = OBF_32014.OBF_7567;
		<OBF_10163>k__BackingField = OBF_32014.OBF_18148;
		<OBF_5607>k__BackingField = OBF_32014.OBF_33201;
		<OBF_20314>k__BackingField = OBF_32014.OBF_28585;
		<OBF_22003>k__BackingField = OBF_32014.OBF_5184;
		<OBF_34331>k__BackingField = OBF_32014.OBF_9633;
		<OBF_31668>k__BackingField = OBF_32014.OBF_20941;
		<OBF_29286>k__BackingField = OBF_32014.OBF_4549;
		<OBF_22565>k__BackingField = OBF_32014.OBF_9592;
		<OBF_12219>k__BackingField = OBF_32014.OBF_15909;
		<OBF_31102>k__BackingField = OBF_32014.OBF_0326;
		<OBF_10252>k__BackingField = OBF_32014.OBF_6211;
		<OBF_5543>k__BackingField = OBF_32014.OBF_22758;
		<OBF_21151>k__BackingField = OBF_32014.OBF_16589;
		<OBF_9107>k__BackingField = OBF_32014.OBF_30844;
		<OBF_17973>k__BackingField = OBF_32014.OBF_30386;
		<OBF_28570>k__BackingField = OBF_32014.OBF_13572;
		<OBF_4732>k__BackingField = OBF_32014.OBF_0282;
		<OBF_10070>k__BackingField = OBF_32014.OBF_6192;
		<OBF_2954>k__BackingField = OBF_32014.OBF_10450;
		<OBF_7288>k__BackingField = OBF_32014.OBF_2969;
		<OBF_6178>k__BackingField = OBF_32014.OBF_17612;
		OBF_26313? obj = OBF_32014.OBF_15074;
		if (obj != null && obj.OBF_11939.Count == 0)
		{
			OBF_13228 = true;
		}
	}

	public OBF_29274 OBF_22686(OBF_3025 OBF_8111)
	{
		OBF_17447 = OBF_8111;
		return this;
	}

	public OBF_29274 OBF_18091(int OBF_7373)
	{
		OBF_4989 = OBF_7373;
		return this;
	}

	public OBF_29274 OBF_6408(bool OBF_3825)
	{
		OBF_8745 = OBF_3825;
		return this;
	}

	public OBF_29274 OBF_29004(OBF_11611.OBF_9158 OBF_15218)
	{
		OBF_7166 = OBF_15218;
		return this;
	}

	public OBF_29274 OBF_31430(sbyte OBF_0959)
	{
		OBF_26151 = OBF_0959;
		return this;
	}
}
public interface OBF_26126
{
	OBF_8141? OBF_24995(OBF_26401 OBF_11162);

	bool OBF_11426(ISerializable OBF_33424, OBF_23416 OBF_24331, OBF_15856 OBF_4183)
	{
		return false;
	}
}
[DefaultMember("Item")]
public interface OBF_31445
{
	bool OBF_17398 { get; }

	bool OBF_0944()
	{
		if (!this.OBF_18206(OBF_11552.Stun))
		{
			return this.OBF_18206(OBF_11552.Sleep);
		}
		return true;
	}
}
public sealed class OBF_27127
{
	private readonly OBF_15856 OBF_4183;

	private readonly List<OBF_31413> OBF_29135 = new List<OBF_31413>();

	private readonly List<OBF_5286> OBF_16983 = new List<OBF_5286>();

	public int OBF_26375 => OBF_29135.Count;

	private IDesignLogger OBF_31787 => OBF_4183.OBF_28167;

	public OBF_27127(OBF_15856 OBF_4183)
	{
		this.OBF_4183 = OBF_4183;
	}

	public static int OBF_28899(OBF_14880 OBF_4462, OBF_26401 OBF_29694, double OBF_6447)
	{
		double num = 0.0;
		if (OBF_4462 is OBF_26401 OBF_26402)
		{
			num = OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP).OBF_28933() + OBF_8665.OBF_28028(OBF_26402, OBF_29694).OBF_28933() + OBF_8665.OBF_12490(OBF_26402, OBF_29694).OBF_28933();
			if (OBF_29694.OBF_22121.OBF_21481())
			{
				num += OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_BREAK).OBF_28933();
			}
		}
		return (int)((OBF_6447 + OBF_6447 * num) * OBF_26925.OBF_20393.OBF_29600);
	}

	public void OBF_26884(OBF_31413 OBF_22183)
	{
		OBF_29135.Add(OBF_22183);
	}

	public bool OBF_17358()
	{
		if (OBF_29135.Count == 0)
		{
			return false;
		}
		List<IGrouping<int, OBF_31413>> list = (from e in OBF_29135
			orderby e.OBF_20047
			group e by e.OBF_20047 into @group
			orderby @group.Select((OBF_31413 history) => history.OBF_19432.OBF_17789).Distinct().Count() descending
			select @group).ToList();
		OBF_29135.Clear();
		foreach (IGrouping<int, OBF_31413> item in list)
		{
			List<OBF_27980> list2 = new List<OBF_27980>();
			int OBF_32644 = OBF_4183.OBF_33128.OBF_0641();
			foreach (OBF_31413 item2 in item)
			{
				if (item2.OBF_19432.OBF_8462() && item2.OBF_13228 && !OBF_7379(item2))
				{
					OBF_31787.WriteLine($"[AddDamage] {item2.ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ}에게 buffId:{item2.ഉഊഅഋഊഅഈഌഇഉഅഌഌഈഊ}으로 데미지 처리하려 했으나 대체 타겟을 찾지 못하여 스킵함.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\AddDamageController.cs", 84);
					continue;
				}
				int num = item2.OBF_19432.OBF_10131();
				OBF_27980 OBF_27981 = OBF_4183.OBF_30385.OBF_12991(OBF_32644, item2.OBF_19432, item2.OBF_26966, item2.OBF_32125, item2.OBF_26605);
				if (OBF_27981 == null)
				{
					OBF_31787.WriteLine($"[AddDamage] {item2.ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ}에게 buffId:{item2.ഉഊഅഋഊഅഈഌഇഉഅഌഌഈഊ}으로 데미지 처리하였으나 피해가 발생하지 않았음.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\AddDamageController.cs", 93);
					continue;
				}
				int num2 = item2.OBF_19432.OBF_10131();
				list2.Add(OBF_27981);
				OBF_31787.WriteLine($"[AddDamage] {item2.ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ}에게 buffId:{item2.ഉഊഅഋഊഅഈഌഇഉഅഌഌഈഊ}으로 {item2.ഋഇഅഉആഉഌഈഌഊഅഋഈഇഊ} - {ഋഉഅഇഅഇആഌഌആഌഉഇആഌ2.ഇഊഈഊഅഇഇഊആഅഊഋഇഊഅ}(피해분배) 만큼의 데미지 처리!! beforeHp:{num} -> afterHp:{num2} / trueDamage:{item2.ഌഈഉഋഊആഊഉഋഅഈഇആഌആ} finalDamage:{ഋഉഅഇഅഇആഌഌആഌഉഇആഌ2.ഉഌഋആഌഇഌഈഊഅഊഊഊഉഉ} realDamage:{num - num2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\AddDamageController.cs", 100);
			}
			List<IGrouping<short?, OBF_27980>> list3 = (from e in list2
				group e by e?.OBF_26218?.OBF_11841).ToList();
			list2.Clear();
			foreach (IGrouping<short?, OBF_27980> item3 in list3)
			{
				int num3 = 0;
				int num4 = 0;
				foreach (OBF_27980 item4 in item3)
				{
					if (item4 != null)
					{
						num3 += item4.OBF_21518;
						num4 += item4.OBF_11593;
					}
				}
				OBF_27980 OBF_27982 = item3.Last().DeepCopy();
				if (OBF_27982 != null)
				{
					OBF_27982.OBF_21518 = num3;
					OBF_27982.OBF_11593 = num4;
					list2.Add(OBF_27982);
				}
			}
			foreach (OBF_26401 item5 in OBF_4183.OBF_19136())
			{
				item5.OBF_2308.OBF_10144();
			}
			OBF_5286 OBF_5287 = new OBF_5286();
			OBF_5287.OBF_15830 = item.Key;
			OBF_5287.OBF_20312.AddRange(list2);
			OBF_5287.OBF_33936 = OBF_4183.OBF_14818.OBF_7722().DeepCopy();
			OBF_5287.OBF_0011 = OBF_4183.OBF_31016.OBF_7722().DeepCopy();
			OBF_16983.Add(OBF_5287);
		}
		return true;
	}

	public List<OBF_5286> OBF_23089()
	{
		List<OBF_5286> result = new List<OBF_5286>(OBF_16983);
		OBF_16983.Clear();
		return result;
	}

	private bool OBF_7379(OBF_31413 OBF_13211)
	{
		if (OBF_13211.OBF_19432.OBF_21545())
		{
			return false;
		}
		IEnumerable<OBF_26401> enumerable = OBF_13211.OBF_2260 switch
		{
			OBF_3715.Ateam => OBF_4183.OBF_14818.OBF_17693, 
			OBF_3715.Bteam => OBF_4183.OBF_31016.OBF_17693, 
			_ => null, 
		};
		if (enumerable == null || !enumerable.Any())
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_13211.OBF_19432;
		OBF_26401 OBF_23266 = enumerable.OrderBy((OBF_26401 x) => RandomGenerator.RandomInt()).First();
		OBF_13211.OBF_19356(OBF_23266);
		OBF_13211.OBF_27765(OBF_28899(OBF_13211.OBF_11877, OBF_13211.OBF_19432, OBF_13211.OBF_2464));
		OBF_4183.OBF_28167.WriteLine($"[AddDamage] {ഈഅഈഉഇഊആഊഈആഅഊഈഉഌ.ഇഊഌഉഈഌഊആആഊഅഌഌഅആ}의 AddDamage 버프는 {ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2}이 사망하여, {ഈഅഈഉഇഊആഊഈആഅഊഈഉഌ.ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ}에게 {ഈഅഈഉഇഊആഊഈആഅഊഈഉഌ.ഋഇഅഉആഉഌഈഌഊഅഋഈഇഊ}만큼의 추가데미지(공격력)가 생성 되었습니다. TruDamage:{ഈഅഈഉഇഊആഊഈആഅഊഈഉഌ.ഌഈഉഋഊആഊഉഋഅഈഇആഌആ} AttackerStatDamage:{ഈഅഈഉഇഊആഊഈആഅഊഈഉഌ.അഉഉഇഊഉആഋഉഋആഊഊഈആ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\AddDamageController.cs", 184);
		return true;
	}
}
public sealed class OBF_31413
{
	[CompilerGenerated]
	private OBF_11611.OBF_19967 <OBF_11186>k__BackingField;

	public int OBF_20047 { get; private set; }

	public int OBF_26966 { get; private set; }

	public OBF_26401 OBF_19432 { get; private set; }

	public bool OBF_32125 { get; private set; }

	public OBF_3715 OBF_26605 { get; private set; }

	public double OBF_2464 { get; private set; }

	private OBF_11611.OBF_19967 OBF_18910
	{
		[CompilerGenerated]
		set
		{
			<OBF_11186>k__BackingField = value;
		}
	}

	public OBF_14880 OBF_11877 { get; private set; }

	public OBF_3715 OBF_2260 { get; private set; }

	public bool OBF_13228 { get; private set; }

	public OBF_31413(int OBF_15830, int OBF_21518, OBF_26401 OBF_29694, bool OBF_2230, OBF_3715 OBF_5291, double OBF_9016, OBF_11611.OBF_19967 OBF_24901, OBF_14880 OBF_12466, OBF_3715 OBF_10139, bool OBF_14124)
	{
		OBF_20047 = OBF_15830;
		OBF_26966 = OBF_21518;
		OBF_19432 = OBF_29694;
		OBF_32125 = OBF_2230;
		OBF_26605 = OBF_5291;
		OBF_2464 = OBF_9016;
		OBF_18910 = OBF_24901;
		OBF_11877 = OBF_12466;
		OBF_2260 = OBF_10139;
		OBF_13228 = OBF_14124;
	}

	public void OBF_19356(OBF_26401 OBF_23266)
	{
		OBF_19432 = OBF_23266;
	}

	public void OBF_27765(int OBF_21518)
	{
		OBF_26966 = OBF_21518;
	}
}
public sealed class OBF_20769
{
	[Serializable]
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9 = new <>c();

		public static Func<OBF_26401, string> <>9__7_1;

		public static Func<OBF_26401, int> <>9__7_2;

		public static Predicate<OBF_26401> <>9__9_0;

		public static Func<OBF_26401, string> <>9__9_2;

		public static Func<OBF_26401, int> <>9__9_1;

		public static Func<OBF_26401, bool> <>9__15_0;

		public static Func<OBF_26401, bool> <>9__15_1;

		public static Predicate<OBF_26401> <>9__19_6;

		public static Func<OBF_26401, int> <>9__19_7;

		public static Func<OBF_26401, int> <>9__19_8;

		public static Func<OBF_26401, int> <>9__19_9;

		public static Func<OBF_26401, int> <>9__19_10;

		public static Func<OBF_26401, int> <>9__19_11;

		public static Func<OBF_26401, int> <>9__19_12;

		public static Func<OBF_26401, int> <>9__19_13;

		public static Func<OBF_26401, int> <>9__19_14;

		public static Func<OBF_26401, int> <>9__19_15;

		public static Func<OBF_26401, int> <>9__19_16;

		public static Predicate<OBF_26401> <>9__19_17;

		public static Func<OBF_26401, bool> <>9__19_26;

		public static Func<OBF_26401, int> <>9__19_28;

		public static Predicate<OBF_26401> <>9__19_18;

		public static Func<OBF_17715, bool> <>9__19_32;

		public static Func<OBF_26401, bool> <>9__19_20;

		public static Func<OBF_17715, bool> <>9__19_33;

		public static Func<OBF_26401, bool> <>9__19_21;

		public static Func<OBF_26401, bool> <>9__19_22;

		public static Func<OBF_26401, int> <>9__19_39;

		public static Func<OBF_26401, bool> <>9__19_23;

		public static Func<OBF_26401, bool> <>9__19_24;

		public static Func<int, int, bool> <>9__19_40;

		public static Func<int, int, bool> <>9__19_41;

		public static Func<OBF_26401, bool> <>9__20_2;

		public static Func<OBF_26401, bool> <>9__20_3;

		public static Func<OBF_26401, bool> <>9__20_4;

		public static Func<OBF_26401, bool> <>9__20_5;

		public static Func<OBF_26401, bool> <>9__20_6;

		public static Func<OBF_26401, bool> <>9__20_7;

		public static Func<OBF_17715, bool> <>9__22_4;

		public static Func<OBF_17715, bool> <>9__22_5;

		public static Func<OBF_17715, bool> <>9__22_6;

		public static Func<OBF_17715, bool> <>9__22_7;

		internal string OBF_31050(OBF_26401 x)
		{
			return x.OBF_17447.OBF_6032;
		}

		internal int OBF_4632(OBF_26401 x)
		{
			return RandomGenerator.RandomInt();
		}

		internal bool OBF_14071(OBF_26401 x)
		{
			return x.OBF_30043.OBF_18206(OBF_11552.Hide);
		}

		internal string OBF_14807(OBF_26401 x)
		{
			return x.OBF_17447.OBF_6032;
		}

		internal int OBF_7183(OBF_26401 x)
		{
			return RandomGenerator.RandomInt();
		}

		internal bool OBF_7884(OBF_26401 x)
		{
			return x.OBF_26892;
		}

		internal bool OBF_23521(OBF_26401 x)
		{
			return x.OBF_26892;
		}

		internal bool OBF_22418(OBF_26401 target)
		{
			return target.OBF_17317;
		}

		internal int OBF_8704(OBF_26401 target)
		{
			return target.OBF_14897(OBF_11611.OBF_27739.NST_ATK);
		}

		internal int OBF_8317(OBF_26401 target)
		{
			return (int)(target.OBF_1455() * 10000f);
		}

		internal int OBF_22363(OBF_26401 target)
		{
			return target.OBF_2758();
		}

		internal int OBF_10381(OBF_26401 target)
		{
			return target.OBF_29795.OBF_15541;
		}

		internal int OBF_22786(OBF_26401 target)
		{
			return target.OBF_14897(OBF_11611.OBF_27739.NST_TURN_SPEED);
		}

		internal int OBF_33711(OBF_26401 target)
		{
			return target.OBF_14897(OBF_11611.OBF_27739.NST_ATK);
		}

		internal int OBF_31910(OBF_26401 target)
		{
			return (int)(target.OBF_1455() * 10000f);
		}

		internal int OBF_32470(OBF_26401 target)
		{
			return target.OBF_2758();
		}

		internal int OBF_0213(OBF_26401 target)
		{
			return target.OBF_29795.OBF_15541;
		}

		internal int OBF_23825(OBF_26401 target)
		{
			return target.OBF_14897(OBF_11611.OBF_27739.NST_TURN_SPEED);
		}

		internal bool OBF_30759(OBF_26401 target)
		{
			return !target.OBF_30043.OBF_18206(OBF_11552.Invincible);
		}

		internal bool OBF_30704(OBF_26401 target)
		{
			return target.OBF_29795.OBF_0728 == OBF_11611.OBF_14669.NUPS_PLAY;
		}

		internal int OBF_5282(OBF_26401 x)
		{
			return RandomGenerator.RandomInt();
		}

		internal bool OBF_5979(OBF_26401 target)
		{
			return target.OBF_26892;
		}

		internal bool OBF_8898(OBF_26401 target)
		{
			return target.OBF_2308.OBF_29351.Any((OBF_17715 buff) => buff.OBF_17447.OBF_3108 && buff.OBF_17447.OBF_14228);
		}

		internal bool OBF_34172(OBF_17715 buff)
		{
			if (buff.OBF_17447.OBF_3108)
			{
				return buff.OBF_17447.OBF_14228;
			}
			return false;
		}

		internal bool OBF_22917(OBF_26401 target)
		{
			return target.OBF_2308.OBF_29351.Any((OBF_17715 buff) => buff.OBF_17447.OBF_3108 && !buff.OBF_17447.OBF_14228);
		}

		internal bool OBF_19467(OBF_17715 buff)
		{
			if (buff.OBF_17447.OBF_3108)
			{
				return !buff.OBF_17447.OBF_14228;
			}
			return false;
		}

		internal bool OBF_21906(OBF_26401 target)
		{
			return target.OBF_13239;
		}

		internal int OBF_12397(OBF_26401 x)
		{
			return RandomGenerator.RandomInt();
		}

		internal bool OBF_20853(OBF_26401 target)
		{
			return target.OBF_22121.OBF_21481();
		}

		internal bool OBF_31369(OBF_26401 target)
		{
			return !target.OBF_22121.OBF_21481();
		}

		internal bool OBF_12936(int x, int y)
		{
			return x > y;
		}

		internal bool OBF_3999(int x, int y)
		{
			return x < y;
		}

		internal bool OBF_13723(OBF_26401 target)
		{
			return target.OBF_5793 == OBF_11611.OBF_27492.NURT_DEFENDER;
		}

		internal bool OBF_11547(OBF_26401 target)
		{
			return target.OBF_5793 == OBF_11611.OBF_27492.NURT_STRIKER;
		}

		internal bool OBF_31031(OBF_26401 target)
		{
			return target.OBF_5793 == OBF_11611.OBF_27492.NURT_RANGER;
		}

		internal bool OBF_23470(OBF_26401 target)
		{
			return target.OBF_5793 == OBF_11611.OBF_27492.NURT_CASTER;
		}

		internal bool OBF_10312(OBF_26401 target)
		{
			return target.OBF_5793 == OBF_11611.OBF_27492.NURT_ASSASSIN;
		}

		internal bool OBF_2694(OBF_26401 target)
		{
			return target.OBF_5793 == OBF_11611.OBF_27492.NURT_SUPPORTER;
		}

		internal bool OBF_18644(OBF_17715 buff)
		{
			return buff.OBF_17447.OBF_27420;
		}

		internal bool OBF_32297(OBF_17715 buff)
		{
			return buff.OBF_17447.OBF_27420;
		}

		internal bool OBF_12268(OBF_17715 buff)
		{
			return buff.OBF_17447.OBF_25566;
		}

		internal bool OBF_29086(OBF_17715 buff)
		{
			return buff.OBF_17447.OBF_25566;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_16764
	{
		public OBF_25458 reactInfo;

		internal bool OBF_17624(OBF_26401 unit)
		{
			return unit.OBF_17789 == reactInfo.OBF_17336.OBF_17789;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_12784
	{
		public OBF_3235 condition;

		internal bool OBF_6983(OBF_17715 buff)
		{
			return buff.OBF_8346 == condition.OBF_2895;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_31135
	{
		public OBF_17844 buffCondition;

		internal bool OBF_21887(OBF_17715 buff)
		{
			return buffCondition.OBF_22170.Contains(buff.OBF_20047);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_24370
	{
		public OBF_16792 condition;

		public Func<OBF_17715, bool> <>9__2;

		public Func<OBF_17715, bool> <>9__3;

		internal bool OBF_19486(OBF_26401 target)
		{
			return target.OBF_2308.OBF_29351.Any((OBF_17715 buff) => condition.OBF_22170.Contains(buff.OBF_20047));
		}

		internal bool OBF_12519(OBF_17715 buff)
		{
			return condition.OBF_22170.Contains(buff.OBF_20047);
		}

		internal bool OBF_22262(OBF_26401 target)
		{
			return target.OBF_2308.OBF_29351.All((OBF_17715 buff) => !condition.OBF_22170.Contains(buff.OBF_20047));
		}

		internal bool OBF_23029(OBF_17715 buff)
		{
			return !condition.OBF_22170.Contains(buff.OBF_20047);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_29932
	{
		public OBF_14880 caster;

		public OBF_20769 <>4__this;

		public List<OBF_26401> findList;

		internal bool OBF_23029(OBF_26401 target)
		{
			return OBF_8665.OBF_11522(caster.OBF_22162, target.OBF_22162);
		}

		internal bool OBF_17701(OBF_26401 target)
		{
			return !OBF_8665.OBF_11522(target.OBF_22162, caster.OBF_22162);
		}

		internal bool OBF_10951(OBF_26401 target)
		{
			return target.OBF_17789 != caster.OBF_17789;
		}

		internal bool OBF_0685(OBF_26401 x)
		{
			return x.OBF_11376 != <>4__this.OBF_4183.OBF_33897;
		}

		internal bool OBF_2680(OBF_26401 target)
		{
			return target.OBF_17789 == caster.OBF_20678;
		}

		internal bool OBF_24114(OBF_26401 target)
		{
			return target.OBF_30294 == caster.OBF_30294;
		}

		internal bool OBF_21551(OBF_26401 target)
		{
			return target.OBF_30294 != caster.OBF_30294;
		}

		internal bool OBF_34369(OBF_26401 target)
		{
			return target.OBF_17789 == caster.OBF_17789;
		}

		internal bool OBF_25588(OBF_26401 target)
		{
			if (target.OBF_30294 == caster.OBF_30294)
			{
				return target.OBF_17789 != caster.OBF_17789;
			}
			return false;
		}

		internal void OBF_15577(List<OBF_26401> targetList, Func<OBF_26401, int> keySelector)
		{
			OBF_34413(targetList, -2147483648, keySelector, <>c.<>9.OBF_12936);
		}

		internal void OBF_33933(List<OBF_26401> targetList, Func<OBF_26401, int> keySelector)
		{
			OBF_34413(targetList, 2147483647, keySelector, <>c.<>9.OBF_3999);
		}

		internal void OBF_34413(List<OBF_26401> targetList, int initialValue, Func<OBF_26401, int> keySelector, Func<int, int, bool> predicate)
		{
			int num = initialValue;
			foreach (OBF_26401 target in targetList)
			{
				int num2 = keySelector(target);
				if (predicate(num2, num))
				{
					num = num2;
					findList.Clear();
					findList.Add(target);
				}
				else if (num2 == num)
				{
					findList.Add(target);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class OBF_1257
	{
		public OBF_25458 reactInfo;

		internal bool OBF_9320(OBF_26401 target)
		{
			return target.OBF_17789 == reactInfo.OBF_17336.OBF_17789;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_27807
	{
		public List<OBF_26401> aliveList;

		public short objectId;

		internal bool OBF_7508(OBF_26401 x)
		{
			OBF_2706 OBF_2706 = new OBF_2706
			{
				x = x
			};
			return aliveList.Any(OBF_2706.OBF_7271);
		}

		internal bool OBF_31427(OBF_26401 x)
		{
			return x.OBF_17789 != objectId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_27082
	{
		public OBF_26401 targetUnit;

		internal bool OBF_31071(OBF_26401 x)
		{
			return x.OBF_17789 != targetUnit.OBF_17789;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_2706
	{
		public OBF_26401 x;

		internal bool OBF_7271(OBF_26401 t)
		{
			return t.OBF_21762 == x.OBF_21762;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_9208
	{
		public OBF_21048 condition;

		internal bool OBF_19486(OBF_26401 target)
		{
			return target.OBF_22162 == condition.OBF_22162;
		}

		internal bool OBF_22262(OBF_26401 target)
		{
			return target.OBF_22162 != condition.OBF_22162;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_14202
	{
		public OBF_4624 condition;

		internal bool OBF_19486(OBF_26401 target)
		{
			return target.OBF_2308.OBF_29351.Count(<>c.<>9.OBF_18644) >= condition.OBF_2895;
		}

		internal bool OBF_22262(OBF_26401 target)
		{
			return target.OBF_2308.OBF_29351.Count(<>c.<>9.OBF_32297) <= condition.OBF_2895;
		}

		internal bool OBF_12519(OBF_26401 target)
		{
			return target.OBF_2308.OBF_29351.Count(<>c.<>9.OBF_12268) >= condition.OBF_2895;
		}

		internal bool OBF_23029(OBF_26401 target)
		{
			return target.OBF_2308.OBF_29351.Count(<>c.<>9.OBF_29086) <= condition.OBF_2895;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_3918
	{
		public OBF_3242 condition;

		internal bool OBF_19486(OBF_26401 target)
		{
			return target.OBF_5793 == condition.OBF_5793;
		}

		internal bool OBF_22262(OBF_26401 target)
		{
			return target.OBF_5793 != condition.OBF_5793;
		}
	}

	private readonly OBF_15856 OBF_4183;

	private IDesignLogger OBF_28167 => OBF_4183.OBF_28167;

	public OBF_20769(OBF_15856 OBF_4183)
	{
		this.OBF_4183 = OBF_4183;
	}

	public void OBF_11864(OBF_26401 OBF_0648)
	{
		if (OBF_4183.OBF_17525 && OBF_0648.OBF_5457() != OBF_11611.OBF_20984.NSI_INVALID)
		{
			OBF_13218(OBF_0648, OBF_0648.OBF_5457());
		}
		else
		{
			if (OBF_32268(OBF_0648))
			{
				return;
			}
			if (OBF_0648.OBF_30043.OBF_18206(OBF_11552.Silence))
			{
				OBF_13218(OBF_0648, OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK);
				return;
			}
			foreach (OBF_11611.OBF_20984 item in OBF_0648.OBF_17447.OBF_17680)
			{
				OBF_4283? obj = OBF_0648.OBF_29311(item);
				if (obj != null && obj.OBF_29878 == OBF_11611.OBF_22077.NST_ACTIVE && OBF_24127(OBF_0648, item, OBF_9168: false, null))
				{
					return;
				}
			}
			OBF_13218(OBF_0648, OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK);
		}
	}

	public bool OBF_24127(OBF_26401 OBF_4462, OBF_11611.OBF_20984 OBF_23581, bool OBF_9168, OBF_26313? OBF_6275)
	{
		OBF_26313 OBF_30610 = OBF_16153(OBF_4462, OBF_23581, OBF_9168);
		if (OBF_6275 != null)
		{
			OBF_30610 = OBF_6275;
		}
		return OBF_2645(OBF_4462, OBF_30610, OBF_24293: false);
	}

	public void OBF_13218(OBF_26401 OBF_4462, OBF_11611.OBF_20984 OBF_23581)
	{
		OBF_26313 OBF_30610 = OBF_16153(OBF_4462, OBF_23581, OBF_24293: true);
		OBF_2645(OBF_4462, OBF_30610, OBF_24293: true);
	}

	public List<OBF_26401>? OBF_23927(OBF_14880 OBF_4462, OBF_11611.OBF_19967 OBF_24901, OBF_26313 OBF_30610, OBF_11611.OBF_9158 OBF_8053)
	{
		if (OBF_4462 == null || OBF_30610 == null)
		{
			return null;
		}
		OBF_3981 OBF_3982 = (OBF_24901.OBF_4241() ? OBF_4183.OBF_31901(OBF_4462.OBF_30294) : (OBF_24901.OBF_27320() ? OBF_4183.OBF_13446(OBF_4462.OBF_30294) : null));
		if (OBF_3982 == null)
		{
			return null;
		}
		List<OBF_26401> OBF_19002 = OBF_3982.OBF_17693.ToList();
		if (OBF_19002.Count == 0)
		{
			return null;
		}
		bool flag = false;
		foreach (OBF_1360 item2 in OBF_30610.OBF_11939)
		{
			if (OBF_5276(item2.OBF_2310, OBF_8053))
			{
				bool flag2 = OBF_7106(OBF_4462, item2, ref OBF_19002);
				string arg = string.Join(", ", OBF_19002.Select((OBF_26401 x) => x.OBF_17447.OBF_6032));
				OBF_28167.WriteLine($"[타겟필터링] condition:{item2.ആഈആഈഋഉഇആഈആഋആഈഋഅ} result:{flag2} targetList:[{arg}]", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\AutoSkillController.cs", 121);
				if (!flag && flag2)
				{
					flag = true;
				}
				if (OBF_24901.OBF_5009() && flag2 && OBF_19002.Count == 1)
				{
					return OBF_19002;
				}
			}
		}
		if (OBF_24901.OBF_5009())
		{
			OBF_26401 item = ((OBF_19002.Count <= 1) ? OBF_19002.First() : (item = OBF_19002.OrderBy((OBF_26401 x) => RandomGenerator.RandomInt()).First()));
			OBF_19002.Clear();
			OBF_19002.Add(item);
			return OBF_19002;
		}
		if (flag)
		{
			return OBF_19002;
		}
		return null;
	}

	private OBF_26313? OBF_28005(OBF_26401 OBF_4462, OBF_8969 OBF_12034)
	{
		foreach (OBF_18606 item in OBF_12034.OBF_23901)
		{
			if (item.OBF_7011.Count == 0)
			{
				OBF_28167.WriteLine("[자동스킬사용] 조건 없음 result:true", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\AutoSkillController.cs", 177);
				return item.OBF_4280;
			}
			bool flag = true;
			foreach (OBF_14313 item2 in item.OBF_7011)
			{
				if (!OBF_34165(OBF_4462, item2))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return item.OBF_4280;
			}
		}
		return null;
	}

	private bool OBF_2645(OBF_26401 OBF_4462, OBF_26313? OBF_30610, bool OBF_24293)
	{
		if (OBF_4462.OBF_30945 == null)
		{
			return false;
		}
		if (OBF_4462.OBF_30945.OBF_6025.OBF_6775())
		{
			OBF_3981 OBF_3982 = (OBF_4462.OBF_30945.OBF_6025.OBF_20729() ? OBF_4183.OBF_31901(OBF_4462.OBF_30294) : OBF_4183.OBF_13446(OBF_4462.OBF_30294));
			List<OBF_26401> OBF_19002 = OBF_3982.OBF_17693.ToList();
			if (OBF_4462.OBF_30945.OBF_6025.OBF_23086() && !OBF_4462.OBF_30043.OBF_18206(OBF_11552.HideDetect) && !OBF_3982.OBF_26453())
			{
				OBF_19002.RemoveAll((OBF_26401 x) => x.OBF_30043.OBF_18206(OBF_11552.Hide));
			}
			if (OBF_4462.OBF_30945.OBF_6025 == OBF_11611.OBF_12139.NSTT_ALLY_ONE_NOT_SELF)
			{
				OBF_19002.Remove(OBF_4462);
			}
			if (OBF_19002.Count <= 0 && !OBF_4462.OBF_30945.OBF_15481)
			{
				return false;
			}
			if (OBF_30610 == null && !OBF_24293)
			{
				return false;
			}
			if (OBF_30610 != null)
			{
				foreach (OBF_1360 item in OBF_30610.OBF_11939)
				{
					bool flag = OBF_7106(OBF_4462, item, ref OBF_19002);
					if (flag && OBF_19002.Count == 1)
					{
						OBF_28167.WriteLine($"[타겟필터링] condition:{item.ആഈആഈഋഉഇആഈആഋആഈഋഅ} result:{flag} targetList:[{ഉഈആഅഇഅഉഅഊആഈആഅഊഌ[0].ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ}]", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\AutoSkillController.cs", 250);
						break;
					}
					string arg = string.Join(", ", OBF_19002.Select((OBF_26401 x) => x.OBF_17447.OBF_6032));
					OBF_28167.WriteLine($"[타겟필터링] condition:{item.ആഈആഈഋഉഇആഈആഋആഈഋഅ} result:{flag} targetList:[{arg}]", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\AutoSkillController.cs", 255);
				}
				if (OBF_19002.Count <= 0)
				{
					return false;
				}
			}
			short OBF_12733 = ((OBF_19002.Count <= 1) ? OBF_19002.First().OBF_17789 : (OBF_12733 = OBF_19002.OrderBy((OBF_26401 x) => RandomGenerator.RandomInt()).First().OBF_17789));
			OBF_4462.OBF_32095(OBF_12733);
		}
		else if (OBF_4462.OBF_30945.OBF_6025.OBF_0907())
		{
			OBF_4462.OBF_32095(0);
		}
		else if (OBF_4462.OBF_30945.OBF_6025.OBF_27078())
		{
			OBF_4462.OBF_32095(OBF_4462.OBF_17789);
		}
		return OBF_4462.OBF_20678 > -1;
	}

	private bool OBF_32268(OBF_26401 OBF_4462)
	{
		OBF_26401 OBF_26402 = OBF_4462.OBF_2308.OBF_21146(OBF_11552.Aggro);
		if (OBF_26402 == null)
		{
			return false;
		}
		OBF_16153(OBF_4462, OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK, OBF_24293: true);
		if (OBF_4462.OBF_30945 == null)
		{
			return false;
		}
		if (OBF_4462.OBF_30945.OBF_6025.OBF_0907())
		{
			OBF_4462.OBF_32095(0);
		}
		else
		{
			OBF_4462.OBF_32095(OBF_26402.OBF_17789);
		}
		return true;
	}

	private OBF_26313? OBF_16153(OBF_26401 OBF_4462, OBF_11611.OBF_20984 OBF_23581, bool OBF_24293)
	{
		if (OBF_23581 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return null;
		}
		OBF_4283 OBF_4284 = OBF_4462.OBF_29311(OBF_23581);
		if (OBF_4284 == null)
		{
			return null;
		}
		OBF_8969 OBF_8970 = OBF_4284.OBF_29902;
		if (OBF_8970 == null)
		{
			OBF_33029.OBF_2010 OBF_2010 = OBF_4462.OBF_17447.OBF_3065;
			OBF_8969 OBF_8971 = ((OBF_2010 != OBF_33029.OBF_2010.NUT_SAVIOR && OBF_2010 != OBF_33029.OBF_2010.NUT_MERCENARY) ? OBF_8969.OBF_10454(1001) : OBF_8969.OBF_10454(1));
			OBF_8970 = OBF_8971;
		}
		OBF_8969 OBF_8972 = OBF_8970;
		if (OBF_8972 == null)
		{
			throw new Exception($"AutoSkillTemplet이 없습니다. unit:{ആഅആഌഅഇഇഅഇഋഈആഇഅഋ.അഊഇഉഋആആഇഊഈഅഊഈഇഇ} skillIndex:{ഊഈഉഌഊഇഈഊഈഌഅഅഈഋഅ}");
		}
		if (OBF_24293)
		{
			OBF_4462.OBF_16123(OBF_23581);
			return OBF_8972.OBF_23901.FirstOrDefault()?.OBF_4280;
		}
		switch (OBF_4284.OBF_29878)
		{
		case OBF_11611.OBF_22077.NST_ACTIVE:
			if (OBF_4462.OBF_10902(OBF_23581).OBF_6806())
			{
				return null;
			}
			break;
		case OBF_11611.OBF_22077.NST_REACT:
			if (OBF_4462.OBF_19382(OBF_23581).OBF_6806())
			{
				return null;
			}
			break;
		default:
			return null;
		}
		OBF_26313 OBF_26314 = OBF_28005(OBF_4462, OBF_8972);
		if (OBF_26314 == null)
		{
			return null;
		}
		OBF_4462.OBF_16123(OBF_23581);
		return OBF_26314;
	}

	private bool OBF_7106(OBF_14880 OBF_4462, OBF_1360 OBF_6863, ref List<OBF_26401> OBF_19002)
	{
		if (!(OBF_6863 is OBF_16792 OBF_6864))
		{
			if (!(OBF_6863 is OBF_5338 OBF_6865))
			{
				if (!(OBF_6863 is OBF_17553 OBF_6866))
				{
					if (!(OBF_6863 is OBF_21048 OBF_6867))
					{
						if (!(OBF_6863 is OBF_4624 OBF_6868))
						{
							if (OBF_6863 is OBF_3242 OBF_6869)
							{
								return OBF_17175(OBF_4462, OBF_6869, ref OBF_19002);
							}
							return false;
						}
						return OBF_17175(OBF_4462, OBF_6868, ref OBF_19002);
					}
					return OBF_17175(OBF_4462, OBF_6867, ref OBF_19002);
				}
				return OBF_17175(OBF_4462, OBF_6866, ref OBF_19002);
			}
			return OBF_17175(OBF_4462, OBF_6865, ref OBF_19002);
		}
		return OBF_17175(OBF_4462, OBF_6864, ref OBF_19002);
	}

	private bool OBF_34165(OBF_26401 OBF_4462, OBF_14313 OBF_29763)
	{
		bool flag = ((OBF_29763 is OBF_17844 OBF_6863) ? OBF_20795(OBF_4462, OBF_6863) : ((OBF_29763 is OBF_21383 OBF_6864) ? OBF_20795(OBF_4462, OBF_6864) : ((OBF_29763 is OBF_32759 OBF_6865) ? OBF_20795(OBF_4462, OBF_6865) : (OBF_29763 is OBF_3235 OBF_6866 && OBF_20795(OBF_4462, OBF_6866)))));
		bool flag2 = flag;
		OBF_28167.WriteLine($"[자동스킬사용] conditionBase:{ഋഌആഉഈഌആഈആഊഋആഇഊഅ?.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 조건체크결과:{flag2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\AutoSkillController.cs", 401);
		return flag2;
	}

	private bool OBF_20795(OBF_26401 OBF_4462, OBF_17844 OBF_6863)
	{
		if (!OBF_6863.OBF_27716)
		{
			return false;
		}
		switch (OBF_6863.OBF_2310)
		{
		case OBF_3092.ExistAllySpecificBuff:
			foreach (OBF_26401 item in OBF_4183.OBF_2011(OBF_4462.OBF_30294).OBF_17693)
			{
				foreach (OBF_17715 item2 in item.OBF_2308.OBF_29351)
				{
					if (OBF_6863.OBF_22170.Contains(item2.OBF_20047))
					{
						return true;
					}
				}
			}
			break;
		case OBF_3092.ExistEnemySpecificBuff:
			foreach (OBF_26401 item3 in OBF_4183.OBF_2011(OBF_4462.OBF_30294.OBF_23693()).OBF_17693)
			{
				foreach (OBF_17715 item4 in item3.OBF_2308.OBF_29351)
				{
					if (OBF_6863.OBF_22170.Contains(item4.OBF_20047))
					{
						return true;
					}
				}
			}
			break;
		case OBF_3092.SelfSpecificBuff:
			foreach (OBF_17715 item5 in OBF_4462.OBF_2308.OBF_29351)
			{
				if (OBF_6863.OBF_22170.Contains(item5.OBF_20047))
				{
					return true;
				}
			}
			break;
		}
		return false;
	}

	private bool OBF_20795(OBF_26401 OBF_4462, OBF_21383 OBF_6863)
	{
		if (!OBF_6863.OBF_27716)
		{
			return false;
		}
		switch (OBF_6863.OBF_2310)
		{
		case OBF_3092.AllyDie:
			if (OBF_4183.OBF_2011(OBF_4462.OBF_30294).OBF_15634.Count > 0)
			{
				return true;
			}
			break;
		case OBF_3092.ExistAllyLeader:
			if (OBF_4183.OBF_2011(OBF_4462.OBF_30294).OBF_17693.Any((OBF_26401 x) => x.OBF_26892))
			{
				return true;
			}
			break;
		case OBF_3092.ExistEnemyLeader:
			if (OBF_4183.OBF_2011(OBF_4462.OBF_30294.OBF_23693()).OBF_17693.Any((OBF_26401 x) => x.OBF_26892))
			{
				return true;
			}
			break;
		case OBF_3092.ExistTriggerUnit:
		{
			OBF_25458 reactInfo = OBF_4183.OBF_33128.OBF_21665();
			if (reactInfo == null)
			{
				return false;
			}
			if (OBF_4462.OBF_17789 != reactInfo.OBF_26521.OBF_17789)
			{
				return false;
			}
			if (reactInfo.OBF_17336 == null)
			{
				return false;
			}
			if (OBF_4183.OBF_19136().Any((OBF_26401 unit) => unit.OBF_17789 == reactInfo.OBF_17336.OBF_17789))
			{
				return true;
			}
			break;
		}
		}
		return false;
	}

	private bool OBF_20795(OBF_26401 OBF_4462, OBF_32759 OBF_6863)
	{
		if (OBF_6863.OBF_15083 == 0)
		{
			return false;
		}
		if (OBF_6863.OBF_2310 == OBF_3092.AllyHpRateLessThan)
		{
			foreach (OBF_26401 item in OBF_4183.OBF_2011(OBF_4462.OBF_30294).OBF_17693)
			{
				if ((int)(item.OBF_1455() * 10000f) <= OBF_6863.OBF_15083)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool OBF_20795(OBF_26401 OBF_4462, OBF_3235 OBF_6863)
	{
		if (OBF_6863.OBF_2310 == OBF_3092.SelfBuffLevelCount)
		{
			OBF_17844 buffCondition = (OBF_17844)OBF_6863.OBF_1107;
			if (!buffCondition.OBF_27716)
			{
				return false;
			}
			List<OBF_17715> list = OBF_4462.OBF_2308.OBF_29351.Where((OBF_17715 buff) => buffCondition.OBF_22170.Contains(buff.OBF_20047)).ToList();
			if (list.Count > 0)
			{
				return list.All((OBF_17715 buff) => buff.OBF_8346 == OBF_6863.OBF_2895);
			}
			return false;
		}
		return false;
	}

	private bool OBF_17175(OBF_14880 OBF_4462, OBF_16792 OBF_6863, ref List<OBF_26401> OBF_19002)
	{
		if (!OBF_6863.OBF_27716)
		{
			return false;
		}
		List<OBF_26401> list = new List<OBF_26401>();
		switch (OBF_6863.OBF_2310)
		{
		case OBF_17722.IsSpecificBuff:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_2308.OBF_29351.Any((OBF_17715 buff) => OBF_6863.OBF_22170.Contains(buff.OBF_20047))).ToList();
			break;
		case OBF_17722.IsNotSpecificBuff:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_2308.OBF_29351.All((OBF_17715 buff) => !OBF_6863.OBF_22170.Contains(buff.OBF_20047))).ToList();
			break;
		}
		if (list.Count > 0)
		{
			OBF_19002 = list;
			return true;
		}
		return false;
	}

	private bool OBF_17175(OBF_14880 OBF_4462, OBF_5338 OBF_6863, ref List<OBF_26401> OBF_19002)
	{
		OBF_29932 CS$<>8__locals65 = new OBF_29932();
		CS$<>8__locals65.caster = OBF_4462;
		CS$<>8__locals65.<>4__this = this;
		if (!OBF_6863.OBF_27716)
		{
			return false;
		}
		CS$<>8__locals65.findList = new List<OBF_26401>();
		switch (OBF_6863.OBF_2310)
		{
		case OBF_17722.IsAdvantageAdjustType:
			CS$<>8__locals65.findList = OBF_19002.Where((OBF_26401 target) => OBF_8665.OBF_11522(CS$<>8__locals65.caster.OBF_22162, target.OBF_22162)).ToList();
			if (CS$<>8__locals65.findList.Count <= 0)
			{
				CS$<>8__locals65.findList = OBF_19002.Where((OBF_26401 target) => !OBF_8665.OBF_11522(target.OBF_22162, CS$<>8__locals65.caster.OBF_22162)).ToList();
			}
			break;
		case OBF_17722.IsAllyOneNotSelf:
			CS$<>8__locals65.findList = OBF_19002.Where((OBF_26401 target) => target.OBF_17789 != CS$<>8__locals65.caster.OBF_17789).ToList();
			break;
		case OBF_17722.IsBoss:
			CS$<>8__locals65.findList = OBF_19002.FindAll((OBF_26401 target) => target.OBF_17317);
			break;
		case OBF_17722.IsHighAtk:
			CS$<>8__locals65.OBF_15577(OBF_19002, (OBF_26401 target) => target.OBF_14897(OBF_11611.OBF_27739.NST_ATK));
			break;
		case OBF_17722.IsHighHpRate:
			CS$<>8__locals65.OBF_15577(OBF_19002, (OBF_26401 target) => (int)(target.OBF_1455() * 10000f));
			break;
		case OBF_17722.IsHighMaxHp:
			CS$<>8__locals65.OBF_15577(OBF_19002, (OBF_26401 target) => target.OBF_2758());
			break;
		case OBF_17722.IsHighSpeedGauge:
			CS$<>8__locals65.OBF_15577(OBF_19002, (OBF_26401 target) => target.OBF_29795.OBF_15541);
			break;
		case OBF_17722.IsHighTurnSpeed:
			CS$<>8__locals65.OBF_15577(OBF_19002, (OBF_26401 target) => target.OBF_14897(OBF_11611.OBF_27739.NST_TURN_SPEED));
			break;
		case OBF_17722.IsLowAtk:
			CS$<>8__locals65.OBF_33933(OBF_19002, (OBF_26401 target) => target.OBF_14897(OBF_11611.OBF_27739.NST_ATK));
			break;
		case OBF_17722.IsLowHpRate:
			CS$<>8__locals65.OBF_33933(OBF_19002, (OBF_26401 target) => (int)(target.OBF_1455() * 10000f));
			break;
		case OBF_17722.IsLowMaxHp:
			CS$<>8__locals65.OBF_33933(OBF_19002, (OBF_26401 target) => target.OBF_2758());
			break;
		case OBF_17722.IsLowSpeedGauge:
			CS$<>8__locals65.OBF_33933(OBF_19002, (OBF_26401 target) => target.OBF_29795.OBF_15541);
			break;
		case OBF_17722.IsLowTurnSpeed:
			CS$<>8__locals65.OBF_33933(OBF_19002, (OBF_26401 target) => target.OBF_14897(OBF_11611.OBF_27739.NST_TURN_SPEED));
			break;
		case OBF_17722.IsNotInvincible:
			CS$<>8__locals65.findList = OBF_19002.FindAll((OBF_26401 target) => !target.OBF_30043.OBF_18206(OBF_11552.Invincible));
			break;
		case OBF_17722.IsRandomDeadAllyOne:
		{
			OBF_3981 OBF_3982 = OBF_4183.OBF_2011(CS$<>8__locals65.caster.OBF_30294);
			CS$<>8__locals65.findList = OBF_3982.OBF_15634.ToList();
			if (CS$<>8__locals65.findList.Count <= 0)
			{
				break;
			}
			if (OBF_3982.OBF_12662 == OBF_3715.Ateam)
			{
				OBF_26401 targetUnit = CS$<>8__locals65.findList.LastOrDefault();
				if (targetUnit == null)
				{
					return false;
				}
				CS$<>8__locals65.findList.RemoveAll((OBF_26401 x) => x.OBF_17789 != targetUnit.OBF_17789);
				if (CS$<>8__locals65.findList.Count <= 0)
				{
					return false;
				}
			}
			else
			{
				CS$<>8__locals65.findList.RemoveAll((OBF_26401 x) => x.OBF_11376 != CS$<>8__locals65.<>4__this.OBF_4183.OBF_33897);
				if (CS$<>8__locals65.findList.Count <= 0)
				{
					return false;
				}
			}
			List<OBF_26401> aliveList = OBF_19002.Where((OBF_26401 target) => target.OBF_29795.OBF_0728 == OBF_11611.OBF_14669.NUPS_PLAY).ToList();
			CS$<>8__locals65.findList.RemoveAll(delegate(OBF_26401 x)
			{
				OBF_2706 OBF_2706 = new OBF_2706();
				OBF_2706.x = x;
				return aliveList.Any(OBF_2706.OBF_7271);
			});
			if (CS$<>8__locals65.findList.Count <= 0)
			{
				return false;
			}
			short objectId = CS$<>8__locals65.findList.OrderBy((OBF_26401 x) => RandomGenerator.RandomInt()).First().OBF_17789;
			CS$<>8__locals65.findList.RemoveAll((OBF_26401 x) => x.OBF_17789 != objectId);
			break;
		}
		case OBF_17722.IsLastHitTarget:
		{
			OBF_26401 OBF_26402 = OBF_4183.OBF_24661(CS$<>8__locals65.caster.OBF_14585);
			if (OBF_26402 != null)
			{
				CS$<>8__locals65.findList.Add(OBF_26402);
			}
			break;
		}
		case OBF_17722.IsLeader:
			CS$<>8__locals65.findList = OBF_19002.FindAll((OBF_26401 target) => target.OBF_26892);
			break;
		case OBF_17722.IsTriggerUnit:
		{
			OBF_25458 reactInfo = OBF_4183.OBF_33128.OBF_21665();
			if (reactInfo == null || CS$<>8__locals65.caster.OBF_17789 != reactInfo.OBF_26521.OBF_17789 || reactInfo.OBF_17336 == null)
			{
				return false;
			}
			CS$<>8__locals65.findList = OBF_19002.Where((OBF_26401 target) => target.OBF_17789 == reactInfo.OBF_17336.OBF_17789).ToList();
			if (CS$<>8__locals65.findList.Count == 0 && !reactInfo.OBF_17336.OBF_8462())
			{
				CS$<>8__locals65.findList.Add(reactInfo.OBF_17336);
			}
			break;
		}
		case OBF_17722.IsPositiveBuffUnit:
			CS$<>8__locals65.findList = OBF_19002.Where((OBF_26401 target) => target.OBF_2308.OBF_29351.Any((OBF_17715 buff) => buff.OBF_17447.OBF_3108 && buff.OBF_17447.OBF_14228)).ToList();
			break;
		case OBF_17722.IsNegativeBuffUnit:
			CS$<>8__locals65.findList = OBF_19002.Where((OBF_26401 target) => target.OBF_2308.OBF_29351.Any((OBF_17715 buff) => buff.OBF_17447.OBF_3108 && !buff.OBF_17447.OBF_14228)).ToList();
			break;
		case OBF_17722.IsLastDamageTarget:
		{
			OBF_26401 OBF_26403 = OBF_4183.OBF_24661(CS$<>8__locals65.caster.OBF_4064);
			if (OBF_26403 != null)
			{
				CS$<>8__locals65.findList.Add(OBF_26403);
			}
			break;
		}
		case OBF_17722.IsElite:
			CS$<>8__locals65.findList = OBF_19002.Where((OBF_26401 target) => target.OBF_13239).ToList();
			break;
		case OBF_17722.FollowSkillTargetType:
			if (CS$<>8__locals65.caster.OBF_30945 == null)
			{
				return false;
			}
			switch (CS$<>8__locals65.caster.OBF_30945.OBF_6025)
			{
			case OBF_11611.OBF_12139.NSTT_ALLY_ONE:
			case OBF_11611.OBF_12139.NSTT_ENEMY_ONE:
				CS$<>8__locals65.findList = OBF_19002.Where((OBF_26401 target) => target.OBF_17789 == CS$<>8__locals65.caster.OBF_20678).ToList();
				break;
			case OBF_11611.OBF_12139.NSTT_ALLY_ALL:
				CS$<>8__locals65.findList = OBF_19002.Where((OBF_26401 target) => target.OBF_30294 == CS$<>8__locals65.caster.OBF_30294).ToList();
				break;
			case OBF_11611.OBF_12139.NSTT_ENEMY_ALL:
				CS$<>8__locals65.findList = OBF_19002.Where((OBF_26401 target) => target.OBF_30294 != CS$<>8__locals65.caster.OBF_30294).ToList();
				break;
			case OBF_11611.OBF_12139.NSTT_MYSELF:
				CS$<>8__locals65.findList = OBF_19002.Where((OBF_26401 target) => target.OBF_17789 == CS$<>8__locals65.caster.OBF_17789).ToList();
				break;
			case OBF_11611.OBF_12139.NSTT_ALLY_ONE_NOT_SELF:
			{
				List<OBF_26401> list = OBF_19002.Where((OBF_26401 target) => target.OBF_30294 == CS$<>8__locals65.caster.OBF_30294 && target.OBF_17789 != CS$<>8__locals65.caster.OBF_17789).ToList();
				if (list.Count > 0)
				{
					CS$<>8__locals65.findList.Add(list.OrderBy((OBF_26401 x) => RandomGenerator.RandomInt()).First());
				}
				break;
			}
			case OBF_11611.OBF_12139.NSTT_REACT_ENEMY_TARGET:
			case OBF_11611.OBF_12139.NSTT_REACT_ALLY_TARGET:
				CS$<>8__locals65.findList = OBF_19002;
				break;
			default:
				return false;
			}
			break;
		case OBF_17722.IsSuperArmorBreak:
			CS$<>8__locals65.findList = OBF_19002.Where((OBF_26401 target) => target.OBF_22121.OBF_21481()).ToList();
			break;
		case OBF_17722.IsNotSuperArmorBreak:
			CS$<>8__locals65.findList = OBF_19002.Where((OBF_26401 target) => !target.OBF_22121.OBF_21481()).ToList();
			break;
		}
		if (CS$<>8__locals65.findList.Count > 0)
		{
			OBF_19002 = CS$<>8__locals65.findList;
			return true;
		}
		return false;
	}

	private bool OBF_17175(OBF_14880 OBF_4462, OBF_17553 OBF_6863, ref List<OBF_26401> OBF_19002)
	{
		if (OBF_6863.OBF_15083 == 0)
		{
			return false;
		}
		if (!RandomGenerator.RollDice(OBF_6863.OBF_15083, 10000))
		{
			return false;
		}
		List<OBF_26401> list = new List<OBF_26401>();
		switch (OBF_6863.OBF_2310)
		{
		case OBF_17722.BackLineTargetRate:
			list = OBF_19002.Where((OBF_26401 OBF_29694) => OBF_4183.OBF_1393(OBF_29694.OBF_21762)).ToList();
			break;
		case OBF_17722.FrontLineTargetRate:
			list = OBF_19002.Where((OBF_26401 OBF_29694) => OBF_4183.OBF_3340(OBF_29694.OBF_21762)).ToList();
			break;
		case OBF_17722.DefenderTargetRate:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_5793 == OBF_11611.OBF_27492.NURT_DEFENDER).ToList();
			break;
		case OBF_17722.StrikerTargetRate:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_5793 == OBF_11611.OBF_27492.NURT_STRIKER).ToList();
			break;
		case OBF_17722.RangerTargetRate:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_5793 == OBF_11611.OBF_27492.NURT_RANGER).ToList();
			break;
		case OBF_17722.CasterTargetRate:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_5793 == OBF_11611.OBF_27492.NURT_CASTER).ToList();
			break;
		case OBF_17722.AssassinTargetRate:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_5793 == OBF_11611.OBF_27492.NURT_ASSASSIN).ToList();
			break;
		case OBF_17722.SupporterTargetRate:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_5793 == OBF_11611.OBF_27492.NURT_SUPPORTER).ToList();
			break;
		}
		if (list.Count > 0)
		{
			OBF_19002 = list;
			return true;
		}
		return false;
	}

	private bool OBF_17175(OBF_14880 OBF_4462, OBF_21048 OBF_6863, ref List<OBF_26401> OBF_19002)
	{
		if (OBF_6863.OBF_22162 == OBF_11611.OBF_6635.NUAT_INVALID)
		{
			return false;
		}
		List<OBF_26401> list = new List<OBF_26401>();
		switch (OBF_6863.OBF_2310)
		{
		case OBF_17722.IsAdjustType:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_22162 == OBF_6863.OBF_22162).ToList();
			break;
		case OBF_17722.IsNotAdjustType:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_22162 != OBF_6863.OBF_22162).ToList();
			break;
		}
		if (list.Count > 0)
		{
			OBF_19002 = list;
			return true;
		}
		return false;
	}

	private bool OBF_17175(OBF_14880 OBF_4462, OBF_4624 OBF_6863, ref List<OBF_26401> OBF_19002)
	{
		if (OBF_6863.OBF_2895 < 0)
		{
			return false;
		}
		List<OBF_26401> list = new List<OBF_26401>();
		switch (OBF_6863.OBF_2310)
		{
		case OBF_17722.IsPositiveBuffCountOverThan:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_2308.OBF_29351.Count(<>c.<>9.OBF_18644) >= OBF_6863.OBF_2895).ToList();
			break;
		case OBF_17722.IsPositiveBuffCountLessThan:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_2308.OBF_29351.Count(<>c.<>9.OBF_32297) <= OBF_6863.OBF_2895).ToList();
			break;
		case OBF_17722.IsNegativeBuffCountOverThan:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_2308.OBF_29351.Count(<>c.<>9.OBF_12268) >= OBF_6863.OBF_2895).ToList();
			break;
		case OBF_17722.IsNegativeBuffCountLessThan:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_2308.OBF_29351.Count(<>c.<>9.OBF_29086) <= OBF_6863.OBF_2895).ToList();
			break;
		}
		if (list.Count > 0)
		{
			OBF_19002 = list;
			return true;
		}
		return false;
	}

	private bool OBF_17175(OBF_14880 OBF_4462, OBF_3242 OBF_6863, ref List<OBF_26401> OBF_19002)
	{
		if (OBF_6863.OBF_5793 == OBF_11611.OBF_27492.NURT_INVALID)
		{
			return false;
		}
		List<OBF_26401> list = new List<OBF_26401>();
		switch (OBF_6863.OBF_2310)
		{
		case OBF_17722.IsRoleType:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_5793 == OBF_6863.OBF_5793).ToList();
			break;
		case OBF_17722.IsNotRoleType:
			list = OBF_19002.Where((OBF_26401 target) => target.OBF_5793 != OBF_6863.OBF_5793).ToList();
			break;
		}
		if (list.Count > 0)
		{
			OBF_19002 = list;
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	internal static bool OBF_5276(OBF_17722 OBF_26324, OBF_11611.OBF_9158 OBF_8053)
	{
		if (OBF_26324 == OBF_17722.FollowSkillTargetType && OBF_8053 != OBF_11611.OBF_9158.NSEAT_SKILL_START && OBF_8053 != OBF_11611.OBF_9158.NSEAT_HIT && OBF_8053 != OBF_11611.OBF_9158.NSEAT_SKILL_END)
		{
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private bool OBF_32056(OBF_26401 OBF_29694)
	{
		return OBF_4183.OBF_1393(OBF_29694.OBF_21762);
	}

	[CompilerGenerated]
	private bool OBF_27358(OBF_26401 OBF_29694)
	{
		return OBF_4183.OBF_3340(OBF_29694.OBF_21762);
	}
}
public sealed class OBF_3023
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OBF_12509
	{
		public OBF_3023 <>4__this;

		public OBF_14880 attacker;
	}

	[CompilerGenerated]
	private sealed class OBF_22270
	{
		public OBF_26401 target;

		internal bool OBF_10049(OBF_27980 e)
		{
			return e.OBF_26218.OBF_11841 == target.OBF_17789;
		}
	}

	private readonly OBF_15856 OBF_4183;

	public OBF_3023(OBF_15856 OBF_4183)
	{
		this.OBF_4183 = OBF_4183;
	}

	public OBF_27980? OBF_2998(OBF_14880 OBF_4462, OBF_26401 OBF_29694, OBF_31737.OBF_17809 OBF_12462, int OBF_24075, OBF_27177 OBF_30129)
	{
		if (OBF_4462 == null || OBF_4462.OBF_30945 == null)
		{
			return null;
		}
		double OBF_6561 = 0.0;
		if (OBF_29694.OBF_14365.Any())
		{
			OBF_6561 = OBF_29694.OBF_14365[OBF_24075];
		}
		OBF_26401 OBF_26402 = OBF_4183.OBF_2011(OBF_29694.OBF_30294).OBF_21445(OBF_4462.OBF_5315()?.OBF_17789 ?? 0);
		OBF_27980 OBF_27981 = OBF_8665.OBF_33238(OBF_4183, OBF_4462.OBF_30945?.OBF_23789, OBF_4462, OBF_29694, OBF_26402, OBF_12462.OBF_34480, 0.0, OBF_6561, OBF_2230: false, OBF_11611.OBF_6353.DAMAGE_SKILL, null);
		OBF_27981.OBF_0901 = OBF_12462.OBF_4547();
		if (OBF_29694.OBF_25469(OBF_27981, OBF_12462.OBF_23261, OBF_29678: true, OBF_11611.OBF_6353.DAMAGE_SKILL) > 0)
		{
			OBF_29694.OBF_2308.OBF_14297(OBF_11552.Hide, OBF_6720: true);
		}
		OBF_4462.OBF_9162(OBF_27981.OBF_21518);
		OBF_29694.OBF_19595(OBF_27981.OBF_21518);
		if (OBF_12462.OBF_23261 && OBF_27981.OBF_21518 > 0)
		{
			OBF_4183.OBF_33128.OBF_30074(new OBF_5880
			{
				OBF_0169 = OBF_4183.OBF_33128.OBF_0169,
				OBF_22641 = OBF_30129.OBF_28301,
				OBF_13686 = (OBF_4462.OBF_30945 ?? null),
				OBF_26301 = OBF_30129.OBF_18013,
				OBF_24205 = OBF_4462,
				OBF_19432 = OBF_29694,
				OBF_20716 = OBF_4183.OBF_0173,
				OBF_20288 = OBF_30129.OBF_10827.Select((OBF_27980 e) => e.OBF_10484).Concat(new OBF_3547[1] { OBF_27981.OBF_10484 }).ToList()
			});
			OBF_9679(OBF_12462, OBF_27981, OBF_4462, OBF_29694, OBF_30129.OBF_10827.Where((OBF_27980 e) => e.OBF_26218.OBF_11841 == OBF_29694.OBF_17789).Sum((OBF_27980 e) => e.OBF_21518) + OBF_27981.OBF_21518);
		}
		OBF_27981.OBF_14920 = OBF_4462.OBF_7722();
		OBF_27981.OBF_26218 = OBF_29694.OBF_7722();
		OBF_4183.OBF_1769.OBF_25471(OBF_29694, OBF_27981);
		if (OBF_26402 == null || OBF_27981.OBF_7219 < 1.0)
		{
			return OBF_27981;
		}
		if (OBF_26402.OBF_8962)
		{
			int num = OBF_4462.OBF_17331()?.OBF_18261.Count() ?? 0;
			if (num > 0)
			{
				OBF_26402.OBF_7611(OBF_27981.OBF_7219, OBF_24075, num);
			}
			return OBF_27981;
		}
		OBF_5040(OBF_4462, OBF_26402, OBF_4462.OBF_30945?.OBF_23789, OBF_27981, OBF_12462.OBF_34480, OBF_6561, OBF_12462.OBF_23261, OBF_2230: false, OBF_11611.OBF_6353.DAMAGE_SKILL);
		return OBF_27981;
	}

	public void OBF_18465(OBF_18125 OBF_5382, OBF_26401 OBF_29694)
	{
		OBF_26401 OBF_26402 = OBF_4183.OBF_2011(OBF_29694.OBF_30294).OBF_21445(OBF_29694.OBF_17789);
		OBF_17715[] array = OBF_29694.OBF_2308.OBF_29351.ToArray();
		foreach (OBF_17715 OBF_17716 in array)
		{
			if (OBF_17716.OBF_17447.OBF_23789 != null && OBF_17716.OBF_24205 is OBF_26401 OBF_26403)
			{
				OBF_27980 OBF_27981 = OBF_8665.OBF_33238(OBF_4183, OBF_17716.OBF_17447.OBF_23789, OBF_26403, OBF_29694, OBF_26402, 1f, 0.0, 0.0, OBF_2230: false, OBF_11611.OBF_6353.DAMAGE_DOT, null);
				OBF_29694.OBF_25469(OBF_27981, OBF_11097: false, OBF_29678: true, OBF_11611.OBF_6353.DAMAGE_DOT);
				if (OBF_4183.OBF_33128.OBF_17603 == null)
				{
					OBF_27864 OBF_22692 = new OBF_27864
					{
						OBF_0169 = OBF_4183.OBF_33128.OBF_0641(),
						OBF_22641 = OBF_16965.NormalAttack,
						OBF_13686 = null,
						OBF_26301 = OBF_11611.OBF_20984.NSI_INVALID,
						OBF_24205 = null,
						OBF_19432 = OBF_29694,
						OBF_20716 = OBF_4183.OBF_0173
					};
					OBF_4183.OBF_33128.OBF_0374(OBF_22692);
				}
				OBF_4183.OBF_33128.OBF_30074(new OBF_12256
				{
					OBF_0169 = OBF_4183.OBF_33128.OBF_0169,
					OBF_20047 = OBF_17716.OBF_20047,
					OBF_24205 = OBF_26403,
					OBF_19432 = OBF_29694,
					OBF_20716 = OBF_4183.OBF_0173
				});
				OBF_26403.OBF_9162(OBF_27981.OBF_21518);
				OBF_29694.OBF_19595(OBF_27981.OBF_21518);
				OBF_17716.OBF_8064(1);
				OBF_20270(OBF_26403, OBF_29694, OBF_27981, OBF_11611.OBF_6353.DAMAGE_DOT);
				OBF_27981.OBF_14920 = OBF_26403.OBF_7722();
				OBF_27981.OBF_26218 = OBF_29694.OBF_7722();
				OBF_5382.OBF_29411.OBF_10835.Add(OBF_27981);
				if (OBF_26402 != null && OBF_27981.OBF_7219 > 0.0)
				{
					OBF_5040(OBF_26403, OBF_26402, OBF_17716.OBF_17447.OBF_23789, OBF_27981, 1f, 0.0, OBF_11097: false, OBF_2230: false, OBF_11611.OBF_6353.DAMAGE_DOT);
				}
				if (OBF_29694.OBF_29795.OBF_0728 == OBF_11611.OBF_14669.NUPS_DIE)
				{
					break;
				}
			}
		}
	}

	public void OBF_0821(OBF_18125 OBF_5382, OBF_26401 OBF_29694)
	{
		OBF_17715[] array = OBF_29694.OBF_2308.OBF_29351.ToArray();
		foreach (OBF_17715 OBF_17716 in array)
		{
			if (OBF_17716.OBF_17447.OBF_34355 != null && OBF_17716.OBF_24205 is OBF_26401 OBF_26402)
			{
				int num = OBF_8665.OBF_18744(OBF_4183, OBF_17716.OBF_17447.OBF_34355, OBF_26402, OBF_29694, OBF_15290: true);
				OBF_29694.OBF_26934(num);
				OBF_26402.OBF_9073(num);
				OBF_17716.OBF_8064(1);
				OBF_14300 item = new OBF_14300
				{
					OBF_32576 = OBF_26402.OBF_7722(),
					OBF_7502 = OBF_29694.OBF_7722(),
					OBF_0545 = num
				};
				OBF_5382.OBF_29411.OBF_9987.Add(item);
			}
		}
	}

	public OBF_27980? OBF_29043(OBF_14880 OBF_12466, OBF_26401 OBF_29694, OBF_24448? OBF_9818)
	{
		if (OBF_9818 == null || OBF_12466 == null)
		{
			return null;
		}
		OBF_26401 OBF_26402 = OBF_4183.OBF_2011(OBF_29694.OBF_30294).OBF_21445(OBF_29694.OBF_17789);
		OBF_27980 OBF_27981 = OBF_8665.OBF_33238(OBF_4183, OBF_9818, OBF_12466, OBF_29694, OBF_26402, 1f, 0.0, 0.0, OBF_2230: false, OBF_11611.OBF_6353.DAMAGE_INSTANT, null);
		int num = OBF_29694.OBF_25469(OBF_27981, OBF_11097: true, OBF_29678: true, OBF_11611.OBF_6353.DAMAGE_INSTANT);
		OBF_29694.OBF_29795.OBF_29590(OBF_27981.OBF_21518);
		if (num > 0)
		{
			OBF_29694.OBF_2308.OBF_14297(OBF_11552.Hide, OBF_6720: true);
		}
		OBF_27981.OBF_14920 = OBF_12466.OBF_7722();
		OBF_27981.OBF_26218 = OBF_29694.OBF_7722();
		if (OBF_12466.OBF_17789 == OBF_29694.OBF_17789)
		{
			OBF_27981.OBF_26218 = OBF_27981.OBF_14920;
		}
		OBF_4183.OBF_22657(OBF_12466, OBF_29694, OBF_27981);
		if (OBF_12466.OBF_17789 != OBF_29694.OBF_17789 && OBF_29694.OBF_21545())
		{
			OBF_12466.OBF_9162(OBF_27981.OBF_21518);
			OBF_29694.OBF_19595(OBF_27981.OBF_21518);
		}
		OBF_20270(OBF_12466, OBF_29694, OBF_27981, OBF_11611.OBF_6353.DAMAGE_INSTANT);
		if (OBF_26402 == null || OBF_27981.OBF_7219 < 1.0)
		{
			return OBF_27981;
		}
		OBF_5040(OBF_12466, OBF_26402, OBF_9818, OBF_27981, 1f, 0.0, OBF_11097: true, OBF_2230: false, OBF_11611.OBF_6353.DAMAGE_INSTANT);
		return OBF_27981;
	}

	public OBF_27980? OBF_12991(int OBF_32644, OBF_26401 OBF_29694, int OBF_12456, bool OBF_2230, OBF_3715 OBF_23970)
	{
		if (OBF_29694 == null)
		{
			return null;
		}
		OBF_27864 OBF_22692 = new OBF_27864
		{
			OBF_0169 = OBF_32644,
			OBF_22641 = OBF_16965.NormalAttack,
			OBF_13686 = null,
			OBF_26301 = OBF_11611.OBF_20984.NSI_INVALID,
			OBF_24205 = null,
			OBF_19432 = OBF_29694,
			OBF_20716 = OBF_4183.OBF_0173
		};
		OBF_4183.OBF_33128.OBF_0374(OBF_22692);
		if (OBF_29694.OBF_17317 && OBF_4183.OBF_22293.HasValue)
		{
			_ = OBF_4183.OBF_22293;
		}
		OBF_26401 OBF_26402 = OBF_4183.OBF_2011(OBF_29694.OBF_30294).OBF_21445(OBF_29694.OBF_17789);
		OBF_27980 OBF_27981 = OBF_8665.OBF_33238(OBF_4183, null, null, OBF_29694, OBF_26402, 1f, OBF_12456, 0.0, OBF_2230, OBF_11611.OBF_6353.DAMAGE_ADD, OBF_23970);
		OBF_29694.OBF_25469(OBF_27981, OBF_11097: true, OBF_29678: false, OBF_11611.OBF_6353.DAMAGE_ADD);
		OBF_29694.OBF_19595(OBF_27981.OBF_21518);
		OBF_4183.OBF_33128.OBF_30074(new OBF_1968
		{
			OBF_0169 = OBF_32644,
			OBF_20716 = OBF_4183.OBF_0173,
			OBF_19432 = OBF_29694
		});
		OBF_20270(null, OBF_29694, OBF_27981, OBF_11611.OBF_6353.DAMAGE_ADD);
		OBF_27981.OBF_26218 = null;
		OBF_27981.OBF_26218 = OBF_29694.OBF_7722();
		if (OBF_26402 == null || OBF_27981.OBF_7219 < 1.0)
		{
			return OBF_27981;
		}
		OBF_5040(null, OBF_26402, null, OBF_27981, 1f, 0.0, OBF_11097: true, OBF_2230, OBF_11611.OBF_6353.DAMAGE_ADD);
		return OBF_27981;
	}

	public void OBF_22793(OBF_14880 OBF_4462, OBF_26401 OBF_29694)
	{
		if (OBF_4462 == null || OBF_29694 == null || OBF_4462.OBF_30945 == null)
		{
			return;
		}
		OBF_23711 OBF_23712 = OBF_23711.Evade;
		OBF_4283? obj = OBF_4462.OBF_30945;
		if (obj != null && obj.OBF_1309 == OBF_20878.SAT_NONATTACK)
		{
			OBF_23712 = OBF_23711.NormalHit;
		}
		else
		{
			bool flag = OBF_22587(OBF_4462, OBF_29694);
			bool flag2 = OBF_31317(flag, OBF_4462, OBF_29694);
			if (flag)
			{
				OBF_23712 = ((!flag2) ? OBF_23711.NormalHit : OBF_23711.CriticalHit);
			}
		}
		OBF_29694.OBF_12313(OBF_23712);
		OBF_4462.OBF_17330?.Add(OBF_23712);
	}

	private bool OBF_22587(OBF_14880 OBF_4462, OBF_26401 OBF_29694)
	{
		if (OBF_4462 is OBF_26401 OBF_26402)
		{
			if (OBF_26402.OBF_30043.OBF_18206(OBF_11552.ForceHit) && !OBF_29694.OBF_30043.OBF_18206(OBF_11552.ForceEvade))
			{
				return true;
			}
			if (!OBF_26402.OBF_30043.OBF_18206(OBF_11552.ForceHit) && OBF_29694.OBF_30043.OBF_18206(OBF_11552.ForceEvade))
			{
				return false;
			}
			bool result = false;
			int num = OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_HIT) - OBF_29694.OBF_14897(OBF_11611.OBF_27739.NST_RATE_EVADE);
			if (RandomGenerator.Range(0, 10000) <= num)
			{
				result = true;
			}
			return result;
		}
		return true;
	}

	private bool OBF_31317(bool OBF_11582, OBF_14880 OBF_4462, OBF_26401 OBF_29694)
	{
		if (!OBF_11582)
		{
			return false;
		}
		if (OBF_4462 is OBF_26401 OBF_26402)
		{
			if (OBF_26402.OBF_30043.OBF_18206(OBF_11552.ForceCritical))
			{
				return true;
			}
			int num = OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_CRITICAL);
			int num2 = OBF_29694.OBF_14897(OBF_11611.OBF_27739.NST_RATE_CRITICAL_EVADE);
			int num3 = num - num2;
			OBF_4183.OBF_28167.WriteLine("[크리티컬 확률] " + num3.OBF_12213() + " = 공격자" + OBF_26402.OBF_17447.OBF_6032 + "확률:" + num.OBF_12213() + " - 방어자" + OBF_29694.OBF_17447.OBF_6032 + "확률:" + num2.OBF_12213(), "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\BattleDamageController.cs", 491);
			return RandomGenerator.RollDice(num3, 10000);
		}
		return false;
	}

	private void OBF_9679(OBF_31737.OBF_17809 OBF_25513, OBF_27980 OBF_24681, OBF_14880 OBF_4462, OBF_26401 OBF_29694, int OBF_31615)
	{
		if (OBF_26925.OBF_20393.OBF_2139.OBF_27716 && OBF_29694.OBF_29795.OBF_27599 != OBF_11611.OBF_20984.NSI_INVALID && OBF_29694.OBF_29795.OBF_27599 == OBF_4462.OBF_29888)
		{
			int num = (int)(10000.0 * OBF_26925.OBF_20393.OBF_2139.OBF_13273);
			OBF_29694.OBF_29795.OBF_28002(OBF_29694.OBF_29795.OBF_15541 - num);
		}
		int num2 = OBF_4462.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_VAMPIRISM);
		if (num2 > 0)
		{
			double num3 = (double)OBF_31615 * num2.OBF_28933();
			int num4 = 10000;
			num4 += OBF_4462.OBF_14897(OBF_11611.OBF_27739.NST_RATE_HEAL_RECEIVE);
			int num5 = (int)(num3 * num4.OBF_28933());
			if (num5 > 0)
			{
				OBF_4462.OBF_26934(num5);
				OBF_4462.OBF_9073(num5);
				OBF_4462.OBF_29795?.OBF_28931(num5);
			}
		}
		OBF_29694.OBF_2308.OBF_14297(OBF_11552.Sleep, OBF_6720: true);
		OBF_29694.OBF_2308.OBF_19234(OBF_18892.DC_DAMAGE);
		OBF_29694.OBF_22121.OBF_22392(OBF_4462);
		if (OBF_29694.OBF_22121.OBF_31449())
		{
			int OBF_20577 = 1;
			OBF_3981 obj = OBF_4183.OBF_2011(OBF_4462.OBF_30294);
			if (OBF_29694.OBF_17317)
			{
				OBF_20577 = OBF_26925.OBF_20393.OBF_28787;
			}
			obj.OBF_26025(OBF_20577);
		}
		OBF_20270(OBF_4462, OBF_29694, OBF_24681, OBF_11611.OBF_6353.DAMAGE_SKILL);
	}

	private OBF_27980? OBF_5040(OBF_14880? OBF_12466, OBF_26401 OBF_29694, OBF_24448? OBF_25681, OBF_27980 OBF_24681, float OBF_24939, double OBF_6561, bool OBF_11097, bool OBF_2230, OBF_11611.OBF_6353 OBF_12860)
	{
		if (OBF_29694 == null || OBF_24681.OBF_7219 < 1.0)
		{
			return null;
		}
		OBF_27980 OBF_27981 = OBF_8665.OBF_33238(OBF_4183, OBF_25681, OBF_12466, OBF_29694, null, OBF_24939, OBF_24681.OBF_7219, OBF_6561, OBF_2230, OBF_12860, OBF_12466?.OBF_30294);
		OBF_29694.OBF_25469(OBF_27981, OBF_11097, OBF_29678: false, OBF_11611.OBF_6353.DAMAGE_SHARED);
		OBF_12466?.OBF_9162(OBF_27981.OBF_21518);
		OBF_29694.OBF_19595(OBF_27981.OBF_21518);
		OBF_20270(OBF_12466, OBF_29694, OBF_24681, OBF_11611.OBF_6353.DAMAGE_SHARED);
		OBF_24681.OBF_19233 = OBF_29694.OBF_7722();
		OBF_24681.OBF_11593 = OBF_27981.OBF_21518;
		OBF_4183.OBF_28167.WriteLine($"[피해분배 데미지] [{ഇഌഅഈഅഊഅഌഉഈഌഊഋഌഅ?.ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ}] -> {ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ.ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} : 수호 효과로 가져온 기본데미지:[{ഊഊഉഌഋഉഊഋഊഋഉഌഊഉആ.ആഊഇഉഌഈഈഉഉഊഇഋഉഉഊ}], 최종데미지:[{ഋഉഅഇഅഇആഌഌആഌഉഇആഌ2.ഉഌഋആഌഇഌഈഊഅഊഊഊഉഉ}] 현재Hp:{ഊഊഉഌഋഉഊഋഊഋഉഌഊഉആ.ഉഈഉഉഅഈഈഈഋഅഉഌഋഉആ.ഇഅഅഅഊഋഋഌഌഈആഅഋഉഋ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\BattleDamageController.cs", 598);
		return OBF_27981;
	}

	private void OBF_20270(OBF_14880? OBF_12466, OBF_26401 OBF_11162, OBF_27980 OBF_24681, OBF_11611.OBF_6353 OBF_12860)
	{
		OBF_12509 OBF_12509 = default(OBF_12509);
		OBF_12509.<>4__this = this;
		OBF_12509.attacker = OBF_12466;
		if (OBF_11162.OBF_16098())
		{
			OBF_4183.OBF_22222(OBF_11162);
			OBF_11162.OBF_23839(OBF_4183.OBF_33897);
			if (OBF_4183.OBF_18659(OBF_20751: true) || (OBF_11162.OBF_17317 && OBF_4183.OBF_8975 == OBF_20633.BM_BOSS_KILL))
			{
				OBF_24681.OBF_31975 = true;
			}
			if (OBF_12860 == OBF_11611.OBF_6353.DAMAGE_INSTANT)
			{
				OBF_4183.OBF_10777(new OBF_18125
				{
					OBF_14338 = OBF_27413.UnitDead,
					OBF_27070 = new OBF_6282
					{
						OBF_11841 = OBF_11162.OBF_17789,
						OBF_28809 = OBF_11162.OBF_7722()
					}
				});
			}
			OBF_4183.OBF_33128.OBF_30074(new OBF_8500
			{
				OBF_20716 = OBF_4183.OBF_0173,
				OBF_24205 = OBF_12509.attacker,
				OBF_19432 = OBF_11162
			});
			OBF_4183.OBF_18434(OBF_11162);
			if (OBF_11162.OBF_17317 && OBF_4183.OBF_8975 == OBF_20633.BM_BOSS_KILL)
			{
				OBF_8936(OBF_11162, ref OBF_12509);
			}
		}
	}

	[CompilerGenerated]
	private void OBF_8936(OBF_26401 OBF_12667, ref OBF_12509 P_1)
	{
		OBF_3981 OBF_3982 = OBF_4183.OBF_2011(OBF_12667.OBF_30294);
		if (OBF_3982 == null)
		{
			return;
		}
		foreach (OBF_26401 item in OBF_3982.OBF_17693)
		{
			if (item.OBF_21545())
			{
				OBF_4183.OBF_22222(item);
				item.OBF_23839(OBF_4183.OBF_33897);
				OBF_4183.OBF_10777(new OBF_18125
				{
					OBF_14338 = OBF_27413.UnitDead,
					OBF_27070 = new OBF_6282
					{
						OBF_11841 = item.OBF_17789,
						OBF_28809 = item.OBF_7722()
					}
				});
				OBF_4183.OBF_33128.OBF_30074(new OBF_8500
				{
					OBF_20716 = OBF_4183.OBF_0173,
					OBF_24205 = P_1.attacker,
					OBF_19432 = item
				});
				OBF_4183.OBF_18434(item);
			}
		}
	}
}
public sealed class OBF_2798 : OBF_26126
{
	private readonly IEnumerable<int> OBF_3499 = new List<int>();

	private readonly OBF_3715 OBF_24415;

	public OBF_2798(OBF_3715 OBF_24415, IEnumerable<int> OBF_3499)
	{
		this.OBF_24415 = OBF_24415;
		this.OBF_3499 = OBF_3499;
	}

	public OBF_8141? OBF_24995(OBF_26401 OBF_11162)
	{
		if (OBF_11162.OBF_30294 != OBF_24415)
		{
			return null;
		}
		if (OBF_11162.OBF_8462())
		{
			return null;
		}
		return OBF_7405.OBF_19397(OBF_3499, OBF_11162);
	}
}
public sealed class OBF_10010 : OBF_26126
{
	private OBF_8141? OBF_12452(OBF_26401 OBF_11162)
	{
		if (OBF_26925.OBF_20393.OBF_0686.Count == 0)
		{
			return null;
		}
		if (!OBF_11162.OBF_26892)
		{
			return null;
		}
		return OBF_7405.OBF_19397(OBF_26925.OBF_20393.OBF_0686, OBF_11162);
	}

	OBF_8141? OBF_26126.OBF_24995(OBF_26401 OBF_11162)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ഇഌഅആആഇഈഌആഉഅഇഈഇഋ
		return this.OBF_12452(OBF_11162);
	}
}
public sealed class OBF_11702
{
	[CompilerGenerated]
	private sealed class OBF_5453
	{
		public int attackId;

		internal bool OBF_34452(OBF_27864 history)
		{
			return history.OBF_0169 == attackId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_23236
	{
		public int attackId;

		internal bool OBF_8106(OBF_27864 history)
		{
			return history.OBF_0169 == attackId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_6550
	{
		public OBF_16965 attackType;

		public OBF_11702 <>4__this;

		internal bool OBF_12892(OBF_27864 skillHistory)
		{
			return skillHistory.OBF_22641 == attackType;
		}

		internal bool OBF_18814(OBF_13450 hitHistory)
		{
			if (hitHistory.OBF_2310 == OBF_11611.OBF_12314.HIT && ((OBF_5880)hitHistory).OBF_19449(<>4__this.OBF_24864))
			{
				return !<>4__this.OBF_2449(hitHistory.OBF_19432);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_33838
	{
		public int attackId;

		public OBF_11702 <>4__this;

		internal bool OBF_12892(OBF_27864 skillHistory)
		{
			return skillHistory.OBF_0169 == attackId;
		}

		internal bool OBF_18814(OBF_13450 hitHistory)
		{
			if (hitHistory.OBF_2310 == OBF_11611.OBF_12314.HIT && ((OBF_5880)hitHistory).OBF_19449(<>4__this.OBF_24864))
			{
				return !<>4__this.OBF_2449(hitHistory.OBF_19432);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_30996
	{
		public OBF_26401 unit;

		public Func<OBF_13450, bool> <>9__0;

		internal bool OBF_10751(OBF_13450 e)
		{
			if (e.OBF_2310 == OBF_11611.OBF_12314.HIT && ((OBF_5880)e).OBF_22641 == OBF_16965.RevengeAttack)
			{
				return ((OBF_5880)e).OBF_24205 == unit;
			}
			return false;
		}
	}

	private readonly Queue<OBF_14717> OBF_33536 = new Queue<OBF_14717>();

	private readonly HashSet<short> OBF_6549 = new HashSet<short>();

	private readonly HashSet<OBF_11552> OBF_28237 = new HashSet<OBF_11552>();

	private readonly IDesignLogger OBF_24864;

	private OBF_25458? OBF_16218;

	private OBF_27864? OBF_22692;

	private List<OBF_27864> OBF_1242 = new List<OBF_27864>();

	public int OBF_0169 { get; private set; }

	public int OBF_18460 => OBF_33536.Count;

	public OBF_27864? OBF_17603 => OBF_22692;

	public IReadOnlyList<OBF_27864> OBF_11060 => OBF_1242;

	public OBF_11702()
	{
		OBF_24864 = DiContainer.Instance.GetInstance<IDesignLogger>("battle");
	}

	public void OBF_1215()
	{
		OBF_0169 = 0;
		OBF_33536.Clear();
		OBF_6549.Clear();
		OBF_28237.Clear();
		OBF_1242.Clear();
		OBF_22692 = null;
	}

	public OBF_27864? OBF_31238(int OBF_32644)
	{
		OBF_27864 OBF_27865 = OBF_1242.FirstOrDefault((OBF_27864 history) => history.OBF_0169 == OBF_32644);
		if (OBF_27865 == null)
		{
			Log.Error($"Skill history not found for attackId({ഌഉഉഈഇഇഊഅഊഇഅഇഇഉഋ}).", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\Blackboard.cs", 48);
			return null;
		}
		return OBF_27865;
	}

	public IEnumerable<OBF_13450> OBF_18981(int OBF_32644)
	{
		return OBF_1242.Where((OBF_27864 history) => history.OBF_0169 == OBF_32644).SelectMany((OBF_27864 history) => history.OBF_4909);
	}

	public IReadOnlyList<OBF_13450> OBF_4601()
	{
		return OBF_17603?.OBF_4909 ?? Array.Empty<OBF_13450>();
	}

	public IEnumerable<OBF_13450> OBF_20859(OBF_16965 OBF_28301)
	{
		return (from hitHistory in OBF_1242.Where((OBF_27864 skillHistory) => skillHistory.OBF_22641 == OBF_28301).SelectMany((OBF_27864 skillHistory) => skillHistory.OBF_4909)
			where hitHistory.OBF_2310 == OBF_11611.OBF_12314.HIT && ((OBF_5880)hitHistory).OBF_19449(OBF_24864) && !OBF_2449(hitHistory.OBF_19432)
			select hitHistory).ToArray();
	}

	public IEnumerable<OBF_13450> OBF_20859(int OBF_32644)
	{
		return (from hitHistory in OBF_1242.Where((OBF_27864 skillHistory) => skillHistory.OBF_0169 == OBF_32644).SelectMany((OBF_27864 skillHistory) => skillHistory.OBF_4909)
			where hitHistory.OBF_2310 == OBF_11611.OBF_12314.HIT && ((OBF_5880)hitHistory).OBF_19449(OBF_24864) && !OBF_2449(hitHistory.OBF_19432)
			select hitHistory).ToArray();
	}

	public void OBF_30074(OBF_13450 OBF_6625)
	{
		OBF_24864.WriteLine($" - 유효타격 발생. 피격자:{ആഉഇഈഅഊഈഋഌഅഅഋഈആഇ.ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ} 타입:{ആഉഇഈഅഊഈഋഌഅഅഋഈആഇ.അഉആഌഇഊഇഇഅഈഌഉഈഌഊ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\Blackboard.cs", 83);
		OBF_17603?.OBF_16537(OBF_6625);
	}

	public void OBF_15939(OBF_25458 OBF_5070)
	{
		int num = OBF_18460;
		OBF_33536.Enqueue(OBF_5070);
		int num2 = OBF_18460;
		OBF_6549.Add(OBF_5070.OBF_26521.OBF_17789);
		OBF_24864.WriteLine($" - 반응형 스킬을 예약했습니다. {ആആഇഊഅഊഉഉഋഇഋഅഌഇഅ} 예약스킬 수:{num} -> {num2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\Blackboard.cs", 94);
	}

	public void OBF_29842(OBF_20205 OBF_5070)
	{
		int num = OBF_18460;
		OBF_33536.Enqueue(OBF_5070);
		int num2 = OBF_18460;
		OBF_24864.WriteLine($" - 추가 행동 스킬을 예약했습니다. {ആആഇഊഅഊഉഉഋഇഋഅഌഇഅ} 예약스킬 수:{num} -> {num2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\Blackboard.cs", 104);
	}

	public bool OBF_31883(out OBF_14717? OBF_5070)
	{
		return OBF_33536.TryDequeue(out OBF_5070);
	}

	public int OBF_0641()
	{
		return ++OBF_0169;
	}

	public bool OBF_9213(OBF_26401 OBF_11162)
	{
		return OBF_6549.Contains(OBF_11162.OBF_17789);
	}

	public bool OBF_29426(OBF_26401 OBF_11162)
	{
		return OBF_6549.Remove(OBF_11162.OBF_17789);
	}

	public void OBF_14994(OBF_11552 OBF_29359)
	{
		OBF_28237.Add(OBF_29359);
	}

	public void OBF_5467(OBF_25458? OBF_23014)
	{
		OBF_16218 = OBF_23014;
	}

	public OBF_25458? OBF_21665()
	{
		return OBF_16218;
	}

	public void OBF_0374(OBF_27864 OBF_22692)
	{
		OBF_24864.WriteLine($" - 스킬 시전 시도. 시전자:{ഊആഌഊആഉഅഈഋഅഇഌഌആആ.ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ} 스킬:{ഊആഌഊആഉഅഈഋഅഇഌഌആആ.ഋഅഊഌഋആഉഉഊഇഈഌആഈഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\Blackboard.cs", 165);
		OBF_1242.Add(OBF_22692);
		this.OBF_22692 = OBF_22692;
	}

	public void OBF_3529()
	{
		OBF_22692 = null;
	}

	private bool OBF_2449(OBF_26401 OBF_11162)
	{
		foreach (OBF_27864 item in OBF_1242)
		{
			OBF_13450 OBF_13451 = item.OBF_4909.FirstOrDefault((OBF_13450 e) => e.OBF_2310 == OBF_11611.OBF_12314.HIT && ((OBF_5880)e).OBF_22641 == OBF_16965.RevengeAttack && ((OBF_5880)e).OBF_24205 == OBF_11162);
			if (OBF_13451 != null)
			{
				OBF_24864.WriteLine($"{((ആഇഌഅഈഇആഌഈഇഋഇഅഇആ)ഈഅഌഅഌഅഋഋഌഇഋഋഉആഊ2).ആഈആഈഋഉഇആഈആഋആഈഋഅ} [반격 불발] 이미 반격했었습니다. 반격아이디:{((ആഇഌഅഈഇആഌഈഇഋഇഅഇആ)ഈഅഌഅഌഅഋഋഌഇഋഋഉആഊ2).അഅഇഈആഉഈഉഈഋഌഉഊഇഌ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\Blackboard.cs", 184);
				return true;
			}
		}
		return false;
	}
}
public sealed class OBF_27864
{
	private readonly List<OBF_13450> OBF_1768 = new List<OBF_13450>();

	public int OBF_0169 { get; set; }

	public OBF_16965 OBF_22641 { get; set; }

	public OBF_4283 OBF_13686 { get; set; }

	public OBF_11611.OBF_20984 OBF_26301 { get; set; }

	public OBF_14880 OBF_24205 { get; set; }

	public OBF_26401 OBF_19432 { get; set; }

	public int OBF_20716 { get; set; }

	public bool OBF_2377 { get; set; }

	public OBF_11611.OBF_20984 OBF_3094 { get; set; }

	public IReadOnlyList<OBF_13450> OBF_4909 => OBF_1768;

	public override string ToString()
	{
		return $"[{അഅഇഈആഉഈഉഈഋഌഉഊഇഌ}/{ഊആഋഋഌആഅഉഅആഌഉഈഌഅ}/{ഋഅഊഌഋആഉഉഊഇഈഌആഈഈ}]";
	}

	public void OBF_16537(OBF_13450 OBF_8933)
	{
		OBF_1768.Add(OBF_8933);
	}

	public OBF_27864 OBF_0448()
	{
		OBF_27864 OBF_27865 = new OBF_27864
		{
			OBF_0169 = OBF_0169,
			OBF_22641 = OBF_22641,
			OBF_13686 = OBF_13686,
			OBF_26301 = OBF_26301,
			OBF_24205 = OBF_24205,
			OBF_19432 = OBF_19432,
			OBF_20716 = OBF_20716,
			OBF_2377 = OBF_2377,
			OBF_3094 = OBF_3094
		};
		foreach (OBF_13450 item in OBF_1768)
		{
			OBF_27865.OBF_16537(item);
		}
		return OBF_27865;
	}
}
public sealed class OBF_20205 : OBF_14717
{
	[CompilerGenerated]
	private int <OBF_5611>k__BackingField;

	public int OBF_0169
	{
		[CompilerGenerated]
		set
		{
			<OBF_5611>k__BackingField = value;
		}
	}

	public OBF_26401 OBF_24205 { get; set; }

	public OBF_11611.OBF_20984 OBF_12128 { get; set; }

	public OBF_23050 OBF_30211 { get; set; }

	public OBF_26313 OBF_12013 { get; set; }

	public OBF_14880 OBF_6189 { get; set; }

	public OBF_20205()
	{
		OBF_28301 = OBF_16965.EnforceAttack;
	}

	public override bool OBF_0462(IDesignLogger OBF_24864, OBF_15856 OBF_4183)
	{
		if (OBF_24205.OBF_8462())
		{
			OBF_24864.WriteLine($"[EnforceSkill] 시전자가 사망했습니다. 시전자:{ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\EnforceSkillBooking.cs", 28);
			return false;
		}
		if (OBF_30211.OBF_17447.OBF_29878 != OBF_11611.OBF_22077.NST_ACTIVE && OBF_30211.OBF_17447.OBF_29878 != OBF_11611.OBF_22077.NST_REACT)
		{
			OBF_24864.WriteLine($"[EnforceSkill] Enforce스킬은 NST_ACTIVE or NST_REACT 만 가능합니다. 스킬타입:{ഋഌഌഌആഋഊആഇഉഉഌഌഇഉ.ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ഋഌഈഉഅഌഋഈഋഌഈഇഉഊഋ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\EnforceSkillBooking.cs", 34);
			return false;
		}
		OBF_30145 OBF_30146 = OBF_24205.OBF_22543(OBF_30211.OBF_0403);
		if (OBF_30146.OBF_6806())
		{
			OBF_24864.WriteLine($"[EnforceSkill] Enforce스킬[{ഋഌഌഌആഋഊആഇഉഉഌഌഇഉ.അഅഊഋഌഉഊഅഊഊഈഅഉഊഅ}] 사용 불가. errorCode:{ഋഌഌഅഊഈഋഌഇഌഌഋഇഈഋ2} 시전자:{ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\EnforceSkillBooking.cs", 41);
			return false;
		}
		if (!OBF_4183.OBF_9377.OBF_24127(OBF_24205, OBF_30211.OBF_0403, OBF_9168: true, OBF_12013))
		{
			OBF_24205.OBF_16123(OBF_11611.OBF_20984.NSI_INVALID);
			OBF_24205.OBF_32095(-1);
			return false;
		}
		OBF_4283 OBF_4284 = OBF_24205.OBF_30945;
		if (OBF_4284 != null)
		{
			if (OBF_4284.OBF_6025.OBF_6775())
			{
				OBF_24864.WriteLine("[EnforceSkill] 발동 조건 확인 완료. 시전 대상:" + OBF_24205.OBF_5315().OBF_26877, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\EnforceSkillBooking.cs", 58);
			}
			else
			{
				OBF_24864.WriteLine($"[EnforceSkill] 발동 조건 확인 완료. 시전 대상:{അഌഌഇഋഉഈഇഋഋഊഋഉഅഇ2.ആഈആഇഉഈഅഇഉഇഅഌഅഉഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\EnforceSkillBooking.cs", 62);
			}
		}
		return true;
	}

	public override OBF_26401 OBF_10019()
	{
		return OBF_24205;
	}

	public override string ToString()
	{
		return "enforceSkill:" + OBF_30211.OBF_17447.OBF_6032 + " caster:" + OBF_24205.OBF_26877;
	}
}
public sealed class OBF_3321
{
	public int OBF_11910 { get; }

	public int OBF_23610 { get; }

	public DateTime OBF_19956 { get; private set; }

	public TimeSpan OBF_12964 { get; private set; }

	public OBF_3321(int OBF_33685)
	{
		<OBF_24776>k__BackingField = OBF_33685;
		DateTime recent = ServiceTime.Recent;
		OBF_12964 = OBF_26925.OBF_25779.OBF_24766;
		OBF_19956 = recent + OBF_12964;
	}
}
public static class OBF_0373
{
	public static OBF_4723? OBF_5031(OBF_15856 OBF_4183, OBF_26401 OBF_0648)
	{
		OBF_4283? obj = OBF_0648.OBF_30945;
		if (obj == null || obj.OBF_6025 != OBF_11611.OBF_12139.NSTT_ENEMY_ONE || OBF_0648.OBF_20678 <= 0)
		{
			return null;
		}
		OBF_26401 OBF_26402 = OBF_4183.OBF_24661(OBF_0648.OBF_20678);
		if (OBF_26402 == null)
		{
			return null;
		}
		foreach (OBF_26401 item in OBF_4183.OBF_13446(OBF_0648.OBF_30294).OBF_17693)
		{
			if (item == OBF_26402)
			{
				continue;
			}
			OBF_30145 OBF_30146 = item.OBF_19428();
			if (OBF_30146.OBF_6806())
			{
				OBF_4183.OBF_28167.WriteHead($"선제 방어 불가 상태. 방어자:{item} 사유:{ഋഌഌഅഊഈഋഌഇഌഌഋഇഈഋ2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\PreemptiveDefenseController.cs", 38);
				continue;
			}
			int num = item.OBF_14897(OBF_11611.OBF_27739.NST_RATE_PREEMPTIVE_DEFEND);
			int num2 = OBF_0648.OBF_14897(OBF_11611.OBF_27739.NST_RATE_PREEMPTIVE_DEFEND_REDUCE);
			int num3 = Math.Max(0, num - num2);
			if (num3 <= 0)
			{
				OBF_4183.OBF_28167.WriteHead($"선제 방어 불가 상태. 방어자:{item}, 최종 확률 {(double)num3 / 100.0:F2}%", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\PreemptiveDefenseController.cs", 48);
				continue;
			}
			int num4 = RandomGenerator.RangeIncludeMax(1, 10000);
			if (num4 > num3)
			{
				continue;
			}
			OBF_4183.OBF_28167.WriteHead($"선제 방어 발동. 기존 피격자: {ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2}, 방어자:{item} 확률:{(double)num / 100.0:F2}% - 공격자:{അആആആഅഌഌഋആഊഋആഌഌഌ} 확률:{(double)num2 / 100.0:F2}% = 최종 확률:{(double)num3 / 100.0:F2}% >= (서버확률:{(double)num4 / 100.0:F2}%)", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\PreemptiveDefenseController.cs", 55);
			OBF_4723 result = new OBF_4723
			{
				OBF_11759 = OBF_0648.OBF_20678,
				OBF_5304 = item.OBF_17789
			};
			OBF_0648.OBF_32095(item.OBF_17789);
			return result;
		}
		return null;
	}
}
public sealed class OBF_25458 : OBF_14717
{
	[CompilerGenerated]
	private OBF_23050 <OBF_25705>k__BackingField;

	public int OBF_0169 { get; set; }

	public OBF_26401 OBF_17336 { get; set; }

	public OBF_26401 OBF_26521 { get; set; }

	public short OBF_14955 { get; set; }

	public OBF_23050 OBF_1009
	{
		[CompilerGenerated]
		set
		{
			<OBF_25705>k__BackingField = value;
		}
	}

	public OBF_23050 OBF_4930 { get; set; }

	public OBF_0221 OBF_33750 => OBF_4930.OBF_17447.OBF_8540;

	public OBF_25458()
	{
		OBF_28301 = OBF_16965.ReactAttack;
	}

	public override bool OBF_0462(IDesignLogger OBF_24864, OBF_15856 OBF_4183)
	{
		OBF_24864.WriteHead($"[{അഅഇഈആഉഈഉഈഋഌഉഊഇഌ}]번 공격에서 예약한 {ഋആആഊഉഌഋഊഈഈഊഇആഈഋ.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ}의 반응형 스킬 {ഌഋഉഉഈഉആആഈഈഋഋഅഉഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 확인 중... 스킬인덱스:{ആആഅഋഋഌആഌഈഊഇഌഇഊഇ.അഅഊഋഌഉഊഅഊഊഈഅഉഊഅ} (예약 대기상태 반응형 스킬 개수:{അഌഊഋഈഉആഌഅഉഌഋഅആഋ.ഌഊഈഇഈഊഇഌഇഋഇഇഅഌഅ.ഉഇഅഌഌഈഅഉഊഊഇഋഋഈഋ})", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\ReactSkillBooking.cs", 27);
		if (OBF_26521.OBF_8462())
		{
			OBF_24864.WriteLine($"[ReactSkill] 시전자가 사망했습니다. 시전자:{ഋആആഊഉഌഋഊഈഈഊഇആഈഋ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\ReactSkillBooking.cs", 30);
			return false;
		}
		OBF_30145 OBF_30146 = OBF_26521.OBF_19382(OBF_4930.OBF_0403);
		if (OBF_30146.OBF_6806())
		{
			OBF_24864.WriteLine($"[ReactSkill] 반응형 스킬 사용 불가. errorCode:{ഋഌഌഅഊഈഋഌഇഌഌഋഇഈഋ2} 시전자:{ഋആആഊഉഌഋഊഈഈഊഇആഈഋ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\ReactSkillBooking.cs", 37);
			return false;
		}
		OBF_4283 OBF_4284 = OBF_26521.OBF_29311(OBF_4930.OBF_0403);
		if (OBF_4284 == null)
		{
			Log.Error($"[ReactSkill] skillTemplet not found. skillIndex:{ആആഅഋഋഌആഌഈഊഇഌഇഊഇ.അഅഊഋഌഉഊഅഊഊഈഅഉഊഅ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\ReactSkillBooking.cs", 44);
			return false;
		}
		OBF_4183.OBF_33128.OBF_5467(this);
		OBF_26401 OBF_26402 = null;
		if (OBF_4284.OBF_6025 == OBF_11611.OBF_12139.NSTT_MYSELF)
		{
			OBF_26402 = OBF_26521;
			string text = OBF_26402.OBF_26877;
			OBF_24864.WriteLine("[ReactSkill] 발동 조건 확인 완료. 시전 대상:" + text, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\ReactSkillBooking.cs", 87);
			OBF_26521.OBF_16123(OBF_4930.OBF_0403);
			OBF_26521.OBF_32095(OBF_26402.OBF_17789);
			return true;
		}
		if (OBF_4284.OBF_6025 == OBF_11611.OBF_12139.NSTT_ALLY_ALL)
		{
			OBF_24864.WriteLine("[ReactSkill] 발동 조건 확인 완료. 시전 대상 우리팀 전체", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\ReactSkillBooking.cs", 58);
			OBF_26521.OBF_16123(OBF_4930.OBF_0403);
			OBF_26521.OBF_32095(0);
			return true;
		}
		if (OBF_4284.OBF_6025 == OBF_11611.OBF_12139.NSTT_ENEMY_ALL)
		{
			OBF_24864.WriteLine("[ReactSkill] 발동 조건 확인 완료. 시전 대상 상대팀 전체", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\ReactSkillBooking.cs", 65);
			OBF_26521.OBF_16123(OBF_4930.OBF_0403);
			OBF_26521.OBF_32095(0);
			return true;
		}
		if (OBF_4284.OBF_6025 == OBF_11611.OBF_12139.NSTT_REACT_ALLY_TARGET || OBF_4284.OBF_6025 == OBF_11611.OBF_12139.NSTT_REACT_ENEMY_TARGET)
		{
			OBF_24864.WriteLine($"[ReactSkill] 발동 조건 확인 완료. [{അഌഌഇഋഉഈഇഋഋഊഋഉഅഇ2.ആഈആഇഉഈഅഇഉഇഅഌഅഉഈ}]", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\ReactSkillBooking.cs", 73);
			if (OBF_4183.OBF_9377.OBF_24127(OBF_26521, OBF_4930.OBF_0403, OBF_9168: false, null))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public override OBF_26401 OBF_10019()
	{
		return OBF_26521;
	}

	public override string ToString()
	{
		return "reactSkill:" + OBF_4930.OBF_17447.OBF_6032 + " condition:" + OBF_33750.OBF_6032 + " contributor:" + OBF_17336.OBF_26877 + " reactor:" + OBF_26521.OBF_26877;
	}
}
public abstract class OBF_14717
{
	public OBF_16965 OBF_28301;

	public abstract bool OBF_0462(IDesignLogger OBF_24864, OBF_15856 OBF_4183);

	public abstract OBF_26401 OBF_10019();
}
public sealed class OBF_4406
{
	[Serializable]
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9 = new <>c();

		public static Func<OBF_7296, bool> <>9__3_0;

		public static Func<OBF_17715, bool> <>9__8_15;

		public static Func<OBF_17715, bool> <>9__8_2;

		public static Func<OBF_17715, bool> <>9__8_16;

		public static Func<OBF_17715, bool> <>9__8_3;

		public static Func<OBF_26401, bool> <>9__8_17;

		public static Func<OBF_17715, bool> <>9__8_19;

		public static Func<OBF_17715, bool> <>9__8_20;

		public static Func<OBF_26401, bool> <>9__8_4;

		public static Func<OBF_26401, bool> <>9__8_21;

		public static Func<OBF_17715, bool> <>9__8_23;

		public static Func<OBF_17715, bool> <>9__8_24;

		public static Func<OBF_26401, bool> <>9__8_5;

		public static Func<OBF_26401, bool> <>9__8_6;

		public static Func<OBF_26401, bool> <>9__8_7;

		public static Func<OBF_26401, bool> <>9__8_8;

		public static Func<OBF_26401, bool> <>9__8_9;

		public static Func<OBF_17715, bool> <>9__13_4;

		public static Func<OBF_17715, bool> <>9__13_0;

		public static Func<OBF_17715, bool> <>9__13_5;

		public static Func<OBF_17715, bool> <>9__13_1;

		public static Func<OBF_17715, bool> <>9__14_7;

		public static Func<OBF_17715, bool> <>9__14_2;

		public static Func<OBF_17715, bool> <>9__14_8;

		public static Func<OBF_17715, bool> <>9__14_3;

		public static Func<OBF_17715, bool> <>9__28_3;

		public static Func<OBF_17715, bool> <>9__28_0;

		public static Func<OBF_17715, bool> <>9__28_4;

		public static Func<OBF_17715, bool> <>9__28_1;

		public static Func<OBF_17715, bool> <>9__29_3;

		public static Func<OBF_17715, bool> <>9__29_0;

		public static Func<OBF_17715, bool> <>9__29_4;

		public static Func<OBF_17715, bool> <>9__29_1;

		public static Func<OBF_17715, bool> <>9__34_4;

		public static Func<OBF_17715, bool> <>9__34_0;

		public static Func<OBF_17715, bool> <>9__34_5;

		public static Func<OBF_17715, bool> <>9__34_1;

		internal bool OBF_32752(OBF_7296 seTemplet)
		{
			if (seTemplet.OBF_33750?.OBF_1413 is OBF_10724)
			{
				return seTemplet.OBF_33750.OBF_1413.OBF_19168;
			}
			return false;
		}

		internal bool OBF_28909(OBF_17715 x)
		{
			return x.OBF_17447.OBF_27420;
		}

		internal bool OBF_4526(OBF_17715 x)
		{
			return x.OBF_17447.OBF_27420;
		}

		internal bool OBF_4970(OBF_17715 x)
		{
			return x.OBF_17447.OBF_25566;
		}

		internal bool OBF_18702(OBF_17715 x)
		{
			return x.OBF_17447.OBF_25566;
		}

		internal bool OBF_2971(OBF_26401 e)
		{
			return e != null;
		}

		internal bool OBF_27862(OBF_17715 e)
		{
			return e.OBF_17447.OBF_27420;
		}

		internal bool OBF_29412(OBF_26401 e)
		{
			return e?.OBF_2308.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_27420) ?? false;
		}

		internal bool OBF_10925(OBF_17715 x)
		{
			return x.OBF_17447.OBF_27420;
		}

		internal bool OBF_34330(OBF_26401 e)
		{
			return e != null;
		}

		internal bool OBF_4108(OBF_17715 e)
		{
			return e.OBF_17447.OBF_25566;
		}

		internal bool OBF_27555(OBF_26401 e)
		{
			return e?.OBF_2308.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_25566) ?? false;
		}

		internal bool OBF_24324(OBF_17715 x)
		{
			return x.OBF_17447.OBF_25566;
		}

		internal bool OBF_19978(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22121.OBF_2342() <= 0;
			}
			return false;
		}

		internal bool OBF_29269(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22121.OBF_2342() > 0;
			}
			return false;
		}

		internal bool OBF_12705(OBF_26401 x)
		{
			return x.OBF_26892;
		}

		internal bool OBF_25630(OBF_26401 x)
		{
			return x.OBF_26892;
		}

		internal bool OBF_32077(OBF_17715 x)
		{
			return x.OBF_17447.OBF_27420;
		}

		internal bool OBF_23983(OBF_17715 x)
		{
			return x.OBF_17447.OBF_27420;
		}

		internal bool OBF_24219(OBF_17715 x)
		{
			return x.OBF_17447.OBF_25566;
		}

		internal bool OBF_14666(OBF_17715 x)
		{
			return x.OBF_17447.OBF_25566;
		}

		internal bool OBF_29506(OBF_17715 x)
		{
			return x.OBF_17447.OBF_27420;
		}

		internal bool OBF_28766(OBF_17715 x)
		{
			return x.OBF_17447.OBF_27420;
		}

		internal bool OBF_6345(OBF_17715 x)
		{
			return x.OBF_17447.OBF_25566;
		}

		internal bool OBF_11352(OBF_17715 x)
		{
			return x.OBF_17447.OBF_25566;
		}

		internal bool OBF_32540(OBF_17715 x)
		{
			return x.OBF_17447.OBF_27420;
		}

		internal bool OBF_15795(OBF_17715 x)
		{
			return x.OBF_17447.OBF_27420;
		}

		internal bool OBF_9166(OBF_17715 x)
		{
			return x.OBF_17447.OBF_25566;
		}

		internal bool OBF_19693(OBF_17715 x)
		{
			return x.OBF_17447.OBF_25566;
		}

		internal bool OBF_29961(OBF_17715 x)
		{
			return x.OBF_17447.OBF_27420;
		}

		internal bool OBF_5399(OBF_17715 x)
		{
			return x.OBF_17447.OBF_27420;
		}

		internal bool OBF_19350(OBF_17715 x)
		{
			return x.OBF_17447.OBF_25566;
		}

		internal bool OBF_19955(OBF_17715 x)
		{
			return x.OBF_17447.OBF_25566;
		}

		internal bool OBF_0896(OBF_17715 x)
		{
			return x.OBF_17447.OBF_27420;
		}

		internal bool OBF_17946(OBF_17715 x)
		{
			return x.OBF_17447.OBF_27420;
		}

		internal bool OBF_31242(OBF_17715 x)
		{
			return x.OBF_17447.OBF_25566;
		}

		internal bool OBF_22736(OBF_17715 x)
		{
			return x.OBF_17447.OBF_25566;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_6419
	{
		public OBF_26401 target;

		public OBF_15901 skillCondition;

		internal bool OBF_10675(int e)
		{
			return OBF_6131(target, e, skillCondition.OBF_5153);
		}

		internal bool OBF_17858(int buffId)
		{
			OBF_14331 OBF_14331 = new OBF_14331
			{
				buffId = buffId
			};
			return target.OBF_2308.OBF_29351.Any(OBF_14331.OBF_8706);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_14331
	{
		public int buffId;

		internal bool OBF_8706(OBF_17715 x)
		{
			return x.OBF_17447.OBF_1446 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_12975
	{
		public OBF_10724 skillCondition;

		internal bool OBF_10675(OBF_26401 target)
		{
			OBF_6776 OBF_6776 = new OBF_6776
			{
				CS$<>8__locals1 = this,
				target = target
			};
			if (OBF_6776.target != null)
			{
				return !skillCondition.OBF_10654.Any(OBF_6776.OBF_8471);
			}
			return false;
		}

		internal bool OBF_17858(OBF_26401 e)
		{
			OBF_24152 OBF_24152 = new OBF_24152
			{
				e = e
			};
			if (OBF_24152.e != null)
			{
				return skillCondition.OBF_2383.Any(OBF_24152.OBF_18009);
			}
			return false;
		}

		internal bool OBF_8706(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) > skillCondition.OBF_2900.Value;
			}
			return false;
		}

		internal bool OBF_9701(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) < skillCondition.OBF_19365.Value;
			}
			return false;
		}

		internal bool OBF_22660(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22162 != skillCondition.OBF_19943;
			}
			return false;
		}

		internal bool OBF_3266(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22162 == skillCondition.OBF_2711;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_6776
	{
		public OBF_26401 target;

		public OBF_12975 CS$<>8__locals1;

		internal bool OBF_8471(int e)
		{
			return OBF_6131(target, e, CS$<>8__locals1.skillCondition.OBF_5153);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_24152
	{
		public OBF_26401 e;

		internal bool OBF_18009(int buffId)
		{
			OBF_9890 OBF_9890 = new OBF_9890
			{
				buffId = buffId
			};
			return e.OBF_2308.OBF_29351.Any(OBF_9890.OBF_4776);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_9890
	{
		public int buffId;

		internal bool OBF_4776(OBF_17715 x)
		{
			return x.OBF_17447.OBF_1446 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_27079
	{
		public OBF_14403 skillCondition;

		internal bool OBF_10675(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) > skillCondition.OBF_2900.Value;
			}
			return false;
		}

		internal bool OBF_17858(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22162 != skillCondition.OBF_19943;
			}
			return false;
		}

		internal bool OBF_8706(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22162 == skillCondition.OBF_2711;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_10825
	{
		public OBF_14880 caster;

		public OBF_9299 skillCondition;

		internal bool OBF_8706(int buffId)
		{
			OBF_33625 OBF_33625 = new OBF_33625
			{
				buffId = buffId
			};
			if (!OBF_6131(caster, OBF_33625.buffId, skillCondition.OBF_32659))
			{
				return false;
			}
			if (!OBF_31063(skillCondition, caster.OBF_2308?.OBF_29351.Count(OBF_33625.OBF_9701) ?? 0))
			{
				return false;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_33625
	{
		public int buffId;

		internal bool OBF_9701(OBF_17715 x)
		{
			return x.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_19835
	{
		public OBF_26401 target;

		public OBF_19786 skillCondition;

		public OBF_14880 caster;

		internal bool OBF_10675(int e)
		{
			return OBF_6131(target, e, skillCondition.OBF_5153);
		}

		internal bool OBF_17858(int buffId)
		{
			OBF_21583 OBF_21583 = new OBF_21583
			{
				buffId = buffId
			};
			return target.OBF_2308.OBF_29351.Any(OBF_21583.OBF_22660);
		}

		internal bool OBF_3266(int buffId)
		{
			OBF_10918 OBF_10918 = new OBF_10918
			{
				buffId = buffId
			};
			if (!OBF_6131(caster, OBF_10918.buffId, skillCondition.OBF_32659))
			{
				return false;
			}
			if (!OBF_31063(skillCondition, caster.OBF_2308?.OBF_29351.Count(OBF_10918.OBF_8471) ?? 0))
			{
				return false;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_21583
	{
		public int buffId;

		internal bool OBF_22660(OBF_17715 x)
		{
			return x.OBF_17447.OBF_1446 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_10918
	{
		public int buffId;

		internal bool OBF_8471(OBF_17715 x)
		{
			return x.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_10318
	{
		public OBF_25434 skillCondition;

		internal bool OBF_10675(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) > skillCondition.OBF_2900.Value;
			}
			return false;
		}

		internal bool OBF_17858(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) < skillCondition.OBF_19365.Value;
			}
			return false;
		}

		internal bool OBF_8706(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22162 != skillCondition.OBF_19943;
			}
			return false;
		}

		internal bool OBF_9701(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22162 == skillCondition.OBF_2711;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_16268
	{
		public OBF_32465 skillCondition;

		internal bool OBF_10675(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) > skillCondition.OBF_2900.Value;
			}
			return false;
		}

		internal bool OBF_17858(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) < skillCondition.OBF_19365.Value;
			}
			return false;
		}

		internal bool OBF_8706(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22162 != skillCondition.OBF_19943;
			}
			return false;
		}

		internal bool OBF_9701(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22162 == skillCondition.OBF_2711;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_1245
	{
		public OBF_32062 skillCondition;

		internal bool OBF_10675(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) > skillCondition.OBF_2900.Value;
			}
			return false;
		}

		internal bool OBF_17858(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) < skillCondition.OBF_19365.Value;
			}
			return false;
		}

		internal bool OBF_8706(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22162 != skillCondition.OBF_19943;
			}
			return false;
		}

		internal bool OBF_9701(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22162 == skillCondition.OBF_2711;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_25045
	{
		public OBF_13464 skillCondition;

		public OBF_14880 caster;

		internal bool OBF_10675(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) > skillCondition.OBF_2900.Value;
			}
			return false;
		}

		internal bool OBF_17858(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) < skillCondition.OBF_19365.Value;
			}
			return false;
		}

		internal bool OBF_8706(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22162 != skillCondition.OBF_19943;
			}
			return false;
		}

		internal bool OBF_9701(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22162 == skillCondition.OBF_2711;
			}
			return false;
		}

		internal bool OBF_22660(int buffId)
		{
			OBF_8269 OBF_8269 = new OBF_8269
			{
				buffId = buffId
			};
			if (!OBF_6131(caster, OBF_8269.buffId, skillCondition.OBF_32659))
			{
				return false;
			}
			if (!OBF_31063(skillCondition, caster.OBF_2308?.OBF_29351.Count(OBF_8269.OBF_3266) ?? 0))
			{
				return false;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_8269
	{
		public int buffId;

		internal bool OBF_3266(OBF_17715 x)
		{
			return x.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_18956
	{
		public OBF_30701 skillCondition;

		public OBF_26401 target;

		public OBF_14880 caster;

		internal bool OBF_10675(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) > skillCondition.OBF_2900.Value;
			}
			return false;
		}

		internal bool OBF_17858(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) < skillCondition.OBF_19365.Value;
			}
			return false;
		}

		internal bool OBF_8706(int e)
		{
			return OBF_6131(target, e, skillCondition.OBF_5153);
		}

		internal bool OBF_9701(int buffId)
		{
			OBF_27166 OBF_27166 = new OBF_27166
			{
				buffId = buffId
			};
			return target.OBF_2308.OBF_29351.Any(OBF_27166.OBF_22660);
		}

		internal bool OBF_3266(int buffId)
		{
			OBF_28709 OBF_28709 = new OBF_28709
			{
				buffId = buffId
			};
			if (!OBF_6131(caster, OBF_28709.buffId, skillCondition.OBF_32659))
			{
				return false;
			}
			if (!OBF_31063(skillCondition, caster.OBF_2308?.OBF_29351.Count(OBF_28709.OBF_8471) ?? 0))
			{
				return false;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_27166
	{
		public int buffId;

		internal bool OBF_22660(OBF_17715 x)
		{
			return x.OBF_17447.OBF_1446 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_28709
	{
		public int buffId;

		internal bool OBF_8471(OBF_17715 x)
		{
			return x.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_11153
	{
		public OBF_30042 skillCondition;

		public OBF_14880 caster;

		internal bool OBF_10675(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) > skillCondition.OBF_2900.Value;
			}
			return false;
		}

		internal bool OBF_17858(OBF_26401 e)
		{
			if (e != null)
			{
				return (int)(e.OBF_1455() * 10000f) < skillCondition.OBF_19365.Value;
			}
			return false;
		}

		internal bool OBF_8706(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22162 != skillCondition.OBF_19943;
			}
			return false;
		}

		internal bool OBF_9701(OBF_26401 e)
		{
			if (e != null)
			{
				return e.OBF_22162 == skillCondition.OBF_2711;
			}
			return false;
		}

		internal bool OBF_22660(int buffId)
		{
			OBF_9516 OBF_9516 = new OBF_9516
			{
				buffId = buffId
			};
			if (!OBF_6131(caster, OBF_9516.buffId, skillCondition.OBF_32659))
			{
				return false;
			}
			if (!OBF_31063(skillCondition, caster.OBF_2308?.OBF_29351.Count(OBF_9516.OBF_3266) ?? 0))
			{
				return false;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_9516
	{
		public int buffId;

		internal bool OBF_3266(OBF_17715 x)
		{
			return x.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_7044
	{
		public OBF_14880 caster;

		public OBF_15093 skillCondition;

		internal bool OBF_10675(int buffId)
		{
			OBF_21657 OBF_21657 = new OBF_21657
			{
				buffId = buffId
			};
			if (!OBF_6131(caster, OBF_21657.buffId, skillCondition.OBF_32659))
			{
				return false;
			}
			if (!OBF_31063(skillCondition, caster.OBF_2308?.OBF_29351.Count(OBF_21657.OBF_17858) ?? 0))
			{
				return false;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_21657
	{
		public int buffId;

		internal bool OBF_17858(OBF_17715 x)
		{
			return x.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_21405
	{
		public OBF_26401 target;

		public OBF_9424 skillCondition;

		public OBF_14880 caster;

		internal bool OBF_10675(int e)
		{
			return OBF_6131(target, e, skillCondition.OBF_5153);
		}

		internal bool OBF_17858(int buffId)
		{
			OBF_13620 OBF_13620 = new OBF_13620
			{
				buffId = buffId
			};
			return target.OBF_2308.OBF_29351.Any(OBF_13620.OBF_8706);
		}

		internal bool OBF_9701(int buffId)
		{
			OBF_27963 OBF_27963 = new OBF_27963
			{
				buffId = buffId
			};
			if (!OBF_6131(caster, OBF_27963.buffId, skillCondition.OBF_32659))
			{
				return false;
			}
			if (!OBF_31063(skillCondition, caster.OBF_2308?.OBF_29351.Count(OBF_27963.OBF_22660) ?? 0))
			{
				return false;
			}
			return true;
		}

		internal bool OBF_3266(OBF_23711 hitResult)
		{
			return !skillCondition.OBF_12819.Contains(hitResult);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_13620
	{
		public int buffId;

		internal bool OBF_8706(OBF_17715 x)
		{
			return x.OBF_17447.OBF_1446 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_27963
	{
		public int buffId;

		internal bool OBF_22660(OBF_17715 x)
		{
			return x.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_26655
	{
		public OBF_14880 caster;

		public OBF_12370 skillCondition;

		internal bool OBF_10675(int buffId)
		{
			OBF_24986 OBF_24986 = new OBF_24986
			{
				buffId = buffId
			};
			if (!OBF_6131(caster, OBF_24986.buffId, skillCondition.OBF_32659))
			{
				return false;
			}
			if (!OBF_31063(skillCondition, caster.OBF_2308?.OBF_29351.Count(OBF_24986.OBF_17858) ?? 0))
			{
				return false;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_24986
	{
		public int buffId;

		internal bool OBF_17858(OBF_17715 x)
		{
			return x.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_4584
	{
		public OBF_21951 skillCondition;

		public OBF_26401 turnUnit;

		internal bool OBF_8706(int buffId)
		{
			if (!OBF_6131(turnUnit, buffId, skillCondition.OBF_7216))
			{
				return false;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_29165
	{
		public OBF_15386 skillCondition;

		public OBF_26401 turnUnit;

		internal bool OBF_8706(int buffId)
		{
			if (!OBF_6131(turnUnit, buffId, skillCondition.OBF_7216))
			{
				return false;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_8312
	{
		public OBF_26627 skillCondition;

		internal bool OBF_10675(OBF_23711 hitResult)
		{
			return !skillCondition.OBF_12819.Contains(hitResult);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_18845
	{
		public OBF_14880 caster;

		public OBF_31026 skillCondition;

		internal bool OBF_8706(int buffId)
		{
			OBF_16937 OBF_16937 = new OBF_16937
			{
				buffId = buffId
			};
			if (!OBF_6131(caster, OBF_16937.buffId, skillCondition.OBF_32659))
			{
				return false;
			}
			if (!OBF_31063(skillCondition, caster.OBF_2308?.OBF_29351.Count(OBF_16937.OBF_9701) ?? 0))
			{
				return false;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_16937
	{
		public int buffId;

		internal bool OBF_9701(OBF_17715 x)
		{
			return x.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_11459
	{
		public int buffId;

		internal bool OBF_34166(OBF_17715 x)
		{
			return x.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_28032
	{
		public int buffId;

		internal bool OBF_34389(OBF_17715 x)
		{
			return x.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_13916
	{
		public int buffId;

		internal bool OBF_21622(OBF_17715 x)
		{
			return x.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_22159
	{
		public OBF_14880 skillOwner;

		public OBF_0221 skillCondition;

		public Func<OBF_17715, bool> <>9__25;

		public Func<OBF_17715, bool> <>9__26;

		internal bool OBF_13210(int buffId)
		{
			OBF_19934 OBF_19934 = new OBF_19934
			{
				buffId = buffId
			};
			if (!OBF_6131(skillOwner, OBF_19934.buffId, skillCondition.OBF_3263))
			{
				return false;
			}
			if (skillCondition.OBF_0237 > 0 && !OBF_28946(skillOwner, OBF_19934.buffId, skillCondition.OBF_0237))
			{
				return false;
			}
			if (skillCondition.OBF_12935 > 0 && !OBF_31318(skillOwner, OBF_19934.buffId, skillCondition.OBF_12935))
			{
				return false;
			}
			if (!OBF_31063(skillCondition, skillOwner.OBF_2308?.OBF_29351.Count(OBF_19934.OBF_8457) ?? 0))
			{
				return false;
			}
			return true;
		}

		internal bool OBF_34361(int buffId)
		{
			return OBF_6131(skillOwner, buffId, skillCondition.OBF_31484);
		}

		internal bool OBF_5362(int buffId)
		{
			OBF_17734 OBF_17734 = new OBF_17734
			{
				buffId = buffId
			};
			return skillOwner.OBF_2308?.OBF_29351.Any(OBF_17734.OBF_4945) ?? false;
		}

		internal bool OBF_24179(OBF_26401 targetUnit)
		{
			if (!OBF_31063(skillCondition, targetUnit.OBF_2308.OBF_29351.Count(<>c.<>9.OBF_27862)))
			{
				return false;
			}
			return true;
		}

		internal bool OBF_20182(OBF_26401 targetUnit)
		{
			if (!OBF_31063(skillCondition, targetUnit.OBF_2308.OBF_29351.Count(<>c.<>9.OBF_4108)))
			{
				return false;
			}
			return true;
		}

		internal bool OBF_0735(OBF_26401 unit)
		{
			return unit.OBF_2308.OBF_29351.Any((OBF_17715 buff) => skillCondition.OBF_33028.Contains(buff.OBF_17447.OBF_1446));
		}

		internal bool OBF_14251(OBF_17715 buff)
		{
			return skillCondition.OBF_33028.Contains(buff.OBF_17447.OBF_1446);
		}

		internal bool OBF_18143(OBF_26401 unit)
		{
			return unit.OBF_2308.OBF_29351.Any((OBF_17715 buff) => skillCondition.OBF_24570.Contains(buff.OBF_17447.OBF_1446));
		}

		internal bool OBF_17242(OBF_17715 buff)
		{
			return skillCondition.OBF_24570.Contains(buff.OBF_17447.OBF_1446);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_19934
	{
		public int buffId;

		internal bool OBF_8457(OBF_17715 x)
		{
			return x.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_17734
	{
		public int buffId;

		internal bool OBF_4945(OBF_17715 x)
		{
			return x.OBF_20047 == buffId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_14759
	{
		public OBF_26401 target;

		public OBF_33847 skillCondition;

		internal bool OBF_10675(int e)
		{
			return OBF_6131(target, e, skillCondition.OBF_5153);
		}

		internal bool OBF_17858(int buffId)
		{
			OBF_4038 OBF_4038 = new OBF_4038
			{
				buffId = buffId
			};
			return target.OBF_2308.OBF_29351.Any(OBF_4038.OBF_8706);
		}

		internal bool OBF_9701(OBF_23711 hitResult)
		{
			return !skillCondition.OBF_12819.Contains(hitResult);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_4038
	{
		public int buffId;

		internal bool OBF_8706(OBF_17715 x)
		{
			return x.OBF_17447.OBF_1446 == buffId;
		}
	}

	private readonly OBF_15856 OBF_4183;

	public OBF_4406(OBF_15856 OBF_4183)
	{
		this.OBF_4183 = OBF_4183;
	}

	public bool OBF_3709(OBF_14880 OBF_4462, in OBF_30869 OBF_27548, OBF_0221 OBF_21412)
	{
		if (!(OBF_21412 is OBF_19986 OBF_21423))
		{
			if (!(OBF_21412 is OBF_21951 OBF_21431))
			{
				if (!(OBF_21412 is OBF_15386 OBF_21432))
				{
					if (!(OBF_21412 is OBF_26627 OBF_21433))
					{
						if (!(OBF_21412 is OBF_10724 OBF_10725))
						{
							if (OBF_21412 is OBF_14403 OBF_21434)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21434);
							}
							if (OBF_21412 is OBF_32062 OBF_21435)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21435);
							}
							if (OBF_21412 is OBF_13464 OBF_21436)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21436);
							}
							if (OBF_21412 is OBF_30701 OBF_21437)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21437);
							}
							if (OBF_21412 is OBF_30042 OBF_21413)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21413);
							}
							if (OBF_21412 is OBF_25434 OBF_21414)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21414);
							}
							if (OBF_21412 is OBF_32465 OBF_21415)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21415);
							}
							if (OBF_21412 is OBF_31026 OBF_21416)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21416);
							}
							if (OBF_21412 is OBF_9299 OBF_21417)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21417);
							}
							if (OBF_21412 is OBF_33847 OBF_21418)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21418);
							}
							if (OBF_21412 is OBF_15901 OBF_21419)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21419);
							}
							if (OBF_21412 is OBF_19786 OBF_21420)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21420);
							}
							if (OBF_21412 is OBF_11349 OBF_21421)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21421);
							}
							if (OBF_21412 is OBF_15093 OBF_21422)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21422);
							}
							if (OBF_21412 is OBF_9424 OBF_21424)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21424);
							}
							if (OBF_21412 is OBF_12370 OBF_21425)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21425);
							}
							if (OBF_21412 is OBF_19933 OBF_21426)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21426);
							}
							if (OBF_21412 is OBF_25396 OBF_21427)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21427);
							}
							if (OBF_21412 is OBF_1152 OBF_21428)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21428);
							}
							if (OBF_21412 is OBF_24556 OBF_21429)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21429);
							}
							if (OBF_21412 is OBF_4121 OBF_21430)
							{
								return OBF_16729(OBF_4462, in OBF_27548, OBF_21430);
							}
						}
						else if (!OBF_10725.OBF_19168)
						{
							return OBF_16729(OBF_4462, in OBF_27548, OBF_10725, OBF_9923: false);
						}
						return false;
					}
					return OBF_16729(OBF_4462, in OBF_27548, OBF_21433);
				}
				return OBF_16729(OBF_4462, in OBF_27548, OBF_21432);
			}
			return OBF_16729(OBF_4462, in OBF_27548, OBF_21431);
		}
		return OBF_16729(OBF_4462, in OBF_27548, OBF_21423);
	}

	public double OBF_12121(OBF_14880 OBF_4462, OBF_26401 OBF_7058)
	{
		if (OBF_4462 == null || OBF_7058 == null)
		{
			return 0.0;
		}
		if (OBF_4183.OBF_33128.OBF_17603 == null || OBF_4183.OBF_33128.OBF_17603.OBF_13686 == null)
		{
			return 0.0;
		}
		double num = 0.0;
		foreach (OBF_7296 item in from seTemplet in OBF_4462.OBF_0472()
			where seTemplet.OBF_33750?.OBF_1413 is OBF_10724 && seTemplet.OBF_33750.OBF_1413.OBF_19168
			select seTemplet)
		{
			OBF_30869 OBF_4227 = new OBF_30869(OBF_4183.OBF_26891(), OBF_4183.OBF_33128.OBF_17603.OBF_0448());
			OBF_4227.OBF_17603.OBF_19432 = OBF_7058;
			if (!OBF_16729(OBF_4462, in OBF_4227, (OBF_10724)item.OBF_33750.OBF_1413, OBF_9923: true))
			{
				continue;
			}
			OBF_3750[] array = item.OBF_30131.OBF_4580.ToArray();
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				if (item.OBF_12376[num2] != 0)
				{
					array[num2] = array[num2].OBF_31805(item.OBF_12376[num2]);
				}
			}
			if (OBF_3750.OBF_1627(array, OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP, out var OBF_0945))
			{
				num += (double)OBF_0945.OBF_2895;
			}
		}
		return num / 10000.0;
	}

	private static bool OBF_6131(OBF_14880 OBF_9020, int OBF_15830, int OBF_23995)
	{
		OBF_17715 OBF_17716 = OBF_9020.OBF_2308?.OBF_29351.FirstOrDefault((OBF_17715 x) => x.OBF_20047 == OBF_15830);
		if (OBF_17716 == null)
		{
			return false;
		}
		if (OBF_23995 > 0 && OBF_17716.OBF_17447.OBF_31627 && OBF_23995 != OBF_17716.OBF_8346)
		{
			return false;
		}
		return true;
	}

	private static bool OBF_28946(OBF_14880 OBF_9020, int OBF_15830, int OBF_30256)
	{
		OBF_17715 OBF_17716 = OBF_9020.OBF_2308?.OBF_29351.FirstOrDefault((OBF_17715 x) => x.OBF_20047 == OBF_15830);
		if (OBF_17716 == null)
		{
			return false;
		}
		if (OBF_17716.OBF_17447.OBF_31627 && OBF_30256 > OBF_17716.OBF_8346)
		{
			return false;
		}
		return true;
	}

	private static bool OBF_31318(OBF_14880 OBF_9020, int OBF_15830, int OBF_33703)
	{
		OBF_17715 OBF_17716 = OBF_9020.OBF_2308?.OBF_29351.FirstOrDefault((OBF_17715 x) => x.OBF_20047 == OBF_15830);
		if (OBF_17716 == null)
		{
			return false;
		}
		if (OBF_17716.OBF_17447.OBF_31627 && OBF_33703 < OBF_17716.OBF_8346)
		{
			return false;
		}
		return true;
	}

	private static bool OBF_31063(OBF_0221 OBF_21412, int OBF_4082)
	{
		if (OBF_21412.OBF_33176 > 0 && OBF_21412.OBF_33176 != OBF_4082)
		{
			return false;
		}
		if (OBF_21412.OBF_10890 > 0 && !OBF_18885(OBF_21412.OBF_10890, OBF_4082))
		{
			return false;
		}
		if (OBF_21412.OBF_28104 > 0 && !OBF_20377(OBF_21412.OBF_28104, OBF_4082))
		{
			return false;
		}
		if (OBF_21412.OBF_10890 <= 0 && OBF_21412.OBF_28104 <= 0 && OBF_21412.OBF_33176 <= 0 && OBF_4082 <= 0)
		{
			return false;
		}
		return true;
	}

	private bool OBF_0459(OBF_14880 OBF_13098, OBF_26401 OBF_29694, in OBF_30869 OBF_4227, OBF_0221 OBF_21412)
	{
		IEnumerable<OBF_26401> source;
		if (OBF_29694 == null)
		{
			OBF_27864 obj = OBF_4227.OBF_17603;
			if (obj != null && obj.OBF_13686?.OBF_6025.OBF_0907() == true)
			{
				source = (OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_20729() ? OBF_4183.OBF_2011(OBF_4227.OBF_17603.OBF_24205.OBF_30294).OBF_17693 : OBF_4183.OBF_13446(OBF_4227.OBF_17603.OBF_24205.OBF_30294).OBF_17693);
				goto IL_00da;
			}
		}
		source = ((OBF_29694 == null) ? Enumerable.Empty<OBF_26401>() : new List<OBF_26401> { OBF_29694 });
		goto IL_00da;
		IL_00da:
		if (OBF_21412.OBF_10399.Count > 0 && !OBF_21412.OBF_10399.Any(delegate(int buffId)
		{
			OBF_19934 OBF_19934 = new OBF_19934();
			OBF_19934.buffId = buffId;
			if (!OBF_6131(OBF_13098, OBF_19934.buffId, OBF_21412.OBF_3263))
			{
				return false;
			}
			if (OBF_21412.OBF_0237 > 0 && !OBF_28946(OBF_13098, OBF_19934.buffId, OBF_21412.OBF_0237))
			{
				return false;
			}
			if (OBF_21412.OBF_12935 > 0 && !OBF_31318(OBF_13098, OBF_19934.buffId, OBF_21412.OBF_12935))
			{
				return false;
			}
			return OBF_31063(OBF_21412, OBF_13098.OBF_2308?.OBF_29351.Count(OBF_19934.OBF_8457) ?? 0) ? true : false;
		}))
		{
			return false;
		}
		if (OBF_21412.OBF_25880.Count > 0)
		{
			if (OBF_21412.OBF_31484 > 0)
			{
				if (OBF_21412.OBF_25880.Any((int buffId) => OBF_6131(OBF_13098, buffId, OBF_21412.OBF_31484)))
				{
					return false;
				}
			}
			else if (OBF_21412.OBF_25880.Any(delegate(int buffId)
			{
				OBF_17734 OBF_17734 = new OBF_17734();
				OBF_17734.buffId = buffId;
				return OBF_13098.OBF_2308?.OBF_29351.Any(OBF_17734.OBF_4945) ?? false;
			}))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_22815)
		{
			int OBF_4082 = OBF_13098.OBF_2308?.OBF_29351.Count((OBF_17715 x) => x.OBF_17447.OBF_27420) ?? 0;
			if (!OBF_31063(OBF_21412, OBF_4082))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_12805)
		{
			OBF_23332? obj2 = OBF_13098.OBF_2308;
			if (obj2 != null && obj2.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_27420))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_8009)
		{
			int OBF_4083 = OBF_13098.OBF_2308?.OBF_29351.Count((OBF_17715 x) => x.OBF_17447.OBF_25566) ?? 0;
			if (!OBF_31063(OBF_21412, OBF_4083))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_17468)
		{
			OBF_23332? obj3 = OBF_13098.OBF_2308;
			if (obj3 != null && obj3.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_25566))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_28381 && !source.Where((OBF_26401 e) => e != null).Any((OBF_26401 targetUnit) => OBF_31063(OBF_21412, targetUnit.OBF_2308.OBF_29351.Count(<>c.<>9.OBF_27862)) ? true : false))
		{
			return false;
		}
		if (OBF_21412.OBF_0056 && source.Any((OBF_26401 e) => e?.OBF_2308.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_27420) ?? false))
		{
			return false;
		}
		if (OBF_21412.OBF_13355 && !source.Where((OBF_26401 e) => e != null).Any((OBF_26401 targetUnit) => OBF_31063(OBF_21412, targetUnit.OBF_2308.OBF_29351.Count(<>c.<>9.OBF_4108)) ? true : false))
		{
			return false;
		}
		if (OBF_21412.OBF_30204 && source.Any((OBF_26401 e) => e?.OBF_2308.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_25566) ?? false))
		{
			return false;
		}
		if (OBF_21412.OBF_8946 && source.All((OBF_26401 e) => e != null && e.OBF_22121.OBF_2342() <= 0))
		{
			return false;
		}
		if (OBF_21412.OBF_6216 && source.All((OBF_26401 e) => e != null && e.OBF_22121.OBF_2342() > 0))
		{
			return false;
		}
		OBF_3981 OBF_3982 = OBF_4183.OBF_2011(OBF_13098.OBF_30294);
		OBF_3981 OBF_3983 = OBF_4183.OBF_2011(OBF_13098.OBF_30294.OBF_23693());
		if (OBF_21412.OBF_28294 && !OBF_3982.OBF_17693.Any((OBF_26401 x) => x.OBF_26892))
		{
			return false;
		}
		if (OBF_21412.OBF_12348 && !OBF_3983.OBF_17693.Any((OBF_26401 x) => x.OBF_26892))
		{
			return false;
		}
		if (OBF_21412.OBF_14455 && !OBF_3982.OBF_17693.Any((OBF_26401 unit) => unit.OBF_2308.OBF_29351.Any((OBF_17715 buff) => OBF_21412.OBF_33028.Contains(buff.OBF_17447.OBF_1446))))
		{
			return false;
		}
		if (OBF_21412.OBF_30181 && OBF_29694 != null && !OBF_3983.OBF_17693.Any((OBF_26401 unit) => unit.OBF_2308.OBF_29351.Any((OBF_17715 buff) => OBF_21412.OBF_24570.Contains(buff.OBF_17447.OBF_1446))))
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_33847 OBF_21412)
	{
		if (OBF_4227.OBF_15180 == null || OBF_4227.OBF_15180.OBF_13686 == null || OBF_4227.OBF_17603 == null || OBF_4227.OBF_17603.OBF_13686 == null)
		{
			return false;
		}
		if (OBF_4227.OBF_10583 == null)
		{
			return false;
		}
		OBF_26401 target = OBF_4227.OBF_15180.OBF_19432;
		if (target == null)
		{
			return false;
		}
		if (OBF_4227.OBF_15180.OBF_13686.OBF_1309 != OBF_20878.SAT_ATTACK)
		{
			return false;
		}
		if (OBF_21412.OBF_16005 && !OBF_4227.OBF_15180.OBF_13686.OBF_16005)
		{
			return false;
		}
		if (OBF_21412.OBF_25810 != OBF_11611.OBF_12139.NSTT_INVALID && OBF_21412.OBF_25810 != OBF_4227.OBF_15180.OBF_13686.OBF_6025)
		{
			return false;
		}
		if (OBF_21412.OBF_8036 && !OBF_4227.OBF_15180.OBF_13686.OBF_6025.OBF_30606())
		{
			return false;
		}
		if (OBF_21412.OBF_2171 && !OBF_4227.OBF_15180.OBF_13686.OBF_6025.OBF_5423())
		{
			return false;
		}
		if (OBF_21412.OBF_15964 && OBF_4227.OBF_15180.OBF_22641 != OBF_16965.EnforceAttack)
		{
			return false;
		}
		if (OBF_21412.OBF_13675 && OBF_4227.OBF_15180.OBF_22641 == OBF_16965.EnforceAttack)
		{
			return false;
		}
		if (OBF_21412.OBF_2377)
		{
			if (!OBF_4227.OBF_17603.OBF_2377)
			{
				return false;
			}
			if (OBF_21412.OBF_3094 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_3094 != OBF_21412.OBF_3094)
			{
				return false;
			}
		}
		if ((OBF_21412.OBF_20415 || OBF_21412.OBF_33099) && !target.OBF_8462())
		{
			return false;
		}
		if ((OBF_21412.OBF_12267 || OBF_21412.OBF_14569) && target.OBF_8462())
		{
			return false;
		}
		if (OBF_4227.OBF_15180.OBF_24205.OBF_17789 != OBF_13098.OBF_17789)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, target, in OBF_4227, OBF_21412))
		{
			return false;
		}
		int num = (int)(target.OBF_1455() * 10000f);
		if (OBF_21412.OBF_2900.HasValue && num > OBF_21412.OBF_2900.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_19365.HasValue && num < OBF_21412.OBF_19365.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_10654.Count > 0 && !OBF_21412.OBF_10654.Any((int e) => OBF_6131(target, e, OBF_21412.OBF_5153)))
		{
			return false;
		}
		if (OBF_21412.OBF_2383.Count > 0 && OBF_21412.OBF_2383.Any(delegate(int buffId)
		{
			OBF_4038 OBF_4038 = new OBF_4038();
			OBF_4038.buffId = buffId;
			return target.OBF_2308.OBF_29351.Any(OBF_4038.OBF_8706);
		}))
		{
			return false;
		}
		if (OBF_21412.OBF_14230 && target != null && !target.OBF_22121.OBF_31449())
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && target != null && target.OBF_22162 != OBF_21412.OBF_19943)
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && target != null && target.OBF_22162 == OBF_21412.OBF_2711)
		{
			return false;
		}
		if (OBF_21412.OBF_12819.Count > 0)
		{
			OBF_14880? obj = OBF_4227.OBF_15180.OBF_24205;
			if (obj != null && obj.OBF_17330?.All((OBF_23711 hitResult) => !OBF_21412.OBF_12819.Contains(hitResult)) == true)
			{
				return false;
			}
		}
		if (OBF_21412.OBF_21135 && OBF_13098.OBF_17789 != OBF_4227.OBF_10583.OBF_17789)
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_15901 OBF_21412)
	{
		if (OBF_4227.OBF_15180 == null)
		{
			return false;
		}
		OBF_26401 target = OBF_4227.OBF_15180.OBF_19432;
		if (target == null)
		{
			return false;
		}
		OBF_4283? obj = OBF_4227.OBF_15180.OBF_13686;
		if (obj != null && obj.OBF_1309 == OBF_20878.SAT_ATTACK)
		{
			return false;
		}
		if ((OBF_21412.OBF_20415 || OBF_21412.OBF_33099) && !target.OBF_8462())
		{
			return false;
		}
		if (OBF_4227.OBF_15180.OBF_24205.OBF_17789 != OBF_13098.OBF_17789)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, target, in OBF_4227, OBF_21412))
		{
			return false;
		}
		int num = (int)(target.OBF_1455() * 10000f);
		if (OBF_21412.OBF_2900.HasValue && num > OBF_21412.OBF_2900.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_10654.Count > 0 && !OBF_21412.OBF_10654.Any((int e) => OBF_6131(target, e, OBF_21412.OBF_5153)))
		{
			return false;
		}
		if (OBF_21412.OBF_2383.Count > 0 && OBF_21412.OBF_2383.Any(delegate(int buffId)
		{
			OBF_14331 OBF_14331 = new OBF_14331();
			OBF_14331.buffId = buffId;
			return target.OBF_2308.OBF_29351.Any(OBF_14331.OBF_8706);
		}))
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && target != null && target.OBF_22162 != OBF_21412.OBF_19943)
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && target != null && target.OBF_22162 == OBF_21412.OBF_2711)
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_10724 OBF_21412, bool OBF_9923)
	{
		if (OBF_4227.OBF_10583 == null)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_13098.OBF_5315();
		if (OBF_4227.OBF_17603 == null || OBF_4227.OBF_17603.OBF_13686 == null)
		{
			return false;
		}
		IEnumerable<OBF_26401> source = new List<OBF_26401> { OBF_26402 };
		if (OBF_26402 == null && OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_0907())
		{
			source = OBF_4183.OBF_13446(OBF_4227.OBF_17603.OBF_24205.OBF_30294).OBF_17693;
			if (OBF_9923)
			{
				source = new List<OBF_26401> { OBF_4227.OBF_17603.OBF_19432 };
				OBF_26402 = OBF_4227.OBF_17603.OBF_19432;
			}
		}
		if (OBF_21412.OBF_16005 && !OBF_4227.OBF_17603.OBF_13686.OBF_16005)
		{
			return false;
		}
		if (OBF_21412.OBF_25810 != OBF_11611.OBF_12139.NSTT_INVALID && OBF_21412.OBF_25810 != OBF_4227.OBF_17603.OBF_13686.OBF_6025)
		{
			return false;
		}
		if (OBF_21412.OBF_8036 && !OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_30606())
		{
			return false;
		}
		if (OBF_21412.OBF_2171 && !OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_5423())
		{
			return false;
		}
		if (OBF_13098.OBF_17789 != OBF_4227.OBF_17603.OBF_24205.OBF_17789)
		{
			return false;
		}
		OBF_4283? obj = OBF_13098.OBF_30945;
		if (obj == null || obj.OBF_1309 != OBF_20878.SAT_ATTACK)
		{
			return false;
		}
		if (OBF_21412.OBF_15964 && OBF_4227.OBF_17603.OBF_22641 != OBF_16965.EnforceAttack)
		{
			return false;
		}
		if (OBF_21412.OBF_13675 && OBF_4227.OBF_17603.OBF_22641 == OBF_16965.EnforceAttack)
		{
			return false;
		}
		if (OBF_21412.OBF_2377)
		{
			if (!OBF_4227.OBF_17603.OBF_2377)
			{
				return false;
			}
			if (OBF_21412.OBF_3094 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_3094 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_3094 != OBF_21412.OBF_3094)
			{
				return false;
			}
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_13098.OBF_29888 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_13098.OBF_29888 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, OBF_26402, in OBF_4227, OBF_21412))
		{
			return false;
		}
		OBF_12975 CS$<>8__locals0;
		if (OBF_21412.OBF_10654.Count > 0 && source.All(delegate(OBF_26401 target)
		{
			OBF_6776 OBF_6776 = new OBF_6776();
			OBF_6776.CS$<>8__locals1 = CS$<>8__locals0;
			OBF_6776.target = target;
			return OBF_6776.target != null && !OBF_21412.OBF_10654.Any(OBF_6776.OBF_8471);
		}))
		{
			return false;
		}
		if (OBF_21412.OBF_2383.Count > 0 && source.All(delegate(OBF_26401 e)
		{
			OBF_24152 OBF_24152 = new OBF_24152();
			OBF_24152.e = e;
			return OBF_24152.e != null && OBF_21412.OBF_2383.Any(OBF_24152.OBF_18009);
		}))
		{
			return false;
		}
		if (OBF_21412.OBF_2900.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) > OBF_21412.OBF_2900.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_19365.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) < OBF_21412.OBF_19365.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && source.All((OBF_26401 e) => e != null && e.OBF_22162 != OBF_21412.OBF_19943))
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && source.All((OBF_26401 e) => e != null && e.OBF_22162 == OBF_21412.OBF_2711))
		{
			return false;
		}
		if (OBF_21412.OBF_21135 && OBF_13098.OBF_17789 != OBF_4227.OBF_10583.OBF_17789)
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_14403 OBF_21412)
	{
		OBF_26401 OBF_26402 = OBF_13098.OBF_5315();
		if (OBF_4227.OBF_17603 == null || OBF_4227.OBF_17603.OBF_13686 == null)
		{
			return false;
		}
		IEnumerable<OBF_26401> source = new List<OBF_26401> { OBF_26402 };
		if (OBF_26402 == null && OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_0907())
		{
			source = OBF_4183.OBF_2011(OBF_4227.OBF_17603.OBF_24205.OBF_30294).OBF_17693;
		}
		if (OBF_13098.OBF_17789 != OBF_4227.OBF_17603.OBF_24205.OBF_17789)
		{
			return false;
		}
		OBF_4283? obj = OBF_13098.OBF_30945;
		if (obj != null && obj.OBF_1309 == OBF_20878.SAT_ATTACK)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_13098.OBF_29888 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_13098.OBF_29888 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, OBF_26402, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_2900.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) > OBF_21412.OBF_2900.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && source.All((OBF_26401 e) => e != null && e.OBF_22162 != OBF_21412.OBF_19943))
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && source.All((OBF_26401 e) => e != null && e.OBF_22162 == OBF_21412.OBF_2711))
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_9299 OBF_21412)
	{
		if (OBF_4227.OBF_15180 == null)
		{
			return false;
		}
		OBF_14880 caster = OBF_4227.OBF_15180.OBF_24205;
		if (caster == null)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_4227.OBF_15180.OBF_19432;
		if (OBF_26402 == null || OBF_26402 == null)
		{
			return false;
		}
		OBF_4283? obj = OBF_4227.OBF_15180.OBF_13686;
		if (obj == null || obj.OBF_1309 != OBF_20878.SAT_ATTACK)
		{
			return false;
		}
		if (OBF_21412.OBF_25810 != OBF_11611.OBF_12139.NSTT_INVALID && OBF_21412.OBF_25810 != OBF_4227.OBF_15180.OBF_13686?.OBF_6025)
		{
			return false;
		}
		if (OBF_21412.OBF_8036)
		{
			OBF_4283? obj2 = OBF_4227.OBF_15180.OBF_13686;
			if (obj2 != null && !obj2.OBF_6025.OBF_30606())
			{
				return false;
			}
		}
		if (OBF_21412.OBF_2171)
		{
			OBF_4283? obj3 = OBF_4227.OBF_15180.OBF_13686;
			if (obj3 != null && !obj3.OBF_6025.OBF_5423())
			{
				return false;
			}
		}
		if (caster.OBF_18697(OBF_13098))
		{
			return false;
		}
		if (OBF_26402.OBF_17789 != OBF_13098.OBF_17789)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, OBF_26402, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_5433.Count > 0 && !OBF_21412.OBF_5433.Any(delegate(int buffId)
		{
			OBF_33625 OBF_33625 = new OBF_33625();
			OBF_33625.buffId = buffId;
			if (!OBF_6131(caster, OBF_33625.buffId, OBF_21412.OBF_32659))
			{
				return false;
			}
			return OBF_31063(OBF_21412, caster.OBF_2308?.OBF_29351.Count(OBF_33625.OBF_9701) ?? 0) ? true : false;
		}))
		{
			return false;
		}
		if (OBF_21412.OBF_14230 && OBF_26402 != null && !OBF_26402.OBF_22121.OBF_31449())
		{
			return false;
		}
		if (OBF_21412.OBF_10737 != OBF_11611.OBF_6635.NUAT_INVALID && caster.OBF_22162 != OBF_21412.OBF_10737)
		{
			return false;
		}
		if (OBF_21412.OBF_21534 != OBF_11611.OBF_6635.NUAT_INVALID && caster.OBF_22162 == OBF_21412.OBF_21534)
		{
			return false;
		}
		if (OBF_21412.OBF_31629)
		{
			int OBF_4082 = caster.OBF_2308?.OBF_29351.Count((OBF_17715 x) => x.OBF_17447.OBF_27420) ?? 0;
			if (!OBF_31063(OBF_21412, OBF_4082))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_25479)
		{
			OBF_23332? obj4 = caster.OBF_2308;
			if (obj4 != null && obj4.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_27420))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_20020)
		{
			int OBF_4083 = caster.OBF_2308?.OBF_29351.Count((OBF_17715 x) => x.OBF_17447.OBF_25566) ?? 0;
			if (!OBF_31063(OBF_21412, OBF_4083))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_7691)
		{
			OBF_23332? obj5 = caster.OBF_2308;
			if (obj5 != null && obj5.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_25566))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_12819.Count > 0 && !OBF_21412.OBF_12819.Contains(OBF_26402.OBF_28743))
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_19786 OBF_21412)
	{
		if (OBF_4227.OBF_15180 == null)
		{
			return false;
		}
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		OBF_26401 target = OBF_4227.OBF_15180.OBF_19432;
		if (target == null)
		{
			return false;
		}
		OBF_14880 caster = OBF_4227.OBF_15180.OBF_24205;
		if (caster == null)
		{
			return false;
		}
		OBF_4283? obj = OBF_4227.OBF_15180.OBF_13686;
		if (obj == null || obj.OBF_1309 != OBF_20878.SAT_ATTACK)
		{
			return false;
		}
		if (!OBF_21412.OBF_3170 && target == OBF_13098)
		{
			return false;
		}
		if (OBF_21412.OBF_25810 != OBF_11611.OBF_12139.NSTT_INVALID && OBF_21412.OBF_25810 != OBF_4227.OBF_15180.OBF_13686?.OBF_6025)
		{
			return false;
		}
		if (OBF_21412.OBF_8036)
		{
			OBF_4283? obj2 = OBF_4227.OBF_15180.OBF_13686;
			if (obj2 != null && !obj2.OBF_6025.OBF_30606())
			{
				return false;
			}
		}
		if (OBF_21412.OBF_2171)
		{
			OBF_4283? obj3 = OBF_4227.OBF_15180.OBF_13686;
			if (obj3 != null && !obj3.OBF_6025.OBF_5423())
			{
				return false;
			}
		}
		if (!target.OBF_18697(OBF_13098))
		{
			return false;
		}
		if (caster.OBF_18697(OBF_13098))
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, target, in OBF_4227, OBF_21412))
		{
			return false;
		}
		int num = (int)(target.OBF_1455() * 10000f);
		if (OBF_21412.OBF_2900.HasValue && num > OBF_21412.OBF_2900.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_10654.Count > 0 && !OBF_21412.OBF_10654.Any((int e) => OBF_6131(target, e, OBF_21412.OBF_5153)))
		{
			return false;
		}
		if (OBF_21412.OBF_2383.Count > 0 && OBF_21412.OBF_2383.Any(delegate(int buffId)
		{
			OBF_21583 OBF_21583 = new OBF_21583();
			OBF_21583.buffId = buffId;
			return target.OBF_2308.OBF_29351.Any(OBF_21583.OBF_22660);
		}))
		{
			return false;
		}
		if (OBF_21412.OBF_5433.Count > 0 && !OBF_21412.OBF_5433.Any(delegate(int buffId)
		{
			OBF_10918 OBF_10918 = new OBF_10918();
			OBF_10918.buffId = buffId;
			if (!OBF_6131(caster, OBF_10918.buffId, OBF_21412.OBF_32659))
			{
				return false;
			}
			return OBF_31063(OBF_21412, caster.OBF_2308?.OBF_29351.Count(OBF_10918.OBF_8471) ?? 0) ? true : false;
		}))
		{
			return false;
		}
		if (OBF_21412.OBF_14230 && target != null && !target.OBF_22121.OBF_31449())
		{
			return false;
		}
		if (OBF_21412.OBF_10737 != OBF_11611.OBF_6635.NUAT_INVALID && caster.OBF_22162 != OBF_21412.OBF_10737)
		{
			return false;
		}
		if (OBF_21412.OBF_21534 != OBF_11611.OBF_6635.NUAT_INVALID && caster.OBF_22162 == OBF_21412.OBF_21534)
		{
			return false;
		}
		if (OBF_21412.OBF_31629)
		{
			int OBF_4082 = caster.OBF_2308?.OBF_29351.Count((OBF_17715 x) => x.OBF_17447.OBF_27420) ?? 0;
			if (!OBF_31063(OBF_21412, OBF_4082))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_25479)
		{
			OBF_23332? obj4 = caster.OBF_2308;
			if (obj4 != null && obj4.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_27420))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_20020)
		{
			int OBF_4083 = caster.OBF_2308?.OBF_29351.Count((OBF_17715 x) => x.OBF_17447.OBF_25566) ?? 0;
			if (!OBF_31063(OBF_21412, OBF_4083))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_7691)
		{
			OBF_23332? obj5 = caster.OBF_2308;
			if (obj5 != null && obj5.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_25566))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && target != null && target.OBF_22162 != OBF_21412.OBF_19943)
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && target != null && target.OBF_22162 == OBF_21412.OBF_2711)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_12819.Count > 0 && !OBF_21412.OBF_12819.Contains(target.OBF_28743))
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_25434 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_17603 == null || OBF_4227.OBF_17603.OBF_13686 == null)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_4227.OBF_17603.OBF_19432;
		if (OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_6775() && OBF_26402 == null)
		{
			return false;
		}
		IEnumerable<OBF_26401> source = new List<OBF_26401> { OBF_26402 };
		if (OBF_26402 == null && OBF_4227.OBF_17603 != null && OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_0907())
		{
			source = OBF_4183.OBF_13446(OBF_4227.OBF_17603.OBF_24205.OBF_30294).OBF_17693;
		}
		OBF_14880 OBF_14881 = OBF_4227.OBF_17603?.OBF_24205;
		if (OBF_14881 == null)
		{
			return false;
		}
		if (OBF_4227.OBF_17603.OBF_13686.OBF_1309 != OBF_20878.SAT_ATTACK)
		{
			return false;
		}
		if (OBF_13098.OBF_30294 == OBF_14881.OBF_30294)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, OBF_26402, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_2900.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) > OBF_21412.OBF_2900.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_19365.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) < OBF_21412.OBF_19365.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && source.All((OBF_26401 e) => e != null && e.OBF_22162 != OBF_21412.OBF_19943))
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && source.All((OBF_26401 e) => e != null && e.OBF_22162 == OBF_21412.OBF_2711))
		{
			return false;
		}
		if (OBF_21412.OBF_10737 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_14881.OBF_22162 != OBF_21412.OBF_10737)
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_32465 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_17603 == null || OBF_4227.OBF_17603.OBF_13686 == null)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_4227.OBF_17603.OBF_19432;
		if (OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_6775() && OBF_26402 == null)
		{
			return false;
		}
		IEnumerable<OBF_26401> source = new List<OBF_26401> { OBF_26402 };
		if (OBF_26402 == null && OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_0907())
		{
			source = OBF_4183.OBF_2011(OBF_4227.OBF_17603.OBF_24205.OBF_30294).OBF_17693;
		}
		OBF_14880 OBF_14881 = OBF_4227.OBF_17603.OBF_24205;
		if (OBF_14881 == null)
		{
			return false;
		}
		if (OBF_4227.OBF_17603.OBF_13686.OBF_1309 != OBF_20878.SAT_NONATTACK)
		{
			return false;
		}
		if (OBF_13098.OBF_30294 == OBF_14881.OBF_30294)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, OBF_26402, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_2900.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) > OBF_21412.OBF_2900.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_19365.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) < OBF_21412.OBF_19365.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && source.All((OBF_26401 e) => e != null && e.OBF_22162 != OBF_21412.OBF_19943))
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && source.All((OBF_26401 e) => e != null && e.OBF_22162 == OBF_21412.OBF_2711))
		{
			return false;
		}
		if (OBF_21412.OBF_10737 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_14881.OBF_22162 != OBF_21412.OBF_10737)
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_19933 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_15180 == null)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_4227.OBF_15180.OBF_19432;
		OBF_4283? obj = OBF_4227.OBF_15180.OBF_13686;
		if (obj != null && obj.OBF_6025.OBF_6775() && OBF_26402 == null)
		{
			return false;
		}
		OBF_14880 OBF_14881 = OBF_4227.OBF_15180.OBF_24205;
		if (OBF_14881 == null)
		{
			return false;
		}
		OBF_4283? obj2 = OBF_4227.OBF_15180.OBF_13686;
		if (obj2 == null || obj2.OBF_1309 != OBF_20878.SAT_ATTACK)
		{
			return false;
		}
		if (OBF_13098.OBF_30294 == OBF_14881.OBF_30294)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, OBF_26402, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_2900.HasValue && OBF_26402 != null && (int)(OBF_26402.OBF_1455() * 10000f) > OBF_21412.OBF_2900.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_19365.HasValue && OBF_26402 != null && (int)(OBF_26402.OBF_1455() * 10000f) < OBF_21412.OBF_19365.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_26402 != null && OBF_26402.OBF_22162 != OBF_21412.OBF_19943)
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_26402 != null && OBF_26402.OBF_22162 == OBF_21412.OBF_2711)
		{
			return false;
		}
		if (OBF_21412.OBF_10737 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_14881.OBF_22162 != OBF_21412.OBF_10737)
		{
			return false;
		}
		if (OBF_21412.OBF_14230 && OBF_26402 != null && !OBF_26402.OBF_22121.OBF_31449())
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_25396 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_15180 == null)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_4227.OBF_15180.OBF_19432;
		OBF_4283? obj = OBF_4227.OBF_15180.OBF_13686;
		if (obj != null && obj.OBF_6025.OBF_6775() && OBF_26402 == null)
		{
			return false;
		}
		OBF_14880 OBF_14881 = OBF_4227.OBF_15180.OBF_24205;
		if (OBF_14881 == null)
		{
			return false;
		}
		OBF_4283? obj2 = OBF_4227.OBF_15180.OBF_13686;
		if (obj2 == null || obj2.OBF_1309 != OBF_20878.SAT_NONATTACK)
		{
			return false;
		}
		if (OBF_13098.OBF_30294 == OBF_14881.OBF_30294)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, OBF_26402, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_2900.HasValue && OBF_26402 != null && (int)(OBF_26402.OBF_1455() * 10000f) > OBF_21412.OBF_2900.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_19365.HasValue && OBF_26402 != null && (int)(OBF_26402.OBF_1455() * 10000f) < OBF_21412.OBF_19365.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_26402 != null && OBF_26402.OBF_22162 != OBF_21412.OBF_19943)
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_26402 != null && OBF_26402.OBF_22162 == OBF_21412.OBF_2711)
		{
			return false;
		}
		if (OBF_21412.OBF_10737 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_14881.OBF_22162 != OBF_21412.OBF_10737)
		{
			return false;
		}
		if (OBF_21412.OBF_14230 && OBF_26402 != null && !OBF_26402.OBF_22121.OBF_31449())
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_32062 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_17603 == null || OBF_4227.OBF_17603.OBF_13686 == null)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_4227.OBF_17603.OBF_19432;
		if (OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_6775() && OBF_26402 == null)
		{
			return false;
		}
		IEnumerable<OBF_26401> source = new List<OBF_26401> { OBF_26402 };
		if (OBF_26402 == null && OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_0907())
		{
			source = ((!OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_20729()) ? OBF_4183.OBF_13446(OBF_4227.OBF_17603.OBF_24205.OBF_30294).OBF_17693 : OBF_4183.OBF_2011(OBF_4227.OBF_17603.OBF_24205.OBF_30294).OBF_17693);
		}
		OBF_14880 OBF_14881 = OBF_4227.OBF_17603.OBF_24205;
		if (OBF_14881 == null)
		{
			return false;
		}
		if (OBF_13098.OBF_17789 != OBF_14881.OBF_17789)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, OBF_26402, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_2900.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) > OBF_21412.OBF_2900.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_19365.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) < OBF_21412.OBF_19365.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && source.All((OBF_26401 e) => e != null && e.OBF_22162 != OBF_21412.OBF_19943))
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && source.All((OBF_26401 e) => e != null && e.OBF_22162 == OBF_21412.OBF_2711))
		{
			return false;
		}
		if (OBF_21412.OBF_10737 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_14881.OBF_22162 != OBF_21412.OBF_10737)
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_13464 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_17603 == null || OBF_4227.OBF_17603.OBF_13686 == null)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_4227.OBF_17603.OBF_19432;
		if (OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_6775() && OBF_26402 == null)
		{
			return false;
		}
		IEnumerable<OBF_26401> source = new List<OBF_26401> { OBF_26402 };
		if (OBF_26402 == null && OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_0907())
		{
			source = ((!OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_20729()) ? OBF_4183.OBF_13446(OBF_4227.OBF_17603.OBF_24205.OBF_30294).OBF_17693 : OBF_4183.OBF_2011(OBF_4227.OBF_17603.OBF_24205.OBF_30294).OBF_17693);
		}
		OBF_14880 caster = OBF_4227.OBF_17603?.OBF_24205;
		if (caster == null)
		{
			return false;
		}
		if (!OBF_21412.OBF_3170 && OBF_13098.OBF_17789 == caster.OBF_17789)
		{
			return false;
		}
		if (OBF_13098.OBF_30294 != caster.OBF_30294)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, OBF_26402, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_2900.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) > OBF_21412.OBF_2900.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_19365.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) < OBF_21412.OBF_19365.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && source.All((OBF_26401 e) => e != null && e.OBF_22162 != OBF_21412.OBF_19943))
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && source.All((OBF_26401 e) => e != null && e.OBF_22162 == OBF_21412.OBF_2711))
		{
			return false;
		}
		if (OBF_21412.OBF_10737 != OBF_11611.OBF_6635.NUAT_INVALID && caster.OBF_22162 != OBF_21412.OBF_10737)
		{
			return false;
		}
		if (!OBF_21412.OBF_3170 && OBF_13098 == caster)
		{
			return false;
		}
		if (OBF_21412.OBF_5433.Count > 0 && !OBF_21412.OBF_5433.Any(delegate(int buffId)
		{
			OBF_8269 OBF_8269 = new OBF_8269();
			OBF_8269.buffId = buffId;
			if (!OBF_6131(caster, OBF_8269.buffId, OBF_21412.OBF_32659))
			{
				return false;
			}
			return OBF_31063(OBF_21412, caster.OBF_2308?.OBF_29351.Count(OBF_8269.OBF_3266) ?? 0) ? true : false;
		}))
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_30701 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_17603 == null || OBF_4227.OBF_17603.OBF_13686 == null)
		{
			return false;
		}
		OBF_26401 target = OBF_4227.OBF_17603.OBF_19432;
		if (OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_6775() && target == null)
		{
			return false;
		}
		IEnumerable<OBF_26401> source = new List<OBF_26401> { target };
		if (target == null && OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_0907())
		{
			source = ((!OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_20729()) ? OBF_4183.OBF_13446(OBF_4227.OBF_17603.OBF_24205.OBF_30294).OBF_17693 : OBF_4183.OBF_2011(OBF_4227.OBF_17603.OBF_24205.OBF_30294).OBF_17693);
		}
		OBF_14880 caster = OBF_4227.OBF_17603?.OBF_24205;
		if (caster == null)
		{
			return false;
		}
		if (!OBF_21412.OBF_3170 && OBF_13098.OBF_17789 == caster.OBF_17789)
		{
			return false;
		}
		if (OBF_13098.OBF_30294 != caster.OBF_30294)
		{
			return false;
		}
		OBF_27864 obj = OBF_4227.OBF_17603;
		if (obj == null || obj.OBF_13686.OBF_1309 != OBF_20878.SAT_ATTACK)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, target, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_2900.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) > OBF_21412.OBF_2900.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_19365.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) < OBF_21412.OBF_19365.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_10654.Count > 0 && !OBF_21412.OBF_10654.Any((int e) => OBF_6131(target, e, OBF_21412.OBF_5153)))
		{
			return false;
		}
		if (OBF_21412.OBF_2383.Count > 0 && OBF_21412.OBF_2383.Any(delegate(int buffId)
		{
			OBF_27166 OBF_27166 = new OBF_27166();
			OBF_27166.buffId = buffId;
			return target.OBF_2308.OBF_29351.Any(OBF_27166.OBF_22660);
		}))
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && target != null && target.OBF_22162 != OBF_21412.OBF_19943)
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && target != null && target.OBF_22162 == OBF_21412.OBF_2711)
		{
			return false;
		}
		if (!OBF_21412.OBF_3170 && OBF_13098 == caster)
		{
			return false;
		}
		if (OBF_21412.OBF_5433.Count > 0 && !OBF_21412.OBF_5433.Any(delegate(int buffId)
		{
			OBF_28709 OBF_28709 = new OBF_28709();
			OBF_28709.buffId = buffId;
			if (!OBF_6131(caster, OBF_28709.buffId, OBF_21412.OBF_32659))
			{
				return false;
			}
			return OBF_31063(OBF_21412, caster.OBF_2308?.OBF_29351.Count(OBF_28709.OBF_8471) ?? 0) ? true : false;
		}))
		{
			return false;
		}
		if (OBF_21412.OBF_24323 != OBF_11611.OBF_6635.NUAT_INVALID && caster.OBF_22162 != OBF_21412.OBF_24323)
		{
			return false;
		}
		if (OBF_21412.OBF_19334 != OBF_11611.OBF_6635.NUAT_INVALID && caster.OBF_22162 == OBF_21412.OBF_19334)
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_30042 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_17603 == null || OBF_4227.OBF_17603.OBF_13686 == null)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_4227.OBF_17603.OBF_19432;
		if (OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_6775() && OBF_26402 == null)
		{
			return false;
		}
		IEnumerable<OBF_26401> source = new List<OBF_26401> { OBF_26402 };
		if (OBF_26402 == null && OBF_4227.OBF_17603 != null && OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_0907())
		{
			source = ((!OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_20729()) ? OBF_4183.OBF_13446(OBF_4227.OBF_17603.OBF_24205.OBF_30294).OBF_17693 : OBF_4183.OBF_2011(OBF_4227.OBF_17603.OBF_24205.OBF_30294).OBF_17693);
		}
		OBF_14880 caster = OBF_4227.OBF_17603?.OBF_24205;
		if (caster == null)
		{
			return false;
		}
		if (OBF_13098.OBF_17789 == caster.OBF_17789)
		{
			return false;
		}
		if (OBF_13098.OBF_30294 == caster.OBF_30294)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, OBF_26402, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_2900.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) > OBF_21412.OBF_2900.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_19365.HasValue && source.All((OBF_26401 e) => e != null && (int)(e.OBF_1455() * 10000f) < OBF_21412.OBF_19365.Value))
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && source.All((OBF_26401 e) => e != null && e.OBF_22162 != OBF_21412.OBF_19943))
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && source.All((OBF_26401 e) => e != null && e.OBF_22162 == OBF_21412.OBF_2711))
		{
			return false;
		}
		if (OBF_21412.OBF_10737 != OBF_11611.OBF_6635.NUAT_INVALID && caster.OBF_22162 != OBF_21412.OBF_10737)
		{
			return false;
		}
		if (OBF_21412.OBF_5433.Count > 0 && !OBF_21412.OBF_5433.Any(delegate(int buffId)
		{
			OBF_9516 OBF_9516 = new OBF_9516();
			OBF_9516.buffId = buffId;
			if (!OBF_6131(caster, OBF_9516.buffId, OBF_21412.OBF_32659))
			{
				return false;
			}
			return OBF_31063(OBF_21412, caster.OBF_2308?.OBF_29351.Count(OBF_9516.OBF_3266) ?? 0) ? true : false;
		}))
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_11349 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_15180 == null)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_4227.OBF_15180.OBF_19432;
		OBF_4283? obj = OBF_4227.OBF_15180.OBF_13686;
		if (obj != null && obj.OBF_6025.OBF_6775() && OBF_26402 == null)
		{
			return false;
		}
		OBF_14880 OBF_14881 = OBF_4227.OBF_15180.OBF_24205;
		if (OBF_14881 == null)
		{
			return false;
		}
		if (OBF_13098.OBF_17789 != OBF_14881.OBF_17789)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, OBF_26402, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_2900.HasValue && OBF_26402 != null && (int)(OBF_26402.OBF_1455() * 10000f) > OBF_21412.OBF_2900.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_19365.HasValue && OBF_26402 != null && (int)(OBF_26402.OBF_1455() * 10000f) < OBF_21412.OBF_19365.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_26402 != null && OBF_26402.OBF_22162 != OBF_21412.OBF_19943)
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_26402 != null && OBF_26402.OBF_22162 == OBF_21412.OBF_2711)
		{
			return false;
		}
		if (OBF_21412.OBF_10737 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_14881.OBF_22162 != OBF_21412.OBF_10737)
		{
			return false;
		}
		if ((OBF_21412.OBF_20415 || OBF_21412.OBF_33099) && OBF_26402 != null && !OBF_26402.OBF_8462())
		{
			return false;
		}
		if ((OBF_21412.OBF_12267 || OBF_21412.OBF_14569) && OBF_26402 != null && OBF_26402.OBF_8462())
		{
			return false;
		}
		if (OBF_21412.OBF_14230 && OBF_26402 != null && !OBF_26402.OBF_22121.OBF_31449())
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_15093 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_15180 == null)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_4227.OBF_15180.OBF_19432;
		OBF_4283? obj = OBF_4227.OBF_15180.OBF_13686;
		if (obj != null && obj.OBF_6025.OBF_6775() && OBF_26402 == null)
		{
			return false;
		}
		OBF_14880 caster = OBF_4227.OBF_15180.OBF_24205;
		if (caster == null)
		{
			return false;
		}
		if (!OBF_21412.OBF_3170 && OBF_13098.OBF_17789 == caster.OBF_17789)
		{
			return false;
		}
		if (OBF_13098.OBF_30294 != caster.OBF_30294)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, OBF_26402, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_2900.HasValue && OBF_26402 != null && (int)(OBF_26402.OBF_1455() * 10000f) > OBF_21412.OBF_2900.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_19365.HasValue && OBF_26402 != null && (int)(OBF_26402.OBF_1455() * 10000f) < OBF_21412.OBF_19365.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_26402 != null && OBF_26402.OBF_22162 != OBF_21412.OBF_19943)
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_26402 != null && OBF_26402.OBF_22162 == OBF_21412.OBF_2711)
		{
			return false;
		}
		if (OBF_21412.OBF_10737 != OBF_11611.OBF_6635.NUAT_INVALID && caster.OBF_22162 != OBF_21412.OBF_10737)
		{
			return false;
		}
		if ((OBF_21412.OBF_20415 || OBF_21412.OBF_33099) && OBF_26402 != null && !OBF_26402.OBF_8462())
		{
			return false;
		}
		if ((OBF_21412.OBF_12267 || OBF_21412.OBF_14569) && OBF_26402 != null && OBF_26402.OBF_8462())
		{
			return false;
		}
		if (OBF_21412.OBF_14230 && OBF_26402 != null && !OBF_26402.OBF_22121.OBF_31449())
		{
			return false;
		}
		if (OBF_21412.OBF_5433.Count > 0 && !OBF_21412.OBF_5433.Any(delegate(int buffId)
		{
			OBF_21657 OBF_21657 = new OBF_21657();
			OBF_21657.buffId = buffId;
			if (!OBF_6131(caster, OBF_21657.buffId, OBF_21412.OBF_32659))
			{
				return false;
			}
			return OBF_31063(OBF_21412, caster.OBF_2308?.OBF_29351.Count(OBF_21657.OBF_17858) ?? 0) ? true : false;
		}))
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_9424 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_15180 == null)
		{
			return false;
		}
		OBF_26401 target = OBF_4227.OBF_15180.OBF_19432;
		OBF_4283? obj = OBF_4227.OBF_15180.OBF_13686;
		if (obj != null && obj.OBF_6025.OBF_6775() && target == null)
		{
			return false;
		}
		OBF_14880 caster = OBF_4227.OBF_15180.OBF_24205;
		if (caster == null)
		{
			return false;
		}
		if (!OBF_21412.OBF_3170 && OBF_13098.OBF_17789 == caster.OBF_17789)
		{
			return false;
		}
		if (OBF_13098.OBF_30294 != caster.OBF_30294)
		{
			return false;
		}
		OBF_4283? obj2 = OBF_4227.OBF_15180.OBF_13686;
		if (obj2 == null || obj2.OBF_1309 != OBF_20878.SAT_ATTACK)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, target, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_2900.HasValue && target != null && (int)(target.OBF_1455() * 10000f) > OBF_21412.OBF_2900.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_19365.HasValue && target != null && (int)(target.OBF_1455() * 10000f) < OBF_21412.OBF_19365.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_10654.Count > 0 && !OBF_21412.OBF_10654.Any((int e) => OBF_6131(target, e, OBF_21412.OBF_5153)))
		{
			return false;
		}
		if (OBF_21412.OBF_2383.Count > 0 && OBF_21412.OBF_2383.Any(delegate(int buffId)
		{
			OBF_13620 OBF_13620 = new OBF_13620();
			OBF_13620.buffId = buffId;
			return target.OBF_2308.OBF_29351.Any(OBF_13620.OBF_8706);
		}))
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && target != null && target.OBF_22162 != OBF_21412.OBF_19943)
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && target != null && target.OBF_22162 == OBF_21412.OBF_2711)
		{
			return false;
		}
		if ((OBF_21412.OBF_20415 || OBF_21412.OBF_33099) && target != null && !target.OBF_8462())
		{
			return false;
		}
		if ((OBF_21412.OBF_12267 || OBF_21412.OBF_14569) && target != null && target.OBF_8462())
		{
			return false;
		}
		if (OBF_21412.OBF_8946 && target != null && target.OBF_22121.OBF_2342() <= 0)
		{
			return false;
		}
		if (OBF_21412.OBF_5433.Count > 0 && !OBF_21412.OBF_5433.Any(delegate(int buffId)
		{
			OBF_27963 OBF_27963 = new OBF_27963();
			OBF_27963.buffId = buffId;
			if (!OBF_6131(caster, OBF_27963.buffId, OBF_21412.OBF_32659))
			{
				return false;
			}
			return OBF_31063(OBF_21412, caster.OBF_2308?.OBF_29351.Count(OBF_27963.OBF_22660) ?? 0) ? true : false;
		}))
		{
			return false;
		}
		if (OBF_21412.OBF_12819.Count > 0)
		{
			OBF_14880? obj3 = OBF_4227.OBF_15180.OBF_24205;
			if (obj3 != null && obj3.OBF_17330?.All((OBF_23711 hitResult) => !OBF_21412.OBF_12819.Contains(hitResult)) == true)
			{
				return false;
			}
		}
		if (OBF_21412.OBF_24323 != OBF_11611.OBF_6635.NUAT_INVALID && caster.OBF_22162 != OBF_21412.OBF_24323)
		{
			return false;
		}
		if (OBF_21412.OBF_19334 != OBF_11611.OBF_6635.NUAT_INVALID && caster.OBF_22162 == OBF_21412.OBF_19334)
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_12370 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_15180 == null)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_4227.OBF_15180.OBF_19432;
		OBF_4283? obj = OBF_4227.OBF_15180.OBF_13686;
		if (obj != null && obj.OBF_6025.OBF_6775() && OBF_26402 == null)
		{
			return false;
		}
		OBF_14880 caster = OBF_4227.OBF_15180.OBF_24205;
		if (caster == null)
		{
			return false;
		}
		if (OBF_13098.OBF_17789 == caster.OBF_17789)
		{
			return false;
		}
		if (OBF_13098.OBF_30294 == caster.OBF_30294)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, OBF_26402, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_15180.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_2900.HasValue && OBF_26402 != null && (int)(OBF_26402.OBF_1455() * 10000f) > OBF_21412.OBF_2900.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_19365.HasValue && OBF_26402 != null && (int)(OBF_26402.OBF_1455() * 10000f) < OBF_21412.OBF_19365.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_19943 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_26402 != null && OBF_26402.OBF_22162 != OBF_21412.OBF_19943)
		{
			return false;
		}
		if (OBF_21412.OBF_2711 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_26402 != null && OBF_26402.OBF_22162 == OBF_21412.OBF_2711)
		{
			return false;
		}
		if (OBF_21412.OBF_10737 != OBF_11611.OBF_6635.NUAT_INVALID && caster.OBF_22162 != OBF_21412.OBF_10737)
		{
			return false;
		}
		if ((OBF_21412.OBF_20415 || OBF_21412.OBF_33099) && OBF_26402 != null && !OBF_26402.OBF_8462())
		{
			return false;
		}
		if ((OBF_21412.OBF_12267 || OBF_21412.OBF_14569) && OBF_26402 != null && OBF_26402.OBF_8462())
		{
			return false;
		}
		if (OBF_21412.OBF_14230 && OBF_26402 != null && !OBF_26402.OBF_22121.OBF_31449())
		{
			return false;
		}
		if (OBF_21412.OBF_5433.Count > 0 && !OBF_21412.OBF_5433.Any(delegate(int buffId)
		{
			OBF_24986 OBF_24986 = new OBF_24986();
			OBF_24986.buffId = buffId;
			if (!OBF_6131(caster, OBF_24986.buffId, OBF_21412.OBF_32659))
			{
				return false;
			}
			return OBF_31063(OBF_21412, caster.OBF_2308?.OBF_29351.Count(OBF_24986.OBF_17858) ?? 0) ? true : false;
		}))
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_19986 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_10583 == null)
		{
			return false;
		}
		if (OBF_13098.OBF_17789 != OBF_4227.OBF_10583.OBF_17789)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, null, in OBF_4227, OBF_21412))
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_21951 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_10583 == null)
		{
			return false;
		}
		if (OBF_13098.OBF_30294 != OBF_4227.OBF_10583.OBF_30294)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, null, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (!OBF_21412.OBF_3170 && OBF_13098.OBF_17789 == OBF_4227.OBF_10583.OBF_17789)
		{
			return false;
		}
		if (OBF_21412.OBF_17059.Count > 0)
		{
			OBF_26401 turnUnit = OBF_4227.OBF_10583;
			if (!OBF_21412.OBF_17059.Any((int buffId) => OBF_6131(turnUnit, buffId, OBF_21412.OBF_7216) ? true : false))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_4664 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_4227.OBF_10583.OBF_22162 != OBF_21412.OBF_4664)
		{
			return false;
		}
		if (OBF_21412.OBF_18413 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_4227.OBF_10583.OBF_22162 == OBF_21412.OBF_18413)
		{
			return false;
		}
		if (OBF_21412.OBF_2015)
		{
			int OBF_4082 = OBF_4227.OBF_10583.OBF_2308.OBF_29351.Count((OBF_17715 x) => x.OBF_17447.OBF_27420);
			if (!OBF_31063(OBF_21412, OBF_4082))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_8228 && OBF_4227.OBF_10583.OBF_2308.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_27420))
		{
			return false;
		}
		if (OBF_21412.OBF_6532)
		{
			int OBF_4083 = OBF_4227.OBF_10583.OBF_2308.OBF_29351.Count((OBF_17715 x) => x.OBF_17447.OBF_25566);
			if (!OBF_31063(OBF_21412, OBF_4083))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_12515 && OBF_4227.OBF_10583.OBF_2308.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_25566))
		{
			return false;
		}
		if (OBF_21412.OBF_20876 && OBF_4227.OBF_10583.OBF_22121.OBF_2342() <= 0)
		{
			return false;
		}
		if (OBF_21412.OBF_32372 && OBF_4227.OBF_10583.OBF_22121.OBF_2342() > 0)
		{
			return false;
		}
		int num = (int)(OBF_4227.OBF_10583.OBF_1455() * 10000f);
		if (OBF_21412.OBF_23268.HasValue && num > OBF_21412.OBF_23268.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_31600.HasValue && num < OBF_21412.OBF_31600.Value)
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_15386 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_4227.OBF_10583 == null)
		{
			return false;
		}
		if (OBF_13098.OBF_30294 == OBF_4227.OBF_10583.OBF_30294)
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, null, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_17059.Count > 0)
		{
			OBF_26401 turnUnit = OBF_4227.OBF_10583;
			if (!OBF_21412.OBF_17059.Any((int buffId) => OBF_6131(turnUnit, buffId, OBF_21412.OBF_7216) ? true : false))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_4664 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_4227.OBF_10583.OBF_22162 != OBF_21412.OBF_4664)
		{
			return false;
		}
		if (OBF_21412.OBF_18413 != OBF_11611.OBF_6635.NUAT_INVALID && OBF_4227.OBF_10583.OBF_22162 == OBF_21412.OBF_18413)
		{
			return false;
		}
		if (OBF_21412.OBF_2015)
		{
			int OBF_4082 = OBF_4227.OBF_10583.OBF_2308.OBF_29351.Count((OBF_17715 x) => x.OBF_17447.OBF_27420);
			if (!OBF_31063(OBF_21412, OBF_4082))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_8228 && OBF_4227.OBF_10583.OBF_2308.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_27420))
		{
			return false;
		}
		if (OBF_21412.OBF_6532)
		{
			int OBF_4083 = OBF_4227.OBF_10583.OBF_2308.OBF_29351.Count((OBF_17715 x) => x.OBF_17447.OBF_25566);
			if (!OBF_31063(OBF_21412, OBF_4083))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_12515 && OBF_4227.OBF_10583.OBF_2308.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_25566))
		{
			return false;
		}
		if (OBF_21412.OBF_20876 && OBF_4227.OBF_10583.OBF_22121.OBF_2342() <= 0)
		{
			return false;
		}
		if (OBF_21412.OBF_32372 && OBF_4227.OBF_10583.OBF_22121.OBF_2342() > 0)
		{
			return false;
		}
		int num = (int)(OBF_4227.OBF_10583.OBF_1455() * 10000f);
		if (OBF_21412.OBF_23268.HasValue && num > OBF_21412.OBF_23268.Value)
		{
			return false;
		}
		if (OBF_21412.OBF_31600.HasValue && num < OBF_21412.OBF_31600.Value)
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_1152 OBF_21412)
	{
		if (OBF_4227.OBF_15180.OBF_2310 != OBF_11611.OBF_12314.DIE)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_4227.OBF_15180.OBF_19432;
		if (OBF_26402 == null)
		{
			return false;
		}
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_13098.OBF_17789 != OBF_26402.OBF_17789)
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_24556 OBF_21412)
	{
		if (OBF_4227.OBF_15180.OBF_2310 != OBF_11611.OBF_12314.DIE)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_4227.OBF_15180.OBF_19432;
		if (OBF_26402 == null)
		{
			return false;
		}
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (!OBF_21412.OBF_3170 && OBF_13098.OBF_17789 == OBF_26402.OBF_17789)
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_4121 OBF_21412)
	{
		if (OBF_4227.OBF_15180.OBF_2310 != OBF_11611.OBF_12314.DIE)
		{
			return false;
		}
		OBF_26401 OBF_26402 = OBF_4227.OBF_15180.OBF_19432;
		if (OBF_26402 == null)
		{
			return false;
		}
		if (!(OBF_13098 is OBF_26401))
		{
			return false;
		}
		if (OBF_13098.OBF_30294 == OBF_26402.OBF_30294)
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_26627 OBF_21412)
	{
		if (OBF_21412.OBF_12819.Count <= 0)
		{
			return true;
		}
		if (OBF_4227.OBF_17603 == null || OBF_4227.OBF_17603.OBF_13686 == null)
		{
			return false;
		}
		if (OBF_13098.OBF_17789 != OBF_4227.OBF_17603.OBF_24205.OBF_17789)
		{
			return false;
		}
		if (OBF_21412.OBF_12819.Count > 0)
		{
			OBF_14880 obj = OBF_4227.OBF_17603.OBF_24205;
			if (obj != null && obj.OBF_17330?.All((OBF_23711 hitResult) => !OBF_21412.OBF_12819.Contains(hitResult)) == true)
			{
				return false;
			}
		}
		if (OBF_4227.OBF_17603.OBF_13686.OBF_1309 != OBF_20878.SAT_ATTACK)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_21412.OBF_26301 != OBF_4227.OBF_17603.OBF_26301)
		{
			return false;
		}
		return true;
	}

	private bool OBF_16729(OBF_14880 OBF_13098, in OBF_30869 OBF_4227, OBF_31026 OBF_21412)
	{
		if (!(OBF_13098 is OBF_26401 OBF_26402))
		{
			return false;
		}
		if (OBF_4227.OBF_17603 == null || OBF_4227.OBF_17603.OBF_13686 == null)
		{
			return false;
		}
		OBF_26401 OBF_26403 = OBF_4227.OBF_17603.OBF_19432;
		if (OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_6775() && OBF_26403 == null)
		{
			return false;
		}
		if (OBF_26403 == null && OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_0907())
		{
			OBF_26403 = OBF_26402;
		}
		OBF_14880 caster = OBF_4227.OBF_17603.OBF_24205;
		if (caster == null)
		{
			return false;
		}
		if (OBF_13098.OBF_17789 == caster.OBF_17789)
		{
			return false;
		}
		if (OBF_4227.OBF_17603.OBF_13686.OBF_1309 != OBF_20878.SAT_ATTACK)
		{
			return false;
		}
		if (OBF_21412.OBF_25810 != OBF_11611.OBF_12139.NSTT_INVALID && OBF_21412.OBF_25810 != OBF_4227.OBF_17603.OBF_13686.OBF_6025)
		{
			return false;
		}
		if (OBF_21412.OBF_8036 && !OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_30606())
		{
			return false;
		}
		if (OBF_21412.OBF_2171 && !OBF_4227.OBF_17603.OBF_13686.OBF_6025.OBF_5423())
		{
			return false;
		}
		if (!OBF_0459(OBF_13098, OBF_26403, in OBF_4227, OBF_21412))
		{
			return false;
		}
		if (OBF_21412.OBF_5433.Count > 0 && !OBF_21412.OBF_5433.Any(delegate(int buffId)
		{
			OBF_16937 OBF_16937 = new OBF_16937();
			OBF_16937.buffId = buffId;
			if (!OBF_6131(caster, OBF_16937.buffId, OBF_21412.OBF_32659))
			{
				return false;
			}
			return OBF_31063(OBF_21412, caster.OBF_2308?.OBF_29351.Count(OBF_16937.OBF_9701) ?? 0) ? true : false;
		}))
		{
			return false;
		}
		if (OBF_21412.OBF_14230 && OBF_26403 != null && !OBF_26403.OBF_22121.OBF_31449())
		{
			return false;
		}
		if (OBF_21412.OBF_10737 != OBF_11611.OBF_6635.NUAT_INVALID && caster.OBF_22162 != OBF_21412.OBF_10737)
		{
			return false;
		}
		if (OBF_21412.OBF_21534 != OBF_11611.OBF_6635.NUAT_INVALID)
		{
			if (!(caster is OBF_26401 OBF_26404))
			{
				return false;
			}
			if (OBF_26404.OBF_22162 == OBF_21412.OBF_21534)
			{
				return false;
			}
		}
		if (OBF_21412.OBF_31629)
		{
			if (!(caster is OBF_26401 OBF_26405))
			{
				return false;
			}
			int OBF_4082 = OBF_26405.OBF_2308.OBF_29351.Count((OBF_17715 x) => x.OBF_17447.OBF_27420);
			if (!OBF_31063(OBF_21412, OBF_4082))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_25479)
		{
			OBF_23332? obj = caster.OBF_2308;
			if (obj != null && obj.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_27420))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_20020)
		{
			int OBF_4083 = caster.OBF_2308?.OBF_29351.Count((OBF_17715 x) => x.OBF_17447.OBF_25566) ?? 0;
			if (!OBF_31063(OBF_21412, OBF_4083))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_7691)
		{
			OBF_23332? obj2 = caster.OBF_2308;
			if (obj2 != null && obj2.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_25566))
			{
				return false;
			}
		}
		if (OBF_21412.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_26301 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			return false;
		}
		if (OBF_21412.OBF_26301 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4227.OBF_17603.OBF_26301 != OBF_21412.OBF_26301)
		{
			return false;
		}
		if (OBF_21412.OBF_12819.Count > 0 && !OBF_21412.OBF_12819.Contains(OBF_26403.OBF_28743))
		{
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	internal static bool OBF_18885(int OBF_18840, int OBF_32521)
	{
		return OBF_18840 <= OBF_32521;
	}

	[CompilerGenerated]
	internal static bool OBF_20377(int OBF_15640, int OBF_32521)
	{
		return OBF_15640 >= OBF_32521;
	}
}
public sealed class OBF_1968 : OBF_13450
{
	public OBF_11611.OBF_12314 OBF_2310 => OBF_11611.OBF_12314.ADD_DAMAGE;

	public OBF_16965 OBF_22641 => OBF_16965.NormalAttack;

	public int OBF_0169 { get; set; }

	private OBF_4283? OBF_30966 => null;

	private OBF_11611.OBF_20984 OBF_6309 => OBF_11611.OBF_20984.NSI_INVALID;

	public int OBF_20716 { get; set; }

	private OBF_14880? OBF_22747 => null;

	public OBF_26401 OBF_19432 { get; set; }

	public override string ToString()
	{
		return $"[{അഅഇഈആഉഈഉഈഋഌഉഊഇഌ}/{അഉആഌഇഊഇഇഅഈഌഉഈഌഊ}/[]/[]/[]/{null}->{ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ?.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]";
	}
}
public sealed class OBF_8500 : OBF_13450
{
	public OBF_11611.OBF_12314 OBF_2310 => OBF_11611.OBF_12314.DIE;

	public OBF_16965 OBF_22641 => OBF_16965.NormalAttack;

	private OBF_4283? OBF_30966 => null;

	private OBF_11611.OBF_20984 OBF_6309 => OBF_11611.OBF_20984.NSI_INVALID;

	public int OBF_20716 { get; set; }

	public OBF_14880? OBF_24205 { get; set; }

	public OBF_26401 OBF_19432 { get; set; }

	public override string ToString()
	{
		return $"[[]/{അഉആഌഇഊഇഇഅഈഌഉഈഌഊ}/[]/[]/[]/{ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ?.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}->{ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ?.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]";
	}
}
public sealed class OBF_12256 : OBF_13450
{
	[CompilerGenerated]
	private int <OBF_4139>k__BackingField;

	public OBF_11611.OBF_12314 OBF_2310 => OBF_11611.OBF_12314.DOT_DAMAGE;

	public OBF_16965 OBF_22641 => OBF_16965.NormalAttack;

	public int OBF_0169 { get; set; }

	private OBF_4283? OBF_30966 => null;

	private OBF_11611.OBF_20984 OBF_6309 => OBF_11611.OBF_20984.NSI_INVALID;

	public int OBF_20047
	{
		[CompilerGenerated]
		set
		{
			<OBF_4139>k__BackingField = value;
		}
	}

	public OBF_14880? OBF_24205 { get; set; }

	public OBF_26401 OBF_19432 { get; set; }

	public int OBF_20716 { get; set; }

	public override string ToString()
	{
		return $"[{അഅഇഈആഉഈഉഈഋഌഉഊഇഌ}/{അഉആഌഇഊഇഇഅഈഌഉഈഌഊ}/[]/[]/[]/{ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ?.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}->{ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ?.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]";
	}
}
public sealed class OBF_3593 : OBF_13450
{
	public OBF_11611.OBF_12314 OBF_2310 => OBF_11611.OBF_12314.HEAL;

	public int OBF_0169 { get; set; }

	public OBF_16965 OBF_22641 { get; set; }

	public OBF_4283? OBF_13686 { get; set; }

	public OBF_11611.OBF_20984 OBF_26301 { get; set; }

	public OBF_14880? OBF_24205 { get; set; }

	public OBF_26401 OBF_19432 { get; set; }

	public int OBF_20716 { get; set; }

	public override string ToString()
	{
		return $"[{അഅഇഈആഉഈഉഈഋഌഉഊഇഌ}/{അഉആഌഇഊഇഇഅഈഌഉഈഌഊ}/{ഊആഋഋഌആഅഉഅആഌഉഈഌഅ}/{ഋഅഊഌഋആഉഉഊഇഈഌആഈഈ}/{ഈആഇഋഅഇഅഌഇഅആഉഌഅഊ?.അഇഊഇഅഈആഌഋഅഈആആഋഊ}/{ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ?.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}->{ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ?.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]";
	}
}
public sealed class OBF_11875 : OBF_13450
{
	public OBF_11611.OBF_12314 OBF_2310 => OBF_11611.OBF_12314.RESURRECTION;

	public OBF_16965 OBF_22641 => OBF_16965.NormalAttack;

	private OBF_4283? OBF_30966 => null;

	private OBF_11611.OBF_20984 OBF_6309 => OBF_11611.OBF_20984.NSI_INVALID;

	public int OBF_20716 { get; set; }

	public OBF_14880? OBF_24205 { get; set; }

	public OBF_26401 OBF_19432 { get; set; }

	public override string ToString()
	{
		return $"[[]/{അഉആഌഇഊഇഇഅഈഌഉഈഌഊ}/[]/[]/[]/{ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ?.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}->{ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ?.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]";
	}
}
public sealed class OBF_5880 : OBF_13450
{
	public OBF_11611.OBF_12314 OBF_2310 => OBF_11611.OBF_12314.HIT;

	public int OBF_0169 { get; set; }

	public OBF_16965 OBF_22641 { get; set; }

	public OBF_4283? OBF_13686 { get; set; }

	public OBF_11611.OBF_20984 OBF_26301 { get; set; }

	public OBF_14880? OBF_24205 { get; set; }

	public OBF_26401 OBF_19432 { get; set; }

	public int OBF_20716 { get; set; }

	public List<OBF_3547> OBF_20288 { get; set; }

	internal string OBF_6032 => $"[{അഅഇഈആഉഈഉഈഋഌഉഊഇഌ}. {ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ?.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ} -> {ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ}]";

	public bool OBF_19449(IDesignLogger OBF_24864)
	{
		if (OBF_13686 == null)
		{
			OBF_24864.WriteLine(OBF_6032 + " [반격 불발] SkillTemplet이 없습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\SkillHitHistory\\SkillHitHistory.cs", 29);
			return false;
		}
		if (OBF_13686.OBF_1309 != OBF_20878.SAT_ATTACK)
		{
			return false;
		}
		if (OBF_19432.OBF_8462())
		{
			OBF_24864.WriteLine($"{ആഈആഈഋഉഇആഈആഋആഈഋഅ} [반격 불발] 피격자는 이미 사망했습니다. 피격자:{ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\SkillHitHistory\\SkillHitHistory.cs", 41);
			return false;
		}
		if (OBF_19432.OBF_22121.OBF_21481())
		{
			OBF_24864.WriteLine($"{ആഈആഈഋഉഇആഈആഋആഈഋഅ} [반격 불발] 피격자는 아머브레이크 상태입니다. 피격자:{ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\SkillHitHistory\\SkillHitHistory.cs", 47);
			return false;
		}
		OBF_14880? obj = OBF_24205;
		if (obj != null && obj.OBF_8462())
		{
			OBF_24864.WriteLine($"{ആഈആഈഋഉഇആഈആഋആഈഋഅ} [반격 불발] 공격자가 이미 사망했습니다. 공격자:{ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\SkillHitHistory\\SkillHitHistory.cs", 53);
			return false;
		}
		OBF_14880? obj2 = OBF_24205;
		if (obj2 != null && !obj2.OBF_28122(OBF_19432))
		{
			OBF_24864.WriteLine($"{ആഈആഈഋഉഇആഈആഋആഈഋഅ} [반격 불발] 공격자가 같은 편입니다. 공격자:{ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\SkillHitHistory\\SkillHitHistory.cs", 59);
			return false;
		}
		OBF_30145 OBF_30146 = OBF_19432.OBF_10902(OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK);
		if (OBF_30146.OBF_6806())
		{
			OBF_24864.WriteLine($"{ആഈആഈഋഉഇആഈആഋആഈഋഅ} [반격 불발] 스킬사용 불가상태:{ഋഌഌഅഊഈഋഌഇഌഌഋഇഈഋ2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\SkillHitHistory\\SkillHitHistory.cs", 66);
			return false;
		}
		BasisPointOld basisPointOld = new BasisPointOld(OBF_19432.OBF_14897(OBF_11611.OBF_27739.NST_RATE_REVENGE_ATTACK));
		if (OBF_19432.OBF_1956.OBF_33547)
		{
			basisPointOld = new BasisPointOld(10000);
			OBF_24864.WriteLine($"{ആഈആഈഋഉഇആഈആഋആഈഋഅ} [반격 이벤트] [치트] 에 의해 확률:{basisPointOld} 처리.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\SkillHitHistory\\SkillHitHistory.cs", 76);
		}
		if (basisPointOld == BasisPointOld.Zero)
		{
			OBF_24864.WriteLine(OBF_6032 + " [반격 불발] 반격 확률 0%", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\SkillHitHistory\\SkillHitHistory.cs", 81);
			return false;
		}
		if (!RandomGenerator.RollDice(basisPointOld.Value, 10000))
		{
			OBF_24864.WriteLine($"{ആഈആഈഋഉഇആഈആഋആഈഋഅ} [반격 불발] 확률:{basisPointOld}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\SkillHitHistory\\SkillHitHistory.cs", 87);
			return false;
		}
		OBF_24864.WriteLine($"{ആഈആഈഋഉഇആഈആഋആഈഋഅ} [반격 이벤트] 발생. 확률:{basisPointOld}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\SkillHitHistory\\SkillHitHistory.cs", 91);
		return true;
	}

	public override string ToString()
	{
		return $"[{അഅഇഈആഉഈഉഈഋഌഉഊഇഌ}/{അഉആഌഇഊഇഇഅഈഌഉഈഌഊ}/{ഊആഋഋഌആഅഉഅആഌഉഈഌഅ}/{ഋഅഊഌഋആഉഉഊഇഈഌആഈഈ}/{ഈആഇഋഅഇഅഌഇഅആഉഌഅഊ?.അഇഊഇഅഈആഌഋഅഈആആഋഊ}/{ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ?.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}->{ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ?.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]";
	}
}
public sealed class OBF_0649 : OBF_13450
{
	public OBF_11611.OBF_12314 OBF_2310 => OBF_11611.OBF_12314.SUMMON;

	public OBF_16965 OBF_22641 => OBF_16965.NormalAttack;

	private OBF_4283? OBF_30966 => null;

	private OBF_11611.OBF_20984 OBF_6309 => OBF_11611.OBF_20984.NSI_INVALID;

	public int OBF_20716 { get; set; }

	public OBF_14880? OBF_24205 { get; set; }

	public OBF_26401 OBF_19432 { get; set; }

	public override string ToString()
	{
		return $"[[]/{അഉആഌഇഊഇഇഅഈഌഉഈഌഊ}/[]/[]/[]/{ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ?.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}->{ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ?.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]";
	}
}
public sealed class OBF_0985
{
	private readonly List<OBF_16727> OBF_14580 = new List<OBF_16727>();

	private OBF_16727 OBF_20696;

	public IReadOnlyList<OBF_16727> OBF_18029 => OBF_14580;

	public bool OBF_20357 { get; set; }

	private OBF_16727 OBF_5266 => OBF_20696;

	private OBF_20470 OBF_9885
	{
		get
		{
			List<OBF_20470> OBF_14931 = OBF_20696.OBF_14931;
			return OBF_14931[OBF_14931.Count - 1];
		}
	}

	public void OBF_3335(OBF_15856 OBF_4183)
	{
		if (OBF_20696 != null)
		{
			OBF_20696.OBF_18312 = (from e in OBF_4183.OBF_29260()
				select e.OBF_16484()).ToList();
		}
	}

	public void OBF_1599(OBF_15856 OBF_4183)
	{
		short OBF_24527 = OBF_4183.OBF_31536;
		if (OBF_20696 != null)
		{
			OBF_14580.Add(OBF_20696);
			if (OBF_20357)
			{
				OBF_4183.OBF_24456(new OBF_32875
				{
					OBF_2322 = OBF_20696
				});
			}
		}
		OBF_20696 = new OBF_16727
		{
			OBF_3082 = OBF_14580.Count,
			OBF_24527 = OBF_24527,
			OBF_18312 = (from e in OBF_4183.OBF_29260()
				select e.OBF_16484()).ToList()
		};
	}

	public void OBF_23061(OBF_14880 OBF_12695, OBF_16965 OBF_28301)
	{
		List<int> OBF_27800 = new List<int>();
		string OBF_25918 = OBF_12695.OBF_30945?.OBF_23789?.OBF_8402 ?? string.Empty;
		OBF_20470 item = new OBF_20470
		{
			OBF_15607 = OBF_12695.OBF_17789,
			OBF_28301 = OBF_28301,
			OBF_18013 = OBF_12695.OBF_29888,
			OBF_5708 = OBF_12695.OBF_14485(),
			OBF_4740 = OBF_12695.OBF_14215(),
			OBF_24414 = OBF_12695.OBF_26344.ToList(),
			OBF_27800 = OBF_27800,
			OBF_25918 = OBF_25918,
			OBF_3401 = OBF_12695.OBF_2308?.OBF_29351.Select((OBF_17715 e) => e.OBF_23089()).ToList()
		};
		OBF_5266.OBF_14931.Add(item);
	}

	public void OBF_32537(int OBF_12912, OBF_14880 OBF_4462)
	{
		OBF_9885.OBF_12912 = OBF_12912;
		OBF_9885.OBF_3672 = OBF_4462.OBF_14215();
		OBF_9885.OBF_4461 = OBF_4462.OBF_26344.ToList();
		OBF_9885.OBF_1795 = OBF_4462.OBF_2308?.OBF_29351.Select((OBF_17715 e) => e.OBF_23089()).ToList();
	}

	public void OBF_25471(OBF_26401 OBF_7058, OBF_27980 OBF_24681)
	{
		OBF_9290 item = new OBF_9290
		{
			OBF_28924 = OBF_24681.OBF_26218.OBF_11841,
			OBF_19110 = OBF_7058.OBF_14215(),
			OBF_5717 = OBF_7058.OBF_26344.ToList(),
			OBF_18517 = OBF_7058.OBF_2758(),
			OBF_24681 = OBF_24681.DeepCopy(),
			OBF_12443 = OBF_7058.OBF_2308.OBF_29351.Select((OBF_17715 e) => e.OBF_23089()).ToList()
		};
		OBF_9885.OBF_27484.Add(item);
	}

	public void OBF_15668(OBF_14300 OBF_16744)
	{
		OBF_9885.OBF_34482.Add(OBF_16744.DeepCopy());
	}

	public void OBF_13372(OBF_14880 OBF_12695)
	{
		OBF_9885.OBF_26779 = OBF_12695.OBF_14215();
		OBF_9885.OBF_9588 = OBF_12695.OBF_26344.ToList();
		OBF_9885.OBF_26408 = OBF_12695.OBF_2308?.OBF_29351.Select((OBF_17715 e) => e.OBF_23089()).ToList();
	}
}
public sealed class OBF_10140 : IDisposable
{
	private sealed class OBF_20616 : IComparer<OBF_21085>
	{
		private readonly short OBF_30080;

		public OBF_20616(short OBF_11841)
		{
			OBF_30080 = OBF_11841;
		}

		public int Compare(OBF_21085? OBF_24825, OBF_21085? OBF_9262)
		{
			if (OBF_24825 == null)
			{
				if (OBF_9262 != null)
				{
					return 1;
				}
				return 0;
			}
			if (OBF_9262 == null)
			{
				return -1;
			}
			if (OBF_30080 == OBF_24825.OBF_17789)
			{
				return -1;
			}
			if (OBF_30080 == OBF_9262.OBF_17789)
			{
				return 1;
			}
			return OBF_24825.CompareTo(OBF_9262);
		}
	}

	private sealed class OBF_21085 : IComparable<OBF_21085>
	{
		public int OBF_20046 { get; private set; }

		public double OBF_25254 { get; }

		public double OBF_2976 { get; }

		public OBF_26401 OBF_6232 { get; }

		public bool OBF_18979 { get; }

		public int OBF_15669 { get; }

		public short OBF_17789 => OBF_6232.OBF_17789;

		public OBF_21085(OBF_26401 OBF_11162, bool OBF_13576, bool OBF_6331, bool OBF_1196)
		{
			<OBF_3791>k__BackingField = OBF_11162;
			<OBF_30176>k__BackingField = OBF_11162.OBF_2308.OBF_20695.OBF_33868();
			double num = OBF_11162.OBF_14897(OBF_11611.OBF_27739.NST_TURN_SPEED);
			if (OBF_13576)
			{
				double num2 = RandomGenerator.Range(9500, 10500).OBF_28933();
				num *= num2;
			}
			if (OBF_6331)
			{
				num *= 0.30000001192092896;
			}
			<OBF_28617>k__BackingField = num;
			if (OBF_1196 && OBF_18979)
			{
				OBF_6232.OBF_29795.OBF_28002(10000);
			}
			<OBF_33370>k__BackingField = (double)(10000 - (OBF_20046 = OBF_11162.OBF_29795.OBF_15541)) / num;
			if (OBF_2976 < 0.0)
			{
				<OBF_33370>k__BackingField = 0.0;
			}
			<OBF_19884>k__BackingField = OBF_11162.OBF_26100;
		}

		public void OBF_21286(double OBF_18807)
		{
			if (!(OBF_18807 <= 0.0))
			{
				OBF_20046 += (int)(OBF_25254 * OBF_18807);
			}
		}

		public int CompareTo(OBF_21085? OBF_20822)
		{
			if (OBF_20822 == null)
			{
				return 1;
			}
			int num = OBF_20822.OBF_18979.CompareTo(OBF_18979);
			if (num != 0)
			{
				return num;
			}
			num = OBF_20822.OBF_20046.CompareTo(OBF_20046);
			if (num != 0)
			{
				return num;
			}
			num = OBF_20822.OBF_25254.CompareTo(OBF_20822.OBF_25254);
			if (num != 0)
			{
				return num;
			}
			return OBF_20822.OBF_15669.CompareTo(OBF_15669);
		}
	}

	private readonly OBF_15856 OBF_4183;

	private readonly List<OBF_21085> OBF_11722 = new List<OBF_21085>();

	private readonly bool OBF_1196;

	public OBF_10140(OBF_15856 OBF_4183, bool OBF_1196)
	{
		this.OBF_4183 = OBF_4183;
		this.OBF_1196 = OBF_1196;
		bool flag = OBF_4183.OBF_0173 == 1 && OBF_1196;
		bool flag2 = flag && OBF_4183.OBF_15928();
		OBF_4183.OBF_28167.WriteHead($"행동 게이지 계산 TurnSpeedApplyRandom:{flag2} isChangeTurn:{this.അഇആഇആഌഊഅആഅഅഅഅഇഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\TurnSpeedCalculator.cs", 25);
		foreach (OBF_26401 item in OBF_4183.OBF_19136())
		{
			bool OBF_6331 = OBF_4183.OBF_17525 && flag && item.OBF_14659();
			OBF_21085 OBF_21085 = new OBF_21085(item, flag2, OBF_6331, OBF_1196);
			OBF_4183.OBF_28167.WriteLine($"objId:{item.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ} [{item.അഊഇഉഋആആഇഊഈഅഊഈഇഇ}] 행동 게이지:{ഉഋഌഋഇഉഅഋഌഌഋഊഇഌഋ.ഉഊഅഋഉആഊഈഅഊഊഈഋഌഊ} 추가턴:{ഉഋഌഋഇഉഅഋഌഌഋഊഇഌഋ.ഉഈഅഉഈആഇഉഈഌആആഌഊഌ} 속도:{ഉഋഌഋഇഉഅഋഌഌഋഊഇഌഋ.ഊഋഊഌഊഋഊഇഊആഋഅഉഉഅ} 남은 틱:{ഉഋഌഋഇഉഅഋഌഌഋഊഇഌഋ.അഊഉഉആഉഌഅഅഈഅഈഇഌഌ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\TurnSpeedCalculator.cs", 30);
			OBF_11722.Add(OBF_21085);
		}
	}

	public short OBF_9980()
	{
		if (OBF_11722.Count <= 0)
		{
			return 0;
		}
		if (OBF_1196)
		{
			OBF_21286();
		}
		OBF_5002();
		return OBF_11722[0].OBF_17789;
	}

	public void Dispose()
	{
		if (!OBF_1196)
		{
			return;
		}
		foreach (OBF_21085 item in OBF_11722)
		{
			item.OBF_6232.OBF_29795.OBF_28002(item.OBF_20046);
		}
	}

	private void OBF_21286()
	{
		using (new IDesignLogger.Indentation(OBF_4183.OBF_28167))
		{
			if (OBF_11722.Any((OBF_21085 e) => e.OBF_20046 >= 10000))
			{
				OBF_4183.OBF_28167.WriteLine("MaxTurnSpeed보다 큰값을 가진 유닛이 있어서 행동 게이지가 증가하지 않습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\TurnSpeedCalculator.cs", 76);
				return;
			}
			double num = OBF_11722.Min((OBF_21085 e) => e.OBF_2976);
			OBF_4183.OBF_28167.WriteLine($"행동 게이지 증가. 최소 틱:{num}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\TurnSpeedCalculator.cs", 81);
			foreach (OBF_21085 item in OBF_11722)
			{
				item.OBF_21286(num);
			}
		}
	}

	private void OBF_5002()
	{
		using (new IDesignLogger.Indentation(OBF_4183.OBF_28167))
		{
			if (OBF_1196)
			{
				OBF_11722.Sort();
			}
			else
			{
				short OBF_11841 = OBF_4183.OBF_31536;
				OBF_11722.Sort(new OBF_20616(OBF_11841));
			}
			for (int i = 0; i < OBF_11722.Count; i++)
			{
				OBF_21085 OBF_21085 = OBF_11722[i];
				OBF_21085.OBF_6232.OBF_29795.OBF_4067(i);
				OBF_4183.OBF_28167.WriteLine($"objId:{ഉഋഌഋഇഉഅഋഌഌഋഊഇഌഋ.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ} [{ഉഋഌഋഇഉഅഋഌഌഋഊഇഌഋ.ആഈഉഉഋആആഇഈഇഌഉആഊഊ.അഊഇഉഋആആഇഊഈഅഊഈഇഇ}] 행동 순서:{i} 행동 게이지:{ഉഋഌഋഇഉഅഋഌഌഋഊഇഌഋ.ഉഊഅഋഉആഊഈഅഊഊഈഋഌഊ} 속도:{ഉഋഌഋഇഉഅഋഌഌഋഊഇഌഋ.ഊഋഊഌഊഋഊഇഊആഋഅഉഉഅ}  우선순위:{ഉഋഌഋഇഉഅഋഌഌഋഊഇഌഋ.ഈഊഅഅആആഋഈഅഊആഋഉഇഊ:00000}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Detail\\TurnSpeedCalculator.cs", 107);
			}
		}
	}
}
public readonly ref struct OBF_26067
{
	public string OBF_14986 { get; }

	public OBF_4416 OBF_24929 { get; }

	public OBF_14243? OBF_4149 { get; }

	public IEnumerable<OBF_26126> OBF_21605 { get; }

	public bool OBF_9149 { get; }

	public OBF_30634 OBF_11211 { get; }

	public OBF_14376 OBF_16270 { get; }

	public bool OBF_18717 { get; }

	public bool OBF_8381 { get; }

	public OBF_26067(string OBF_27563, OBF_4416 OBF_16916, IEnumerable<OBF_26126> OBF_9077, bool OBF_25689, OBF_30634 OBF_10871, OBF_14376 OBF_16255)
		: this(OBF_27563, OBF_16916, OBF_9077, OBF_25689, OBF_10871, OBF_16255, OBF_1005: false, OBF_8371: true)
	{
	}

	public OBF_26067(string OBF_27563, OBF_4416 OBF_16916, IEnumerable<OBF_26126> OBF_9077, bool OBF_25689, OBF_30634 OBF_10871, OBF_14376 OBF_16255, bool OBF_1005, bool OBF_8371)
	{
		<OBF_23258>k__BackingField = OBF_27563;
		<OBF_24115>k__BackingField = OBF_16916;
		<OBF_8109>k__BackingField = null;
		<OBF_11385>k__BackingField = OBF_9077;
		<OBF_22594>k__BackingField = OBF_25689;
		<OBF_14963>k__BackingField = OBF_10871;
		<OBF_9800>k__BackingField = OBF_16255;
		<OBF_27870>k__BackingField = OBF_1005;
		<OBF_7217>k__BackingField = OBF_8371;
	}
}
public readonly ref struct OBF_29664
{
	[CompilerGenerated]
	private readonly int <OBF_6348>k__BackingField;

	public OBF_26067 OBF_23695 { get; }

	public OBF_33297? OBF_17447 { get; }

	public OBF_11801 OBF_20791 { get; }

	public OBF_11801? OBF_22719 { get; }

	public int OBF_10764 { get; }

	public int OBF_17618 { get; }

	public OBF_29664(OBF_33297? OBF_12034, OBF_11801 OBF_5254, OBF_11801? OBF_14062, OBF_26067 OBF_27402, int OBF_3389, int OBF_11010, int OBF_30736)
	{
		<OBF_29357>k__BackingField = OBF_12034;
		<OBF_6515>k__BackingField = OBF_27402;
		<OBF_32803>k__BackingField = OBF_5254;
		<OBF_10241>k__BackingField = OBF_14062;
		<OBF_6348>k__BackingField = ((OBF_3389 <= 1) ? 1 : OBF_3389);
		<OBF_10078>k__BackingField = ((OBF_11010 > 0) ? OBF_11010 : 10000);
		<OBF_9861>k__BackingField = ((OBF_30736 > 0) ? OBF_30736 : 10000);
	}

	public static OBF_29664 OBF_33596(OBF_33297 OBF_13048, OBF_4416 OBF_16916, IEnumerable<OBF_26126> OBF_9077, bool OBF_25689, OBF_11801 OBF_5254, OBF_14376 OBF_16255, int OBF_3389, int OBF_11010, int OBF_30736)
	{
		OBF_26067 OBF_27402 = new OBF_26067(OBF_13048.OBF_14986, OBF_16916, OBF_9077, OBF_25689, OBF_30634.OBF_13537, OBF_16255);
		return new OBF_29664(OBF_13048, OBF_5254, null, OBF_27402, OBF_3389, OBF_11010, OBF_30736);
	}
}
public readonly struct OBF_14376
{
	public bool OBF_29418 { get; }

	public bool OBF_19669 { get; }

	public bool OBF_16779 { get; }

	public bool OBF_32529 { get; }

	public OBF_14376(bool OBF_31343, bool OBF_9795, bool OBF_6578, bool OBF_23584)
	{
		<OBF_4492>k__BackingField = OBF_31343;
		<OBF_34276>k__BackingField = OBF_9795;
		<OBF_2953>k__BackingField = OBF_6578;
		<OBF_19717>k__BackingField = OBF_23584;
	}

	public static OBF_14376 OBF_21731()
	{
		return new OBF_14376(OBF_31343: true, OBF_9795: true, OBF_6578: true, OBF_23584: true);
	}

	public OBF_18928 OBF_23089()
	{
		return new OBF_18928
		{
			OBF_31343 = OBF_29418,
			OBF_9795 = OBF_19669,
			OBF_6578 = OBF_16779,
			OBF_23584 = OBF_32529
		};
	}
}
[GenPacketHandler("self", null, "IBattlePacketContext")]
public abstract class OBF_15856 : ScopedActorBase<OBF_15856>, OBF_33503
{
	public sealed class OBF_3365 : IPacketHandler
	{
		public ushort OBF_24348 { get; }

		public OBF_15856 OBF_34015 { get; }

		public Action<OBF_15856, ISerializable, OBF_23416> OBF_23209 { get; }

		public Action<OBF_3365, ISerializable, ConnectionBase> OBF_20339 { get; set; }

		public OBF_3365(ushort OBF_33884, OBF_15856 OBF_6191, Action<OBF_15856, ISerializable, OBF_23416> OBF_7080)
		{
			<OBF_7933>k__BackingField = OBF_33884;
			<OBF_10487>k__BackingField = OBF_6191;
			<OBF_1693>k__BackingField = OBF_7080;
		}

		public void Execute(ISerializable OBF_26566, ConnectionBase OBF_26011)
		{
			if (OBF_20339 != null)
			{
				OBF_20339(this, OBF_26566, OBF_26011);
			}
			else
			{
				OBF_23209(OBF_34015, OBF_26566, null);
			}
		}
	}

	[CompilerGenerated]
	private sealed class OBF_29598
	{
		public OBF_14880 attacker;

		internal bool OBF_28708(OBF_18125 x)
		{
			if (x.OBF_14338 == OBF_27413.DoSkill)
			{
				return x.OBF_21624.OBF_18013 == attacker.OBF_29888;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_10628
	{
		public Type injectorType;

		internal bool OBF_24895(OBF_26126 e)
		{
			return e.GetType() == injectorType;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_3189
	{
		public OBF_15856 <>4__this;

		public short turnObjectId;

		internal string OBF_24458(OBF_26401 unit)
		{
			if (unit == null)
			{
				return ": X";
			}
			string text = ((unit.OBF_17789 == turnObjectId) ? "+" : ":");
			return $"{text} objId:{unit.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ} {unit.ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ,-25} {unit.ഇഇഊഋഊഅഊഊഈആഉഊഈഅഋ(),4}/{unit.അഊഅഌഈഈഅഌഋഉഈഌഉഅഊ(),4}({unit.ഋഌഇഅഅഊഌഌആഇഇഈഊഌആ.ഊആഇഌഌഉഌഋഋഌഅഋഈഌആ,4}) {unit.അഇഊഈആഌഇഌഋഇഈഌആഊഌ() * 100f,-5:0.##}%  turnSpeed:{unit.ഋഌഇഅഅഊഌഌആഇഇഈഊഌആ.ഈഉഋഅഌഈഈഋഊഇഅഊആആഊ,5} extraTurn:[obj:{unit.അഉആഌഇആഌഋഉഇഋഋആഇഅ.ഉഋഇഉഌഉഌഈഊഊഉഅഉഇഈ.അഊഅഊഉഋഋഈഅഇഇആഉഈഈ,-2}/extraTurn:{unit.അഉആഌഇആഌഋഉഇഋഋആഇഅ.ഉഋഇഉഌഉഌഈഊഊഉഅഉഇഈ.ഌഊഋഉഌഈഋആആഈആഈഋആഊ,-2}] armor:{unit.ഊഅഌഋഌഅഇആഊഌഋഌഅഌഇ.അഉഇഈഇആഅഋഊആഉഉഇആഌ()}/{unit.ഊഅഌഋഌഅഇആഊഌഋഌഅഌഇ.ഇഌഅഊഇഉഈഉഊഊഇഅഋഇഇ()}";
		}
	}

	[CompilerGenerated]
	private sealed class OBF_25904
	{
		public int i;

		public OBF_3189 CS$<>8__locals1;

		internal bool OBF_1235(OBF_26401 unit)
		{
			if (unit != null && unit.OBF_11376 == CS$<>8__locals1.<>4__this.OBF_33897)
			{
				return unit.OBF_21762 == i;
			}
			return false;
		}

		internal bool OBF_6324(OBF_26401 unit)
		{
			if (unit != null && unit.OBF_11376 == CS$<>8__locals1.<>4__this.OBF_33897)
			{
				return unit.OBF_21762 == i;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_23665
	{
		public OBF_3321 context;

		public int timerFilter;

		internal void OBF_0868(OBF_15856 self)
		{
			self.OBF_17239(context, timerFilter);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_28364
	{
		public OBF_26401 targetUnit;

		public Func<OBF_26401, bool> <>9__0;

		internal bool OBF_12161(OBF_26401 e)
		{
			return e != targetUnit;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_4727
	{
		public OBF_26401 turnUnit;

		internal bool OBF_25892(OBF_26401 unit)
		{
			return unit != turnUnit;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_6892
	{
		public OBF_27432 packet;

		internal bool OBF_25409(OBF_26401 x)
		{
			return x.OBF_17789 == packet.OBF_12733;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OBF_14851
	{
		public OBF_14880 caster;

		public OBF_15856 <>4__this;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OBF_34127
	{
		public OBF_4283 skillTemplet;

		public OBF_11611.OBF_12139 targetType;

		public OBF_14880 caster;
	}

	[CompilerGenerated]
	private sealed class OBF_31124
	{
		public OBF_26401 caster;

		internal bool OBF_2298(OBF_26401 e)
		{
			return e != caster;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_11183
	{
		public Random random;

		internal double OBF_11840(OBF_26401 _)
		{
			return random.NextDouble();
		}
	}

	[CompilerGenerated]
	private sealed class OBF_32784
	{
		public OBF_26401 damageSharedUnit;

		internal bool OBF_34339(OBF_26401 x)
		{
			return x.OBF_17789 != damageSharedUnit.OBF_17789;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_2784
	{
		public short targetObjectId;

		public Func<OBF_26401, bool> <>9__0;

		internal bool OBF_6019(OBF_26401 e)
		{
			return e.OBF_17789 != targetObjectId;
		}
	}

	[CompilerGenerated]
	private sealed class OBF_32617
	{
		public OBF_15856 <>4__this;

		public OBF_14880 seCaster;

		public OBF_7296 seTemplet;

		internal bool OBF_4905()
		{
			return <>4__this.OBF_32642(seCaster, seTemplet);
		}

		internal bool OBF_12425()
		{
			return <>4__this.OBF_14721(seCaster, seTemplet);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_15398
	{
		public OBF_15856 <>4__this;

		public OBF_14880 caster;

		public OBF_0221 skillCondition;

		internal bool OBF_10804(OBF_13450 hitHistory)
		{
			return <>4__this.OBF_8879(caster, hitHistory, skillCondition);
		}

		internal bool OBF_21200(OBF_13450 hitHistory)
		{
			return <>4__this.OBF_8879(caster, hitHistory, skillCondition);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_4184
	{
		public OBF_15856 <>4__this;

		public OBF_14880 caster;

		public OBF_0221 skillCondition;

		internal bool OBF_31140(OBF_13450 dieHistory)
		{
			return <>4__this.OBF_8879(caster, dieHistory, skillCondition);
		}
	}

	[CompilerGenerated]
	private sealed class OBF_32273
	{
		public OBF_14880 caster;

		internal bool OBF_14683(OBF_26401 e)
		{
			return e.OBF_17789 != caster.OBF_17789;
		}

		internal bool OBF_17779(OBF_26401 e)
		{
			return e.OBF_17789 != caster.OBF_17789;
		}
	}

	private readonly OBF_14243 OBF_4095;

	private readonly List<OBF_18125> OBF_18015 = new List<OBF_18125>();

	private readonly IDesignLogger OBF_18560;

	private readonly IDesignLogger OBF_27856;

	private readonly string OBF_27563;

	private readonly IGameLog OBF_30107;

	private readonly OBF_0985 OBF_13178 = new OBF_0985();

	private short OBF_31986;

	private bool OBF_29783;

	private bool OBF_34030;

	private OBF_18736 OBF_34395;

	private bool OBF_26983;

	private OBF_3321 OBF_0168;

	private bool OBF_15861;

	private long OBF_33590;

	private short OBF_19253;

	private List<OBF_26126> OBF_32123 = new List<OBF_26126>();

	private int OBF_11010 = 10000;

	private int OBF_30736 = 10000;

	[CompilerGenerated]
	private OBF_1816 <OBF_16773>k__BackingField;

	[CompilerGenerated]
	private readonly OBF_20917 <OBF_7694>k__BackingField;

	public long OBF_11169 => OBF_15940.OBF_11169;

	public OBF_11702 OBF_33128 { get; }

	public OBF_0985 OBF_1769 => OBF_13178;

	public OBF_14243 OBF_4149 => OBF_4095;

	public bool OBF_17525 => OBF_15940.OBF_17525;

	public OBF_30634 OBF_11211 { get; }

	public bool OBF_18717 { get; }

	public bool OBF_8381 { get; }

	public OBF_4416 OBF_24929 { get; }

	public IEnumerable<OBF_26126> OBF_21605 { get; }

	public IEnumerable<OBF_26126> OBF_1423 => OBF_32123;

	public OBF_20769 OBF_9377 { get; }

	public OBF_4406 OBF_25867 { get; }

	public OBF_3023 OBF_30385 { get; }

	public OBF_27127 OBF_29516 { get; }

	public OBF_26361 OBF_15940 { get; }

	public abstract IReadOnlyList<OBF_3981> OBF_30466 { get; }

	public OBF_3981 OBF_14818 => OBF_30466[0];

	public OBF_3981 OBF_31016 => OBF_30466[1];

	public virtual int OBF_33897 { get; }

	public string OBF_6032 => $"[{ഇഉഊആഇഇഋഈഉഊഋഉഈഈആ}. {GetType().Name}]";

	public virtual int? OBF_22293 => null;

	public OBF_8099 OBF_8643 { get; private set; }

	public OBF_15702 OBF_12992 { get; private set; }

	private OBF_1816 OBF_17066
	{
		[CompilerGenerated]
		set
		{
			<OBF_16773>k__BackingField = value;
		}
	}

	public short OBF_31536 { get; private set; }

	public short OBF_0173 { get; set; }

	public bool OBF_5682
	{
		get
		{
			if (!OBF_14818.OBF_5682)
			{
				return OBF_31016.OBF_5682;
			}
			return true;
		}
	}

	public OBF_14376 OBF_16270 { get; }

	public bool OBF_24707
	{
		get
		{
			if ((OBF_14818.OBF_5075?.OBF_21550 ?? 0) <= 0)
			{
				return (OBF_31016.OBF_5075?.OBF_21550 ?? 0) > 0;
			}
			return true;
		}
	}

	public virtual OBF_20633 OBF_8975 => OBF_20633.BM_ALL_KILL;

	public OBF_25843 OBF_14776 { get; }

	public int OBF_10764 => OBF_11010;

	public int OBF_17618 => OBF_30736;

	public IDesignLogger OBF_28167 => OBF_18560;

	public IDesignLogger OBF_28735 => OBF_27856;

	protected short OBF_8813 => OBF_19253;

	private int OBF_22357 => (int)(OBF_0168?.OBF_12964.TotalSeconds ?? 0.0);

	private DateTime OBF_8552 => OBF_0168?.OBF_19956 ?? DateTime.MinValue;

	protected OBF_15856(JobDispatcher OBF_10944, OBF_26067 OBF_27402, OBF_26361 OBF_3648)
	{
		<OBF_17994>k__BackingField = new OBF_11702();
		<OBF_9629>k__BackingField = 1;
		<OBF_0591>k__BackingField = new OBF_25843();
		base..ctor(OBF_10944);
		<OBF_10104>k__BackingField = OBF_3648;
		DiContainer instance = DiContainer.Instance;
		OBF_4095 = OBF_27402.OBF_4149;
		OBF_18560 = instance.GetInstance<IDesignLogger>("battle");
		OBF_27856 = instance.GetInstance<IDesignLogger>("damage");
		OBF_27563 = OBF_27402.OBF_14986;
		<OBF_24115>k__BackingField = OBF_27402.OBF_24929;
		<OBF_14963>k__BackingField = OBF_27402.OBF_11211;
		<OBF_27870>k__BackingField = OBF_27402.OBF_18717;
		<OBF_7217>k__BackingField = OBF_27402.OBF_8381;
		<OBF_9800>k__BackingField = OBF_27402.OBF_16270;
		<OBF_11385>k__BackingField = OBF_27402.OBF_21605;
		<OBF_30737>k__BackingField = new OBF_20769(this);
		<OBF_15380>k__BackingField = new OBF_4406(this);
		<OBF_6829>k__BackingField = new OBF_3023(this);
		<OBF_8418>k__BackingField = new OBF_27127(this);
		<OBF_7694>k__BackingField = new OBF_20917(this);
		OBF_30107 = DiContainer.Instance.GetInstance<IGameLog>();
		OBF_0186 instance2 = DiContainer.Instance.GetInstance<OBF_0186>();
		OBF_28167.WriteLine("[NKMBattleHost] 생성. " + OBF_6032, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 80).WriteLine($" - CanUseAutoBattle: {ഈഋആഅആആഊഉഊഇഇആഈഋഊ.ഋഋഉഅഊഌഋഋഋഈഅആഋഌഉ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 81).WriteLine($" - CanUseSpeed2X: {ഈഋആഅആആഊഉഊഇഇആഈഋഊ.ഉഉഈഇഊഉഈഋഈഋഇഊഅഈആ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 82)
			.WriteLine($" - CanUseSkip: {ഈഋആഅആആഊഉഊഇഇആഈഋഊ.ഈഌഅഋഊഅഉഇഅഉഅഅഋഇഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 83)
			.WriteLine($" - CanUseNovaBurst: {ഈഋആഅആആഊഉഊഇഇആഈഋഊ.ഌഉഇഉഈഊഌഉഊഈഌഇആഌഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 84)
			.WriteLine(string.Format(" - RandomDamageTag: {0}", instance2.OBF_21264("RANDOM_DAMAGE")), "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 85);
	}

	public OBF_26401 OBF_11356(short OBF_11841)
	{
		return OBF_14818.OBF_11356(OBF_11841) ?? OBF_31016.OBF_11356(OBF_11841);
	}

	public OBF_26401 OBF_21373(short OBF_11841)
	{
		return OBF_14818.OBF_21373(OBF_11841) ?? OBF_31016.OBF_21373(OBF_11841);
	}

	public OBF_26401 OBF_24661(short OBF_11841)
	{
		return OBF_14818.OBF_24661(OBF_11841) ?? OBF_31016.OBF_24661(OBF_11841);
	}

	public short OBF_8656()
	{
		return ++OBF_31986;
	}

	public IEnumerable<OBF_26401> OBF_4743()
	{
		return OBF_14818.OBF_22794.Concat(OBF_31016.OBF_22794);
	}

	public IEnumerable<OBF_26401> OBF_19136()
	{
		return OBF_14818.OBF_17693.Concat(OBF_31016.OBF_17693);
	}

	public IEnumerable<OBF_26401> OBF_29260()
	{
		return OBF_14818.OBF_3139.Concat(OBF_31016.OBF_3139);
	}

	public IEnumerable<OBF_26401> OBF_10572()
	{
		return OBF_14818.OBF_15634.Concat(OBF_31016.OBF_15634);
	}

	public bool OBF_27165(long OBF_7313, [MaybeNullWhen(false)] out OBF_3981 OBF_5511)
	{
		if (OBF_14818.OBF_29413 == OBF_7313)
		{
			OBF_5511 = OBF_14818;
			return true;
		}
		if (OBF_31016.OBF_29413 == OBF_7313)
		{
			OBF_5511 = OBF_31016;
			return true;
		}
		OBF_5511 = null;
		return false;
	}

	public virtual OBF_30883 OBF_23089()
	{
		return new OBF_30883
		{
			OBF_5950 = OBF_11169,
			OBF_25187 = OBF_17525,
			OBF_16916 = OBF_24929,
			OBF_27563 = OBF_27563,
			OBF_13523 = OBF_14818.OBF_23089(),
			OBF_32632 = OBF_31016.OBF_23089(),
			OBF_1006 = OBF_29783,
			OBF_15747 = OBF_16270.OBF_23089(),
			OBF_14430 = OBF_14776.OBF_29227
		};
	}

	public bool OBF_2045()
	{
		return OBF_2045(null, null);
	}

	public bool OBF_2045(OBF_23416 OBF_24331, List<OBF_18125> OBF_18674)
	{
		if (OBF_0173 >= 500)
		{
			OBF_15702 OBF_27774 = ((!OBF_24929.OBF_9216()) ? OBF_15702.BteamWin : OBF_3991());
			OBF_9343(OBF_27774, OBF_1816.Normal);
			OBF_21041(OBF_8099.Result, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 236);
			OBF_4539();
			OBF_30052(OBF_24331, OBF_18674);
			return false;
		}
		if (OBF_8643 == OBF_8099.Start)
		{
			OBF_21041(OBF_8099.Play, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 245);
			OBF_0266();
		}
		if (OBF_8643 != OBF_8099.Play)
		{
			return true;
		}
		OBF_26401 OBF_26402 = OBF_26891();
		if (OBF_26402 != null)
		{
			if (OBF_20706())
			{
				if (!OBF_6546(OBF_26402, OBF_29845: true))
				{
					return true;
				}
			}
			else
			{
				OBF_19290(OBF_26402);
			}
			OBF_8640();
			OBF_1665();
		}
		OBF_28167.WriteHead("ProcessTurn - End", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 275);
		using (new IDesignLogger.Indentation(OBF_18560))
		{
			foreach (OBF_27864 item in OBF_33128.OBF_11060)
			{
				OBF_28167.WriteLine($"SkillHistoriesThisTurn:{item.ഉഋഇഌഉഈഌഈഋഌആആഈആആ} - {item} caster:{item.ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ} target:{item.ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 280);
				using (new IDesignLogger.Indentation(OBF_18560))
				{
					foreach (OBF_13450 item2 in item.OBF_4909)
					{
						OBF_28167.WriteLine($"HitHistory:{item2.ഉഋഇഌഉഈഌഈഋഌആആഈആആ} - {item2} type:{item2.അഉആഌഇഊഇഇഅഈഌഉഈഌഊ} caster:{item2?.ഊഉഊഌഊഇഈഉഊആഇഈഊഌഈ} target:{item2.ഉഈഌഉഇഌഅഉഈഇഊഊഉഉഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 285);
						if (!(OBF_28735 is LoggerToNull) && item2.OBF_2310 == OBF_11611.OBF_12314.HIT)
						{
							string message = JsonConvert.SerializeObject(new
							{
								globalTurn = item2.OBF_20716,
								type = item2.OBF_2310,
								sKill = item2.OBF_13686?.OBF_6032,
								casterUnitId = item2.OBF_24205?.OBF_2853,
								targetUnitId = item2.OBF_19432.OBF_2853,
								DamageLog = ((OBF_5880)item2).OBF_20288
							});
							OBF_28735.WriteLine(message, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 299);
						}
					}
				}
			}
			if (OBF_18659(OBF_20751: false))
			{
				OBF_4539();
				OBF_30052(OBF_24331, OBF_18674);
				return true;
			}
			OBF_26942(0);
			if (OBF_18659(OBF_20751: false))
			{
				OBF_4539();
				OBF_30052(OBF_24331, OBF_18674);
				return true;
			}
			OBF_30052(OBF_24331, OBF_18674);
			return true;
		}
	}

	public void OBF_17727(bool OBF_29610, OBF_23416 OBF_24331)
	{
		if (OBF_8643 == OBF_8099.Init)
		{
			OBF_21041(OBF_8099.Start, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 333);
			OBF_16515();
			OBF_24456(new OBF_29174
			{
				OBF_18015 = OBF_18015
			});
			OBF_18015.Clear();
			OBF_18560.WriteLine($"[데미지 역보정 설정] A팀의 최종 데미지 배율 설정: {ഇഉഇഊഊഉഇആഉഌആഋആഌഋ}({(double)ഇഉഇഊഊഉഇആഉഌആഋആഌഋ / 100.0:F2}%)", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 339);
			OBF_18560.WriteLine($"[데미지 역보정 설정] B팀의 최종 데미지 배율 설정: {ഌഅഌഊഇഌഈഅആഊഊആഇഌആ}({(double)ഌഅഌഊഇഌഈഅആഊഊആഇഌആ / 100.0:F2}%)", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 340);
			if (OBF_29610)
			{
				OBF_11426(new OBF_27287(), OBF_24331);
			}
		}
	}

	public bool OBF_28610(OBF_14880 OBF_27424, OBF_26401 OBF_10277, OBF_11611.OBF_20984 OBF_16300, int OBF_33150)
	{
		OBF_4283 OBF_4284 = OBF_10277.OBF_17447.OBF_29680(OBF_16300);
		if (OBF_4284 == null)
		{
			return false;
		}
		OBF_33128.OBF_29842(new OBF_20205
		{
			OBF_0169 = 0,
			OBF_24205 = OBF_10277,
			OBF_30211 = new OBF_23050(OBF_16300, OBF_4284),
			OBF_12013 = OBF_26313.OBF_10454(OBF_33150),
			OBF_6189 = OBF_27424,
			OBF_12128 = OBF_27424.OBF_29888
		});
		return true;
	}

	public abstract void OBF_14534(OBF_11611.OBF_3153 OBF_26968);

	public abstract bool OBF_18659(bool OBF_20751);

	public abstract OBF_25306 OBF_32958();

	public void OBF_22657(OBF_14880 OBF_12466, OBF_26401 OBF_29694, OBF_27980 OBF_24681)
	{
		OBF_18015.LastOrDefault((OBF_18125 x) => x.OBF_14338 == OBF_27413.DoSkill && x.OBF_21624.OBF_18013 == OBF_12466.OBF_29888)?.OBF_21624.OBF_11467.Add(OBF_24681);
	}

	public void OBF_9343(OBF_15702 OBF_27774, OBF_1816 OBF_31964)
	{
		OBF_12992 = OBF_27774;
		OBF_17066 = OBF_31964;
	}

	public void OBF_23451(short OBF_11841, [CallerFilePath] string OBF_17969 = "", [CallerLineNumber] int OBF_29773 = 0)
	{
		if (OBF_11841 > 0)
		{
			OBF_19253 = OBF_11841;
		}
		OBF_28167.WriteLine($"[BattleSync] 턴 유닛 변경:{ഌഇഈഊഈഅഊഊഉഇഌഌആആഈ} -> {ഇഊഌഅഅഉഋഌഈഈഅഇഊആഉ}", OBF_17969, OBF_29773);
		OBF_31536 = OBF_11841;
	}

	public void OBF_16923(short OBF_10958)
	{
		OBF_28167.WriteLine($"[BattleSync] 글로벌 턴 강제 조정:{അഅഇഈഈഊആഌഉഅഉഈആഌഉ} -> {ഇഉആഌആഅഅഊഇഋആആഌഉഋ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 407);
		short OBF_3722 = OBF_0173;
		OBF_0173 = OBF_10958;
		OBF_14776.OBF_5031(this, OBF_3722, OBF_0173);
	}

	public void OBF_21041(OBF_8099 OBF_17743, [CallerFilePath] string OBF_17969 = "", [CallerLineNumber] int OBF_29773 = 0)
	{
		if (OBF_8643 == OBF_8099.Result || OBF_8643 == OBF_17743)
		{
			return;
		}
		OBF_8099 OBF_8100 = OBF_8643;
		OBF_8643 = OBF_17743;
		OBF_28167.WriteLine($"[BattleSync] 상태 변경:{ആഌഅഈഅഋഅഉഋഈഈഈഅഊഌ2} -> {ഉഅഌഅഇഈഇഌഋഌഌഅഅഇഈ}", OBF_17969, OBF_29773);
		switch (OBF_8643)
		{
		case OBF_8099.Start:
			OBF_14534(OBF_11611.OBF_3153.OnWaveStart);
			{
				foreach (OBF_26401 item in OBF_19136())
				{
					item.OBF_32696(OBF_11611.OBF_9158.NSEAT_BATTLE_START);
				}
				break;
			}
		case OBF_8099.Result:
			OBF_15940.OBF_13917(this);
			break;
		}
	}

	public virtual bool OBF_3340(int OBF_23581)
	{
		if (OBF_23581 != 1)
		{
			return OBF_23581 == 2;
		}
		return true;
	}

	public virtual bool OBF_1393(int OBF_23581)
	{
		if (OBF_23581 != 0)
		{
			return OBF_23581 == 3;
		}
		return true;
	}

	public void OBF_20837(OBF_11611.OBF_28618 OBF_25026, OBF_27177 OBF_30129, OBF_26401 OBF_14614, List<OBF_26401> OBF_1658)
	{
		if (OBF_30129 == null)
		{
			return;
		}
		OBF_14818.OBF_24290(OBF_25026);
		OBF_31016.OBF_24290(OBF_25026);
		OBF_18294 OBF_18295 = OBF_14818.OBF_7722();
		OBF_18294 OBF_18296 = OBF_31016.OBF_7722();
		if (OBF_14614 != null)
		{
			if (OBF_14614.OBF_30294 == OBF_3715.Ateam)
			{
				OBF_18295.OBF_32323.Add(OBF_14614.OBF_7722());
			}
			else
			{
				OBF_18296.OBF_32323.Add(OBF_14614.OBF_7722());
			}
		}
		if (OBF_1658 != null && OBF_1658.Count > 0)
		{
			foreach (OBF_26401 item in OBF_1658)
			{
				OBF_20861 OBF_20862 = new OBF_20861();
				OBF_20862.OBF_34516 = item.OBF_23089();
				OBF_20862.OBF_28483 = item.OBF_7722();
				if (OBF_20862.OBF_34516.OBF_31624 == OBF_3715.Ateam)
				{
					OBF_18295.OBF_4693.Add(OBF_20862);
				}
				else
				{
					OBF_18296.OBF_4693.Add(OBF_20862);
				}
			}
		}
		OBF_30129.OBF_33936.Add(OBF_18295);
		OBF_30129.OBF_0011.Add(OBF_18296);
	}

	public void OBF_33105(OBF_26126 OBF_34407)
	{
		foreach (OBF_26401 item in OBF_19136())
		{
			OBF_8141 OBF_8142 = OBF_34407.OBF_24995(item);
			if (OBF_8142 != null)
			{
				item.OBF_3797(OBF_8142);
				OBF_28167.WriteHead("[AddDynamicBattleInjector] - unit:" + item.OBF_17447.OBF_6032 + " injector:" + OBF_34407.GetType().Name, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 519);
			}
		}
		OBF_32123.Add(OBF_34407);
	}

	public void OBF_23612(Type OBF_7115)
	{
		OBF_26126 OBF_26127 = OBF_32123.FirstOrDefault((OBF_26126 e) => e.GetType() == OBF_7115);
		if (OBF_26127 == null)
		{
			return;
		}
		foreach (OBF_26401 item in OBF_19136())
		{
			OBF_8141 OBF_8142 = OBF_26127.OBF_24995(item);
			if (OBF_8142 != null)
			{
				item.OBF_7955(OBF_8142);
				OBF_28167.WriteHead("[RemoveDynamicBattleInjector] - unit:" + item.OBF_17447.OBF_6032 + " injector:" + OBF_26127.GetType().Name, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 542);
			}
		}
		OBF_32123.Remove(OBF_26127);
	}

	public void OBF_22222(OBF_26401 OBF_11162)
	{
		foreach (OBF_26126 item in OBF_32123)
		{
			OBF_8141 OBF_8142 = item.OBF_24995(OBF_11162);
			if (OBF_8142 != null)
			{
				OBF_11162.OBF_7955(OBF_8142);
				OBF_28167.WriteHead("[ClearDynamicBattleInjector] - unit:" + OBF_11162.OBF_17447.OBF_6032 + " injector:" + item.GetType().Name, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 559);
			}
		}
	}

	public void OBF_21798(string OBF_26566)
	{
		OBF_24456(new OBF_23962
		{
			OBF_26566 = OBF_26566
		});
	}

	public void OBF_10731(int OBF_8127, int OBF_10910)
	{
		OBF_11010 = OBF_8127;
		OBF_30736 = OBF_10910;
	}

	public OBF_3981 OBF_31901(OBF_3715 OBF_2792)
	{
		if (OBF_2792 == OBF_3715.Ateam)
		{
			return OBF_14818;
		}
		return OBF_31016;
	}

	public OBF_3981 OBF_13446(OBF_3715 OBF_2792)
	{
		if (OBF_2792 == OBF_3715.Ateam)
		{
			return OBF_31016;
		}
		return OBF_14818;
	}

	public OBF_26401 OBF_26891()
	{
		return OBF_24661(OBF_31536);
	}

	internal OBF_3981 OBF_2011(OBF_3715 OBF_24415)
	{
		if (OBF_24415 == OBF_3715.Ateam)
		{
			return OBF_14818;
		}
		return OBF_31016;
	}

	internal void OBF_16515()
	{
		OBF_3189 OBF_3189 = new OBF_3189();
		OBF_3189.<>4__this = this;
		StringBuilder stringBuilder = new StringBuilder();
		using StringWriter stringWriter = new StringWriter(stringBuilder);
		stringWriter.WriteLine();
		stringWriter.WriteLine("    [필드 상황]");
		stringWriter.WriteLine($"    [A팀 novaForce]:{ഈഈഈആഉഌഉഉഈഉഊഋഋഊഇ.ഋഉഋഊഇഊഌഅഊആഅആഊഋഈ,-10} [B팀 novaForce]:{ഌആഈഊഈഋഌഈഉആആഇഅആഋ.ഋഉഋഊഇഊഌഅഊആഅആഊഋഈ}");
		OBF_3189.turnObjectId = OBF_31536;
		for (int i = 0; i < 5; i++)
		{
			stringWriter.WriteLine($"    [A{i}] {അഊഌഌഉഉഉഌഊഌആഋഅഉഅ.ഊഊആഊഇഋഌഇഉഇഋഈഌഈഌ(ഈഈഈആഉഌഉഉഈഉഊഋഋഊഇ.ഉആഉഋഌഋആഉഇഅഊഇഋആഌ(i)),-120} [B{i}] {അഊഌഌഉഉഉഌഊഌആഋഅഉഅ.ഊഊആഊഇഋഌഇഉഇഋഈഌഈഌ(ഌആഈഊഈഋഌഈഉആആഇഅആഋ.ഉആഉഋഌഋആഉഇഅഊഇഋആഌ(i))}");
		}
		stringWriter.WriteLine("--------------------------[현재 웨이브에서 죽은 유닛들]--------------------------");
		OBF_3189 OBF_3190 = OBF_3189;
		int i2 = 0;
		while (i2 < 5)
		{
			stringWriter.WriteLine($"    [A{i2}] {അഊഌഌഉഉഉഌഊഌആഋഅഉഅ2.ഊഊആഊഇഋഌഇഉഇഋഈഌഈഌ(ഈഈഈആഉഌഉഉഈഉഊഋഋഊഇ.ഈഉഌഈഈഌഉഇഇഌഋഅഉഅഊ.LastOrDefault((ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ unit) => unit != null && unit.ഇഊഅഅഊആഋഌഌഇഈഈഋഅഅ == അഊഌഌഉഉഉഌഊഌആഋഅഉഅ2.<>4__this.ഌഋഋഊഈഌആഋഉഈആഋഌഉഈ && unit.ഊഅഇഈആഌഉഊഉഌഊഉഌഌഌ == i2)),-120} [B{i2}] {അഊഌഌഉഉഉഌഊഌആഋഅഉഅ2.ഊഊആഊഇഋഌഇഉഇഋഈഌഈഌ(ഌആഈഊഈഋഌഈഉആആഇഅആഋ.ഈഉഌഈഈഌഉഇഇഌഋഅഉഅഊ.LastOrDefault((ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ unit) => unit != null && unit.ഇഊഅഅഊആഋഌഌഇഈഈഋഅഅ == അഊഌഌഉഉഉഌഊഌആഋഅഉഅ2.<>4__this.ഌഋഋഊഈഌആഋഉഈആഋഌഉഈ && unit.ഊഅഇഈആഌഉഊഉഌഊഉഌഌഌ == i2))}");
			int num = i2 + 1;
			i2 = num;
		}
		OBF_18560.WriteLine(stringBuilder.ToString(), "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 642);
	}

	internal void OBF_10777(OBF_18125 OBF_5382)
	{
		OBF_5382.OBF_3908 = ++OBF_33590;
		OBF_18015.Add(OBF_5382);
	}

	internal void OBF_34218(OBF_26401 OBF_24264)
	{
		OBF_18125 OBF_18126 = OBF_18015.FirstOrDefault((OBF_18125 e) => e.OBF_14338 == OBF_27413.Spawn);
		if (OBF_18126 == null)
		{
			OBF_26994 OBF_26995 = new OBF_26994
			{
				OBF_21454 = OBF_32958(),
				OBF_33936 = OBF_3981.OBF_16889(),
				OBF_0011 = OBF_3981.OBF_16889()
			};
			OBF_26995.OBF_33936.OBF_14677 = OBF_14818.OBF_5075?.OBF_23089();
			OBF_26995.OBF_0011.OBF_14677 = OBF_31016.OBF_5075?.OBF_23089();
			OBF_18126 = new OBF_18125
			{
				OBF_14338 = OBF_27413.Spawn,
				OBF_6801 = OBF_26995
			};
			OBF_10777(OBF_18126);
		}
		(OBF_24264.OBF_0197() ? OBF_18126.OBF_6801.OBF_33936 : OBF_18126.OBF_6801.OBF_0011).OBF_21448[OBF_24264.OBF_21762] = OBF_24264.OBF_7722();
		(OBF_24264.OBF_0197() ? OBF_18126.OBF_6801.OBF_14131 : OBF_18126.OBF_6801.OBF_31900).Add(OBF_24264.OBF_23089());
	}

	internal void OBF_5833(OBF_26401 OBF_14614)
	{
		OBF_18125 OBF_18126 = OBF_18015.LastOrDefault((OBF_18125 e) => e.OBF_14338 == OBF_27413.DoSkill);
		if (OBF_18126 != null)
		{
			OBF_20837(OBF_11611.OBF_28618.SKILL_RESURRECTION, OBF_18126.OBF_21624, OBF_14614, null);
		}
		else
		{
			Log.Error("SetBattleSyncEvent_RESURRECT - not found DoSkill Event", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 697);
		}
	}

	internal void OBF_27643(List<OBF_26401> OBF_4310)
	{
		OBF_18125 OBF_18126 = OBF_18015.LastOrDefault((OBF_18125 e) => e.OBF_14338 == OBF_27413.DoSkill);
		if (OBF_18126 != null)
		{
			OBF_20837(OBF_11611.OBF_28618.SKILL_SUMMON, OBF_18126.OBF_21624, null, OBF_4310);
		}
		else
		{
			Log.Error("SetBattleSyncEvent_SUMMONS - not found DoSkill Event", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 710);
		}
	}

	internal void OBF_24456<T>(T OBF_26566) where T : ISerializable, new()
	{
		if (OBF_17525)
		{
			OBF_26566 = OBF_26566.DeepCopy();
		}
		OBF_15940.OBF_24456(OBF_26566);
	}

	internal void OBF_24456<T>(T OBF_26566, long OBF_14564) where T : ISerializable, new()
	{
		if (OBF_17525)
		{
			OBF_26566 = OBF_26566.DeepCopy();
		}
		OBF_15940.OBF_24456(OBF_26566, OBF_14564);
	}

	protected void OBF_10315(bool OBF_26861)
	{
		OBF_26983 = OBF_26861;
	}

	protected void OBF_15812(short OBF_11841)
	{
		if (!OBF_14818.OBF_15812(OBF_11841) && !OBF_31016.OBF_15812(OBF_11841))
		{
			Log.Error($"RemoveUnit Failed. uid:{ഇഊഌഅഅഉഋഌഈഈഅഇഊആഉ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 750);
		}
	}

	protected virtual void OBF_0019(out bool OBF_30259)
	{
		OBF_30259 = true;
	}

	protected virtual void OBF_0266()
	{
	}

	protected virtual void OBF_23378(OBF_3981 OBF_5511)
	{
		if (OBF_26983)
		{
			OBF_24591();
		}
	}

	protected void OBF_24591()
	{
		short num = OBF_0173;
		OBF_0168 = new OBF_3321(num);
		OBF_3321 context = OBF_0168;
		int timerFilter = context.OBF_23610;
		OBF_18560.WriteLine($"notify turn start. turnCount:{num} duration:{context.ഇഌഌഌഉഌആഉഌഌഈഌഈആആ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 775);
		this.Reserve(context.OBF_12964, delegate(OBF_15856 self)
		{
			self.OBF_17239(context, timerFilter);
		}, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 777);
		OBF_24456(new OBF_28768
		{
			OBF_4495 = OBF_22357,
			OBF_17835 = OBF_8552
		});
	}

	protected void OBF_6230()
	{
		OBF_14818.OBF_8190 = false;
		OBF_31016.OBF_8190 = false;
	}

	private static void OBF_31120(IReadOnlyList<OBF_18125> OBF_18015, IDesignLogger OBF_24864)
	{
		OBF_24864.WriteLine($"클라에 공유하는 이벤트: {ഉആഇഈഌഌഊഊഅഋആഌഉഈആ.Count} 건 발생", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 793);
		foreach (OBF_18125 item in OBF_18015)
		{
			OBF_31120(item, OBF_24864);
		}
	}

	private static void OBF_31120(OBF_18125 OBF_4198, IDesignLogger OBF_24864)
	{
		switch (OBF_4198.OBF_14338)
		{
		case OBF_27413.Spawn:
			OBF_24864.WriteLine($" - 이벤트 타입:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ഈഇഉഉഋഉഇഋഋഇഉഈഋഅഈ} {അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ആഉഉഉഌഌഋഅഌഌഅഋആഋഅ} sequenceNo:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.അഌഇഅഇഅഌആഋഈഋഇഊഈആ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 805);
			break;
		case OBF_27413.SelectTurnUnit:
			OBF_24864.WriteLine($" - 이벤트 타입:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ഈഇഉഉഋഉഇഋഋഇഉഈഋഅഈ} turnObjId:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ഋഋഉഅഅഈഇഌഊഇഋഌഌഌഊ.ഉഋഉഇആഇആഇഇആഈഋഉഌഌ} sequenceNo:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.അഌഇഅഇഅഌആഋഈഋഇഊഈആ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 809);
			break;
		case OBF_27413.DoSkill:
			OBF_24864.WriteLine($" - 이벤트 타입:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ഈഇഉഉഋഉഇഋഋഇഉഈഋഅഈ} {അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ഊഅഅആഇഌഇഋഈഈഉഋഊഉഋ} sequenceNo:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.അഌഇഅഇഅഌആഋഈഋഇഊഈആ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 813);
			break;
		case OBF_27413.DoAction:
			OBF_24864.WriteLine($" - 이벤트 타입:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ഈഇഉഉഋഉഇഋഋഇഉഈഋഅഈ} {അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ഉഌഋഈഌഊആഉഌആഋഉഌഌഋ} sequenceNo:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.അഌഇഅഇഅഌആഋഈഋഇഊഈആ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 817);
			break;
		case OBF_27413.UnitDead:
			OBF_24864.WriteLine($" - 이벤트 타입:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ഈഇഉഉഋഉഇഋഋഇഉഈഋഅഈ} objId:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ഋഇആഌഌഉഌഅഋഌഊഋഇഈഅ.ഇഊഌഅഅഉഋഌഈഈഅഇഊആഉ} sequenceNo:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.അഌഇഅഇഅഌആഋഈഋഇഊഈആ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 821);
			break;
		case OBF_27413.BattleResult:
			OBF_24864.WriteLine($" - 이벤트 타입:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ഈഇഉഉഋഉഇഋഋഇഉഈഋഅഈ} 결과:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ഉഈഊഋഌഅഊഌഉഊഉഋഇഇഊ.ഉഌഊആഊഋആആഌഇആഇഋആഋ.ഋഈഊആഇഌഈആഋഈഊഈഊഌആ} sequenceNo:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.അഌഇഅഇഅഌആഋഈഋഇഊഈആ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 825);
			break;
		case OBF_27413.BattleCutscene:
			OBF_24864.WriteLine($" - 이벤트 타입:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ഈഇഉഉഋഉഇഋഋഇഉഈഋഅഈ} 컷신아이디:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ഊഋആഉഇഋഈഌഇഇഉഌആഈഋ.അഋഉഅഅഅഌഉഉഉഉഇഅഉഉ} sequenceNo:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.അഌഇഅഇഅഌആഋഈഋഇഊഈആ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 829);
			break;
		default:
			OBF_24864.WriteLine($" - 이벤트 타입:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.ഈഇഉഉഋഉഇഋഋഇഉഈഋഅഈ} sequenceNo:{അഌഋഅഉഌഌഈഈആഉഈഈഈആ.അഌഇഅഇഅഌആഋഈഋഇഊഈആ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 833);
			break;
		}
	}

	private static void OBF_3156(IEnumerable<OBF_26401> OBF_20972, int OBF_10958)
	{
		foreach (OBF_26401 item in OBF_20972)
		{
			item.OBF_2308.OBF_2626(OBF_10958, OBF_31761: true);
		}
	}

	private void OBF_17239(OBF_3321 OBF_24331, int OBF_8392)
	{
		this.EnsureThreadSafe();
		if (OBF_8643 != OBF_8099.Play || OBF_0173 != OBF_24331.OBF_11910 || OBF_0168 == null || OBF_0168 != OBF_24331 || OBF_0168.OBF_23610 != OBF_8392 || OBF_5682)
		{
			return;
		}
		if (!OBF_26983)
		{
			OBF_21798("타이머가 꺼져있어 동작하지 않습니다");
			OBF_0168 = null;
			return;
		}
		OBF_15861 = true;
		OBF_26401 OBF_26402 = OBF_26891();
		if (OBF_26402 != null)
		{
			OBF_26402.OBF_16123(OBF_11611.OBF_20984.NSI_INVALID);
			OBF_26402.OBF_32095(-1);
		}
		OBF_18560.WriteLine($"턴 대기 시간 초과. 강제로 다음 턴을 시작합니다. turnCount:{ഊഉഌഌഇഈഈഉഇഈഊഈഈഅഊ.ഇഋഅഅഉഈഉഌഅഅആഊആഈഈ} filter:{ആഌഉഉഈഌഌഉഋആഈആഌഈഌ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 878);
		OBF_24456(new OBF_1528
		{
			OBF_33685 = OBF_0173
		});
		OBF_3981 OBF_3982 = ((OBF_26402 != null) ? OBF_2011(OBF_26402.OBF_30294) : null);
		if (OBF_3982 != null && OBF_3982.OBF_9028(OBF_26402) == OBF_30145.NEC_OK)
		{
			OBF_6546(OBF_26402, OBF_29845: false);
		}
		else
		{
			OBF_2045();
		}
		OBF_15861 = false;
		OBF_0168 = null;
	}

	private void OBF_30052(OBF_23416 OBF_24331, List<OBF_18125> OBF_18674)
	{
		if (!OBF_34030)
		{
			OBF_31120(OBF_18015, OBF_18560);
			if (OBF_24331 != null && OBF_18674 != null)
			{
				OBF_18674.AddRange(OBF_18015);
				OBF_24456(new OBF_32159
				{
					OBF_18015 = OBF_18015
				}, OBF_24331.OBF_33114);
			}
			else
			{
				OBF_24456(new OBF_32159
				{
					OBF_18015 = OBF_18015
				});
			}
		}
		OBF_18015.Clear();
		if (OBF_8643 == OBF_8099.Result)
		{
			OBF_18560.WriteLine($"전투 종료. 결과:{ഈഅഅഇഈഊഉഅഅഋഌഇഇഅഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 917);
			return;
		}
		OBF_18560.WriteLine("유저의 입력을 기다립니다....", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 921);
		foreach (OBF_3981 item in OBF_30466)
		{
			item.OBF_25772(OBF_20577: false);
		}
		OBF_26401 OBF_26402 = OBF_26891();
		if (OBF_26402 != null)
		{
			OBF_18560.WriteLine($" - 현재 턴 유닛:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഌഅആഇഇഊഋഌഉഅഋആഊഅആ} {ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ} {ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഉഅആഊഊഊഋഅഉആഋആഈഈ} isAi:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഈഋഅഌഉഊആഋഌഌഊഋഋഈഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 930);
		}
		OBF_16515();
	}

	private void OBF_30052()
	{
		OBF_30052(null, null);
	}

	private void OBF_4539()
	{
		if (OBF_34030)
		{
			OBF_18015.Clear();
			OBF_34030 = false;
		}
		OBF_10777(new OBF_18125
		{
			OBF_14338 = OBF_27413.BattleResult,
			OBF_19309 = new OBF_21442
			{
				OBF_21454 = OBF_32958()
			}
		});
	}

	private bool OBF_20706()
	{
		if (OBF_34030)
		{
			return true;
		}
		OBF_26401 OBF_26402 = OBF_26891();
		if (OBF_26402 != null)
		{
			if (OBF_2011(OBF_26402.OBF_30294).OBF_8190)
			{
				return true;
			}
			if (OBF_26402.OBF_16264 || OBF_26402.OBF_16165())
			{
				return true;
			}
		}
		if (OBF_15861)
		{
			return true;
		}
		return false;
	}

	private OBF_26994 OBF_23934()
	{
		return new OBF_26994
		{
			OBF_21454 = OBF_32958(),
			OBF_33936 = OBF_14818.OBF_7722(),
			OBF_0011 = OBF_31016.OBF_7722(),
			OBF_14131 = OBF_14818.OBF_17693.Select((OBF_26401 unit) => unit.OBF_23089()).ToList(),
			OBF_31900 = OBF_31016.OBF_17693.Select((OBF_26401 unit) => unit.OBF_23089()).ToList()
		};
	}

	private OBF_15702 OBF_3991()
	{
		int num = OBF_14818.OBF_17693.Sum((OBF_26401 unit) => unit.OBF_10131());
		int num2 = OBF_31016.OBF_17693.Sum((OBF_26401 unit) => unit.OBF_10131());
		if (num != num2)
		{
			if (num <= num2)
			{
				return OBF_15702.BteamWin;
			}
			return OBF_15702.AteamWin;
		}
		long num3 = OBF_16504(OBF_14818);
		long num4 = OBF_16504(OBF_31016);
		if (num3 != num4)
		{
			if (num3 <= num4)
			{
				return OBF_15702.BteamWin;
			}
			return OBF_15702.AteamWin;
		}
		OBF_26401 OBF_26402 = OBF_26891();
		OBF_15702 OBF_15703 = ((OBF_26402 == null || !OBF_26402.OBF_0197()) ? OBF_15702.BteamWin : OBF_15702.AteamWin);
		Log.Error($"{ഊഋഅഌഋആഇആഋഈഈഇഉഊഋ}:{ഇഉഊആഇഇഋഈഉഊഋഉഈഈആ} ProcessTurnMax:{500} exceed. lastWinTeam is {ഈഊഅഉഉഇഇഋഉഇഈഈഋഋഊ2}.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1027);
		return OBF_15703;
	}

	private void OBF_30177(OBF_26401 OBF_28569, OBF_18125 OBF_5382)
	{
		OBF_30385.OBF_0821(OBF_5382, OBF_28569);
		OBF_30385.OBF_18465(OBF_5382, OBF_28569);
		OBF_28569.OBF_2308.OBF_12047(OBF_5571: false, OBF_31761: false);
		OBF_28569.OBF_2308.OBF_10144();
		foreach (OBF_26401 item in from e in OBF_19136()
			where e != OBF_28569
			select e)
		{
			item.OBF_2308.OBF_12047(OBF_5571: false, OBF_31761: true);
		}
	}

	private void OBF_26942(int OBF_15716)
	{
		OBF_15716++;
		if (OBF_15716 > 10)
		{
			Log.Warn($"ProcessTurn_SelectTurnUnit- depth:{ഈഊഅഌആഊഉഇഌഊഌഌഇഋഉ} > MaxUnitCount:{10}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1062);
			return;
		}
		int num = OBF_0173;
		OBF_0173++;
		OBF_18560.WriteHead($"턴이 넘어갑니다. 글로벌턴:{num} -> {അഅഇഈഈഊആഌഉഅഉഈആഌഉ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1068);
		OBF_0019(out var OBF_30259);
		if (!OBF_30259)
		{
			return;
		}
		using (OBF_10140 OBF_10141 = new OBF_10140(this, OBF_1196: true))
		{
			short OBF_11841 = OBF_10141.OBF_9980();
			OBF_23451(OBF_11841, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1079);
		}
		OBF_18125 OBF_18126 = new OBF_18125
		{
			OBF_29411 = new OBF_30561()
		};
		OBF_33128.OBF_1215();
		OBF_14818.OBF_24290(OBF_11611.OBF_28618.SKILL_START);
		OBF_31016.OBF_24290(OBF_11611.OBF_28618.SKILL_START);
		OBF_14776.OBF_5031(this, num, OBF_0173);
		OBF_26401 OBF_26402 = OBF_26891();
		if (OBF_26402 != null)
		{
			OBF_26402.OBF_16123(OBF_11611.OBF_20984.NSI_INVALID);
			OBF_26402.OBF_32095(-1);
			OBF_26402.OBF_29795.OBF_28002(0);
			if (!OBF_26402.OBF_8462())
			{
				OBF_26402.OBF_4523();
			}
			OBF_9236(OBF_26402.OBF_30294);
			OBF_26402.OBF_22121.OBF_25798();
			OBF_30177(OBF_26402, OBF_18126);
			OBF_30869 OBF_27548 = new OBF_30869(OBF_26402);
			foreach (OBF_26401 item in OBF_19136())
			{
				if (OBF_8041(OBF_11611.OBF_9158.NSEAT_TURN_START, item, OBF_27548, out var OBF_23014))
				{
					OBF_18560.WriteLine($"- 반응형 스킬 예약. {ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ}의 (NSEAT_TURN_START)시점에 {item.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ}의 {ഊഇഉഉഅആഅഈആഋഅഈഋഅഈ.അഅഊഋഌഉഊഅഊഊഈഅഉഊഅ}가 예약됩니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1125);
					OBF_33128.OBF_15939(new OBF_25458
					{
						OBF_0169 = 0,
						OBF_17336 = OBF_26402,
						OBF_26521 = item,
						OBF_14955 = 0,
						OBF_1009 = new OBF_23050(OBF_11611.OBF_20984.NSI_INVALID, null),
						OBF_4930 = OBF_23014
					});
				}
			}
		}
		OBF_18126.OBF_14338 = OBF_27413.SelectTurnUnit;
		OBF_18126.OBF_29411.OBF_20813 = OBF_31536;
		OBF_18126.OBF_29411.OBF_21454 = OBF_32958();
		OBF_18126.OBF_29411.OBF_33936 = OBF_14818.OBF_7722();
		OBF_18126.OBF_29411.OBF_0011 = OBF_31016.OBF_7722();
		OBF_10777(OBF_18126);
		OBF_13178.OBF_1599(this);
		OBF_14534(OBF_11611.OBF_3153.OnGlobalTurn);
		if (OBF_26402 != null && OBF_26402.OBF_18862())
		{
			OBF_1665();
			OBF_12543();
			if (OBF_18659(OBF_20751: false))
			{
				OBF_4539();
				OBF_30052();
			}
			else
			{
				OBF_26942(OBF_15716);
			}
		}
	}

	private void OBF_19290(OBF_26401 OBF_0648)
	{
		if (OBF_0648.OBF_30945 == null || (OBF_0648.OBF_30945.OBF_6025.OBF_0907() && OBF_0648.OBF_20678 != 0) || (OBF_0648.OBF_30945.OBF_6025.OBF_6775() && OBF_0648.OBF_20678 <= 0) || (OBF_0648.OBF_20678 != 0 && OBF_21373(OBF_0648.OBF_20678) == null))
		{
			OBF_9377.OBF_13218(OBF_0648, OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK);
		}
	}

	private void OBF_1665()
	{
		OBF_26401 turnUnit = OBF_26891();
		if (turnUnit != null && !turnUnit.OBF_8462())
		{
			turnUnit.OBF_29218(OBF_0173);
		}
		OBF_3156(from unit in OBF_19136()
			where unit != turnUnit
			select unit, OBF_0173);
		OBF_27378();
		OBF_3715 OBF_3716 = turnUnit?.OBF_30294 ?? OBF_21373(OBF_31536)?.OBF_30294 ?? OBF_3715.Observer;
		if (OBF_3716 == OBF_3715.Observer)
		{
			Log.Warn($"ProcessTurn_ActionEnd - 턴 유닛을 찾을 수 없습니다. DEBUG:{ആഈആഈഋഉഇആഈആഋആഈഋഅ} TurnObjectId:{ഌഇഈഊഈഅഊഊഉഇഌഌആആഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1206);
			return;
		}
		OBF_2011(OBF_3716).OBF_5075?.OBF_12144();
		foreach (OBF_3981 item in OBF_30466)
		{
			OBF_26964 obj = item.OBF_5075;
			if (obj != null && obj.OBF_21550 > 0)
			{
				item.OBF_5075?.OBF_5437();
				OBF_26964 obj2 = item.OBF_5075;
				if (obj2 != null && obj2.OBF_21550 == 0)
				{
					OBF_23612(typeof(OBF_2798));
				}
			}
		}
		OBF_18560.WriteHead($"추가 피해 처리. 예약된 추가 피해 개수:{ഋഋഊഋഅഇഌഌഌഈഋഋഌഅഈ.ഋഅഌഈഈഈഉഌഌആഅഋഌആഋ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1227);
		if (OBF_29516.OBF_26375 > 0 && OBF_29516.OBF_17358())
		{
			OBF_27654 OBF_27655 = new OBF_27654();
			OBF_10777(new OBF_18125
			{
				OBF_14338 = OBF_27413.AddDamage,
				OBF_5901 = OBF_27655
			});
			OBF_27655.OBF_16983 = OBF_29516.OBF_23089();
			OBF_12543();
		}
		foreach (OBF_26401 item2 in OBF_29260())
		{
			item2.OBF_2308.OBF_31878(OBF_0173);
		}
	}

	private void OBF_27378()
	{
		foreach (OBF_26401 item in OBF_19136())
		{
			OBF_20607(item, OBF_11611.OBF_9158.NSEAT_TURN_END_BATTLE_EFFECT);
		}
	}

	private void OBF_11426(OBF_11143 OBF_25992, OBF_23416 OBF_24331)
	{
		bool flag = OBF_16270.OBF_29418 && OBF_25992.OBF_23915;
		bool flag2 = OBF_16270.OBF_19669 && OBF_25992.OBF_20187;
		if (OBF_15940.OBF_0138())
		{
			flag = false;
			flag2 = false;
		}
		if (OBF_24929.OBF_0234() || OBF_24929.OBF_9216())
		{
			flag2 = true;
		}
		if (OBF_8643 == OBF_8099.Init)
		{
			if (OBF_27165(OBF_24331.OBF_33114, out var OBF_5511))
			{
				if (OBF_5511.OBF_5014)
				{
					OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_21134
					{
						OBF_24480 = OBF_16293
					}, OBF_30145.NEC_FAIL_BATTLE_LOADING_ALREADY_DONE, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1288);
					return;
				}
				OBF_5511.OBF_8190 = flag;
				OBF_29783 = flag2;
				OBF_5511.OBF_8207();
				if (OBF_30466.All((OBF_3981 e) => e.OBF_5014))
				{
					OBF_17727(OBF_29610: false, null);
				}
				OBF_15940.OBF_2119(this, OBF_5511);
			}
			else
			{
				flag = false;
			}
		}
		else
		{
			flag = OBF_27165(OBF_24331.OBF_33114, out var OBF_5512) && OBF_5512.OBF_8190;
			flag2 = OBF_29783;
			OBF_15940.OBF_7556(OBF_24331.OBF_33114, new OBF_26355
			{
				OBF_6801 = OBF_23934(),
				OBF_4495 = OBF_22357,
				OBF_17835 = OBF_8552
			});
		}
		OBF_24331.OBF_23456(new OBF_21134
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_23915 = flag,
			OBF_20187 = flag2
		});
		OBF_30107.Write("BattleLoadComplete", OBF_11169, "Battle", new
		{
			IsAutoBattle = flag,
			IsSpeed2X = flag2
		});
	}

	private void OBF_11426(OBF_9303 OBF_25992, OBF_23416 OBF_24331)
	{
		if (!OBF_27165(OBF_24331.OBF_33114, out var OBF_5511))
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_27647
			{
				OBF_24480 = OBF_16293
			}, $"senderUid:{ഊഉഌഌഇഈഈഉഇഈഊഈഈഅഊ.ഌഊഈഅഌഇഉഊഅഇഈആഇഉഉ}", OBF_30145.NEC_FAIL_INVALID_USER_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1348);
			return;
		}
		if (OBF_8643 != OBF_8099.Start && OBF_8643 != OBF_8099.Play)
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_27647
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_BATTLE_GIVEUP_NOT_PLAY_STATE, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1358);
			return;
		}
		if (OBF_15940.OBF_0138())
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_27647
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TUTORIAL_BATTLE_CANNOT_CANCEL, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1364);
			return;
		}
		OBF_15702 OBF_27774 = OBF_5511.OBF_12662.OBF_3494(OBF_7709: false);
		OBF_9343(OBF_27774, OBF_1816.GiveUpBattle);
		OBF_21041(OBF_8099.Result, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1370);
		OBF_4539();
		OBF_30052();
		OBF_24331.OBF_23456(new OBF_27647
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_21454 = OBF_32958()
		});
	}

	private void OBF_11426(OBF_9234 OBF_33424, OBF_23416 OBF_24331)
	{
		if (!OBF_27165(OBF_24331.OBF_33114, out var OBF_5511))
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_10977
			{
				OBF_24480 = OBF_16293
			}, $"senderUid:{ഊഉഌഌഇഈഈഉഇഈഊഈഈഅഊ.ഌഊഈഅഌഇഉഊഅഇഈആഇഉഉ}", OBF_30145.NEC_FAIL_INVALID_USER_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1388);
			return;
		}
		if (!OBF_30466.All((OBF_3981 e) => e.OBF_7970))
		{
			string text = string.Join(", ", OBF_30466.Select((OBF_3981 e) => e.OBF_7970));
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_10977
			{
				OBF_24480 = OBF_16293
			}, "waitingState:" + text, OBF_30145.NEC_FAIL_BATTLE_PLAYER_IS_NOT_WAITING_STATE, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1395);
			return;
		}
		OBF_26401 OBF_26402 = OBF_26891();
		if (OBF_26402 != null)
		{
			if (OBF_26402.OBF_30294 != OBF_5511.OBF_12662)
			{
				OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_10977
				{
					OBF_24480 = OBF_16293
				}, $"currentTurn:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഌഅആഇഇഊഋഌഉഅഋആഊഅആ} req.teamType:{ആഇഅഌഅആഅഈഇഅഊഋഋഌഊ.ഇഌഈഈഈഈഊഉഊഊഅഉഇഇആ}", OBF_30145.NEC_FAIL_BATTLE_INVALID_TURN_STATE, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1404);
				return;
			}
			if (!OBF_20706() && OBF_26402.OBF_29888 == OBF_11611.OBF_20984.NSI_INVALID)
			{
				OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_10977
				{
					OBF_24480 = OBF_16293
				}, "턴 유닛이 AI가 아닌데 SelectSkillIndex 가 없음", OBF_30145.NEC_FAIL_INVALID_SKILL_INDEX, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1410);
				return;
			}
		}
		OBF_10977 OBF_10978 = new OBF_10977
		{
			OBF_23868 = OBF_5511.OBF_8190
		};
		if (OBF_34030 || OBF_30466.All((OBF_3981 e) => e.OBF_7970))
		{
			OBF_2045(OBF_24331, OBF_10978.OBF_18015);
		}
		OBF_24331.OBF_23456(OBF_10978);
	}

	private void OBF_11426(OBF_2457 OBF_33424, OBF_23416 OBF_24331)
	{
		if (!OBF_27165(OBF_24331.OBF_33114, out var OBF_5511))
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_16235
			{
				OBF_24480 = OBF_16293
			}, $"senderUid:{ഊഉഌഌഇഈഈഉഇഈഊഈഈഅഊ.ഌഊഈഅഌഇഉഊഅഇഈആഇഉഉ}", OBF_30145.NEC_FAIL_INVALID_USER_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1430);
			return;
		}
		if (OBF_5511.OBF_7970)
		{
			OBF_24331.OBF_23456(new OBF_16235
			{
				OBF_24480 = OBF_30145.NEC_OK
			});
			return;
		}
		OBF_5511.OBF_25772(OBF_20577: true);
		OBF_23378(OBF_5511);
		OBF_24331.OBF_23456(new OBF_16235
		{
			OBF_24480 = OBF_30145.NEC_OK
		});
		if (OBF_24929.OBF_9216() && OBF_5682)
		{
			OBF_5511.OBF_19513(OBF_2379: false);
		}
		else if ((OBF_34030 || OBF_30466.All((OBF_3981 e) => e.OBF_7970)) && (OBF_26891() == null || OBF_20706()))
		{
			OBF_2045();
		}
	}

	private void OBF_11426(OBF_31210 OBF_25992, OBF_23416 OBF_24331)
	{
		if (!OBF_27165(OBF_24331.OBF_33114, out var OBF_5511))
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_29992
			{
				OBF_24480 = OBF_16293
			}, $"senderUid:{ഊഉഌഌഇഈഈഉഇഈഊഈഈഅഊ.ഌഊഈഅഌഇഉഊഅഇഈആഇഉഉ}", OBF_30145.NEC_FAIL_INVALID_USER_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1472);
			return;
		}
		OBF_26401 OBF_26402 = OBF_26891();
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_29992
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_BATTLE_TURN_UNIT_NULL, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1479);
			return;
		}
		if (OBF_26402.OBF_16264)
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_29992
			{
				OBF_24480 = OBF_16293
			}, OBF_26402.ToString(), OBF_30145.NEC_FAIL_NOT_AI_UNIT, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1485);
			return;
		}
		if (OBF_5511.OBF_12662 != OBF_26402.OBF_30294)
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_29992
			{
				OBF_24480 = OBF_16293
			}, $"teamType:{ആഇഅഌഅആഅഈഇഅഊഋഋഌഊ.ഇഌഈഈഈഈഊഉഊഊഅഉഇഇആ} casterTeamType:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഌഅആഇഇഊഋഌഉഅഋആഊഅആ}", OBF_30145.NEC_FAIL_INVALID_TEAM_TYPE, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1491);
			return;
		}
		if (OBF_25992.OBF_18013 < OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK || OBF_25992.OBF_18013 > OBF_11611.OBF_20984.NSI_SKILL_3_HYPER)
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_29992
			{
				OBF_24480 = OBF_16293
			}, $"skillIndex:{ഋഅആഈഉആഅഉഊഌഈഅഅആഊ.ഉആഇഈഌഇഌഌഇഋഇഇഈഈഊ}", OBF_30145.NEC_FAIL_INVALID_SKILL_INDEX, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1498);
			return;
		}
		OBF_4283 OBF_4284 = OBF_26402.OBF_29311(OBF_25992.OBF_18013);
		if (OBF_4284 == null)
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_29992
			{
				OBF_24480 = OBF_16293
			}, $"skillIndex:{ഋഅആഈഉആഅഉഊഌഈഅഅആഊ.ഉആഇഈഌഇഌഌഇഋഇഇഈഈഊ}", OBF_30145.NEC_FAIL_INVALID_SKILL_INDEX, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1505);
			return;
		}
		OBF_30145 OBF_24480 = OBF_26402.OBF_10902(OBF_25992.OBF_18013);
		if (OBF_24480.OBF_6806())
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_29992
			{
				OBF_24480 = OBF_16293
			}, OBF_26402.ToString(), OBF_24480, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1512);
			return;
		}
		OBF_26401 OBF_26403 = null;
		switch (OBF_4284.OBF_6025)
		{
		case OBF_11611.OBF_12139.NSTT_ALLY_ALL:
		case OBF_11611.OBF_12139.NSTT_ENEMY_ALL:
			if (OBF_25992.OBF_12733 > 0)
			{
				OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_29992
				{
					OBF_24480 = OBF_16293
				}, $"targetType:{അഌഌഇഋഉഈഇഋഋഊഋഉഅഇ2.ആഈആഇഉഈഅഇഉഇഅഌഅഉഈ} req.targetObjectId:{ഋഅആഈഉആഅഉഊഌഈഅഅആഊ.ഇഌഉഈആഅഇഌഇഇഊആഅഇഈ}", OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1523);
				return;
			}
			break;
		case OBF_11611.OBF_12139.NSTT_ALLY_ONE:
		case OBF_11611.OBF_12139.NSTT_ENEMY_ONE:
			OBF_26403 = OBF_21373(OBF_25992.OBF_12733);
			if (OBF_26403 == null)
			{
				OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_29992
				{
					OBF_24480 = OBF_16293
				}, $"targetType:{അഌഌഇഋഉഈഇഋഋഊഋഉഅഇ2.ആഈആഇഉഈഅഇഉഇഅഌഅഉഈ} req.targetObjectId:{ഋഅആഈഉആഅഉഊഌഈഅഅആഊ.ഇഌഉഈആഅഇഌഇഇഊആഅഇഈ}", OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1534);
				return;
			}
			if (OBF_4284.OBF_6025 == OBF_11611.OBF_12139.NSTT_ENEMY_ONE && OBF_26403.OBF_30043.OBF_18206(OBF_11552.Hide) && !OBF_26402.OBF_30043.OBF_18206(OBF_11552.HideDetect) && !OBF_31901(OBF_26403.OBF_30294).OBF_26453())
			{
				OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_29992
				{
					OBF_24480 = OBF_16293
				}, OBF_26402.ToString(), OBF_30145.NEC_FAIL_HIDE_TARGET, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1544);
				return;
			}
			break;
		case OBF_11611.OBF_12139.NSTT_MYSELF:
			OBF_26403 = OBF_26402;
			break;
		case OBF_11611.OBF_12139.NSTT_ALLY_ONE_NOT_SELF:
			OBF_26403 = OBF_21373(OBF_25992.OBF_12733);
			if (OBF_26403 == null)
			{
				OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_29992
				{
					OBF_24480 = OBF_16293
				}, $"targetType:{അഌഌഇഋഉഈഇഋഋഊഋഉഅഇ2.ആഈആഇഉഈഅഇഉഇഅഌഅഉഈ} req.targetObjectId:{ഋഅആഈഉആഅഉഊഌഈഅഅആഊ.ഇഌഉഈആഅഇഌഇഇഊആഅഇഈ}", OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1558);
				return;
			}
			if (OBF_26402 == OBF_26403)
			{
				OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_29992
				{
					OBF_24480 = OBF_16293
				}, $"targetType:{അഌഌഇഋഉഈഇഋഋഊഋഉഅഇ2.ആഈആഇഉഈഅഇഉഇഅഌഅഉഈ} req.targetObjectId:{ഋഅആഈഉആഅഉഊഌഈഅഅആഊ.ഇഌഉഈആഅഇഌഇഇഊആഅഇഈ} caster.ObjectId:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}", OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1564);
				return;
			}
			break;
		}
		OBF_18560.WriteLine($"유저가 스킬 설정을 조정했습니다. 공격자:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ} 스킬인덱스:{ഋഅആഈഉആഅഉഊഌഈഅഅആഊ.ഉആഇഈഌഇഌഌഇഋഇഇഈഈഊ} 타겟:{ഋഅആഈഉആഅഉഊഌഈഅഅആഊ.ഇഌഉഈആഅഇഌഇഇഊആഅഇഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1571);
		short OBF_12733 = OBF_26403?.OBF_17789 ?? 0;
		OBF_26402.OBF_16123(OBF_25992.OBF_18013);
		OBF_26402.OBF_32095(OBF_12733);
		OBF_24331.OBF_23456(new OBF_29992
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_18013 = OBF_25992.OBF_18013,
			OBF_12733 = OBF_12733
		});
		if (OBF_24929.OBF_9216())
		{
			OBF_15940.OBF_24456(new OBF_27075
			{
				OBF_18013 = OBF_25992.OBF_18013,
				OBF_12733 = OBF_12733
			}, OBF_24331.OBF_33114);
		}
	}

	private void OBF_11426(OBF_23666 OBF_33424, OBF_23416 OBF_24331)
	{
		if (!OBF_16270.OBF_19669)
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_1238
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_BATTLE_SPEED2X_DIABLED, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1598);
		}
		else
		{
			OBF_29783 = OBF_33424.OBF_10402;
			OBF_24331.OBF_23456(new OBF_1238
			{
				OBF_24480 = OBF_30145.NEC_OK,
				OBF_10402 = OBF_29783
			});
		}
	}

	private void OBF_11426(OBF_26866 OBF_33424, OBF_23416 OBF_24331)
	{
		if (!OBF_16270.OBF_29418)
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_27571
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_BATTLE_AUTO_DIABLED, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1617);
			return;
		}
		if (!OBF_27165(OBF_24331.OBF_33114, out var OBF_5511))
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_27571
			{
				OBF_24480 = OBF_16293
			}, $"senderUid:{ഊഉഌഌഇഈഈഉഇഈഊഈഈഅഊ.ഌഊഈഅഌഇഉഊഅഇഈആഇഉഉ}", OBF_30145.NEC_FAIL_INVALID_USER_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1623);
			return;
		}
		OBF_5511.OBF_8190 = OBF_33424.OBF_23868;
		OBF_24331.OBF_23456(new OBF_27571
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_23868 = OBF_5511.OBF_8190
		});
		if (OBF_30466.All((OBF_3981 e) => e.OBF_7970) && OBF_20706())
		{
			OBF_2045();
		}
	}

	private void OBF_11426(OBF_27287 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_17244 OBF_17245 = new OBF_17244();
		if (!OBF_16270.OBF_16779)
		{
			OBF_17245.OBF_24480 = OBF_30145.NEC_FAIL_BATTLE_DISABLED_SKIP;
			OBF_24331.OBF_23456(OBF_17245);
			return;
		}
		if (OBF_34030)
		{
			OBF_17245.OBF_24480 = OBF_30145.NEC_FAIL_BATTLE_ALREADY_SKIP;
			OBF_24331.OBF_23456(OBF_17245);
			return;
		}
		OBF_34030 = true;
		OBF_17245.OBF_24480 = OBF_30145.NEC_OK;
		OBF_24331.OBF_23456(OBF_17245);
		OBF_2045();
		while (OBF_8643 != OBF_8099.Result)
		{
			if (!OBF_2045())
			{
				Log.Error("Skip ProcessTurn overflow", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1671);
				break;
			}
		}
	}

	private void OBF_11426(OBF_19514 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_26891();
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_23456(new OBF_8241
			{
				OBF_24480 = OBF_30145.NEC_FAIL_BATTLE_TURN_UNIT_NULL
			});
			return;
		}
		if (OBF_26402.OBF_8846 == null)
		{
			OBF_24331.OBF_23456(new OBF_8241
			{
				OBF_24480 = OBF_30145.NEC_FAIL_BATTLE_DO_NOT_HAVE_NOVA_BURST_UNIT
			});
			return;
		}
		if (OBF_26402.OBF_16264)
		{
			OBF_24331.OBF_23456(new OBF_8241
			{
				OBF_24480 = OBF_30145.NEC_FAIL_NOT_AI_UNIT
			});
			return;
		}
		if (this.OBF_3408() && OBF_26402.OBF_30294 != OBF_3715.Ateam)
		{
			OBF_24331.OBF_23456(new OBF_8241
			{
				OBF_24480 = OBF_30145.NEC_FAIL_INVALID_TEAM_TYPE
			});
			return;
		}
		OBF_3981 OBF_3982 = OBF_2011(OBF_26402.OBF_30294);
		if (OBF_3982.OBF_28478 < OBF_26925.OBF_20393.OBF_14359.OBF_31488)
		{
			OBF_24331.OBF_23456(new OBF_8241
			{
				OBF_24480 = OBF_30145.NEC_FAIL_BATTLE_NOVA_FORCE_NOT_ENOUGH
			});
			return;
		}
		if (OBF_26402.OBF_32529().OBF_6806())
		{
			OBF_24331.OBF_23456(new OBF_8241
			{
				OBF_24480 = OBF_30145.NEC_FAIL_BATTLE_NOVA_BURST_CC_STATE
			});
			return;
		}
		if (OBF_26402.OBF_8846.OBF_1295 >= 1)
		{
			OBF_24331.OBF_23456(new OBF_8241
			{
				OBF_24480 = OBF_30145.NEC_FAIL_BATTLE_NOVA_BURST_LEVEL_MAX
			});
			return;
		}
		int num = OBF_26925.OBF_20393.OBF_14359.OBF_31488;
		if (num > 0)
		{
			OBF_3982.OBF_3706(num);
			OBF_26402.OBF_8846.OBF_20030();
			if (OBF_26402.OBF_8846.OBF_17136.OBF_8664.OBF_14934.Count > 0)
			{
				OBF_27912(OBF_26402);
			}
		}
		OBF_24331.OBF_23456(new OBF_8241
		{
			OBF_24480 = OBF_30145.NEC_OK
		});
		OBF_24456(new OBF_20737
		{
			OBF_2821 = OBF_26402.OBF_17789,
			OBF_13459 = OBF_26402.OBF_8846.OBF_1295,
			OBF_33936 = ((OBF_26402.OBF_8846.OBF_17136.OBF_8664.OBF_14934.Count > 0) ? OBF_14818.OBF_7722() : null),
			OBF_0011 = ((OBF_26402.OBF_8846.OBF_17136.OBF_8664.OBF_14934.Count > 0) ? OBF_31016.OBF_7722() : null)
		});
		OBF_14534(OBF_11611.OBF_3153.OnAfterNovaBurstActive);
		if (OBF_18015.Count > 0)
		{
			OBF_30052();
		}
	}

	private void OBF_11426(OBF_18153 OBF_33424, OBF_23416 OBF_24331)
	{
		if (OBF_1423.Any((OBF_26126 e) => e is OBF_2798))
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_5081
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_BATTLE_ALREADY_HAVE_BREAK_SKILL_INJECTOR, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1791);
			return;
		}
		OBF_3981 OBF_3982 = OBF_2011(OBF_33424.OBF_6752);
		OBF_26401 OBF_26402 = OBF_26891();
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_5081
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_BATTLE_TURN_UNIT_NULL, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1799);
			return;
		}
		OBF_30145 OBF_24480 = OBF_3982.OBF_9028(OBF_26402);
		if (OBF_24480.OBF_6806())
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_5081
			{
				OBF_24480 = OBF_16293
			}, OBF_24480, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost.cs", 1806);
			return;
		}
		OBF_24331.OBF_23456(new OBF_5081
		{
			OBF_24480 = OBF_30145.NEC_OK
		});
		OBF_6546(OBF_26402, OBF_29845: false);
		OBF_14534(OBF_11611.OBF_3153.OnAfterOrbitalSkill);
		if (OBF_18015.Count > 0)
		{
			OBF_30052();
		}
	}

	private void OBF_11426(OBF_26981 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_24175 OBF_24176 = new OBF_24175();
		if (this.OBF_15928())
		{
			OBF_24176.OBF_24480 = OBF_30145.NEC_FAIL_BATTLE_CHEAT_IMMORTAL;
			OBF_24176.OBF_16718 = OBF_18736.Disable;
			OBF_24331.OBF_23456(OBF_24176);
			return;
		}
		int num = (int)OBF_34395;
		num++;
		if (num >= EnumUtil<OBF_18736>.Count)
		{
			num = 0;
		}
		OBF_34395 = (OBF_18736)num;
		bool flag;
		switch (OBF_34395)
		{
		case OBF_18736.Disable:
			flag = false;
			break;
		case OBF_18736.TeamA:
		case OBF_18736.All:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		bool OBF_23024 = flag;
		switch (OBF_34395)
		{
		case OBF_18736.Disable:
		case OBF_18736.TeamA:
			flag = false;
			break;
		case OBF_18736.All:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		bool OBF_23025 = flag;
		foreach (OBF_26401 item in OBF_14818.OBF_17693)
		{
			item.OBF_1956.OBF_23024 = OBF_23024;
		}
		foreach (OBF_26401 item2 in OBF_31016.OBF_17693)
		{
			item2.OBF_1956.OBF_23024 = OBF_23025;
		}
		OBF_21798(OBF_34395 switch
		{
			OBF_18736.Disable => "불사 치트 비활성화 상태입니다.", 
			OBF_18736.TeamA => "치트 아군 불사 상태입니다.", 
			OBF_18736.All => "치트 모두 불사 상태입니다.", 
			_ => "알 수 없는 상태 입니다.", 
		});
		OBF_24176.OBF_24480 = OBF_30145.NEC_OK;
		OBF_24176.OBF_16718 = OBF_34395;
		OBF_24331.OBF_23456(OBF_24176);
	}

	private void OBF_11426(OBF_25209 OBF_33424, OBF_23416 OBF_24331)
	{
		if (!OBF_14818.OBF_17693.Any())
		{
			OBF_24331.OBF_23456(new OBF_28358
			{
				OBF_24480 = OBF_30145.NEC_FAIL_BATTLE_CHEAT_MAX_STAT
			});
			return;
		}
		bool OBF_18930 = OBF_14818.OBF_17693.First().OBF_1956.OBF_18930;
		foreach (OBF_26401 item in OBF_14818.OBF_17693)
		{
			item.OBF_31603(!OBF_18930);
		}
		string OBF_26566 = (OBF_14818.OBF_17693.First().OBF_1956.OBF_18930 ? "무적 치트 활성화 상태입니다." : "무적 치트 비활성화 상태입니다.");
		OBF_21798(OBF_26566);
		OBF_24331.OBF_23456(new OBF_28358
		{
			OBF_24480 = OBF_30145.NEC_OK
		});
	}

	private void OBF_11426(OBF_11125 OBF_33424, OBF_23416 OBF_24331)
	{
		using IEnumerator<OBF_26126> enumerator = OBF_21605.GetEnumerator();
		while (enumerator.MoveNext() && !enumerator.Current.OBF_11426(OBF_33424, OBF_24331, this))
		{
		}
	}

	private void OBF_11426(OBF_4908 OBF_25992, OBF_23416 OBF_24331)
	{
		OBF_13178.OBF_20357 = OBF_25992.OBF_26861;
		OBF_24331.OBF_23456(new OBF_12821
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_9576 = OBF_13178.OBF_18029.ToList()
		});
	}

	private void OBF_11426(OBF_26826 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_24661(OBF_33424.OBF_12733);
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_1350
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 25);
			return;
		}
		if (OBF_33424.OBF_18013 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			if (OBF_33424.OBF_20964)
			{
				OBF_26402.OBF_29020();
			}
			else
			{
				OBF_26402.OBF_3640();
			}
		}
		else if (OBF_33424.OBF_20964)
		{
			OBF_26402.OBF_28396(OBF_33424.OBF_18013);
		}
		else
		{
			OBF_26402.OBF_12774(OBF_33424.OBF_18013);
		}
		OBF_24331.OBF_23456(new OBF_1350
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_28809 = OBF_26402.OBF_7722()
		});
	}

	private void OBF_11426(OBF_24536 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_24661(OBF_33424.OBF_12733);
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_0811
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 66);
			return;
		}
		if (OBF_26402.OBF_8462())
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_0811
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_BATTLE_CHEAT_COMMON_FAIL, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 77);
			return;
		}
		foreach (OBF_26401 item in OBF_19136())
		{
			item.OBF_2308.OBF_20695.OBF_28479();
			item.OBF_29795.OBF_28002((int)((float)item.OBF_29795.OBF_15541 * 0.5f));
		}
		OBF_26402.OBF_29795.OBF_28002(10000);
		OBF_19136().FirstOrDefault(delegate(OBF_26401 unit)
		{
			OBF_25477? obj = unit.OBF_8846;
			return obj != null && obj.OBF_1295 > 0;
		})?.OBF_8846?.OBF_21815();
		OBF_26942(0);
		if (OBF_18659(OBF_20751: false))
		{
			OBF_4539();
		}
		OBF_30052();
		OBF_24331.OBF_23456(new OBF_0811
		{
			OBF_24480 = OBF_30145.NEC_OK
		});
	}

	private void OBF_11426(OBF_6389 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_24661(OBF_33424.OBF_12733);
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_29907
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 120);
			return;
		}
		if (OBF_33424.OBF_9944 > 0)
		{
			OBF_26402.OBF_29795.OBF_6552(OBF_33424.OBF_9944);
		}
		else
		{
			OBF_22222(OBF_26402);
			OBF_26402.OBF_23839(OBF_33897);
			OBF_15812(OBF_26402.OBF_17789);
			OBF_10777(new OBF_18125
			{
				OBF_14338 = OBF_27413.UnitDead,
				OBF_27070 = new OBF_6282
				{
					OBF_11841 = OBF_26402.OBF_17789,
					OBF_28809 = OBF_26402.OBF_7722()
				}
			});
			OBF_13178.OBF_3335(this);
			OBF_30052();
		}
		OBF_24331.OBF_23456(new OBF_29907
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_28809 = OBF_26402.OBF_7722()
		});
	}

	private void OBF_11426(OBF_2810 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_24661(OBF_33424.OBF_12733);
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_4453
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 163);
		}
		else
		{
			OBF_26402.OBF_1956.DeepCopyFrom<OBF_22986>(OBF_33424.OBF_26577);
			OBF_24331.OBF_23456(new OBF_4453
			{
				OBF_24480 = OBF_30145.NEC_OK,
				OBF_12733 = OBF_26402.OBF_17789,
				OBF_26577 = OBF_26402.OBF_1956
			});
		}
	}

	private void OBF_11426(OBF_20555 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_3981 OBF_3982 = OBF_2011(OBF_33424.OBF_24415);
		OBF_24418 OBF_24419 = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_24418>>().OBF_10454(OBF_33424.OBF_16169.OBF_24951);
		if (OBF_24419 == null)
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_17218
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_INVALID_UNIT_ID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 187);
			return;
		}
		OBF_31851 OBF_31852 = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_31851>>().OBF_10454(OBF_33424.OBF_16169.OBF_20072);
		if (OBF_31852 == null)
		{
			OBF_31852 = OBF_24419.OBF_4382;
		}
		List<OBF_7099> list = new List<OBF_7099>();
		global::OBF_23658<OBF_25259> instance = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_25259>>();
		foreach (OBF_11784 item in OBF_33424.OBF_3892)
		{
			OBF_25259 OBF_25260 = instance.OBF_10454(item.OBF_26820);
			if (OBF_25260 != null)
			{
				list.Add(new OBF_7099
				{
					OBF_18220 = OBF_25260.OBF_18006,
					OBF_3389 = item.OBF_3389
				});
			}
		}
		OBF_26401 OBF_26402 = new OBF_26401(this, OBF_24419, OBF_31852, OBF_33424.OBF_16169, OBF_33424.OBF_24415, OBF_33424.OBF_13677, OBF_33424.OBF_4891, OBF_33424.OBF_17058, OBF_33424.OBF_25819, OBF_0456: false, 0, list);
		if (!OBF_3982.OBF_33864(this, OBF_26402))
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_17218
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_BATTLE_CHEAT_COMMON_FAIL, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 229);
			return;
		}
		OBF_13178.OBF_3335(this);
		OBF_30052();
		OBF_24331.OBF_23456(new OBF_17218
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_13677 = OBF_33424.OBF_13677,
			OBF_34516 = OBF_26402.OBF_23089()
		});
	}

	private void OBF_11426(OBF_30756 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_24661(OBF_33424.OBF_11841);
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_14511
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 251);
			return;
		}
		OBF_26402.OBF_23648(OBF_33424.OBF_27137);
		OBF_26402.OBF_1654();
		OBF_26402.OBF_13352();
		OBF_24331.OBF_23456(new OBF_14511
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_11841 = OBF_33424.OBF_11841,
			OBF_34516 = OBF_26402.OBF_23089(),
			OBF_7907 = OBF_26402.OBF_7722()
		});
	}

	private void OBF_11426(OBF_14631 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_24661(OBF_33424.OBF_11841);
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_13561
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 275);
			return;
		}
		OBF_26402.OBF_23010(OBF_33424.OBF_17769);
		OBF_26402.OBF_1654();
		OBF_26402.OBF_13352();
		OBF_24331.OBF_23456(new OBF_13561
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_11841 = OBF_33424.OBF_11841,
			OBF_34516 = OBF_26402.OBF_23089(),
			OBF_7907 = OBF_26402.OBF_7722()
		});
	}

	private void OBF_11426(OBF_24885 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_24661(OBF_33424.OBF_11841);
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_30603
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 299);
			return;
		}
		OBF_26402.OBF_2732(OBF_33424.OBF_18013, OBF_33424.OBF_5708);
		OBF_26402.OBF_1654();
		OBF_26402.OBF_13352();
		OBF_24331.OBF_23456(new OBF_30603
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_11841 = OBF_33424.OBF_11841,
			OBF_34516 = OBF_26402.OBF_23089(),
			OBF_7907 = OBF_26402.OBF_7722()
		});
	}

	private void OBF_11426(OBF_32817 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_24661(OBF_33424.OBF_11841);
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_14859
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 323);
			return;
		}
		OBF_26402.OBF_4929(OBF_33424.OBF_11558);
		OBF_26402.OBF_1654();
		OBF_26402.OBF_29795.OBF_6552(OBF_26402.OBF_2758());
		OBF_24331.OBF_23456(new OBF_14859
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_11841 = OBF_33424.OBF_11841,
			OBF_34516 = OBF_26402.OBF_23089(),
			OBF_7907 = OBF_26402.OBF_7722()
		});
	}

	private void OBF_11426(OBF_32405 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_24661(OBF_33424.OBF_11841);
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_26548
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 347);
			return;
		}
		for (int num = 0; num < OBF_33424.OBF_32621.OBF_26113.Count; num++)
		{
			OBF_11611.OBF_18829 OBF_26324 = (OBF_11611.OBF_18829)num;
			int OBF_20577 = OBF_33424.OBF_32621.OBF_26113[num];
			OBF_26402.OBF_13679.OBF_30891(OBF_26324, OBF_20577);
		}
		OBF_26402.OBF_1654();
		OBF_26402.OBF_29795.OBF_6552(OBF_26402.OBF_2758());
		OBF_24331.OBF_23456(new OBF_26548
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_11841 = OBF_33424.OBF_11841,
			OBF_34516 = OBF_26402.OBF_23089(),
			OBF_7907 = OBF_26402.OBF_7722()
		});
	}

	private void OBF_11426(OBF_34170 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_24661(OBF_33424.OBF_11841);
		OBF_26401 OBF_26403 = OBF_24661(OBF_33424.OBF_30959);
		if (OBF_26402 == null || OBF_26403 == null)
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_12292
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 378);
			return;
		}
		OBF_7296 OBF_7297 = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_7296>>().OBF_10454(OBF_33424.OBF_14503);
		if (OBF_7297 == null || OBF_7297.OBF_30131 == null)
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_12292
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_BATTLE_CHEAT_COMMON_FAIL, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 387);
			return;
		}
		if (OBF_7297.OBF_30131.OBF_25566 && !OBF_26402.OBF_28122(OBF_26403))
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_12292
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_BATTLE_CHEAT_COMMON_FAIL, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 393);
			return;
		}
		OBF_29274 OBF_7939 = new OBF_29274(OBF_7297).OBF_6408(OBF_3825: true).OBF_29004(OBF_11611.OBF_9158.NSEAT_INSTANT);
		OBF_26402.OBF_2308.OBF_32642(OBF_26403, OBF_7939);
		OBF_26402.OBF_13352();
		OBF_24331.OBF_23456(new OBF_12292
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_11841 = OBF_33424.OBF_11841,
			OBF_7907 = OBF_26402.OBF_7722()
		});
		OBF_26402.OBF_2308.OBF_31878(OBF_0173);
	}

	private void OBF_11426(OBF_5446 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_24661(OBF_33424.OBF_11841);
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_15973
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 421);
			return;
		}
		OBF_26402.OBF_2308.OBF_14297(OBF_33424.OBF_15830, OBF_6720: true);
		OBF_26402.OBF_11878(OBF_11611.OBF_9158.NSEAT_INVALID);
		OBF_26402.OBF_13352();
		OBF_24331.OBF_23456(new OBF_15973
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_11841 = OBF_33424.OBF_11841,
			OBF_7907 = OBF_26402.OBF_7722()
		});
		OBF_26402.OBF_2308.OBF_31878(OBF_0173);
	}

	private void OBF_11426(OBF_5685 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_16923(OBF_33424.OBF_15196);
		OBF_24331.OBF_23456(new OBF_32390
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_21454 = OBF_32958()
		});
	}

	private void OBF_11426(OBF_7383 OBF_33424, OBF_23416 OBF_24331)
	{
		List<OBF_7099> list = new List<OBF_7099>();
		global::OBF_23658<OBF_25259> instance = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_25259>>();
		foreach (OBF_11784 item in OBF_33424.OBF_3892)
		{
			OBF_25259 OBF_25260 = instance.OBF_10454(item.OBF_26820);
			if (OBF_25260 != null)
			{
				list.Add(new OBF_7099
				{
					OBF_18220 = OBF_25260.OBF_18006,
					OBF_3389 = item.OBF_3389
				});
			}
		}
		foreach (OBF_26401 item2 in OBF_14818.OBF_17693)
		{
			item2.OBF_2543(list);
			item2.OBF_1654();
		}
		OBF_24398 OBF_24399 = new OBF_24398
		{
			OBF_24480 = OBF_30145.NEC_OK
		};
		foreach (OBF_26401 item3 in OBF_19136())
		{
			item3.OBF_13352();
			OBF_24399.OBF_34516.Add(item3.OBF_23089());
			OBF_24399.OBF_7907.Add(item3.OBF_7722());
		}
		OBF_24399.OBF_16741 = OBF_23089();
		OBF_24331.OBF_23456(OBF_24399);
	}

	private void OBF_11426(OBF_32231 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_24661(OBF_33424.OBF_11841);
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_25699
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 494);
		}
		else
		{
			OBF_26402.OBF_22121.OBF_0775(OBF_33424.OBF_20131);
			OBF_24331.OBF_23456(new OBF_25699
			{
				OBF_24480 = OBF_30145.NEC_OK,
				OBF_11841 = OBF_33424.OBF_11841,
				OBF_7907 = OBF_26402.OBF_7722()
			});
		}
	}

	private void OBF_11426(OBF_11739 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_24661(OBF_33424.OBF_11841);
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_5605((OBF_30145 OBF_16293) => new OBF_2195
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 515);
			return;
		}
		OBF_3981 OBF_3982 = OBF_2011(OBF_26402.OBF_30294);
		OBF_3982.OBF_5039(OBF_33424.OBF_33828);
		OBF_24331.OBF_23456(new OBF_2195
		{
			OBF_24480 = OBF_30145.NEC_OK,
			OBF_7907 = OBF_26402.OBF_7722(),
			OBF_33828 = OBF_3982.OBF_28478
		});
	}

	private void OBF_11426(OBF_28748 OBF_33424, OBF_23416 OBF_24331)
	{
		if (OBF_2011(OBF_33424.OBF_6752)?.OBF_5075 == null)
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_5681
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_TARGET_UID, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 537);
		}
		else
		{
			OBF_24331.OBF_23456(new OBF_5681
			{
				OBF_24480 = OBF_30145.NEC_OK
			});
			OBF_6546(OBF_26891(), OBF_29845: false);
		}
	}

	private void OBF_11426(OBF_12198 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_3981 OBF_3982 = OBF_2011(OBF_33424.OBF_24415);
		if (!OBF_3982.OBF_29300(OBF_33424.OBF_3614))
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_22625
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_BATTLE_CHEAT_COMMON_FAIL, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 556);
		}
		else
		{
			OBF_24331.OBF_23456(new OBF_22625
			{
				OBF_24415 = OBF_3982.OBF_12662,
				OBF_31622 = OBF_3982.OBF_9425
			});
		}
	}

	private void OBF_11426(OBF_19042 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_3981 OBF_3982 = OBF_2011(OBF_33424.OBF_24415);
		if (!OBF_3982.OBF_26188(OBF_33424.OBF_2340))
		{
			OBF_24331.OBF_4936((OBF_30145 OBF_16293) => new OBF_31755
			{
				OBF_24480 = OBF_16293
			}, OBF_30145.NEC_FAIL_BATTLE_CHEAT_COMMON_FAIL, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_Dev.cs", 574);
		}
		else
		{
			OBF_24331.OBF_23456(new OBF_31755
			{
				OBF_24415 = OBF_3982.OBF_12662,
				OBF_2340 = OBF_3982.OBF_5075.OBF_31716.OBF_5708
			});
		}
	}

	private void OBF_11426(OBF_6985 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_3981 OBF_3982 = OBF_2011(OBF_33424.OBF_24415);
		OBF_30145 OBF_24480 = OBF_3982.OBF_25057(OBF_33424.OBF_32351, OBF_33424.OBF_2340);
		OBF_24331.OBF_23456(new OBF_10296
		{
			OBF_24480 = OBF_24480,
			OBF_24415 = OBF_3982.OBF_12662,
			OBF_21717 = OBF_3982.OBF_5075?.OBF_23089()
		});
	}

	private void OBF_11426(OBF_27432 OBF_33424, OBF_23416 OBF_24331)
	{
		OBF_26401 OBF_26402 = OBF_14818.OBF_17693.FirstOrDefault((OBF_26401 x) => x.OBF_17789 == OBF_33424.OBF_12733);
		if (OBF_26402 == null)
		{
			OBF_24331.OBF_23456(new OBF_21504
			{
				OBF_24480 = OBF_30145.NEC_FAIL_BATTLE_CHEAT_COMMON_FAIL
			});
		}
		List<OBF_7099> list = new List<OBF_7099>();
		global::OBF_23658<OBF_25259> instance = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_25259>>();
		foreach (OBF_11784 item in OBF_33424.OBF_3892)
		{
			OBF_25259 OBF_25260 = instance.OBF_10454(item.OBF_26820);
			if (OBF_25260 != null)
			{
				list.Add(new OBF_7099
				{
					OBF_18220 = OBF_25260.OBF_18006,
					OBF_3389 = item.OBF_3389
				});
			}
		}
		foreach (OBF_26401 item2 in OBF_14818.OBF_17693)
		{
			item2.OBF_1206(item2 == OBF_26402);
		}
		foreach (OBF_26401 item3 in OBF_14818.OBF_17693)
		{
			item3.OBF_2543(list);
			item3.OBF_1654();
		}
		OBF_21504 OBF_21505 = new OBF_21504
		{
			OBF_24480 = OBF_30145.NEC_OK
		};
		foreach (OBF_26401 item4 in OBF_19136())
		{
			item4.OBF_13352();
			OBF_21505.OBF_34516.Add(item4.OBF_23089());
			OBF_21505.OBF_7907.Add(item4.OBF_7722());
		}
		OBF_21505.OBF_16741 = OBF_23089();
		OBF_24331.OBF_23456(OBF_21505);
	}

	protected virtual List<OBF_26401> OBF_12543()
	{
		List<OBF_26401> list = new List<OBF_26401>();
		foreach (OBF_26401 item in OBF_4743())
		{
			list.Add(item);
		}
		for (int i = 0; i < list.Count; i++)
		{
			OBF_15812(list[i].OBF_17789);
		}
		return list;
	}

	private static void OBF_0879(OBF_14880 OBF_4462, OBF_11611.OBF_20984 OBF_18013)
	{
		OBF_4462.OBF_29795?.OBF_27344(OBF_18013);
	}

	private void OBF_8640()
	{
		OBF_26401 OBF_26402 = OBF_26891();
		if (OBF_26402 == null)
		{
			Log.Error("ProcessTurn_DoSkill turnUnit is null", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 50);
			return;
		}
		if (OBF_26402.OBF_29888 == OBF_11611.OBF_20984.NSI_INVALID)
		{
			Log.Error($"ProcessTurn_DoSkill SelectSkillIndex is NSI_INVALID. turnUnit:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.അഊഇഉഋആആഇഊഈഅഊഈഇഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 56);
			return;
		}
		OBF_4283 OBF_4284 = OBF_26402.OBF_30945;
		if (OBF_4284 == null)
		{
			Log.Error($"ProcessTurn_DoSkill cant find skillTemplet. turnUnit:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.അഊഇഉഋആആഇഊഈഅഊഈഇഇ} selectedSkill is null", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 63);
			return;
		}
		if (OBF_26402.OBF_0197() && !OBF_26402.OBF_32844 && OBF_26402.OBF_29888 != OBF_11611.OBF_20984.NSI_INVALID && OBF_4284.OBF_29878 == OBF_11611.OBF_22077.NST_ACTIVE)
		{
			OBF_14818.OBF_16570(OBF_26402.OBF_29888);
		}
		OBF_4723 OBF_6201 = OBF_0373.OBF_5031(this, OBF_26402);
		OBF_18560.WriteHead($"일반 공격 시전. 공격자:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2} 타겟objId:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഉഋഇഈഇഈഅഌഉഅഇഈഉഈഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 80);
		OBF_4339(OBF_26402, OBF_16965.NormalAttack, OBF_19541: false, OBF_11611.OBF_20984.NSI_INVALID, OBF_6201);
		OBF_18560.WriteHead($"협공 처리. 공격자:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2} 타겟objId:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഉഋഇഈഇഈഅഌഉഅഇഈഉഈഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 84);
		OBF_26401 OBF_26403 = null;
		if (OBF_26402.OBF_29888 == OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK)
		{
			OBF_26403 = OBF_10842(OBF_26402);
			if (OBF_26403 != null)
			{
				OBF_26403.OBF_16123(OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK);
				OBF_26403.OBF_32095(OBF_26402.OBF_20678);
				OBF_4339(OBF_26403, OBF_16965.CrossAttack);
			}
		}
		OBF_18560.WriteLine();
		if (OBF_26403 == null)
		{
			OBF_18560.WriteLine("- 협공이 발생하지 않았습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 100);
		}
		else
		{
			OBF_18560.WriteLine($"- 협공이 발생했습니다. 협공자:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ3}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 104);
		}
		OBF_18560.WriteHead($"일반 공격에 대한 반격. 공격자:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2} 타겟objId:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഉഋഇഈഇഈഅഌഉഅഇഈഉഈഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 108);
		List<OBF_26401> list = new List<OBF_26401>();
		foreach (OBF_13450 item in OBF_33128.OBF_20859(OBF_16965.NormalAttack))
		{
			OBF_26401 OBF_26404 = item.OBF_19432;
			OBF_26404.OBF_16123(OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK);
			OBF_26404.OBF_32095(item.OBF_24205.OBF_17789);
			OBF_4339(OBF_26404, OBF_16965.RevengeAttack);
			list.Add(OBF_26404);
			if (item.OBF_24205.OBF_8462())
			{
				OBF_18560.WriteLine("- 대상이 이미 죽었습니다. 반격을 종료합니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 120);
				break;
			}
		}
		OBF_18560.WriteLine();
		if (!list.Any())
		{
			OBF_18560.WriteLine("- 반격이 발생하지 않았습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 128);
		}
		else
		{
			OBF_18560.WriteLine(string.Format("- 반격 {0}회 발생. 반격자:{1}", list.Count, string.Join(", ", list.Select((OBF_26401 e) => e.OBF_26877))), "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 132);
		}
		if (OBF_26403 == null)
		{
			OBF_18560.WriteHead("협공에 대한 반격. 협공이 발생하지 않아 건너뜁니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 138);
		}
		else
		{
			OBF_18560.WriteHead($"협공에 대한 반격. 협공자:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ3} 타겟objId:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഉഋഇഈഇഈഅഌഉഅഇഈഉഈഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 142);
			list.Clear();
			foreach (OBF_13450 item2 in OBF_33128.OBF_20859(OBF_16965.CrossAttack))
			{
				OBF_26401 OBF_26405 = item2.OBF_19432;
				OBF_26405.OBF_16123(OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK);
				OBF_26405.OBF_32095(item2.OBF_24205.OBF_17789);
				OBF_4339(OBF_26405, OBF_16965.RevengeAttack);
				list.Add(OBF_26405);
				if (item2.OBF_24205.OBF_8462())
				{
					OBF_18560.WriteLine("- 대상이 이미 죽었습니다. 협공에 대한 반격을 종료합니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 154);
					break;
				}
			}
			if (!list.Any())
			{
				OBF_18560.WriteLine("- 협공에 대한 반격이 발생하지 않았습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 161);
			}
			else
			{
				OBF_18560.WriteLine();
				OBF_18560.WriteLine(string.Format("- 협공 공격에 대한 반격 {0}회 발생. 반격자:{1}", list.Count, string.Join(", ", list.Select((OBF_26401 e) => e.OBF_26877))), "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 166);
			}
		}
		OBF_18560.WriteHead($"반응형 스킬 처리. 예약된 스킬 개수:{ഌഊഈഇഈഊഇഌഇഋഇഇഅഌഅ.ഉഇഅഌഌഈഅഉഊഊഇഋഋഈഋ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 171);
		using (new IDesignLogger.Indentation(OBF_18560))
		{
			bool flag = true;
			int num = 0;
			OBF_14717 OBF_5070;
			while (OBF_33128.OBF_31883(out OBF_5070))
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					OBF_18560.WriteLine();
				}
				if (OBF_5070 == null)
				{
					continue;
				}
				OBF_26401 OBF_26406 = OBF_5070.OBF_10019();
				if (OBF_26406 == null)
				{
					OBF_18560.WriteLine("[" + OBF_5070.OBF_28301.GetDescription() + "] 스킬이 실행되지 못했습니다. skillUnit이 존재하지 않습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 195);
					break;
				}
				if (!OBF_13446(OBF_26406.OBF_30294).OBF_17693.Any())
				{
					OBF_18560.WriteLine("[" + OBF_5070.OBF_28301.GetDescription() + "] 스킬이 실행되지 못했습니다. 살아있는 적 유닛이 없습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 201);
					break;
				}
				if (!OBF_5070.OBF_0462(OBF_28167, this))
				{
					OBF_18560.WriteLine("[" + OBF_5070.OBF_28301.GetDescription() + "] 스킬이 실행되지 못했습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 207);
					if (OBF_5070.OBF_28301 == OBF_16965.ReactAttack)
					{
						OBF_18560.WriteLine($"반응형 스킬 불발로 예약 이력을 초기화합니다. 재 예약이 가능합니다. unit:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ6}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 211);
						OBF_33128.OBF_29426(OBF_26406);
					}
					continue;
				}
				int num2 = 0;
				if (OBF_5070 is OBF_20205 OBF_20206)
				{
					bool flag2 = OBF_20206.OBF_24205.OBF_17789 == OBF_20206.OBF_6189.OBF_17789;
					OBF_11611.OBF_20984 OBF_21336 = OBF_11611.OBF_20984.NSI_INVALID;
					if (flag2)
					{
						OBF_21336 = OBF_20206.OBF_12128;
					}
					num2 = OBF_4339(OBF_26406, OBF_5070.OBF_28301, flag2, OBF_21336);
				}
				else
				{
					num2 = OBF_4339(OBF_26406, OBF_5070.OBF_28301);
				}
				if (OBF_5070.OBF_28301 == OBF_16965.ReactAttack)
				{
					OBF_33128.OBF_5467(null);
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append($"[{ആആഇഊഅഊഉഉഋഇഋഅഌഇഅ.ഋഉഉഉഋആഅഊഌഌഇആഉഌഉ.GetDescription()}] 스킬로 발생한 [{num2}]번 공격에 대한 반격. caster:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ6}");
				if (OBF_5070.OBF_28301 == OBF_16965.ReactAttack)
				{
					stringBuilder.Append($"target:{((ഊഌഅഋഌഅഅഉഌആഇഅആആഋ)ആആഇഊഅഊഉഉഋഇഋഅഌഇഅ).ഈഈഊഉഉഊഇഅഅആഇഈഊആഈ}");
				}
				OBF_18560.WriteHead(stringBuilder.ToString(), "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 247);
				list.Clear();
				foreach (OBF_13450 item3 in OBF_33128.OBF_20859(num2))
				{
					OBF_26401 OBF_26407 = item3.OBF_19432;
					OBF_26407.OBF_16123(OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK);
					OBF_26407.OBF_32095(item3.OBF_24205.OBF_17789);
					OBF_4339(OBF_26407, OBF_16965.RevengeAttack);
					list.Add(OBF_26407);
					if (item3.OBF_24205.OBF_8462())
					{
						OBF_18560.WriteLine($"- [{num2}]대상이 이미 죽었습니다. [{ആആഇഊഅഊഉഉഋഇഋഅഌഇഅ.ഋഉഉഉഋആഅഊഌഌഇആഉഌഉ.GetDescription()}] 스킬에 대한 반격을 종료합니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 261);
						break;
					}
				}
				OBF_18560.WriteLine();
				if (!list.Any())
				{
					OBF_18560.WriteLine($"- [{num2}][{ആആഇഊഅഊഉഉഋഇഋഅഌഇഅ.ഋഉഉഉഋആഅഊഌഌഇആഉഌഉ.GetDescription()}] 스킬에 대한 반격이 발생하지 않았습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 269);
				}
				else
				{
					OBF_18560.WriteLine(string.Format("- [{0}][{1}] 스킬에 대한 반격 {2}회 발생. 반격자:{3}", num2, OBF_5070.OBF_28301.GetDescription(), list.Count, string.Join(", ", list.Select((OBF_26401 e) => e.OBF_26877))), "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 273);
				}
				if (++num <= 10)
				{
					continue;
				}
				OBF_18560.WriteLine($"[{ആആഇഊഅഊഉഉഋഇഋഅഌഇഅ.ഋഉഉഉഋആഅഊഌഌഇആഉഌഉ.GetDescription()}] 스킬 처리 개수가 너무 많습니다. ReactSkillMax:{10}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 278);
				break;
			}
		}
	}

	private bool OBF_6546(OBF_26401 OBF_0648, bool OBF_29845)
	{
		if (OBF_0648 == null)
		{
			Log.Error("[ProcessTurn_DoBreakSkill] turnUnit is null", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 289);
			return false;
		}
		OBF_18560.WriteHead($"브레이크 스킬 시전. 시전 턴 유닛:{അആആആഅഌഌഋആഊഋആഌഌഌ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 293);
		OBF_3981 OBF_3982 = OBF_2011(OBF_0648.OBF_30294);
		OBF_30145 OBF_30146 = OBF_3982.OBF_9028(OBF_0648);
		if (OBF_30146.OBF_6806())
		{
			OBF_18560.WriteHead($"브레이크 스킬을 사용할 수 없습니다. 시전 턴 유닛:{അആആആഅഌഌഋആഊഋആഌഌഌ} result:{ഋഌഌഅഊഈഋഌഇഌഌഋഇഈഋ2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 298);
			if (OBF_29845)
			{
				OBF_9377.OBF_11864(OBF_0648);
				return true;
			}
			return false;
		}
		if (OBF_24929.OBF_9216())
		{
			OBF_3982.OBF_19513(OBF_2379: true);
		}
		OBF_14880 OBF_14881 = OBF_3982.OBF_5075;
		OBF_27177 OBF_27178 = new OBF_27177
		{
			OBF_11841 = OBF_14881.OBF_17789,
			OBF_18013 = OBF_14881.OBF_29888,
			OBF_12733 = OBF_14881.OBF_20678,
			OBF_28301 = OBF_16965.NormalAttack
		};
		int num = OBF_33128.OBF_0641();
		OBF_18560.WriteLine($"[{num}.{ഋഇഈഉഉആഊആഊഈഌഈആഌഅ2.ഋഉഉഉഋആഅഊഌഌഇആഉഌഉ.GetDescription()}] attacker:{ഈഈഉഇഉഈഊഇഇആഈഈഅഈഊ2.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ} skillIndex:{ഈഈഉഇഉഈഊഇഇആഈഈഅഈഊ2.ഋഌഈഊഈഉഊഇഉഊഉആഌഋഋ} stateName:{ഈഈഉഇഉഈഊഇഇആഈഈഅഈഊ2.ഌആഇഋആഌഇഌഉഌഈഉആഉഌ?.ഈഌഊഅഉഇഇഌഇആഅഊഊഅഋ ?? string.Empty}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 325);
		OBF_10777(new OBF_18125
		{
			OBF_14338 = OBF_27413.DoSkill,
			OBF_21624 = OBF_27178
		});
		OBF_3982.OBF_29245();
		OBF_28763(num, OBF_14881, OBF_27178, OBF_27178.OBF_28301, OBF_23150: false, OBF_11611.OBF_20984.NSI_INVALID);
		OBF_4222(num, OBF_14881, OBF_27178);
		OBF_32721(num, OBF_14881, OBF_27178);
		OBF_19059(num, OBF_14881, OBF_27178, OBF_3982.OBF_5075.OBF_17447.OBF_4996);
		OBF_12543();
		if (OBF_18659(OBF_20751: false))
		{
			if (OBF_24929.OBF_9216())
			{
				OBF_3982.OBF_19513(OBF_2379: false);
			}
			OBF_4539();
			OBF_30052();
			return false;
		}
		if (!OBF_13446(OBF_14881.OBF_30294).OBF_21903())
		{
			if (OBF_24929.OBF_9216())
			{
				OBF_3982.OBF_19513(OBF_2379: false);
			}
			OBF_1665();
			OBF_26942(0);
			if (OBF_18659(OBF_20751: false))
			{
				OBF_4539();
				OBF_30052();
				return false;
			}
			OBF_30052();
			return false;
		}
		if (OBF_29845)
		{
			OBF_9377.OBF_11864(OBF_0648);
			return true;
		}
		OBF_30052();
		return true;
	}

	private int OBF_4339(OBF_14880 OBF_4462, OBF_16965 OBF_28301)
	{
		return OBF_4339(OBF_4462, OBF_28301, OBF_19541: false, OBF_11611.OBF_20984.NSI_INVALID, null);
	}

	private int OBF_4339(OBF_14880 OBF_4462, OBF_16965 OBF_28301, bool OBF_19541, OBF_11611.OBF_20984 OBF_21336)
	{
		return OBF_4339(OBF_4462, OBF_28301, OBF_19541, OBF_21336, null);
	}

	private int OBF_4339(OBF_14880 OBF_4462, OBF_16965 OBF_28301, bool OBF_19541, OBF_11611.OBF_20984 OBF_21336, OBF_4723 OBF_6201)
	{
		OBF_27177 OBF_27178 = new OBF_27177
		{
			OBF_11841 = OBF_4462.OBF_17789,
			OBF_18013 = OBF_4462.OBF_29888,
			OBF_12733 = OBF_4462.OBF_20678,
			OBF_28301 = OBF_28301,
			OBF_6201 = OBF_6201
		};
		OBF_33128.OBF_3529();
		int num = OBF_33128.OBF_0641();
		OBF_18560.WriteLine($"[{num}.{ഋഉഉഉഋആഅഊഌഌഇആഉഌഉ.GetDescription()}] 공격자:{ആഅആഌഅഇഇഅഇഋഈആഇഅഋ.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ} skillIndex:{ആഅആഌഅഇഇഅഇഋഈആഇഅഋ.ഋഌഈഊഈഉഊഇഉഊഉആഌഋഋ} stateName:{ആഅആഌഅഇഇഅഇഋഈആഇഅഋ.ഌആഇഋആഌഇഌഉഌഈഉആഉഌ?.ഈഌഊഅഉഇഇഌഇആഅഊഊഅഋ ?? string.Empty}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 412);
		OBF_10777(new OBF_18125
		{
			OBF_14338 = OBF_27413.DoSkill,
			OBF_21624 = OBF_27178
		});
		OBF_28763(num, OBF_4462, OBF_27178, OBF_28301, OBF_19541, OBF_21336);
		OBF_4222(num, OBF_4462, OBF_27178);
		OBF_32721(num, OBF_4462, OBF_27178);
		OBF_19059(num, OBF_4462, OBF_27178, 0);
		OBF_12543();
		return num;
	}

	private void OBF_28763(int OBF_32644, OBF_14880 OBF_4462, OBF_27177 OBF_30129, OBF_16965 OBF_28301, bool OBF_23150, OBF_11611.OBF_20984 OBF_3412)
	{
		OBF_27864 OBF_22692 = new OBF_27864
		{
			OBF_0169 = OBF_32644,
			OBF_22641 = OBF_28301,
			OBF_13686 = OBF_4462.OBF_30945,
			OBF_26301 = OBF_4462.OBF_29888,
			OBF_24205 = OBF_4462,
			OBF_19432 = OBF_4462.OBF_5315(),
			OBF_20716 = OBF_0173,
			OBF_2377 = OBF_23150,
			OBF_3094 = OBF_3412
		};
		OBF_33128.OBF_0374(OBF_22692);
		foreach (OBF_26401 item in OBF_19136())
		{
			item.OBF_13352();
		}
		if ((OBF_28301 == OBF_16965.NormalAttack || OBF_28301 == OBF_16965.ReactAttack) && !OBF_4462.OBF_1956.OBF_32661)
		{
			OBF_4462.OBF_28396(OBF_30129.OBF_18013);
		}
		OBF_4462.OBF_29266(OBF_30129);
		if (OBF_4462 is OBF_26401 OBF_26402)
		{
			OBF_4283 OBF_12034 = OBF_26402.OBF_29680(OBF_30129.OBF_18013);
			OBF_30869 OBF_27548 = new OBF_30869(OBF_26891(), OBF_33128.OBF_17603);
			foreach (OBF_26401 item2 in OBF_19136())
			{
				if (OBF_8041(OBF_11611.OBF_9158.NSEAT_SKILL_START, item2, OBF_27548, out var OBF_23014))
				{
					OBF_18560.WriteLine($"- 반응형 스킬 예약. {ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ}의 {ഋഌഋഌഋഋഇഊഈഉഋഊഋഇഉ.ഉആഇഈഌഇഌഌഇഋഇഇഈഈഊ}의 사용으로 (NSEAT_SKILL_START)시점에 {item2.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ}의 {ഊഇഉഉഅആഅഈആഋഅഈഋഅഈ.അഅഊഋഌഉഊഅഊഊഈഅഉഊഅ}가 예약됩니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 477);
					OBF_33128.OBF_15939(new OBF_25458
					{
						OBF_0169 = 0,
						OBF_17336 = OBF_26402,
						OBF_26521 = item2,
						OBF_14955 = OBF_26402.OBF_20678,
						OBF_1009 = new OBF_23050(OBF_30129.OBF_18013, OBF_12034),
						OBF_4930 = OBF_23014
					});
				}
			}
		}
		OBF_13178.OBF_23061(OBF_4462, OBF_28301);
		OBF_12891(OBF_4462);
		OBF_20837(OBF_11611.OBF_28618.SKILL_START, OBF_30129, null, null);
	}

	private bool OBF_4222(int OBF_32644, OBF_14880 OBF_4462, OBF_27177 OBF_30129)
	{
		OBF_14851 OBF_14851 = default(OBF_14851);
		OBF_14851.caster = OBF_4462;
		OBF_14851.<>4__this = this;
		OBF_32242 OBF_32243 = OBF_14851.caster.OBF_17331();
		if (OBF_32243 == null)
		{
			return false;
		}
		if (!OBF_32243.OBF_32327.Any())
		{
			return true;
		}
		OBF_0879(OBF_14851.caster, OBF_14851.caster.OBF_29888);
		OBF_4283 OBF_4284 = OBF_14851.caster.OBF_30945;
		if (OBF_4284 == null)
		{
			Log.Error($"ProcessTurn_DoSkill_Attack. Cant find SkillTemplet. caster:{ഈഈഈഊഌഇഈഇഈഉഊആഊഊഋ.caster.അഊഇഉഋആആഇഊഈഅഊഈഇഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 518);
			return false;
		}
		List<OBF_26401> list = OBF_11297(OBF_4284, OBF_14851.caster);
		foreach (OBF_26401 item2 in list)
		{
			OBF_30385.OBF_22793(OBF_14851.caster, item2);
			if (OBF_4284.OBF_1309 == OBF_20878.SAT_ATTACK && OBF_4284.OBF_6025.OBF_23086())
			{
				OBF_14851.caster.OBF_19056(item2);
			}
			if (OBF_4284.OBF_6025.OBF_6775())
			{
				OBF_14851.caster.OBF_14350(item2.OBF_17789);
			}
			item2.OBF_33647(OBF_14851.caster.OBF_17789);
		}
		OBF_14851.caster.OBF_32696(OBF_11611.OBF_9158.NSEAT_HIT);
		OBF_13178.OBF_32537(OBF_4284.OBF_6025.OBF_6775() ? 1 : 4, OBF_14851.caster);
		OBF_11158(OBF_11611.OBF_9158.NSEAT_DAMAGE_START, ref OBF_14851);
		for (int i = 0; i < OBF_32243.OBF_18261.Count(); i++)
		{
			foreach (OBF_26401 item3 in list)
			{
				OBF_31737.OBF_17809 OBF_17809 = OBF_32243.OBF_18261.ElementAtOrDefault(i);
				if (OBF_17809 != null)
				{
					OBF_27980 item = OBF_30385.OBF_2998(OBF_14851.caster, item3, OBF_17809, i, OBF_30129);
					OBF_30129.OBF_10827.Add(item);
				}
			}
		}
		OBF_26902(list);
		if (OBF_4284.OBF_1309 == OBF_20878.SAT_ATTACK)
		{
			OBF_14851.caster.OBF_2308?.OBF_19234(OBF_18892.DC_ATTACK);
		}
		OBF_4283? obj = OBF_14851.caster.OBF_30945;
		if (obj != null && obj.OBF_1309 == OBF_20878.SAT_NONATTACK)
		{
			foreach (OBF_26401 item4 in list)
			{
				OBF_33128.OBF_30074(new OBF_5880
				{
					OBF_0169 = OBF_33128.OBF_0169,
					OBF_22641 = OBF_30129.OBF_28301,
					OBF_13686 = (OBF_14851.caster.OBF_30945 ?? null),
					OBF_26301 = OBF_30129.OBF_18013,
					OBF_24205 = OBF_14851.caster,
					OBF_19432 = item4,
					OBF_20716 = OBF_0173,
					OBF_20288 = OBF_30129.OBF_10827.Select((OBF_27980 e) => e.OBF_10484).ToList()
				});
			}
		}
		OBF_11158(OBF_11611.OBF_9158.NSEAT_DAMAGE_END, ref OBF_14851);
		return true;
	}

	private void OBF_32721(int OBF_32644, OBF_14880 OBF_4462, OBF_27177 OBF_30129)
	{
		OBF_31737.OBF_12201 OBF_12201 = OBF_4462.OBF_17331()?.OBF_4020;
		if (OBF_12201 == null)
		{
			return;
		}
		OBF_25854 OBF_25855 = OBF_4462.OBF_30945?.OBF_34355;
		if (OBF_25855 == null)
		{
			Log.Error($"ProcessTurn_DoSkill_Heal. Cant find healTemplet caster:{ആഅആഌഅഇഇഅഇഋഈആഇഅഋ.അഊഇഉഋആആഇഊഈഅഊഈഇഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 624);
			return;
		}
		OBF_0879(OBF_4462, OBF_4462.OBF_29888);
		foreach (OBF_26401 item in OBF_1234(OBF_4462, OBF_12201.OBF_4549).ToList())
		{
			int num = OBF_8665.OBF_18744(this, OBF_25855, OBF_4462, item, OBF_15290: false);
			item.OBF_26934(num);
			OBF_4462.OBF_9073(num);
			OBF_14300 OBF_14301 = new OBF_14300
			{
				OBF_0901 = OBF_12201.OBF_4547(),
				OBF_32576 = OBF_4462.OBF_7722(),
				OBF_7502 = item.OBF_7722(),
				OBF_0545 = num
			};
			OBF_30129.OBF_16876.Add(OBF_14301);
			OBF_13178.OBF_15668(OBF_14301);
			OBF_33128.OBF_30074(new OBF_3593
			{
				OBF_0169 = OBF_32644,
				OBF_22641 = OBF_30129.OBF_28301,
				OBF_13686 = OBF_4462.OBF_30945,
				OBF_26301 = OBF_30129.OBF_18013,
				OBF_24205 = OBF_4462,
				OBF_19432 = item,
				OBF_20716 = OBF_0173
			});
		}
	}

	private void OBF_19059(int OBF_32644, OBF_14880 OBF_4462, OBF_27177 OBF_30129, int OBF_22447)
	{
		OBF_4462.OBF_32696(OBF_11611.OBF_9158.NSEAT_SKILL_END);
		if (OBF_4462 is OBF_26401 OBF_26402)
		{
			OBF_4283 OBF_12034 = OBF_26402.OBF_29680(OBF_30129.OBF_18013);
			IEnumerable<OBF_13450> enumerable = OBF_33128.OBF_18981(OBF_32644);
			OBF_27864 OBF_22692 = OBF_33128.OBF_31238(OBF_32644);
			foreach (OBF_26401 item in OBF_19136())
			{
				foreach (OBF_13450 item2 in enumerable)
				{
					if (OBF_8041(OBF_11611.OBF_9158.NSEAT_SKILL_END, item, new OBF_30869(OBF_26891(), item2, OBF_22692), out var OBF_23014))
					{
						OBF_18560.WriteLine($"- 반응형 스킬 예약. {ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ}의 {ഋഌഋഌഋഋഇഊഈഉഋഊഋഇഉ.ഉആഇഈഌഇഌഌഇഋഇഇഈഈഊ}에 반응해 {item.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ}의 {ഊഇഉഉഅആഅഈആഋഅഈഋഅഈ.അഅഊഋഌഉഊഅഊഊഈഅഉഊഅ}가 예약됩니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 685);
						OBF_33128.OBF_15939(new OBF_25458
						{
							OBF_0169 = 0,
							OBF_17336 = OBF_26402,
							OBF_26521 = item,
							OBF_14955 = OBF_26402.OBF_20678,
							OBF_1009 = new OBF_23050(OBF_30129.OBF_18013, OBF_12034),
							OBF_4930 = OBF_23014
						});
						break;
					}
				}
			}
		}
		OBF_4283? obj = OBF_4462.OBF_30945;
		if (obj != null && obj.OBF_1309 == OBF_20878.SAT_ATTACK)
		{
			if (OBF_30129.OBF_12733 > 0)
			{
				OBF_26401 OBF_26403 = OBF_24661(OBF_30129.OBF_12733);
				if (OBF_26403 != null)
				{
					OBF_15278(OBF_26403.OBF_30294, OBF_26403.OBF_17789);
				}
			}
			else if (OBF_30129.OBF_12733 == 0)
			{
				OBF_15278(OBF_4462.OBF_30294.OBF_23693(), 0);
			}
		}
		OBF_1615(OBF_4462);
		int num = OBF_4462.OBF_30945?.OBF_12075 ?? 0;
		if (num > 0)
		{
			OBF_2011(OBF_4462.OBF_30294).OBF_14645(num);
		}
		if (OBF_22447 > 0)
		{
			OBF_3981 OBF_3982 = OBF_2011(OBF_4462.OBF_30294);
			OBF_3982.OBF_5075.OBF_31660(OBF_22447, OBF_26925.OBF_20393.OBF_18431);
			OBF_26832 OBF_26833 = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_26832>>().OBF_10454(OBF_22447);
			if (OBF_26833 != null)
			{
				OBF_33105(new OBF_2798(OBF_3982.OBF_12662, OBF_26833.OBF_13939));
			}
		}
		OBF_20837(OBF_11611.OBF_28618.SKILL_END, OBF_30129, null, null);
		OBF_13178.OBF_13372(OBF_4462);
		OBF_9321(OBF_4462);
		OBF_20837(OBF_11611.OBF_28618.SKILL_END, OBF_30129, null, null);
	}

	private List<OBF_26401> OBF_11297(OBF_4283 OBF_7978, OBF_14880 OBF_4462)
	{
		OBF_34127 OBF_34127 = default(OBF_34127);
		OBF_34127.skillTemplet = OBF_7978;
		OBF_34127.caster = OBF_4462;
		List<OBF_26401> list = new List<OBF_26401>();
		if (OBF_34127.skillTemplet == null)
		{
			return list;
		}
		OBF_34127.targetType = OBF_34127.skillTemplet.OBF_6025;
		if (OBF_34127.targetType == OBF_11611.OBF_12139.NSTT_INVALID)
		{
			return list;
		}
		if (OBF_34127.targetType == OBF_11611.OBF_12139.NSTT_MYSELF && OBF_34127.caster is OBF_26401 item)
		{
			list.Add(item);
			return list;
		}
		if (OBF_34127.targetType.OBF_6775())
		{
			OBF_26401 OBF_26402 = OBF_24661(OBF_34127.caster.OBF_20678);
			if (OBF_26402 == null && OBF_34127.skillTemplet.OBF_15481)
			{
				OBF_26402 = OBF_11356(OBF_34127.caster.OBF_20678);
				OBF_11356(OBF_34127.caster.OBF_20678);
			}
			if (OBF_9263(OBF_26402, ref OBF_34127))
			{
				list.Add(OBF_26402);
			}
			return OBF_9919(list);
		}
		foreach (OBF_26401 item2 in OBF_19136())
		{
			if (OBF_9263(item2, ref OBF_34127))
			{
				list.Add(item2);
			}
		}
		if (OBF_34127.skillTemplet.OBF_15481)
		{
			foreach (OBF_26401 item3 in OBF_10572())
			{
				if (OBF_9263(item3, ref OBF_34127))
				{
					list.Add(item3);
				}
			}
		}
		return OBF_9919(list);
	}

	private IEnumerable<OBF_26401> OBF_1234(OBF_14880 OBF_4462, OBF_26650 OBF_4102)
	{
		switch (OBF_4102)
		{
		case OBF_26650.NHTT_TARGET:
		{
			OBF_26401 OBF_26403 = OBF_24661(OBF_4462.OBF_20678);
			if (OBF_26403 != null && !OBF_4462.OBF_28122(OBF_26403))
			{
				yield return OBF_26403;
			}
			break;
		}
		case OBF_26650.NHTT_ALL_TEAM:
			foreach (OBF_26401 item in OBF_31901(OBF_4462.OBF_30294).OBF_17693)
			{
				yield return item;
			}
			break;
		case OBF_26650.NHTT_SELF:
			if (OBF_4462 is OBF_26401 OBF_26402)
			{
				yield return OBF_26402;
			}
			break;
		}
	}

	private OBF_26401 OBF_10842(OBF_26401 OBF_4462)
	{
		if (OBF_4462.OBF_20678 <= 0)
		{
			Random random = new Random();
			OBF_26401 OBF_26402 = OBF_13446(OBF_4462.OBF_30294).OBF_17693.OrderBy((OBF_26401 _) => random.NextDouble()).FirstOrDefault();
			if (OBF_26402 == null)
			{
				OBF_18560.WriteLine("타겟 유닛이 지정되지 않아 협공 처리를 건너뜁니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 886);
				return null;
			}
			OBF_18560.WriteLine($"타겟이 지정되지 않아 임의로 선택했습니다: {ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 890);
			OBF_4462.OBF_32095(OBF_26402.OBF_17789);
		}
		OBF_26401 OBF_26403 = OBF_24661(OBF_4462.OBF_20678);
		if (OBF_26403 == null)
		{
			OBF_18560.WriteLine($"[불발] 타겟 유닛을 찾을 수 없습니다. target:{ആഅആഌഅഇഇഅഇഋഈആഇഅഋ.ഉഋഇഈഇഈഅഌഉഅഇഈഉഈഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 897);
			return null;
		}
		if (OBF_26403.OBF_8462())
		{
			OBF_18560.WriteLine($"[불발] 타겟 유닛은 이미 dead 상태입니다. target:{ആഅആഌഅഇഇഅഇഋഈആഇഅഋ.ഉഋഇഈഇഈഅഌഉഅഇഈഉഈഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 903);
			return null;
		}
		OBF_18560.WriteLine($"협공 타겟:{ഋഅഌഋഌഋഅഌഋഌആഈഌഋആ3}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 907);
		foreach (OBF_26401 item in from e in OBF_31901(OBF_4462.OBF_30294).OBF_17693
			where e != OBF_4462
			orderby e.OBF_14897(OBF_11611.OBF_27739.NST_RATE_CROSS_ATTACK) descending
			select e)
		{
			if (item.OBF_22121.OBF_21481())
			{
				OBF_18560.WriteLine($" - 아군 {item} 아머브레이크 상태에서 협공 불가능", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 917);
				continue;
			}
			OBF_30145 OBF_30146 = item.OBF_10902(OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK);
			if (OBF_30146.OBF_6806())
			{
				OBF_18560.WriteLine($" - 아군 {item} 협공 스킬사용 불가능:{ഋഌഌഅഊഈഋഌഇഌഌഋഇഈഋ2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 924);
				continue;
			}
			BasisPointOld basisPointOld = new BasisPointOld(item.OBF_14897(OBF_11611.OBF_27739.NST_RATE_CROSS_ATTACK));
			if (item.OBF_1956.OBF_21579)
			{
				basisPointOld = new BasisPointOld(10000);
				OBF_18560.WriteLine($" - 아군 {item} [치트]에 의해 협공 확률:{basisPointOld} 처리", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 934);
			}
			if (basisPointOld == BasisPointOld.Zero)
			{
				OBF_18560.WriteLine($" - 아군 {item} 협공 확률 없음", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 939);
				continue;
			}
			if (!RandomGenerator.RollDice(basisPointOld.Value, 10000, out var randomNumber))
			{
				OBF_18560.WriteLine($" - 아군 {item} 협공 이벤트 불발. 확률:{basisPointOld}. 랜덤값:{randomNumber}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 945);
				continue;
			}
			OBF_18560.WriteLine($" - 아군 {item} 협공 이벤트 발생. 확률:{basisPointOld}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 949);
			return item;
		}
		return null;
	}

	private bool OBF_8041(OBF_11611.OBF_9158 OBF_8053, OBF_26401 OBF_2465, OBF_30869 OBF_27548, out OBF_23050 OBF_23014)
	{
		IDesignLogger designLogger = OBF_28167;
		foreach (OBF_23050 item in OBF_2465.OBF_24080())
		{
			OBF_0221 OBF_0222 = item.OBF_17447.OBF_8540;
			if (OBF_0222 == null || !OBF_0222.OBF_17767(OBF_8053) || !OBF_25867.OBF_3709(OBF_2465, in OBF_27548, OBF_0222))
			{
				continue;
			}
			if (OBF_33128.OBF_9213(OBF_2465))
			{
				designLogger.WriteLine("[" + OBF_2465.OBF_26877 + "] 유닛은 반응형 스킬을 예약한 이력이 있어서 스킵합니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 979);
				continue;
			}
			OBF_30145 OBF_30146 = OBF_2465.OBF_19382(item.OBF_0403);
			if (OBF_30146.OBF_6806())
			{
				designLogger.WriteLine($"[{അഉഉഇഋആഉഅഋഌഇഈഋഊഌ.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ}] 반응형 예약 실패. 조건을 만족하지만 지금은 스킬 사용이 불가합니다. skillIndex:{item.അഅഊഋഌഉഊഅഊഊഈഅഉഊഅ} errorCode:{ഋഌഌഅഊഈഋഌഇഌഌഋഇഈഋ2}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill.cs", 986);
				continue;
			}
			OBF_23014 = item;
			return true;
		}
		OBF_23014 = default(OBF_23050);
		return false;
	}

	private List<OBF_26401> OBF_9919(List<OBF_26401> OBF_30808)
	{
		if (OBF_30808.Count <= 1)
		{
			return OBF_30808;
		}
		OBF_26401 OBF_26402 = OBF_30808.FirstOrDefault();
		if (OBF_26402 == null)
		{
			return OBF_30808;
		}
		OBF_26401 damageSharedUnit = OBF_2011(OBF_26402.OBF_30294).OBF_21445(0);
		if (damageSharedUnit == null)
		{
			return OBF_30808;
		}
		damageSharedUnit.OBF_30913(OBF_20577: true);
		List<OBF_26401> list = OBF_30808.Where((OBF_26401 x) => x.OBF_17789 != damageSharedUnit.OBF_17789).ToList();
		list.Add(damageSharedUnit);
		return list;
	}

	private void OBF_26902(List<OBF_26401> OBF_30808)
	{
		foreach (OBF_26401 item in OBF_30808)
		{
			item.OBF_2308.OBF_28164();
			if (item.OBF_8962)
			{
				item.OBF_13589();
			}
		}
	}

	private void OBF_9321(OBF_14880 OBF_4462)
	{
		foreach (OBF_26401 item in OBF_19136())
		{
			if (!(OBF_4462 is OBF_26964))
			{
				item.OBF_2308.OBF_31878(OBF_0173);
			}
			item.OBF_2308.OBF_30536(OBF_6720: false);
			item.OBF_22121.OBF_22251();
			item.OBF_2308.OBF_10144();
		}
		OBF_4462.OBF_2308?.OBF_20695.OBF_23618(OBF_0173);
		OBF_25477? obj = OBF_4462.OBF_8846;
		if (obj != null && obj.OBF_1295 > 0)
		{
			OBF_4462.OBF_8846.OBF_21815();
		}
	}

	public void OBF_20607(OBF_14880 OBF_4462, OBF_11611.OBF_9158 OBF_8053)
	{
		foreach (OBF_7296 item in OBF_8053 switch
		{
			OBF_11611.OBF_9158.NSEAT_SKILL_START => OBF_4462.OBF_13904(), 
			OBF_11611.OBF_9158.NSEAT_HIT => OBF_4462.OBF_13904(), 
			OBF_11611.OBF_9158.NSEAT_DAMAGE_START => OBF_4462.OBF_13904(), 
			OBF_11611.OBF_9158.NSEAT_DAMAGE_END => OBF_4462.OBF_13904(), 
			OBF_11611.OBF_9158.NSEAT_SKILL_END => OBF_4462.OBF_13904(), 
			_ => OBF_4462.OBF_8774(), 
		})
		{
			OBF_13174(item, OBF_4462, OBF_8053);
		}
	}

	public void OBF_15278(OBF_3715 OBF_10139, short OBF_12733)
	{
		foreach (OBF_26401 item in OBF_2011(OBF_10139).OBF_17693.Where((OBF_26401 e) => e.OBF_17789 != OBF_12733))
		{
			foreach (OBF_7296 item2 in item.OBF_8774())
			{
				if (item2.OBF_33750.OBF_1413 is OBF_19786)
				{
					OBF_13174(item2, item, OBF_11611.OBF_9158.NSEAT_SKILL_END);
				}
			}
		}
	}

	public void OBF_12891(OBF_14880 OBF_10277)
	{
		if (!(OBF_10277 is OBF_26401 OBF_26402))
		{
			return;
		}
		foreach (OBF_7296 item in OBF_26402.OBF_8774())
		{
			if (item.OBF_33750.OBF_1413 is OBF_32062)
			{
				OBF_13174(item, OBF_26402, OBF_11611.OBF_9158.NSEAT_SKILL_START);
			}
		}
		foreach (OBF_26401 item2 in OBF_2011(OBF_10277.OBF_30294).OBF_17693)
		{
			foreach (OBF_7296 item3 in item2.OBF_8774())
			{
				if (item3.OBF_33750.OBF_1413 is OBF_13464)
				{
					OBF_13174(item3, item2, OBF_11611.OBF_9158.NSEAT_SKILL_START);
				}
			}
		}
		foreach (OBF_26401 item4 in OBF_2011(OBF_10277.OBF_30294).OBF_17693)
		{
			foreach (OBF_7296 item5 in item4.OBF_8774())
			{
				if (item5.OBF_33750.OBF_1413 is OBF_30701)
				{
					OBF_13174(item5, item4, OBF_11611.OBF_9158.NSEAT_SKILL_START);
				}
			}
		}
		foreach (OBF_26401 item6 in OBF_13446(OBF_10277.OBF_30294).OBF_17693)
		{
			foreach (OBF_7296 item7 in item6.OBF_8774())
			{
				if (item7.OBF_33750.OBF_1413 is OBF_30042)
				{
					OBF_13174(item7, item6, OBF_11611.OBF_9158.NSEAT_SKILL_START);
				}
			}
		}
		foreach (OBF_26401 item8 in OBF_13446(OBF_26402.OBF_30294).OBF_17693)
		{
			foreach (OBF_7296 item9 in item8.OBF_8774())
			{
				if (item9.OBF_33750.OBF_1413 is OBF_25434 || item9.OBF_33750.OBF_1413 is OBF_32465)
				{
					OBF_13174(item9, item8, OBF_11611.OBF_9158.NSEAT_SKILL_START);
				}
			}
		}
	}

	public void OBF_1615(OBF_14880 OBF_10277)
	{
		if (!(OBF_10277 is OBF_26401 OBF_26402))
		{
			return;
		}
		foreach (OBF_7296 item in OBF_26402.OBF_8774())
		{
			if (item.OBF_33750.OBF_1413 is OBF_11349)
			{
				OBF_13174(item, OBF_26402, OBF_11611.OBF_9158.NSEAT_SKILL_END);
			}
		}
		foreach (OBF_26401 item2 in OBF_2011(OBF_10277.OBF_30294).OBF_17693)
		{
			foreach (OBF_7296 item3 in item2.OBF_8774())
			{
				if (item3.OBF_33750.OBF_1413 is OBF_15093)
				{
					OBF_13174(item3, item2, OBF_11611.OBF_9158.NSEAT_SKILL_END);
				}
			}
		}
		foreach (OBF_26401 item4 in OBF_2011(OBF_10277.OBF_30294).OBF_17693)
		{
			foreach (OBF_7296 item5 in item4.OBF_8774())
			{
				if (item5.OBF_33750.OBF_1413 is OBF_9424)
				{
					OBF_13174(item5, item4, OBF_11611.OBF_9158.NSEAT_SKILL_END);
				}
			}
		}
		foreach (OBF_26401 item6 in OBF_13446(OBF_10277.OBF_30294).OBF_17693)
		{
			foreach (OBF_7296 item7 in item6.OBF_8774())
			{
				if (item7.OBF_33750.OBF_1413 is OBF_12370)
				{
					OBF_13174(item7, item6, OBF_11611.OBF_9158.NSEAT_SKILL_END);
				}
			}
		}
		foreach (OBF_26401 item8 in OBF_13446(OBF_26402.OBF_30294).OBF_17693)
		{
			foreach (OBF_7296 item9 in item8.OBF_8774())
			{
				if (item9.OBF_33750.OBF_1413 is OBF_19933 || item9.OBF_33750.OBF_1413 is OBF_25396)
				{
					OBF_13174(item9, item8, OBF_11611.OBF_9158.NSEAT_SKILL_END);
				}
			}
		}
	}

	public void OBF_9236(OBF_3715 OBF_25393)
	{
		foreach (OBF_26401 item in OBF_2011(OBF_25393).OBF_17693)
		{
			foreach (OBF_7296 item2 in item.OBF_8774())
			{
				if (item2.OBF_33750.OBF_1413 is OBF_21951)
				{
					OBF_13174(item2, item, OBF_11611.OBF_9158.NSEAT_TURN_START);
				}
			}
		}
		foreach (OBF_26401 item3 in OBF_13446(OBF_25393).OBF_17693)
		{
			foreach (OBF_7296 item4 in item3.OBF_8774())
			{
				if (item4.OBF_33750.OBF_1413 is OBF_15386)
				{
					OBF_13174(item4, item3, OBF_11611.OBF_9158.NSEAT_TURN_START);
				}
			}
		}
	}

	public void OBF_18434(OBF_26401 OBF_26377)
	{
		foreach (OBF_7296 item in OBF_26377.OBF_8774())
		{
			if (item.OBF_33750.OBF_1413 is OBF_1152)
			{
				OBF_13174(item, OBF_26377, OBF_11611.OBF_9158.NSEAT_DIE);
			}
		}
		foreach (OBF_26401 item2 in OBF_2011(OBF_26377.OBF_30294).OBF_17693.Concat(new OBF_26401[1] { OBF_26377 }))
		{
			foreach (OBF_7296 item3 in item2.OBF_8774())
			{
				if (item3.OBF_33750.OBF_1413 is OBF_24556)
				{
					OBF_13174(item3, item2, OBF_11611.OBF_9158.NSEAT_DIE);
				}
			}
		}
		foreach (OBF_26401 item4 in OBF_13446(OBF_26377.OBF_30294).OBF_17693)
		{
			foreach (OBF_7296 item5 in item4.OBF_8774())
			{
				if (item5.OBF_33750.OBF_1413 is OBF_4121)
				{
					OBF_13174(item5, item4, OBF_11611.OBF_9158.NSEAT_DIE);
				}
			}
		}
	}

	public void OBF_27912(OBF_26401 OBF_4462)
	{
		foreach (OBF_7296 item in OBF_4462.OBF_8846.OBF_17136.OBF_8664.OBF_14934)
		{
			OBF_13174(item, OBF_4462, OBF_11611.OBF_9158.NSEAT_INSTANT);
		}
	}

	private void OBF_13174(OBF_7296 OBF_32014, OBF_14880 OBF_27424, OBF_11611.OBF_9158 OBF_8053)
	{
		if (!OBF_24088(OBF_32014, OBF_27424, OBF_8053, out var OBF_1475))
		{
			return;
		}
		bool flag = false;
		if (OBF_32014.OBF_30131 != null)
		{
			flag = OBF_23461(OBF_1475, () => OBF_32642(OBF_27424, OBF_32014));
		}
		else if (OBF_32014.OBF_19237 != null)
		{
			flag = OBF_23461(OBF_1475, () => OBF_14721(OBF_27424, OBF_32014));
		}
		if (flag)
		{
			OBF_27424.OBF_18913(OBF_32014.OBF_1446);
			OBF_27424.OBF_29795?.OBF_12915(OBF_32014.OBF_1446);
		}
	}

	private bool OBF_23461(int OBF_1475, Func<bool> OBF_11600)
	{
		for (int i = 0; i < OBF_1475; i++)
		{
			if (!OBF_11600())
			{
				return false;
			}
		}
		return true;
	}

	private bool OBF_32642(OBF_14880 OBF_4462, OBF_7296 OBF_32014)
	{
		bool flag = false;
		if (OBF_32014 == null || OBF_32014.OBF_30131 == null)
		{
			return false;
		}
		List<OBF_26401> list = OBF_15391(OBF_4462, OBF_32014.OBF_30131.OBF_18206(OBF_11552.Resurrection), OBF_32014.OBF_18910, OBF_32014.OBF_15074, OBF_32014.OBF_33750.OBF_22090);
		if (list == null)
		{
			return false;
		}
		bool flag2 = OBF_26179(OBF_32014);
		foreach (OBF_26401 item in list)
		{
			if (flag2 && !RandomGenerator.RollDice(OBF_32014.OBF_10500, 10000))
			{
				OBF_33776(OBF_32014, OBF_4462, item, OBF_0945: false);
				continue;
			}
			if (flag2)
			{
				OBF_33776(OBF_32014, OBF_4462, item, OBF_0945: true);
			}
			bool flag3 = item.OBF_2308.OBF_32642(OBF_4462, new OBF_29274(OBF_32014));
			if (!flag && flag3)
			{
				flag = true;
			}
		}
		return flag;
	}

	private bool OBF_14721(OBF_14880 OBF_4462, OBF_7296 OBF_32014)
	{
		bool flag = false;
		if (OBF_32014 == null || OBF_32014.OBF_19237 == null)
		{
			return false;
		}
		List<OBF_26401> list = OBF_15391(OBF_4462, OBF_11462: false, OBF_32014.OBF_18910, OBF_32014.OBF_15074, OBF_32014.OBF_33750.OBF_22090);
		if (list == null)
		{
			return false;
		}
		bool flag2 = OBF_26179(OBF_32014);
		List<OBF_3025> list2 = new List<OBF_3025>();
		foreach (OBF_26401 item2 in list)
		{
			list2.Clear();
			List<OBF_3025> list3 = OBF_32014.OBF_19237.OBF_23785.ToList();
			if (flag2 && !RandomGenerator.RollDice(OBF_32014.OBF_10500, 10000))
			{
				OBF_33776(OBF_32014, OBF_4462, item2, OBF_0945: false);
				continue;
			}
			if (flag2)
			{
				OBF_33776(OBF_32014, OBF_4462, item2, OBF_0945: true);
			}
			for (int i = 0; i < OBF_32014.OBF_19237.OBF_33176; i++)
			{
				RatioLottery<OBF_3025> ratioLottery = new RatioLottery<OBF_3025>();
				foreach (OBF_3025 item3 in list3)
				{
					ratioLottery.AddCase(10000, item3);
				}
				OBF_3025 item = ratioLottery.Decide();
				list2.Add(item);
				list3.Remove(item);
			}
			foreach (OBF_3025 item4 in list2)
			{
				OBF_29274 OBF_7939 = new OBF_29274(OBF_32014).OBF_22686(item4);
				bool flag3 = item2.OBF_2308.OBF_32642(OBF_4462, OBF_7939);
				if (!flag && flag3)
				{
					flag = true;
				}
			}
		}
		return flag;
	}

	private bool OBF_24088(OBF_7296 OBF_12034, OBF_14880 OBF_4462, OBF_11611.OBF_9158 OBF_8053, out int OBF_1475)
	{
		OBF_1475 = 0;
		OBF_19370? obj = OBF_4462.OBF_29795;
		if (obj != null && !obj.OBF_23467(OBF_12034.OBF_1446))
		{
			return false;
		}
		if (OBF_12034.OBF_33750.OBF_22090 != OBF_8053)
		{
			return false;
		}
		if (OBF_12034.OBF_33750.OBF_27168 < 10000 && !RandomGenerator.RollDice(OBF_12034.OBF_33750.OBF_27168, 10000))
		{
			return false;
		}
		int num = (int)(OBF_4462.OBF_1455() * 10000f);
		if (OBF_12034.OBF_33750.OBF_27686 >= 0 && OBF_12034.OBF_33750.OBF_27686 < num)
		{
			return false;
		}
		if (OBF_12034.OBF_33750.OBF_32652 > 0 && OBF_12034.OBF_33750.OBF_32652 > num)
		{
			return false;
		}
		short num2 = OBF_0173;
		if (OBF_12034.OBF_33750.OBF_18820 > 0 && OBF_12034.OBF_33750.OBF_18820 < num2)
		{
			return false;
		}
		if (OBF_12034.OBF_33750.OBF_24933 > 0 && OBF_12034.OBF_33750.OBF_24933 > num2)
		{
			return false;
		}
		if (OBF_12034.OBF_33750.OBF_1413 != null)
		{
			if (!OBF_19594(OBF_8053, OBF_12034.OBF_33750.OBF_1413, OBF_4462))
			{
				OBF_28167.WriteLine($"[seId:{ഇഋആഋഌഋഅആഇഇഋഋഅഇഇ.അഇഊഇഅഈആഌഋഅഈആആഋഊ}] {ഇഋആഋഌഋഅആഇഇഋഋഅഇഇ.ഌഋഉഉഈഉആആഈഈഋഋഅഉഌ.അഇഉഋഌഋഊഊഌഈഅഈഈഅഋ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 조건에 맞지 않습니다. caster:{ആഅആഌഅഇഇഅഇഋഈആഇഅഋ.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ} seActiveType:{ആഋഌഉഋഌഉഌഋഅഇആഇആഌ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill_ActiveSE.cs", 498);
				return false;
			}
			OBF_28167.WriteLine($"[seId:{ഇഋആഋഌഋഅആഇഇഋഋഅഇഇ.അഇഊഇഅഈആഌഋഅഈആആഋഊ}] {ഇഋആഋഌഋഅആഇഇഋഋഅഇഇ.ഌഋഉഉഈഉആആഈഈഋഋഅഉഌ.അഇഉഋഌഋഊഊഌഈഅഈഈഅഋ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 조건 통과. caster:{ആഅആഌഅഇഇഅഇഋഈആഇഅഋ.ഋആഌഇഉഊഇഋഅഊഉഇഋഈഊ} seActiveType:{ആഋഌഉഋഌഉഌഋഅഇആഇആഌ} repeatBuffCount:{ഇഋആഋഌഋഅആഇഇഋഋഅഇഇ.അഋഅഌഋആഊഇഈഈആഅഅഇഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill_ActiveSE.cs", 502);
		}
		OBF_4462.OBF_29795?.OBF_5191(OBF_12034);
		OBF_1475 = OBF_8636(OBF_12034, OBF_4462);
		return true;
	}

	private bool OBF_19594(OBF_11611.OBF_9158 OBF_8053, OBF_0221 OBF_21412, OBF_14880 OBF_4462)
	{
		switch (OBF_8053)
		{
		case OBF_11611.OBF_9158.NSEAT_TURN_START:
			return OBF_9408(OBF_4462, OBF_21412);
		case OBF_11611.OBF_9158.NSEAT_SKILL_START:
		case OBF_11611.OBF_9158.NSEAT_HIT:
		case OBF_11611.OBF_9158.NSEAT_DAMAGE_START:
			return OBF_29612(OBF_4462, OBF_21412);
		case OBF_11611.OBF_9158.NSEAT_SKILL_END:
		case OBF_11611.OBF_9158.NSEAT_DAMAGE_END:
			return OBF_8837(OBF_4462, OBF_21412);
		case OBF_11611.OBF_9158.NSEAT_DIE:
			return OBF_22713(OBF_4462, OBF_21412);
		default:
			return false;
		}
	}

	private bool OBF_9408(OBF_14880 OBF_4462, OBF_0221 OBF_21412)
	{
		OBF_30869 OBF_27548 = new OBF_30869(OBF_26891());
		return OBF_25867.OBF_3709(OBF_4462, in OBF_27548, OBF_21412);
	}

	private bool OBF_29612(OBF_14880 OBF_4462, OBF_0221 OBF_21412)
	{
		if (OBF_33128.OBF_17603 == null)
		{
			return false;
		}
		OBF_30869 OBF_27548 = new OBF_30869(OBF_26891(), OBF_33128.OBF_17603);
		return OBF_25867.OBF_3709(OBF_4462, in OBF_27548, OBF_21412);
	}

	private bool OBF_8837(OBF_14880 OBF_4462, OBF_0221 OBF_21412)
	{
		IEnumerable<OBF_13450> source = from e in OBF_33128.OBF_4601()
			where e.OBF_2310 != OBF_11611.OBF_12314.DIE
			select e;
		if (!OBF_21412.OBF_10486)
		{
			return source.Any((OBF_13450 hitHistory) => OBF_8879(OBF_4462, hitHistory, OBF_21412));
		}
		return source.All((OBF_13450 hitHistory) => OBF_8879(OBF_4462, hitHistory, OBF_21412));
	}

	private bool OBF_22713(OBF_14880 OBF_4462, OBF_0221 OBF_21412)
	{
		return (from e in OBF_33128.OBF_4601()
			where e.OBF_2310 == OBF_11611.OBF_12314.DIE
			select e).Any((OBF_13450 dieHistory) => OBF_8879(OBF_4462, dieHistory, OBF_21412));
	}

	private bool OBF_8879(OBF_14880 OBF_4462, OBF_13450 OBF_13211, OBF_0221 OBF_21412)
	{
		OBF_30869 OBF_27548 = new OBF_30869(OBF_26891(), OBF_13211, OBF_33128.OBF_17603);
		return OBF_25867.OBF_3709(OBF_4462, in OBF_27548, OBF_21412);
	}

	private List<OBF_26401> OBF_15391(OBF_14880 OBF_4462, bool OBF_11462, OBF_11611.OBF_19967 OBF_24901, OBF_26313 OBF_25470, OBF_11611.OBF_9158 OBF_8053)
	{
		List<OBF_26401> list = new List<OBF_26401>(5);
		switch (OBF_24901)
		{
		case OBF_11611.OBF_19967.NSETT_SELF:
			if (OBF_4462 is OBF_26401 item)
			{
				list.Add(item);
			}
			break;
		case OBF_11611.OBF_19967.NSETT_TARGET:
		{
			OBF_26401 OBF_26402 = ((!OBF_11462) ? OBF_24661(OBF_4462.OBF_20678) : OBF_11356(OBF_4462.OBF_20678));
			OBF_26401 OBF_26403 = OBF_26402;
			if (OBF_26403 != null)
			{
				list.Add(OBF_26403);
			}
			break;
		}
		case OBF_11611.OBF_19967.NSETT_MYTEAM_ALL:
			if (OBF_11462)
			{
				list.AddRange(OBF_31901(OBF_4462.OBF_30294).OBF_15634);
			}
			else
			{
				list.AddRange(OBF_31901(OBF_4462.OBF_30294).OBF_17693);
			}
			break;
		case OBF_11611.OBF_19967.NSETT_MYTEAM_ALL_NOT_SELF:
			if (OBF_11462)
			{
				list.AddRange(OBF_31901(OBF_4462.OBF_30294).OBF_15634.Where((OBF_26401 e) => e.OBF_17789 != OBF_4462.OBF_17789));
			}
			else
			{
				list.AddRange(OBF_31901(OBF_4462.OBF_30294).OBF_17693.Where((OBF_26401 e) => e.OBF_17789 != OBF_4462.OBF_17789));
			}
			break;
		case OBF_11611.OBF_19967.NSETT_ENEMY_ALL:
			if (OBF_11462)
			{
				list.AddRange(OBF_13446(OBF_4462.OBF_30294).OBF_15634);
			}
			else
			{
				list.AddRange(OBF_13446(OBF_4462.OBF_30294).OBF_17693);
			}
			break;
		case OBF_11611.OBF_19967.NSETT_AUTO_ALLY_ONE:
		case OBF_11611.OBF_19967.NSETT_AUTO_ALLY:
		case OBF_11611.OBF_19967.NSETT_AUTO_ENEMY_ONE:
		case OBF_11611.OBF_19967.NSETT_AUTO_ENEMY:
			list = OBF_9377.OBF_23927(OBF_4462, OBF_24901, OBF_25470, OBF_8053);
			if (list == null)
			{
				return null;
			}
			break;
		}
		return list;
	}

	private bool OBF_26179(OBF_7296 OBF_32014)
	{
		return OBF_32014.OBF_18910 switch
		{
			OBF_11611.OBF_19967.NSETT_MYTEAM_ALL => true, 
			OBF_11611.OBF_19967.NSETT_MYTEAM_ALL_NOT_SELF => true, 
			OBF_11611.OBF_19967.NSETT_ENEMY_ALL => true, 
			OBF_11611.OBF_19967.NSETT_AUTO_ALLY => true, 
			OBF_11611.OBF_19967.NSETT_AUTO_ENEMY => true, 
			_ => false, 
		};
	}

	private void OBF_33776(OBF_7296 OBF_32014, OBF_14880 OBF_4462, OBF_26401 OBF_29694, bool OBF_0945)
	{
		OBF_28167.WriteHead(OBF_32014.OBF_6032 + " BuffActivateRate 확률 계산", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill_ActiveSE.cs", 668);
		OBF_28167.WriteLine($"BuffActiveRate[{ഌഈഇഌഌഊആആഊഊഋഅഌഉഋ.ഇഈഈഅഈആഉഋആഈഌഉഌഇഋ}/{10000}](rate:{(float)ഌഈഇഌഌഊആആഊഊഋഅഌഉഋ.ഇഈഈഅഈആഉഋആഈഌഉഌഇഋ / 10000f * 100f:##.00}%)]발동 확률 - 결과:{അആഊഊഇഉഋഈഈഇഇഅഌഅആ}. caster:{ആഅആഌഅഇഇഅഇഋഈആഇഅഋ.ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} -> target:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ.ഉഅഇഋഊഋഅഉആഇഌഈഌഇഌ.ആഈആഈഋഉഇആഈആഋആഈഋഅ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NKMBattleHost_ProcessTurn_Action_DoSkill_ActiveSE.cs", 669);
	}

	private int OBF_8636(OBF_7296 OBF_32014, OBF_14880 OBF_4462)
	{
		int result = OBF_32014.OBF_3269;
		if (OBF_32014.OBF_19588 && OBF_4462 is OBF_26401 OBF_26402)
		{
			result = Math.Min(OBF_26402.OBF_17330.Count((OBF_23711 e) => e == OBF_23711.CriticalHit), OBF_32014.OBF_21742);
		}
		return result;
	}

	public static IEnumerable<OBF_3365> OBF_21379(OBF_15856 OBF_6191)
	{
		return new OBF_3365[35]
		{
			new OBF_3365(602, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_11143)message, arg2);
			}),
			new OBF_3365(616, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_9303)message, arg2);
			}),
			new OBF_3365(606, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_9234)message, arg2);
			}),
			new OBF_3365(626, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_2457)message, arg2);
			}),
			new OBF_3365(609, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_31210)message, arg2);
			}),
			new OBF_3365(620, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_23666)message, arg2);
			}),
			new OBF_3365(622, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_26866)message, arg2);
			}),
			new OBF_3365(618, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_27287)message, arg2);
			}),
			new OBF_3365(628, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_19514)message, arg2);
			}),
			new OBF_3365(631, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_18153)message, arg2);
			}),
			new OBF_3365(2076, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_26981)message, arg2);
			}),
			new OBF_3365(2078, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_25209)message, arg2);
			}),
			new OBF_3365(2080, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_11125)message, arg2);
			}),
			new OBF_3365(614, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_4908)message, arg2);
			}),
			new OBF_3365(2088, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_26826)message, arg2);
			}),
			new OBF_3365(2090, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_24536)message, arg2);
			}),
			new OBF_3365(2092, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_6389)message, arg2);
			}),
			new OBF_3365(2094, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_2810)message, arg2);
			}),
			new OBF_3365(2096, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_20555)message, arg2);
			}),
			new OBF_3365(2098, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_30756)message, arg2);
			}),
			new OBF_3365(2100, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_14631)message, arg2);
			}),
			new OBF_3365(2102, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_24885)message, arg2);
			}),
			new OBF_3365(2104, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_32817)message, arg2);
			}),
			new OBF_3365(2106, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_32405)message, arg2);
			}),
			new OBF_3365(2108, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_34170)message, arg2);
			}),
			new OBF_3365(2110, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_5446)message, arg2);
			}),
			new OBF_3365(2112, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_5685)message, arg2);
			}),
			new OBF_3365(2116, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_7383)message, arg2);
			}),
			new OBF_3365(2118, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_32231)message, arg2);
			}),
			new OBF_3365(2120, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_11739)message, arg2);
			}),
			new OBF_3365(2122, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_28748)message, arg2);
			}),
			new OBF_3365(2124, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_12198)message, arg2);
			}),
			new OBF_3365(2126, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_19042)message, arg2);
			}),
			new OBF_3365(2128, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_6985)message, arg2);
			}),
			new OBF_3365(2130, OBF_6191, delegate(OBF_15856 self, ISerializable message, OBF_23416 arg2)
			{
				self.OBF_11426((OBF_27432)message, arg2);
			})
		};
	}

	[CompilerGenerated]
	internal static long OBF_16504(OBF_3981 OBF_5511)
	{
		return (from unit in OBF_5511.OBF_17693.Select((OBF_26401 unit) => unit.OBF_26082()).ToList()
			select unit.OBF_0723.Sum((OBF_8254 wave) => wave.OBF_33934)).Sum();
	}

	[CompilerGenerated]
	internal static OBF_21134 OBF_19058(OBF_30145 OBF_16293)
	{
		return new OBF_21134
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static OBF_27647 OBF_29459(OBF_30145 OBF_16293)
	{
		return new OBF_27647
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static OBF_10977 OBF_4520(OBF_30145 OBF_16293)
	{
		return new OBF_10977
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static OBF_16235 OBF_23115(OBF_30145 OBF_16293)
	{
		return new OBF_16235
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_11130(OBF_30145 OBF_16293)
	{
		return new OBF_29992
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_28384(OBF_30145 OBF_16293)
	{
		return new OBF_1238
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_7937(OBF_30145 OBF_16293)
	{
		return new OBF_27571
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static OBF_5081 OBF_29189(OBF_30145 OBF_16293)
	{
		return new OBF_5081
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_18045(OBF_30145 OBF_16293)
	{
		return new OBF_1350
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_21001(OBF_30145 OBF_16293)
	{
		return new OBF_0811
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_0718(OBF_30145 OBF_16293)
	{
		return new OBF_29907
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_8579(OBF_30145 OBF_16293)
	{
		return new OBF_4453
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_14803(OBF_30145 OBF_16293)
	{
		return new OBF_17218
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_33198(OBF_30145 OBF_16293)
	{
		return new OBF_14511
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_21484(OBF_30145 OBF_16293)
	{
		return new OBF_13561
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_1707(OBF_30145 OBF_16293)
	{
		return new OBF_30603
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_31689(OBF_30145 OBF_16293)
	{
		return new OBF_14859
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_2047(OBF_30145 OBF_16293)
	{
		return new OBF_26548
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_21470(OBF_30145 OBF_16293)
	{
		return new OBF_12292
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_9871(OBF_30145 OBF_16293)
	{
		return new OBF_15973
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_15585(OBF_30145 OBF_16293)
	{
		return new OBF_25699
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_15155(OBF_30145 OBF_16293)
	{
		return new OBF_2195
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_17411(OBF_30145 OBF_16293)
	{
		return new OBF_5681
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_33455(OBF_30145 OBF_16293)
	{
		return new OBF_22625
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	internal static ISerializable OBF_3480(OBF_30145 OBF_16293)
	{
		return new OBF_31755
		{
			OBF_24480 = OBF_16293
		};
	}

	[CompilerGenerated]
	private void OBF_11158(OBF_11611.OBF_9158 OBF_8053, ref OBF_14851 P_1)
	{
		foreach (short item in P_1.caster.OBF_14254)
		{
			OBF_24661(item)?.OBF_32696(OBF_8053);
		}
	}

	[CompilerGenerated]
	internal static bool OBF_9263(OBF_26401 OBF_13716, ref OBF_34127 P_1)
	{
		if (OBF_13716 == null)
		{
			return false;
		}
		if (!P_1.skillTemplet.OBF_15481 && OBF_13716.OBF_8462())
		{
			return false;
		}
		if (P_1.targetType.OBF_23086())
		{
			return P_1.caster.OBF_28122(OBF_13716);
		}
		if (P_1.targetType.OBF_20729())
		{
			return P_1.caster.OBF_18697(OBF_13716);
		}
		return true;
	}
}
public sealed class OBF_25477
{
	private readonly OBF_26401 OBF_11162;

	private readonly IDesignLogger OBF_1093;

	public OBF_13824 OBF_17136 { get; }

	public int OBF_1295 { get; private set; }

	public OBF_25477(OBF_26401 OBF_11162, OBF_13824 OBF_12034, IDesignLogger OBF_24864)
	{
		this.OBF_11162 = OBF_11162;
		<OBF_22862>k__BackingField = OBF_12034;
		OBF_1093 = OBF_24864;
	}

	public void OBF_21815()
	{
		OBF_1295 = 0;
	}

	public IEnumerable<OBF_7296> OBF_0472(OBF_11611.OBF_20984 OBF_18013)
	{
		if (OBF_1295 <= 0 || !OBF_18013.OBF_5335())
		{
			yield break;
		}
		foreach (OBF_7296 item in OBF_17136.OBF_18014[(int)OBF_11162.OBF_29888].OBF_14934)
		{
			yield return item;
		}
	}

	public void OBF_20030()
	{
		int OBF_20577 = OBF_1295 + 1;
		OBF_1295 = OBF_20577;
		OBF_1093.WriteLine($"[NovaBurst] 유닛[{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]의 노바버스트 레벨이 증가하였습니다. level:{അഇഇഌഇഊഅഅഈഊഊഇഉഊഋ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\NovaBurst\\NovaBurstController.cs", 50);
	}
}
public readonly struct OBF_23050
{
	public OBF_11611.OBF_20984 OBF_0403 { get; }

	public OBF_4283 OBF_17447 { get; }

	public OBF_23050(OBF_11611.OBF_20984 OBF_23581, OBF_4283 OBF_12034)
	{
		<OBF_25428>k__BackingField = OBF_23581;
		<OBF_29357>k__BackingField = OBF_12034;
	}
}
public readonly struct OBF_30869
{
	public OBF_27864 OBF_17603 { get; }

	public OBF_26401 OBF_10583 { get; }

	public OBF_13450 OBF_15180 { get; }

	public OBF_30869(OBF_26401 OBF_0648, OBF_27864 OBF_22692)
	{
		<OBF_27939>k__BackingField = OBF_22692;
		<OBF_3586>k__BackingField = OBF_0648;
		<OBF_15173>k__BackingField = null;
	}

	public OBF_30869(OBF_26401 OBF_0648)
	{
		<OBF_27939>k__BackingField = null;
		<OBF_3586>k__BackingField = OBF_0648;
		<OBF_15173>k__BackingField = null;
	}

	public OBF_30869(OBF_26401 OBF_0648, OBF_13450 OBF_8933, OBF_27864 OBF_22692)
	{
		<OBF_27939>k__BackingField = OBF_22692;
		<OBF_3586>k__BackingField = OBF_0648;
		<OBF_15173>k__BackingField = OBF_8933;
	}
}
internal interface OBF_6012
{
	OBF_16678 OBF_17447 { get; }

	void OBF_5031(OBF_15856 OBF_4183, int OBF_3722, int OBF_20889);

	void OBF_8357(OBF_15856 OBF_4183, int OBF_10958, OBF_26401 OBF_11162);
}
public sealed class OBF_25843
{
	private OBF_6012? OBF_15638;

	public int OBF_29227 => OBF_15638?.OBF_17447.OBF_1446 ?? 0;

	internal OBF_25843()
	{
	}

	internal void OBF_5031(OBF_15856 OBF_4183, int OBF_3722, int OBF_20889)
	{
		if (OBF_15638 != null)
		{
			string arg = OBF_15638.OBF_17447.OBF_6032;
			IDesignLogger designLogger = OBF_4183.OBF_28167;
			designLogger.WriteHead($">> 서든데스 처리 시작. globalTurn:{അഋഌഊഋഊആഊഉഇഅഌഅഈഈ} -> {ഉഋഊആഊഊഇആഊഉഌഊഋഊഅ} templet:{arg}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\SuddenDeath\\SuddenDeathController.cs", 79);
			OBF_15638.OBF_5031(OBF_4183, OBF_3722, OBF_20889);
			designLogger.WriteTail($"<< 서든데스 처리 완료. globalTurn:{അഋഌഊഋഊആഊഉഇഅഌഅഈഈ} -> {ഉഋഊആഊഊഇആഊഉഌഊഋഊഅ} templet:{arg}");
		}
	}

	internal void OBF_8357(OBF_15856 OBF_4183, OBF_26401 OBF_11162)
	{
		if (OBF_15638 != null)
		{
			int num = OBF_4183.OBF_0173;
			string arg = OBF_15638.OBF_17447.OBF_6032;
			IDesignLogger designLogger = OBF_4183.OBF_28167;
			designLogger.WriteHead($">> 스폰 대상 서든데스 적용 시작. globalTurnCount:{num} templet:{arg}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\SuddenDeath\\SuddenDeathController.cs", 97);
			designLogger.WriteLine($" 스폰 대상 유닛: {ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\SuddenDeath\\SuddenDeathController.cs", 99);
			OBF_15638.OBF_8357(OBF_4183, num, OBF_11162);
			designLogger.WriteTail($"<< 스폰 대상 서든데스 적용 완료. globalTurnCount:{num} templet:{arg}");
		}
	}
}
public sealed class OBF_17939
{
	private readonly OBF_26401 OBF_11162;

	private readonly IDesignLogger OBF_1093;

	public OBF_17939(OBF_26401 OBF_11162, IDesignLogger OBF_24864)
	{
		this.OBF_11162 = OBF_11162;
		OBF_1093 = OBF_24864;
	}

	public int OBF_2342()
	{
		return OBF_11162.OBF_29795.OBF_4661;
	}

	public int OBF_12484()
	{
		return OBF_11162.OBF_25822();
	}

	public bool OBF_21481()
	{
		return OBF_11162.OBF_29795.OBF_4661 <= 0;
	}

	public void OBF_22392(OBF_14880 OBF_4462)
	{
		if (OBF_11162.OBF_29795.OBF_4661 <= 0)
		{
			OBF_1093.WriteLine($"피격자[{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]의 강인도가 이미 0 이하이므로 무시됩니다. superArmor:{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഋഌഇഅഅഊഌഌആഇഇഈഊഌആ.ആഅഉഌഈഅഅഉആഊഅആആഊഉ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\SuperArmor\\SuperArmorController.cs", 37);
			return;
		}
		if (OBF_11162.OBF_28743 != OBF_23711.NormalHit && OBF_11162.OBF_28743 != OBF_23711.CriticalHit)
		{
			OBF_1093.WriteLine($"피격자[{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]의 피격 결과가 일반타격, 크리티컬타격이 아니므로 무시됩니다. result:{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഋഊഇഉഌആഉആഋആഊഈഅആഋ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\SuperArmor\\SuperArmorController.cs", 44);
			return;
		}
		int num = OBF_4462.OBF_30945?.OBF_21824 ?? 0;
		if (!OBF_8665.OBF_11522(OBF_4462.OBF_22162, OBF_11162.OBF_22162))
		{
			num = ((!OBF_8665.OBF_6671(OBF_4462.OBF_22162, OBF_11162.OBF_22162)) ? (num + OBF_4462.OBF_14897(OBF_11611.OBF_27739.NST_SUPER_ARMOR_DAMAGE)) : 0);
		}
		else
		{
			num++;
			num += OBF_4462.OBF_14897(OBF_11611.OBF_27739.NST_SUPER_ARMOR_DAMAGE);
		}
		num += OBF_4462.OBF_14897(OBF_11611.OBF_27739.NST_SUPER_ARMOR_TRUE_DAMAGE);
		num -= OBF_11162.OBF_14897(OBF_11611.OBF_27739.NST_SUPER_ARMOR_DAMAGE_REDUCE);
		if (num > 0)
		{
			OBF_16868(num);
		}
	}

	public void OBF_25798()
	{
		if (OBF_11162.OBF_25822() <= 0 || OBF_11162.OBF_29795.OBF_4661 > 0)
		{
			return;
		}
		foreach (OBF_7296 item in OBF_11162.OBF_17447.OBF_24844)
		{
			OBF_11162.OBF_2308.OBF_14297(item.OBF_30131.OBF_1446, OBF_6720: false);
			OBF_1093.WriteLine($"턴 순서가 되어 유닛[{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]의 리바운드 버프가 제거되었습니다. seTemplet:{item.ആഈആഈഋഉഇആഈആഋആഈഋഅ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\SuperArmor\\SuperArmorController.cs", 85);
		}
		OBF_20190();
		OBF_1093.WriteLine($"턴 순서가 되어 유닛[{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]의 강인도가 회복되었습니다. superArmorValue:{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഋഌഇഅഅഊഌഌആഇഇഈഊഌആ.ആഅഉഌഈഅഅഉആഊഅആആഊഉ}/{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഊഌഋഊഌഈആഋആഊഊഌഊആഈ()}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\SuperArmor\\SuperArmorController.cs", 89);
	}

	public void OBF_33082()
	{
		OBF_20190();
		OBF_1093.WriteLine($"부활로 인해 유닛[{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]의 강인도가 회복되었습니다. superArmorValue:{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഋഌഇഅഅഊഌഌആഇഇഈഊഌആ.ആഅഉഌഈഅഅഉആഊഅആആഊഉ}/{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഊഌഋഊഌഈആഋആഊഊഌഊആഈ()}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\SuperArmor\\SuperArmorController.cs", 96);
	}

	public bool OBF_31449()
	{
		if (OBF_11162.OBF_29795.OBF_4661 == -1)
		{
			return true;
		}
		return false;
	}

	public void OBF_22251()
	{
		if (OBF_11162.OBF_29795.OBF_4661 < 0)
		{
			OBF_11162.OBF_29795.OBF_19657(0);
		}
	}

	public void OBF_0775(int OBF_20577)
	{
		if (OBF_20577 < 0)
		{
			OBF_1093.WriteLine($"유닛[{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]의 강인도 설정 값은 0 이상이어야 합니다. value:{ഉഋഅഌഉഅഈആഊഉഈഈഅഌഌ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\SuperArmor\\SuperArmorController.cs", 123);
			return;
		}
		if (OBF_20577 > OBF_11162.OBF_29795.OBF_4661)
		{
			OBF_20850(OBF_20577 - OBF_11162.OBF_29795.OBF_4661);
		}
		else if (OBF_20577 < OBF_11162.OBF_29795.OBF_4661)
		{
			OBF_16868(OBF_11162.OBF_29795.OBF_4661 - OBF_20577);
		}
		OBF_11162.OBF_29795.OBF_19657(OBF_20577);
		OBF_1093.WriteLine($"유닛[{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]의 강인도가 [{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഋഌഇഅഅഊഌഌആഇഇഈഊഌആ.ആഅഉഌഈഅഅഉആഊഅആആഊഉ}/{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഊഌഋഊഌഈആഋആഊഊഌഊആഈ()}]로 설정되었습니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\SuperArmor\\SuperArmorController.cs", 138);
	}

	public void OBF_16868(int OBF_20577)
	{
		int num = OBF_11162.OBF_29795.OBF_4661;
		OBF_11162.OBF_29795.OBF_19657(OBF_11162.OBF_29795.OBF_4661 - OBF_20577);
		if (OBF_11162.OBF_29795.OBF_4661 <= 0)
		{
			OBF_11162.OBF_29795.OBF_19657(-1);
		}
		OBF_1093.WriteLine($"유닛[{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]의 강인도가 [{num}/{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഊഌഋഊഌഈആഋആഊഊഌഊആഈ()}] -> [{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഋഌഇഅഅഊഌഌആഇഇഈഊഌആ.ആഅഉഌഈഅഅഉആഊഅആആഊഉ}/{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഊഌഋഊഌഈആഋആഊഊഌഊആഈ()}]으로 감소되었습니다. decreaseValue:{ഉഋഅഌഉഅഈആഊഉഈഈഅഌഌ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\SuperArmor\\SuperArmorController.cs", 151);
		if (OBF_11162.OBF_29795.OBF_4661 > 0)
		{
			return;
		}
		foreach (OBF_7296 item in OBF_11162.OBF_17447.OBF_24844)
		{
			OBF_11162.OBF_2308.OBF_32642(OBF_11162, new OBF_29274(item));
			OBF_1093.WriteLine($"피격자[{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]의 강인도가 [{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഋഌഇഅഅഊഌഌആഇഇഈഊഌആ.ആഅഉഌഈഅഅഉആഊഅആആഊഉ}/{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഊഌഋഊഌഈആഋആഊഊഌഊആഈ()}]이 되어 리바운드 버프가 적용되었습니다. seTemplet:{item.ആഈആഈഋഉഇആഈആഋആഈഋഅ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\SuperArmor\\SuperArmorController.cs", 159);
		}
	}

	public void OBF_20850(int OBF_20577)
	{
		int num = OBF_11162.OBF_29795.OBF_4661;
		OBF_11162.OBF_29795.OBF_19657(OBF_11162.OBF_29795.OBF_4661 + OBF_20577);
		if (OBF_11162.OBF_29795.OBF_4661 > OBF_11162.OBF_25822())
		{
			OBF_20190();
		}
		OBF_1093.WriteLine($"유닛[{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഉഅഌഉഇഊആഌഋഋഈഊഊഋഇ}]의 강인도가 [{num}] -> [{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഋഌഇഅഅഊഌഌആഇഇഈഊഌആ.ആഅഉഌഈഅഅഉആഊഅആആഊഉ}/{ഇഉഉഋഋഊഅഋഅഌഋഅഅഌആ.ഊഌഋഊഌഈആഋആഊഊഌഊആഈ()}]으로 증가되었습니다. increaseValue:{ഉഋഅഌഉഅഈആഊഉഈഈഅഌഌ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\SuperArmor\\SuperArmorController.cs", 173);
	}

	private void OBF_20190()
	{
		OBF_11162.OBF_29795.OBF_19657(OBF_11162.OBF_25822());
	}
}
public static class OBF_10069
{
	public static OBF_30025 OBF_18329(this OBF_25378 OBF_5316)
	{
		return new OBF_30025
		{
			OBF_11985 = OBF_5316,
			OBF_29811 = null,
			OBF_30734 = 6,
			OBF_20480 = 6,
			OBF_30363 = 6,
			OBF_30942 = 6,
			OBF_5654 = 0,
			OBF_8008 = 0,
			OBF_18904 = Array.Empty<int>()
		};
	}
}
public static class OBF_15491
{
	public static int OBF_16350(long OBF_2100, long OBF_10341)
	{
		return (int)Math.Floor(200.0 + (double)OBF_2100 * 1.25 + (double)OBF_10341 * 1.25);
	}

	public static int OBF_34111(OBF_0786 OBF_12034, int OBF_8114, int OBF_29367)
	{
		return (int)Math.Clamp(OBF_12034.OBF_14257 + OBF_12034.OBF_20646 * ((long)(OBF_8114 - OBF_29367) * 10000L / OBF_8114) / 10000, 0L, OBF_12034.OBF_14257 + OBF_12034.OBF_20646);
	}

	public static long OBF_30483(OBF_2386 OBF_12034, IEnumerable<OBF_17725> OBF_22927)
	{
		long num = OBF_12034.OBF_14257;
		foreach (OBF_17725 item in OBF_22927)
		{
			if (item.OBF_17317)
			{
				int num2 = item.OBF_2758();
				int num3 = item.OBF_10131();
				num += OBF_12034.OBF_19520 * ((long)(num2 - num3) * 10000L / num2) / 10000;
			}
			else if (item.OBF_8462() || item.OBF_19427)
			{
				num = ((!item.OBF_13239) ? (num + OBF_12034.OBF_15654) : (num + OBF_12034.OBF_13383));
			}
		}
		return num;
	}
}
public interface OBF_11874
{
	int OBF_2853 { get; }

	int OBF_21963 { get; }

	int OBF_25277 { get; }

	int OBF_3415 { get; }

	int OBF_29454 { get; }

	int OBF_5359 { get; }

	IReadOnlyList<int> OBF_11564 { get; }

	OBF_31375 OBF_13679 { get; }

	IReadOnlyList<OBF_24507?> OBF_23895 { get; }

	IEnumerable<OBF_14766> OBF_19490 { get; }
}
public static class OBF_9802
{
	public static int OBF_29160(this OBF_11874 OBF_5316)
	{
		return OBF_25137.OBF_26687(new OBF_18799().OBF_33627(OBF_5316), OBF_5316.OBF_3415, OBF_5316.OBF_25277, OBF_5316.OBF_11564.Sum((int x) => x), OBF_5316.OBF_19490, null);
	}

	public static int OBF_4373(this OBF_11874 OBF_5316, OBF_14243 OBF_2968, Dictionary<string, double>? OBF_31921)
	{
		OBF_18799 obj = new OBF_18799();
		obj.OBF_3059(OBF_2968);
		return OBF_25137.OBF_26687(obj.OBF_33627(OBF_5316), OBF_5316.OBF_3415, OBF_5316.OBF_25277, OBF_5316.OBF_11564.Sum((int x) => x), OBF_5316.OBF_19490, OBF_31921);
	}

	public static int OBF_3671(this OBF_11874 OBF_5316, OBF_14243 OBF_20741, Dictionary<string, double>? OBF_31921)
	{
		OBF_18799 obj = new OBF_18799();
		obj.OBF_6272(OBF_20741);
		return OBF_25137.OBF_26687(obj.OBF_33627(OBF_5316), OBF_5316.OBF_3415, OBF_5316.OBF_25277, OBF_5316.OBF_11564.Sum((int x) => x), OBF_5316.OBF_19490, OBF_31921);
	}
}
public static class OBF_25137
{
	public static int OBF_26687(OBF_14243 OBF_1830, int OBF_7206, int OBF_1675, int OBF_25493, IEnumerable<OBF_14766> OBF_16992, Dictionary<string, double>? OBF_31921)
	{
		double num = OBF_1830.OBF_18206(OBF_11611.OBF_27739.NST_ATK);
		double num2 = OBF_1830.OBF_18206(OBF_11611.OBF_27739.NST_RATE_CRITICAL).OBF_28933();
		double num3 = OBF_1830.OBF_18206(OBF_11611.OBF_27739.NST_RATE_CRITICAL_DAMAGE).OBF_28933();
		double num4 = OBF_1830.OBF_18206(OBF_11611.OBF_27739.NST_TURN_SPEED);
		double num5 = num / OBF_26925.OBF_20393.OBF_28322 * OBF_26925.OBF_20393.OBF_7073;
		double num6 = num5 * (1.0 - num2);
		if (num6 <= 0.0)
		{
			num6 = 0.0;
		}
		double num7 = num5 * num2 * (1.0 + num3);
		double num8 = num6 + num7;
		double num9 = OBF_1830.OBF_18206(OBF_11611.OBF_27739.NST_HP);
		double num10 = num9 / OBF_26925.OBF_20393.OBF_9383 * OBF_26925.OBF_20393.OBF_7073;
		double num11 = OBF_1830.OBF_18206(OBF_11611.OBF_27739.NST_DEF);
		double num12 = num11 / OBF_26925.OBF_20393.OBF_15966 * OBF_26925.OBF_20393.OBF_7073;
		double num13 = (100.0 + (num4 - 100.0) / OBF_26925.OBF_20393.OBF_10698) / 100.0;
		int num14 = 0;
		global::OBF_23658<OBF_24451> instance = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_24451>>();
		foreach (OBF_14766 item in OBF_16992)
		{
			OBF_24451 OBF_24452 = instance.OBF_10454(item.OBF_17769);
			if (OBF_24452 != null)
			{
				num14 += OBF_24452.OBF_8689(item.OBF_11558);
			}
		}
		double num15 = (double)num14 * OBF_26925.OBF_20393.OBF_33032;
		double num16 = OBF_1830.OBF_18206(OBF_11611.OBF_27739.NST_RATE_EFFECT_HIT).OBF_28933();
		double num17 = OBF_1830.OBF_18206(OBF_11611.OBF_27739.NST_RATE_EFFECT_EVADE).OBF_28933();
		double num18 = 1.0 + (num16 - 10000.OBF_28933() + num17) / 10.0;
		if (num18 <= 0.0)
		{
			num18 = 1.0;
		}
		double num19 = (num8 + num10 + num12) * (1.0 + num15) * num13 * num18;
		double num20 = (double)OBF_1675 * 0.02;
		double num21 = (double)OBF_25493 * 0.01;
		double num22 = 1.0 + num20 + num21;
		double num23 = num19 * num22;
		if (OBF_31921 != null)
		{
			OBF_31921.Clear();
			OBF_31921.Add("nstAtk", num);
			OBF_31921.Add("nstCritical", num2);
			OBF_31921.Add("nstCriticalDamage", num3);
			OBF_31921.Add("nstTurnSpeed", num4);
			OBF_31921.Add("nstHp", num9);
			OBF_31921.Add("nstDef", num11);
			OBF_31921.Add("nstEffectHit", num16);
			OBF_31921.Add("nstEffectEvade", num17);
			OBF_31921.Add("starGrade", OBF_7206);
			OBF_31921.Add("limitBreakGrade", OBF_1675);
			OBF_31921.Add("totalSkillLevel", OBF_25493);
			OBF_31921.Add("totalPotenPoint", num14);
			OBF_31921.Add("finalAtkFactor", num8);
			OBF_31921.Add("finalHpFactor", num10);
			OBF_31921.Add("finalDefFactor", num12);
			OBF_31921.Add("finalTurnSpeedFactor", num13);
			OBF_31921.Add("finalPotenPoint", num15);
			OBF_31921.Add("finalHitResistFactor", num18);
			OBF_31921.Add("firstScore", num19);
			OBF_31921.Add("secondScore", num22);
			OBF_31921.Add("battleScore", num23);
		}
		return (int)num23;
	}
}
public class OBF_8665
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OBF_22355
	{
		public OBF_14880 attacker;

		public OBF_26401 defender;

		public OBF_3547 damageLog;

		public OBF_15856 host;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OBF_12804
	{
		public OBF_14880 attacker;

		public OBF_26401 defender;

		public OBF_3547 damageLog;
	}

	private static readonly Lazy<OBF_0186> OBF_12880 = new Lazy<OBF_0186>(() => DiContainer.Instance.GetInstance<OBF_0186>());

	public static OBF_27980 OBF_33238(OBF_15856 OBF_4183, OBF_24448? OBF_25681, OBF_14880? OBF_12466, OBF_26401 OBF_7058, OBF_26401? OBF_5141, float OBF_24939, double OBF_22198, double OBF_6561, bool OBF_2230, OBF_11611.OBF_6353 OBF_12860, OBF_3715? OBF_23970)
	{
		OBF_27980 OBF_27981 = new OBF_27980();
		OBF_27981.OBF_10484 = new OBF_3547();
		OBF_3547 OBF_10484 = OBF_27981.OBF_10484;
		if (OBF_12860 == OBF_11611.OBF_6353.DAMAGE_DOT)
		{
			OBF_27981.OBF_26753 = true;
		}
		if (OBF_12466 != null)
		{
			if (OBF_12466.OBF_30294 == OBF_7058.OBF_30294 && OBF_12466.OBF_17789 != OBF_7058.OBF_17789)
			{
				return OBF_27981;
			}
			if (OBF_12466.OBF_1956.OBF_18930)
			{
				OBF_27981.OBF_20824 = OBF_23711.CriticalHit;
				OBF_27981.OBF_21518 = OBF_7058.OBF_2758() + 1;
				return OBF_27981;
			}
		}
		int? num = null;
		if (OBF_7058.OBF_17317 && OBF_4183.OBF_22293.HasValue)
		{
			num = OBF_4183.OBF_22293;
		}
		bool flag = OBF_12860 == OBF_11611.OBF_6353.DAMAGE_DOT || OBF_12860 == OBF_11611.OBF_6353.DAMAGE_INSTANT || OBF_22198 > 0.0;
		int OBF_17203 = 1;
		OBF_4283 OBF_4284 = OBF_12466?.OBF_30945;
		if (OBF_4284 != null && OBF_4284.OBF_6025.OBF_0907() && !flag)
		{
			OBF_17203 = 4;
		}
		double num2 = 0.0;
		if (OBF_25681 == null && OBF_22198 > 0.0)
		{
			num2 = (OBF_10484.OBF_19862 = OBF_22198);
		}
		else
		{
			if (OBF_25681 == null)
			{
				Log.Error("[GetFinalDamage] DamageTemplet is null", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\Stat\\NKMUnitStatManager.cs", 98);
				return OBF_27981;
			}
			if (OBF_22198 > 0.0)
			{
				num2 = OBF_22198;
			}
			else
			{
				num2 = OBF_29609(OBF_4183, OBF_25681, OBF_12466, OBF_7058, OBF_24939, OBF_17203, OBF_12860, OBF_10484);
				num2 += OBF_6561;
			}
			OBF_10484.OBF_19862 = num2;
			OBF_10484.OBF_32039 = OBF_6561;
		}
		OBF_23711 OBF_23712 = OBF_7058.OBF_28743;
		if (flag)
		{
			OBF_7058.OBF_12313(OBF_23711.NormalHit);
			OBF_23712 = OBF_7058.OBF_28743;
		}
		double num3 = OBF_10086(OBF_4183, OBF_12466, OBF_7058, OBF_2230, OBF_10484);
		if (OBF_5141 != null && OBF_7058.OBF_17789 != OBF_5141.OBF_17789 && !OBF_7058.OBF_2308.OBF_29351.Any((OBF_17715 x) => x.OBF_17447.OBF_18206(OBF_11552.SkillNullifier) || x.OBF_17447.OBF_18206(OBF_11552.Invincible)))
		{
			double num4 = (OBF_27981.OBF_7219 = (OBF_10484.OBF_24363 = num2 * OBF_5141.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_SHARE).OBF_28933()));
			OBF_27981.OBF_21225 = OBF_5141.OBF_17789;
			num2 = (OBF_10484.OBF_19862 = num2 - num4);
		}
		num2 = (OBF_10484.OBF_20800 = num2 - num2 * num3);
		double num5 = num2 + num2 * ((OBF_10484.OBF_29259 = OBF_12838(OBF_4183, OBF_12466, OBF_7058, OBF_12860, OBF_23712, OBF_2230, OBF_10484)) - (OBF_10484.OBF_9386 = OBF_14809(OBF_4183, OBF_12466, OBF_7058, OBF_12860, OBF_23712, OBF_2230, OBF_10484)));
		double num6 = OBF_31842(OBF_4183, OBF_12466, OBF_7058, num5, OBF_23970, OBF_10484);
		if (num6 > 0.0)
		{
			num5 = num6;
		}
		OBF_10484.OBF_7516 = num5;
		if (!OBF_2230)
		{
			double num7 = RandomGenerator.Range(9500, 10500).OBF_28933();
			if (OBF_12880.Value.OBF_21264("RANDOM_DAMAGE"))
			{
				num5 *= num7;
				OBF_10484.OBF_31990 = num7;
			}
		}
		if (OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_LIMIT_BY_HP) > 0)
		{
			double num8 = (OBF_10484.OBF_6666 = (double)OBF_7058.OBF_2758() * OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_LIMIT_BY_HP).OBF_28933());
			if (num5 > num8)
			{
				num5 = num8;
			}
		}
		if (num.HasValue)
		{
			double num9 = num.Value.OBF_7259();
			int num10 = (int)Math.Ceiling((double)OBF_7058.OBF_2758() * num9 / 100.0);
			num5 = Math.Min(Math.Max(0, OBF_7058.OBF_10131() - num10), num5);
		}
		int OBF_21518 = (int)num5;
		if (num5 > 2147483647.0)
		{
			OBF_21518 = 2147483647;
		}
		else if (num5 < 1.0)
		{
			OBF_21518 = 1;
		}
		if (OBF_23712 != OBF_23711.Evade && OBF_25681 != null && OBF_25681.OBF_3158 > 0 && (double)OBF_7058.OBF_1455() <= OBF_25681.OBF_3158.OBF_28933())
		{
			OBF_21518 = OBF_7058.OBF_10131() + 1;
		}
		if (OBF_25681 != null && OBF_25681.OBF_13273 > 0)
		{
			OBF_27981.OBF_1430 += (int)(10000.0 * OBF_25681.OBF_13273.OBF_28933());
			if (OBF_27981.OBF_1430 > 0)
			{
				OBF_7058.OBF_29795.OBF_28002(OBF_7058.OBF_29795.OBF_15541 - OBF_27981.OBF_1430);
			}
		}
		OBF_27981.OBF_20824 = OBF_23712;
		OBF_27981.OBF_21518 = OBF_21518;
		return OBF_27981;
	}

	public static int OBF_18744(OBF_15856 OBF_4183, OBF_25854 OBF_33457, OBF_14880 OBF_4462, OBF_26401 OBF_29694, bool OBF_15290)
	{
		double num = (OBF_4462.OBF_30945?.OBF_15683(OBF_4462.OBF_14485()) ?? 0).OBF_28933();
		double num2 = 0.0;
		if (OBF_33457.OBF_27092 != 0)
		{
			num2 += (double)OBF_4462.OBF_14897(OBF_11611.OBF_27739.NST_ATK) * (OBF_33457.OBF_27092.OBF_28933() + num);
		}
		if (OBF_33457.OBF_23252 != 0)
		{
			num2 += (double)OBF_4462.OBF_14897(OBF_11611.OBF_27739.NST_HP) * (OBF_33457.OBF_23252.OBF_28933() + num);
		}
		if (OBF_33457.OBF_28697 != 0)
		{
			num2 += (double)OBF_4462.OBF_14897(OBF_11611.OBF_27739.NST_DEF) * (OBF_33457.OBF_28697.OBF_28933() + num);
		}
		if (OBF_33457.OBF_22137 != 0)
		{
			num2 += (double)OBF_4462.OBF_14897(OBF_11611.OBF_27739.NST_TURN_SPEED) * (OBF_33457.OBF_22137.OBF_28933() + num);
		}
		double num3 = 0.0;
		if (OBF_33457.OBF_16635 != 0)
		{
			num3 += (double)OBF_29694.OBF_14897(OBF_11611.OBF_27739.NST_HP) * (OBF_33457.OBF_16635.OBF_28933() + num);
		}
		double num4 = 0.0;
		double num5 = 0.0;
		if (OBF_4462 is OBF_26964)
		{
			foreach (OBF_26401 item in OBF_4183.OBF_2011(OBF_4462.OBF_30294).OBF_17693)
			{
				if (OBF_33457.OBF_23156 != 0)
				{
					num4 += (double)item.OBF_14897(OBF_11611.OBF_27739.NST_ATK) * (OBF_33457.OBF_23156.OBF_28933() + num);
				}
				if (OBF_33457.OBF_33592 != 0)
				{
					num4 += (double)item.OBF_14897(OBF_11611.OBF_27739.NST_HP) * (OBF_33457.OBF_33592.OBF_28933() + num);
				}
				if (OBF_33457.OBF_24698 != 0)
				{
					num4 += (double)item.OBF_14897(OBF_11611.OBF_27739.NST_DEF) * (OBF_33457.OBF_24698.OBF_28933() + num);
				}
			}
			foreach (OBF_26401 item2 in OBF_4183.OBF_2011(OBF_29694.OBF_30294).OBF_17693)
			{
				if (OBF_33457.OBF_23131 != 0)
				{
					num5 += (double)item2.OBF_14897(OBF_11611.OBF_27739.NST_ATK) * (OBF_33457.OBF_23131.OBF_28933() + num);
				}
				if (OBF_33457.OBF_8165 != 0)
				{
					num5 += (double)item2.OBF_14897(OBF_11611.OBF_27739.NST_HP) * (OBF_33457.OBF_8165.OBF_28933() + num);
				}
				if (OBF_33457.OBF_2859 != 0)
				{
					num5 += (double)item2.OBF_14897(OBF_11611.OBF_27739.NST_DEF) * (OBF_33457.OBF_2859.OBF_28933() + num);
				}
			}
		}
		double num6 = num2 + num3 + num4 + num5;
		int num7 = 10000;
		if (!OBF_15290)
		{
			num7 += OBF_4462.OBF_14897(OBF_11611.OBF_27739.NST_RATE_HEAL_GIVE);
		}
		num7 += OBF_29694.OBF_14897(OBF_11611.OBF_27739.NST_RATE_HEAL_RECEIVE);
		int num8 = (int)(num6 * num7.OBF_28933());
		if (num8 < 0)
		{
			num8 = 0;
		}
		return num8;
	}

	public static bool OBF_11522(OBF_11611.OBF_6635 OBF_25302, OBF_11611.OBF_6635 OBF_29967)
	{
		return OBF_25302 switch
		{
			OBF_11611.OBF_6635.NUAT_SUN => OBF_29967 == OBF_11611.OBF_6635.NUAT_STAR, 
			OBF_11611.OBF_6635.NUAT_MOON => OBF_29967 == OBF_11611.OBF_6635.NUAT_SUN, 
			OBF_11611.OBF_6635.NUAT_STAR => OBF_29967 == OBF_11611.OBF_6635.NUAT_MOON, 
			OBF_11611.OBF_6635.NUAT_ORDER => OBF_29967 == OBF_11611.OBF_6635.NUAT_CHAOS, 
			OBF_11611.OBF_6635.NUAT_CHAOS => OBF_29967 == OBF_11611.OBF_6635.NUAT_ORDER, 
			_ => false, 
		};
	}

	public static bool OBF_6671(OBF_11611.OBF_6635 OBF_25302, OBF_11611.OBF_6635 OBF_29967)
	{
		return OBF_25302 switch
		{
			OBF_11611.OBF_6635.NUAT_SUN => OBF_29967 == OBF_11611.OBF_6635.NUAT_MOON, 
			OBF_11611.OBF_6635.NUAT_MOON => OBF_29967 == OBF_11611.OBF_6635.NUAT_STAR, 
			OBF_11611.OBF_6635.NUAT_STAR => OBF_29967 == OBF_11611.OBF_6635.NUAT_SUN, 
			_ => false, 
		};
	}

	public static int OBF_28028(OBF_14880 OBF_4462, OBF_26401 OBF_7058)
	{
		if (OBF_4462 is OBF_26401 OBF_26402)
		{
			return OBF_7058.OBF_17447.OBF_5793 switch
			{
				OBF_11611.OBF_27492.NURT_STRIKER => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_ROLE_STRIKER), 
				OBF_11611.OBF_27492.NURT_DEFENDER => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_ROLE_DEFENDER), 
				OBF_11611.OBF_27492.NURT_RANGER => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_ROLE_RANGER), 
				OBF_11611.OBF_27492.NURT_CASTER => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_ROLE_CASTER), 
				OBF_11611.OBF_27492.NURT_SUPPORTER => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_ROLE_SUPPORTER), 
				OBF_11611.OBF_27492.NURT_ASSASSIN => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_ROLE_ASSASSIN), 
				_ => 0, 
			};
		}
		return 0;
	}

	public static int OBF_12490(OBF_14880 OBF_4462, OBF_26401 OBF_7058)
	{
		if (OBF_4462 is OBF_26401 OBF_26402)
		{
			return OBF_7058.OBF_22162 switch
			{
				OBF_11611.OBF_6635.NUAT_SUN => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_ADJUST_SUN), 
				OBF_11611.OBF_6635.NUAT_MOON => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_ADJUST_MOON), 
				OBF_11611.OBF_6635.NUAT_STAR => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_ADJUST_STAR), 
				OBF_11611.OBF_6635.NUAT_ORDER => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_ADJUST_ORDER), 
				OBF_11611.OBF_6635.NUAT_CHAOS => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_ADJUST_CHAOS), 
				_ => 0, 
			};
		}
		return 0;
	}

	private static double OBF_16299(OBF_14880 OBF_4462, OBF_26401 OBF_7058)
	{
		double result = 0.0;
		if (OBF_4462 is OBF_26401 OBF_26402)
		{
			if (OBF_11522(OBF_26402.OBF_22162, OBF_7058.OBF_22162))
			{
				result = 0.05;
				result += OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_ADJUST).OBF_28933();
			}
			if (OBF_6671(OBF_26402.OBF_22162, OBF_7058.OBF_22162))
			{
				result = -0.05;
			}
		}
		return result;
	}

	private static int OBF_9363(OBF_14880 OBF_4462, OBF_26401 OBF_7058)
	{
		if (OBF_4462 is OBF_26401 OBF_26402)
		{
			return OBF_26402.OBF_17447.OBF_5793 switch
			{
				OBF_11611.OBF_27492.NURT_STRIKER => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_ROLE_STRIKER), 
				OBF_11611.OBF_27492.NURT_DEFENDER => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_ROLE_DEFENDER), 
				OBF_11611.OBF_27492.NURT_RANGER => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_ROLE_RANGER), 
				OBF_11611.OBF_27492.NURT_CASTER => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_ROLE_CASTER), 
				OBF_11611.OBF_27492.NURT_SUPPORTER => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_ROLE_SUPPORTER), 
				OBF_11611.OBF_27492.NURT_ASSASSIN => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_ROLE_ASSASSIN), 
				_ => 0, 
			};
		}
		return 0;
	}

	private static int OBF_20161(OBF_14880 OBF_4462, OBF_26401 OBF_7058)
	{
		if (OBF_4462 is OBF_26401 OBF_26402)
		{
			int num = 0;
			OBF_11611.OBF_6635 OBF_6635 = OBF_26402.OBF_22162;
			OBF_11611.OBF_6635 OBF_6636 = OBF_7058.OBF_22162;
			if ((OBF_6635 == OBF_11611.OBF_6635.NUAT_SUN && OBF_6636 == OBF_11611.OBF_6635.NUAT_STAR) || (OBF_6635 == OBF_11611.OBF_6635.NUAT_STAR && OBF_6636 == OBF_11611.OBF_6635.NUAT_MOON) || (OBF_6635 == OBF_11611.OBF_6635.NUAT_MOON && OBF_6636 == OBF_11611.OBF_6635.NUAT_SUN) || (OBF_6635 == OBF_11611.OBF_6635.NUAT_ORDER && OBF_6636 == OBF_11611.OBF_6635.NUAT_CHAOS) || (OBF_6635 == OBF_11611.OBF_6635.NUAT_CHAOS && OBF_6636 == OBF_11611.OBF_6635.NUAT_ORDER))
			{
				num = OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_ADJUST);
			}
			return num + OBF_26402.OBF_22162 switch
			{
				OBF_11611.OBF_6635.NUAT_SUN => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_ADJUST_SUN), 
				OBF_11611.OBF_6635.NUAT_MOON => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_ADJUST_MOON), 
				OBF_11611.OBF_6635.NUAT_STAR => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_ADJUST_STAR), 
				OBF_11611.OBF_6635.NUAT_ORDER => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_ADJUST_ORDER), 
				OBF_11611.OBF_6635.NUAT_CHAOS => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_ADJUST_CHAOS), 
				_ => 0, 
			};
		}
		return 0;
	}

	private static int OBF_25728(OBF_14880 OBF_4462)
	{
		if (OBF_4462 is OBF_26401 OBF_26402)
		{
			return OBF_26402.OBF_29888 switch
			{
				OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_SKILL_ATTACK), 
				OBF_11611.OBF_20984.NSI_SKILL_2_SPECIAL => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_SKILL_SPECIAL), 
				OBF_11611.OBF_20984.NSI_SKILL_3_HYPER => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_SKILL_HYPER), 
				_ => 0, 
			} + OBF_26402.OBF_30945?.OBF_6025 switch
			{
				OBF_11611.OBF_12139.NSTT_ENEMY_ONE => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_SKILL_ENEMY_ONE), 
				OBF_11611.OBF_12139.NSTT_ENEMY_ALL => OBF_26402.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_SKILL_ENEMY_ALL), 
				_ => 0, 
			};
		}
		return 0;
	}

	private static int OBF_18721(OBF_14880 OBF_4462, OBF_26401 OBF_7058)
	{
		if (OBF_4462 is OBF_26401 OBF_26402)
		{
			return OBF_26402.OBF_29888 switch
			{
				OBF_11611.OBF_20984.NSI_SKILL_1_ATTACK => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_SKILL_ATTACK), 
				OBF_11611.OBF_20984.NSI_SKILL_2_SPECIAL => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_SKILL_SPECIAL), 
				OBF_11611.OBF_20984.NSI_SKILL_3_HYPER => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_SKILL_HYPER), 
				_ => 0, 
			} + OBF_26402.OBF_30945?.OBF_6025 switch
			{
				OBF_11611.OBF_12139.NSTT_ENEMY_ONE => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_SKILL_ENEMY_ONE), 
				OBF_11611.OBF_12139.NSTT_ENEMY_ALL => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_SKILL_ENEMY_ALL), 
				_ => 0, 
			};
		}
		return 0;
	}

	private static double OBF_29609(OBF_15856 OBF_4183, OBF_24448 OBF_25681, OBF_14880? OBF_12466, OBF_26401 OBF_7058, double OBF_24939, int OBF_17203, OBF_11611.OBF_6353 OBF_12860, OBF_3547 OBF_10484)
	{
		double num = OBF_3748(OBF_12466, OBF_7058, OBF_17203, OBF_10484);
		double num2 = OBF_12924(OBF_4183, OBF_25681, OBF_12466, OBF_7058, OBF_24939, OBF_17203, OBF_12860, OBF_10484);
		return num + num2;
	}

	private static double OBF_3748(OBF_14880? OBF_12466, OBF_26401 OBF_7058, int OBF_17203, OBF_3547 OBF_10484)
	{
		double num = 0.0;
		double num2 = OBF_12466?.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_PER_MAX_TARGET_HP).OBF_28933() ?? 0.0;
		double num3 = OBF_12466?.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_PER_NOW_TARGET_HP).OBF_28933() ?? 0.0;
		if (num2 > 0.0)
		{
			num += (double)OBF_7058.OBF_2758() * num2;
		}
		if (num3 > 0.0)
		{
			num += (double)OBF_7058.OBF_10131() * num3;
		}
		return OBF_10484.OBF_33145 = num / (double)OBF_17203;
	}

	private static double OBF_12924(OBF_15856 OBF_4183, OBF_24448 OBF_25681, OBF_14880? OBF_12466, OBF_26401 OBF_29694, double OBF_24939, int OBF_17203, OBF_11611.OBF_6353 OBF_12860, OBF_3547 OBF_10484)
	{
		int num = (OBF_12466?.OBF_30945?.OBF_18951(OBF_12466.OBF_14485())).GetValueOrDefault();
		if (OBF_12860 == OBF_11611.OBF_6353.DAMAGE_DOT)
		{
			num = 0;
			OBF_10484.OBF_20665 = 0;
		}
		OBF_10484.OBF_21872 = OBF_25681.OBF_27092;
		OBF_10484.OBF_14252 = OBF_25681.OBF_23252;
		OBF_10484.OBF_31653 = OBF_25681.OBF_28697;
		OBF_10484.OBF_5978 = OBF_25681.OBF_22137;
		OBF_10484.OBF_27025 = OBF_25681.OBF_27092 + ((OBF_25681.OBF_27092 != 0) ? num : 0);
		double num2 = (OBF_25681.OBF_27092 + ((OBF_25681.OBF_27092 != 0) ? num : 0)).OBF_28933() * OBF_24939 / (double)OBF_17203;
		double num3 = OBF_25681.OBF_23252.OBF_28933() * OBF_24939 / (double)OBF_17203;
		double num4 = OBF_25681.OBF_28697.OBF_28933() * OBF_24939 / (double)OBF_17203;
		double num5 = OBF_25681.OBF_22137.OBF_28933();
		OBF_10484.OBF_17909 = OBF_12466?.OBF_14897(OBF_11611.OBF_27739.NST_ATK) ?? 0;
		OBF_10484.OBF_4049 = OBF_12466?.OBF_14897(OBF_11611.OBF_27739.NST_HP) ?? 0;
		OBF_10484.OBF_13319 = OBF_12466?.OBF_14897(OBF_11611.OBF_27739.NST_DEF) ?? 0;
		OBF_10484.OBF_31206 = OBF_12466?.OBF_14897(OBF_11611.OBF_27739.NST_TURN_SPEED) ?? 0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		double num9 = 0.0;
		double num10 = 0.0;
		double num11 = 0.0;
		if (OBF_12466 is OBF_26964)
		{
			OBF_10484.OBF_22006 = OBF_25681.OBF_23156;
			OBF_10484.OBF_23600 = OBF_25681.OBF_33592;
			OBF_10484.OBF_34464 = OBF_25681.OBF_24698;
			OBF_10484.OBF_7566 = OBF_25681.OBF_23131;
			OBF_10484.OBF_22619 = OBF_25681.OBF_8165;
			OBF_10484.OBF_25081 = OBF_25681.OBF_2859;
			double num12 = (OBF_25681.OBF_23156 + ((OBF_25681.OBF_23156 != 0) ? num : 0)).OBF_28933() * OBF_24939 / (double)OBF_17203;
			double num13 = (OBF_25681.OBF_33592 + ((OBF_25681.OBF_33592 != 0) ? num : 0)).OBF_28933() * OBF_24939 / (double)OBF_17203;
			double num14 = (OBF_25681.OBF_24698 + ((OBF_25681.OBF_24698 != 0) ? num : 0)).OBF_28933() * OBF_24939 / (double)OBF_17203;
			double num15 = (OBF_25681.OBF_23131 + ((OBF_25681.OBF_23131 != 0) ? num : 0)).OBF_28933() * OBF_24939 / (double)OBF_17203;
			double num16 = (OBF_25681.OBF_8165 + ((OBF_25681.OBF_8165 != 0) ? num : 0)).OBF_28933() * OBF_24939 / (double)OBF_17203;
			double num17 = (OBF_25681.OBF_2859 + ((OBF_25681.OBF_2859 != 0) ? num : 0)).OBF_28933() * OBF_24939 / (double)OBF_17203;
			int num18 = 0;
			int num19 = 0;
			int num20 = 0;
			int num21 = 0;
			int num22 = 0;
			int num23 = 0;
			foreach (OBF_26401 item in OBF_4183.OBF_2011(OBF_12466.OBF_30294).OBF_17693)
			{
				num18 += item.OBF_14897(OBF_11611.OBF_27739.NST_ATK);
				num19 += item.OBF_14897(OBF_11611.OBF_27739.NST_HP);
				num20 += item.OBF_14897(OBF_11611.OBF_27739.NST_DEF);
			}
			foreach (OBF_26401 item2 in OBF_4183.OBF_2011(OBF_29694.OBF_30294).OBF_17693)
			{
				num21 += item2.OBF_14897(OBF_11611.OBF_27739.NST_ATK);
				num22 += item2.OBF_14897(OBF_11611.OBF_27739.NST_HP);
				num23 += item2.OBF_14897(OBF_11611.OBF_27739.NST_DEF);
			}
			OBF_10484.OBF_26426 = num18;
			OBF_10484.OBF_23202 = num19;
			OBF_10484.OBF_16475 = num20;
			OBF_10484.OBF_21875 = num21;
			OBF_10484.OBF_12600 = num22;
			OBF_10484.OBF_28835 = num23;
			num6 = (double)num18 * num12;
			num7 = (double)num19 * num13;
			num8 = (double)num20 * num14;
			num9 = (double)num21 * num15;
			num10 = (double)num22 * num16;
			num11 = (double)num23 * num17;
		}
		double num24 = ((double)(OBF_12466?.OBF_14897(OBF_11611.OBF_27739.NST_ATK) ?? 0) * num2 + (double)(OBF_12466?.OBF_14897(OBF_11611.OBF_27739.NST_HP) ?? 0) * num3 + (double)(OBF_12466?.OBF_14897(OBF_11611.OBF_27739.NST_DEF) ?? 0) * num4 + (num6 + num7 + num8 + num9 + num10 + num11)) * (1.0 + (OBF_12466?.OBF_14897(OBF_11611.OBF_27739.NST_TURN_SPEED) ?? 0).OBF_7259() * num5);
		OBF_10484.OBF_12912 = OBF_17203;
		OBF_10484.OBF_2898 = num24;
		OBF_10484.OBF_20518 = OBF_26925.OBF_20393.OBF_29600;
		return num24 * OBF_26925.OBF_20393.OBF_29600;
	}

	private static double OBF_12838(OBF_15856 OBF_4183, OBF_14880? OBF_12466, OBF_26401 OBF_7058, OBF_11611.OBF_6353 OBF_12860, OBF_23711 OBF_20824, bool OBF_2230, OBF_3547 OBF_10484)
	{
		OBF_22355 OBF_22355 = default(OBF_22355);
		OBF_22355.attacker = OBF_12466;
		OBF_22355.defender = OBF_7058;
		OBF_22355.damageLog = OBF_10484;
		OBF_22355.host = OBF_4183;
		if (OBF_2230)
		{
			OBF_22355.damageLog.OBF_2230 = true;
			return 0.0;
		}
		return OBF_2125(ref OBF_22355) + OBF_19628(ref OBF_22355) + OBF_6139(ref OBF_22355) + OBF_15211(ref OBF_22355) + OBF_11646(ref OBF_22355) + OBF_32331(ref OBF_22355) + OBF_29814(OBF_12860, ref OBF_22355) + OBF_6758(OBF_20824, ref OBF_22355) + OBF_10635(OBF_22355.defender, ref OBF_22355) + OBF_4560(OBF_22355.attacker, ref OBF_22355);
	}

	private static double OBF_14809(OBF_15856 OBF_4183, OBF_14880? OBF_12466, OBF_26401 OBF_7058, OBF_11611.OBF_6353 OBF_12860, OBF_23711 OBF_20824, bool OBF_2230, OBF_3547 OBF_10484)
	{
		OBF_12804 OBF_12804 = default(OBF_12804);
		OBF_12804.attacker = OBF_12466;
		OBF_12804.defender = OBF_7058;
		OBF_12804.damageLog = OBF_10484;
		if (OBF_2230)
		{
			OBF_12804.damageLog.OBF_2230 = true;
			return 0.0;
		}
		double num = OBF_16473(OBF_20824, ref OBF_12804) + OBF_21829(ref OBF_12804) + OBF_5409(ref OBF_12804) + OBF_20946(ref OBF_12804) + OBF_22238(OBF_12804.attacker, OBF_12804.defender, ref OBF_12804);
		if (OBF_12860 != OBF_11611.OBF_6353.DAMAGE_DOT && OBF_12804.attacker != null)
		{
			num += OBF_8701(ref OBF_12804);
		}
		double num2 = OBF_26925.OBF_20393.OBF_29950.OBF_12125(OBF_11611.OBF_10860.RATE_DAMAGE_REDUCE_TOTAL_LIMIT);
		if (num2 > 0.0 && num > num2)
		{
			num = num2;
		}
		return num;
	}

	private static double OBF_10086(OBF_15856 OBF_4183, OBF_14880? OBF_12466, OBF_26401 OBF_7058, bool OBF_2230, OBF_3547 OBF_10484)
	{
		double result = 0.0;
		if (OBF_2230)
		{
			OBF_10484.OBF_2230 = true;
			return result;
		}
		double num = OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_DEF);
		double num2 = OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_HP_GROWN_DEF).OBF_28933();
		num2 *= (double)(1f - OBF_7058.OBF_1455());
		num += num * num2;
		result = num / (num + (double)(OBF_4183.OBF_15928() ? OBF_26925.OBF_22476.OBF_30927 : OBF_26925.OBF_20393.OBF_18700));
		OBF_10484.OBF_1598 = num;
		OBF_10484.OBF_21119 = num2;
		OBF_10484.OBF_1891 = result;
		double num3 = OBF_10102(OBF_12466, OBF_7058, OBF_10484);
		result -= result * num3;
		if (result < 0.0)
		{
			result = 0.0;
		}
		OBF_10484.OBF_2233 = result;
		return result;
	}

	private static double OBF_10102(OBF_14880? OBF_12466, OBF_26401 OBF_7058, OBF_3547 OBF_10484)
	{
		double num = OBF_12466?.OBF_14897(OBF_11611.OBF_27739.NST_RATE_PENETRATE_DEF).OBF_28933() ?? 0.0;
		double num2 = OBF_7058?.OBF_14897(OBF_11611.OBF_27739.NST_RATE_PENETRATE_DEF_RESIST).OBF_28933() ?? 0.0;
		num = (OBF_10484.OBF_26182 = num - num2);
		OBF_10484.OBF_7708 = num2;
		return num;
	}

	private static double OBF_31842(OBF_15856 OBF_4183, OBF_14880? OBF_12466, OBF_26401 OBF_7058, double OBF_20703, OBF_3715? OBF_23970, OBF_3547 OBF_10484)
	{
		double result = 0.0;
		int num = 10000;
		OBF_3715 OBF_3716 = OBF_3715.Observer;
		if (OBF_12466 != null)
		{
			OBF_3716 = OBF_12466.OBF_30294;
		}
		else
		{
			if (!OBF_23970.HasValue)
			{
				return result;
			}
			OBF_3716 = OBF_23970.Value;
		}
		if (OBF_3716 == OBF_7058.OBF_30294)
		{
			return result;
		}
		switch (OBF_3716)
		{
		case OBF_3715.Ateam:
			num = OBF_4183.OBF_10764;
			break;
		case OBF_3715.Bteam:
			num = OBF_4183.OBF_17618;
			break;
		}
		if (num <= 0 || num == 10000)
		{
			return result;
		}
		double num2 = num.OBF_28933();
		result = OBF_20703 * num2;
		OBF_10484.OBF_26814 = num2;
		return result;
	}

	[CompilerGenerated]
	internal static double OBF_2125(ref OBF_22355 P_0)
	{
		if (P_0.attacker is OBF_26401)
		{
			double num = OBF_16299(P_0.attacker, P_0.defender);
			P_0.damageLog.OBF_8864 = num;
			P_0.damageLog.OBF_28732 = OBF_11522(P_0.attacker.OBF_22162, P_0.defender.OBF_22162);
			return num;
		}
		return 0.0;
	}

	[CompilerGenerated]
	internal static double OBF_19628(ref OBF_22355 P_0)
	{
		if (P_0.attacker is OBF_26401)
		{
			double num = P_0.attacker.OBF_14897(OBF_11611.OBF_27739.NST_RATE_HP_GROWN_ATK).OBF_28933();
			num *= (double)(1f - ((OBF_26401)P_0.attacker).OBF_1455());
			P_0.damageLog.OBF_2927 = num;
			return num;
		}
		return 0.0;
	}

	[CompilerGenerated]
	internal static double OBF_6139(ref OBF_22355 P_0)
	{
		double num = P_0.attacker?.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP).OBF_28933() ?? 0.0;
		num += P_0.host.OBF_25867.OBF_12121(P_0.attacker, P_0.defender);
		double num2 = (P_0.attacker?.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_TARGET_BUFF_COUNT).OBF_28933() ?? 0.0) * (double)P_0.defender.OBF_2308.OBF_29351.Count((OBF_17715 buff) => buff.OBF_17447.OBF_27420);
		double num3 = (P_0.attacker?.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_TARGET_DEBUFF_COUNT).OBF_28933() ?? 0.0) * (double)P_0.defender.OBF_2308.OBF_29351.Count((OBF_17715 buff) => buff.OBF_17447.OBF_25566);
		num += num2 + num3;
		P_0.damageLog.OBF_32419 = num;
		return num;
	}

	[CompilerGenerated]
	internal static double OBF_15211(ref OBF_22355 P_0)
	{
		P_0.damageLog.OBF_30257 = false;
		if (OBF_26925.OBF_20393.OBF_2139.OBF_27716 && P_0.defender.OBF_29795.OBF_27599 != OBF_11611.OBF_20984.NSI_INVALID && P_0.defender.OBF_29795.OBF_27599 == P_0.attacker?.OBF_29888)
		{
			P_0.damageLog.OBF_30257 = true;
			return OBF_26925.OBF_20393.OBF_2139.OBF_1742;
		}
		return 0.0;
	}

	[CompilerGenerated]
	internal static double OBF_11646(ref OBF_22355 P_0)
	{
		if (P_0.attacker == null)
		{
			return 0.0;
		}
		double num = OBF_28028(P_0.attacker, P_0.defender).OBF_28933();
		P_0.damageLog.OBF_21369 = num;
		return num;
	}

	[CompilerGenerated]
	internal static double OBF_32331(ref OBF_22355 P_0)
	{
		if (P_0.attacker == null)
		{
			return 0.0;
		}
		double num = OBF_12490(P_0.attacker, P_0.defender).OBF_28933();
		P_0.damageLog.OBF_8097 = num;
		return num;
	}

	[CompilerGenerated]
	internal static double OBF_29814(OBF_11611.OBF_6353 OBF_12860, ref OBF_22355 P_1)
	{
		if (OBF_12860 == OBF_11611.OBF_6353.DAMAGE_DOT || P_1.attacker == null)
		{
			return 0.0;
		}
		double num = OBF_25728(P_1.attacker).OBF_28933();
		P_1.damageLog.OBF_27055 = num;
		return num;
	}

	[CompilerGenerated]
	internal static double OBF_6758(OBF_23711 OBF_20824, ref OBF_22355 P_1)
	{
		if (OBF_20824 != OBF_23711.CriticalHit)
		{
			return 0.0;
		}
		int num = (P_1.attacker?.OBF_14897(OBF_11611.OBF_27739.NST_RATE_CRITICAL_DAMAGE) ?? 0) - P_1.defender.OBF_14897(OBF_11611.OBF_27739.NST_RATE_CRITICAL_DAMAGE_REDUCE);
		if (num < 0)
		{
			num = 0;
		}
		double num2 = num.OBF_28933();
		P_1.damageLog.OBF_11830 = num2;
		return num2;
	}

	[CompilerGenerated]
	internal static double OBF_10635(OBF_26401 OBF_7058, ref OBF_22355 P_1)
	{
		double num = 0.0;
		if (OBF_7058.OBF_22121.OBF_21481())
		{
			num = P_1.attacker?.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_BREAK).OBF_28933() ?? 0.0;
		}
		P_1.damageLog.OBF_25012 = num;
		return num;
	}

	[CompilerGenerated]
	internal static double OBF_4560(OBF_14880? OBF_12466, ref OBF_22355 P_1)
	{
		P_1.damageLog.OBF_30298 = 0.0;
		if (OBF_12466 == null)
		{
			return 0.0;
		}
		double num = OBF_12466.OBF_17447.OBF_29887 switch
		{
			OBF_33319.UAT_SLASH => OBF_12466.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_UNIT_SLASH).OBF_28933(), 
			OBF_33319.UAT_IMPACT => OBF_12466.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_UNIT_IMPACT).OBF_28933(), 
			OBF_33319.UAT_ELEMENT => OBF_12466.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_UNIT_ELEMENT).OBF_28933(), 
			OBF_33319.UAT_SPIRIT => OBF_12466.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_UNIT_SPIRIT).OBF_28933(), 
			OBF_33319.UAT_VOID => OBF_12466.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_UP_UNIT_VOID).OBF_28933(), 
			_ => 0.0, 
		};
		P_1.damageLog.OBF_30298 = num;
		return num;
	}

	[CompilerGenerated]
	internal static double OBF_16473(OBF_23711 OBF_20824, ref OBF_12804 P_1)
	{
		if (P_1.attacker is OBF_26401)
		{
			double num = P_1.defender.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE).OBF_28933();
			P_1.damageLog.OBF_5092 = num;
			if (OBF_20824 != OBF_23711.CriticalHit)
			{
				num += P_1.defender.OBF_14897(OBF_11611.OBF_27739.NST_RATE_NONCRITICAL_DAMAGE_REDUCE).OBF_28933();
				P_1.damageLog.OBF_21271 = P_1.defender.OBF_14897(OBF_11611.OBF_27739.NST_RATE_NONCRITICAL_DAMAGE_REDUCE).OBF_28933();
			}
			if (P_1.attacker is OBF_26401)
			{
				P_1.damageLog.OBF_32581 = ((OBF_26401)P_1.attacker).OBF_30043.OBF_18206(OBF_11552.ForceHit);
			}
			P_1.damageLog.OBF_7212 = P_1.defender.OBF_30043.OBF_18206(OBF_11552.ForceEvade);
			P_1.damageLog.OBF_16099 = P_1.attacker.OBF_14897(OBF_11611.OBF_27739.NST_RATE_HIT);
			P_1.damageLog.OBF_9021 = P_1.attacker.OBF_14897(OBF_11611.OBF_27739.NST_RATE_EVADE);
			if (OBF_20824 == OBF_23711.Evade)
			{
				num += 0.5;
			}
			return num;
		}
		return 0.0;
	}

	[CompilerGenerated]
	internal static double OBF_21829(ref OBF_12804 P_0)
	{
		if (P_0.attacker == null)
		{
			return 0.0;
		}
		double num = OBF_9363(P_0.attacker, P_0.defender).OBF_28933();
		P_0.damageLog.OBF_20292 = num;
		return num;
	}

	[CompilerGenerated]
	internal static double OBF_5409(ref OBF_12804 P_0)
	{
		if (P_0.attacker == null)
		{
			return 0.0;
		}
		double num = OBF_20161(P_0.attacker, P_0.defender).OBF_28933();
		P_0.damageLog.OBF_2441 = num;
		return num;
	}

	[CompilerGenerated]
	internal static double OBF_8701(ref OBF_12804 P_0)
	{
		double num = OBF_18721(P_0.attacker, P_0.defender).OBF_28933();
		P_0.damageLog.OBF_18105 = num;
		return num;
	}

	[CompilerGenerated]
	internal static double OBF_20946(ref OBF_12804 P_0)
	{
		double num = 0.0;
		if (P_0.attacker is OBF_26401 OBF_26402 && OBF_26402.OBF_22121.OBF_21481())
		{
			num = P_0.defender.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_BREAK).OBF_28933();
		}
		P_0.damageLog.OBF_10330 = num;
		return num;
	}

	[CompilerGenerated]
	internal static double OBF_22238(OBF_14880? OBF_12466, OBF_26401 OBF_7058, ref OBF_12804 P_2)
	{
		P_2.damageLog.OBF_16222 = 0.0;
		if (!(OBF_12466 is OBF_26401 OBF_26402))
		{
			return 0.0;
		}
		double num = OBF_26402.OBF_17447.OBF_29887 switch
		{
			OBF_33319.UAT_SLASH => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_UNIT_SLASH).OBF_28933(), 
			OBF_33319.UAT_IMPACT => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_UNIT_IMPACT).OBF_28933(), 
			OBF_33319.UAT_ELEMENT => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_UNIT_ELEMENT).OBF_28933(), 
			OBF_33319.UAT_SPIRIT => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_UNIT_SPIRIT).OBF_28933(), 
			OBF_33319.UAT_VOID => OBF_7058.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DAMAGE_REDUCE_UNIT_VOID).OBF_28933(), 
			_ => 0.0, 
		};
		P_2.damageLog.OBF_16222 = num;
		return num;
	}
}
public sealed class OBF_18799
{
	public readonly struct OBF_22718
	{
		public int OBF_5278 { get; }

		public int OBF_7221 { get; }

		public int OBF_3409 { get; }

		public OBF_22718(int OBF_21147, int OBF_32830, int OBF_31708)
		{
			<OBF_26853>k__BackingField = OBF_21147;
			<OBF_30241>k__BackingField = OBF_32830;
			<OBF_12855>k__BackingField = OBF_31708;
		}
	}

	private OBF_14243? OBF_10429;

	private OBF_14243? OBF_32375;

	private OBF_14243? OBF_2968;

	private OBF_14243? OBF_27882;

	private OBF_14243? OBF_10404;

	private OBF_14243? OBF_23679;

	private OBF_14243? OBF_15177;

	private List<OBF_3750> OBF_26593 = new List<OBF_3750>();

	private OBF_30634 OBF_8045 = OBF_30634.OBF_13537;

	private bool OBF_33988 = true;

	private bool OBF_6395;

	private bool OBF_27713;

	private bool OBF_8371 = true;

	private bool OBF_4337 = true;

	public OBF_14243 OBF_33627(OBF_11874 OBF_24232)
	{
		OBF_11669 OBF_7368;
		return OBF_33627(OBF_24232, out OBF_7368);
	}

	public OBF_14243 OBF_33627(OBF_11874 OBF_24232, bool OBF_20116)
	{
		OBF_11669 OBF_7368;
		return OBF_33627(OBF_24232, OBF_20116, out OBF_7368);
	}

	public OBF_14243 OBF_33627(OBF_11874 OBF_24232, out OBF_11669? OBF_7368)
	{
		return OBF_33627(OBF_24232, OBF_20116: false, out OBF_7368);
	}

	public OBF_14243 OBF_33627(OBF_11874 OBF_24232, bool OBF_20116, out OBF_11669? OBF_7368)
	{
		OBF_7368 = OBF_11669.OBF_33596(OBF_24232, OBF_20116);
		if (OBF_7368 == null)
		{
			return new OBF_14243();
		}
		OBF_2105(null);
		OBF_1928(null);
		OBF_31268(OBF_10133: false);
		OBF_18564(OBF_31442: false);
		OBF_23028(null);
		OBF_1302(new List<OBF_3750>());
		OBF_7558 OBF_29334;
		return OBF_9980(OBF_7368, out OBF_29334);
	}

	public OBF_14243 OBF_9980(OBF_11669 OBF_7368, out OBF_7558 OBF_29334)
	{
		Dictionary<OBF_11611.OBF_27739, OBF_22718> dictionary = new Dictionary<OBF_11611.OBF_27739, OBF_22718>();
		foreach (OBF_11611.OBF_27739 item in OBF_11611.OBF_26294)
		{
			OBF_11611.OBF_27739? OBF_27739 = item.OBF_33335();
			if (OBF_27739.HasValue)
			{
				int num = OBF_7368.OBF_31866.OBF_18206(item);
				if (OBF_33988)
				{
					num += OBF_7368.OBF_29735.OBF_18206(item);
				}
				num += OBF_10429?.OBF_18206(item) ?? 0;
				num += OBF_32375?.OBF_18206(item) ?? 0;
				num += OBF_7368.OBF_27512.OBF_18206(item);
				num += OBF_7368.OBF_9851.OBF_18206(item);
				int num2 = OBF_7368.OBF_3415.OBF_18206(item);
				num2 += OBF_27882?.OBF_18206(item) ?? 0;
				num2 += OBF_7368.OBF_17966.OBF_18206(item);
				num2 += (OBF_8371 ? OBF_7368.OBF_17650.OBF_18206(item) : 0);
				num2 += OBF_2968?.OBF_18206(item) ?? 0;
				num2 += (OBF_4337 ? OBF_7368.OBF_4914.OBF_18206(item) : 0);
				if (!OBF_6395)
				{
					num2 += OBF_7368.OBF_6584.OBF_18206(item);
				}
				num2 += OBF_7368.OBF_10244.OBF_18206(item);
				int num3 = OBF_15177?.OBF_18206(item) ?? 0;
				num3 += OBF_10404?.OBF_18206(item) ?? 0;
				if (item == OBF_11611.OBF_27739.NST_NV_RATE_HP && num3 < -9900)
				{
					num3 = -9900;
				}
				num3 += OBF_23679?.OBF_18206(item) ?? 0;
				if (OBF_29721(item, num3, out var OBF_2332))
				{
					num3 = OBF_2332;
				}
				dictionary.Add(OBF_27739.Value, new OBF_22718(num, num2, num3));
			}
		}
		OBF_29334 = new OBF_7558
		{
			OBF_24931 = dictionary.Select((KeyValuePair<OBF_11611.OBF_27739, OBF_22718> e) => new OBF_30005
			{
				OBF_26324 = e.Key,
				OBF_20577 = e.Value.OBF_5278
			}).ToList(),
			OBF_0623 = dictionary.Select((KeyValuePair<OBF_11611.OBF_27739, OBF_22718> e) => new OBF_30005
			{
				OBF_26324 = e.Key,
				OBF_20577 = e.Value.OBF_7221
			}).ToList(),
			OBF_23026 = dictionary.Select((KeyValuePair<OBF_11611.OBF_27739, OBF_22718> e) => new OBF_30005
			{
				OBF_26324 = e.Key,
				OBF_20577 = e.Value.OBF_3409
			}).ToList(),
			OBF_10871 = OBF_8045.OBF_2128(OBF_11611.OBF_27739.NST_HP),
			OBF_22809 = OBF_8045.OBF_17953(OBF_11611.OBF_27739.NST_HP),
			OBF_4485 = OBF_8045.OBF_22025(OBF_11611.OBF_27739.NST_HP),
			OBF_11773 = OBF_8045.OBF_26855(OBF_11611.OBF_27739.NST_HP),
			OBF_11139 = OBF_8045.OBF_0211(OBF_11611.OBF_27739.NST_HP)
		};
		OBF_14243 OBF_14244 = new OBF_14243();
		OBF_14243 OBF_14245 = new OBF_14243();
		OBF_14243 OBF_14246 = new OBF_14243();
		OBF_14243 OBF_14247 = new OBF_14243();
		OBF_14243 OBF_14248 = new OBF_14243();
		OBF_14243 OBF_14249 = new OBF_14243();
		foreach (OBF_11611.OBF_27739 value2 in EnumUtil<OBF_11611.OBF_27739>.GetValues())
		{
			if (!value2.OBF_2137())
			{
				int num4 = OBF_10429?.OBF_18206(value2) ?? 0;
				int num5 = OBF_32375?.OBF_18206(value2) ?? 0;
				int num6 = OBF_2968?.OBF_18206(value2) ?? 0;
				int num7 = OBF_27882?.OBF_18206(value2) ?? 0;
				int num8 = OBF_15177?.OBF_18206(value2) ?? 0;
				int num9 = ((!OBF_6395) ? OBF_7368.OBF_6584.OBF_18206(value2) : 0);
				int num10 = OBF_10404?.OBF_18206(value2) ?? 0;
				int num11 = OBF_23679?.OBF_18206(value2) ?? 0;
				double num12 = OBF_8045.OBF_2128(value2).OBF_28933();
				double num13 = OBF_8045.OBF_17953(value2).OBF_28933();
				double num14 = OBF_8045.OBF_22025(value2).OBF_28933();
				double num15 = OBF_8045.OBF_26855(value2).OBF_28933();
				double num16 = OBF_8045.OBF_0211(value2).OBF_28933();
				if (!dictionary.TryGetValue(value2, out var value))
				{
					value = new OBF_22718(0, 0, 0);
				}
				double num17 = 0.0;
				int num18 = OBF_7368.OBF_31866.OBF_18206(value2);
				num18 += num4;
				num18 += num5;
				double num19 = (double)OBF_7368.OBF_29735.OBF_18206(value2) * num12 + (double)OBF_7368.OBF_11744.OBF_18206(value2) * num14 + (double)OBF_7368.OBF_27512.OBF_18206(value2) * num15;
				num17 = (double)num18 + num19;
				num17 = num17 + (double)OBF_7368.OBF_9851.OBF_18206(value2) * num12 + num17 * value.OBF_5278.OBF_28933();
				double num20 = num7;
				num20 += (double)OBF_7368.OBF_17966.OBF_18206(value2);
				num20 += (double)(OBF_4337 ? OBF_7368.OBF_4914.OBF_18206(value2) : 0);
				num20 += (double)num9;
				num20 += (double)OBF_7368.OBF_10244.OBF_18206(value2);
				double num21 = 0.0;
				if (OBF_8371)
				{
					num21 = (double)OBF_7368.OBF_17650.OBF_18206(value2) * num16;
				}
				num17 = num17 + num20 * num12 + (double)num6 * num13 + num21 + num17 * value.OBF_7221.OBF_28933();
				OBF_14247.OBF_30891(value2, (int)num17);
				int num22 = num8;
				num22 += num10;
				num22 += num11;
				int OBF_26105 = (int)Math.Floor(num17 + (double)num22 + num17 * value.OBF_3409.OBF_28933());
				if (OBF_29721(value2, OBF_26105, out var OBF_2333))
				{
					OBF_26105 = OBF_2333;
				}
				OBF_26105 = OBF_4778(value2, OBF_26105);
				OBF_14244.OBF_30891(value2, num18);
				OBF_14245.OBF_30891(value2, (int)num19);
				OBF_14246.OBF_30891(value2, (int)num20);
				OBF_14248.OBF_30891(value2, num22);
				OBF_14249.OBF_30891(value2, OBF_26105);
			}
		}
		if (OBF_27713)
		{
			OBF_14249.OBF_30891(OBF_11611.OBF_27739.NST_TURN_SPEED, 10000);
		}
		OBF_29334.OBF_27104 = OBF_14244.OBF_23089();
		OBF_29334.OBF_33456 = OBF_14245.OBF_23089();
		OBF_29334.OBF_26242 = OBF_14246.OBF_23089();
		OBF_29334.OBF_13724 = OBF_14247.OBF_23089();
		OBF_29334.OBF_32663 = OBF_14248.OBF_23089();
		OBF_29334.OBF_29181 = OBF_14249.OBF_23089();
		return OBF_14249;
	}

	public OBF_18799 OBF_6272(OBF_14243? OBF_27882)
	{
		this.OBF_27882 = OBF_27882;
		return this;
	}

	public OBF_18799 OBF_3059(OBF_14243? OBF_2968)
	{
		this.OBF_2968 = OBF_2968;
		return this;
	}

	public OBF_18799 OBF_6083(OBF_14243? OBF_10429)
	{
		this.OBF_10429 = OBF_10429;
		return this;
	}

	public OBF_18799 OBF_1057(OBF_14243? OBF_32375)
	{
		this.OBF_32375 = OBF_32375;
		return this;
	}

	public OBF_18799 OBF_2105(OBF_14243? OBF_10404)
	{
		this.OBF_10404 = OBF_10404;
		return this;
	}

	public OBF_18799 OBF_1928(OBF_14243? OBF_23679)
	{
		this.OBF_23679 = OBF_23679;
		return this;
	}

	public OBF_18799 OBF_23028(OBF_14243? OBF_15177)
	{
		this.OBF_15177 = OBF_15177;
		return this;
	}

	public OBF_18799 OBF_1302(List<OBF_3750> OBF_30039)
	{
		OBF_26593 = OBF_30039;
		return this;
	}

	public OBF_18799 OBF_23299(OBF_30634 OBF_10871)
	{
		OBF_8045 = OBF_10871;
		return this;
	}

	public OBF_18799 OBF_28676()
	{
		OBF_33988 = false;
		return this;
	}

	public OBF_18799 OBF_31268(bool OBF_10133)
	{
		OBF_6395 = OBF_10133;
		return this;
	}

	public OBF_18799 OBF_18564(bool OBF_31442)
	{
		OBF_27713 = OBF_31442;
		return this;
	}

	public OBF_18799 OBF_34518(bool OBF_31442)
	{
		OBF_8371 = OBF_31442;
		return this;
	}

	private int OBF_4778(OBF_11611.OBF_27739 OBF_20499, int OBF_26105)
	{
		if (!OBF_20499.OBF_2601() && OBF_26105 < 0)
		{
			OBF_26105 = 0;
		}
		int num = OBF_26925.OBF_20393.OBF_27131.OBF_18206(OBF_20499);
		if ((float)num > 0f && num < OBF_26105)
		{
			OBF_26105 = num;
		}
		if (OBF_20499 == OBF_11611.OBF_27739.NST_SUPER_ARMOR && OBF_26105 < 1)
		{
			OBF_26105 = 1;
		}
		return OBF_26105;
	}

	private bool OBF_29721(OBF_11611.OBF_27739 OBF_20499, int OBF_26105, out int OBF_2332)
	{
		if (!OBF_3750.OBF_1627(OBF_26593, OBF_20499, out var OBF_0945))
		{
			OBF_2332 = OBF_26105;
			return false;
		}
		OBF_2332 = OBF_0945.OBF_2895;
		return true;
	}
}
public sealed class OBF_11669
{
	public OBF_14243 OBF_31866 { get; }

	public OBF_14243 OBF_29735 { get; }

	public OBF_14243 OBF_11744 { get; }

	public OBF_14243 OBF_27512 { get; }

	public OBF_14243 OBF_9851 { get; }

	public OBF_14243 OBF_3415 { get; }

	public OBF_14243 OBF_17966 { get; }

	public OBF_14243 OBF_17650 { get; }

	public OBF_14243 OBF_4914 { get; }

	public OBF_14243 OBF_6584 { get; }

	public OBF_14243 OBF_10244 { get; }

	private OBF_11669()
	{
		<OBF_16704>k__BackingField = new OBF_14243();
		<OBF_6685>k__BackingField = new OBF_14243();
		<OBF_4333>k__BackingField = new OBF_14243();
		<OBF_15212>k__BackingField = new OBF_14243();
		<OBF_17064>k__BackingField = new OBF_14243();
		<OBF_31980>k__BackingField = new OBF_14243();
		<OBF_11507>k__BackingField = new OBF_14243();
		<OBF_29466>k__BackingField = new OBF_14243();
		<OBF_15673>k__BackingField = new OBF_14243();
		<OBF_0342>k__BackingField = new OBF_14243();
		<OBF_30260>k__BackingField = new OBF_14243();
		base..ctor();
	}

	public static OBF_11669? OBF_33596(OBF_11874 OBF_24232, bool OBF_20116)
	{
		OBF_24418 OBF_24419 = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_24418>>().OBF_10454(OBF_24232.OBF_2853);
		if (OBF_24419 == null)
		{
			Log.Error($"[MakeFinalStat] unitTemplet is null. unitId:{ഊഉഋഇഊഉഇഉഈഈആഈഈഇഈ.അഊഇഉഋആആഇഊഈഅഊഈഇഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\Stat\\StatFactorBundle.cs", 51);
			return null;
		}
		OBF_11669 OBF_11670 = new OBF_11669();
		OBF_11670.OBF_19687(OBF_24232, OBF_24419);
		OBF_11670.OBF_27512.OBF_20965(OBF_9952(OBF_24232, OBF_24419));
		OBF_4747 OBF_4748 = OBF_24419.OBF_33140;
		if (OBF_4748 != null)
		{
			int OBF_9686 = OBF_24232.OBF_21963;
			if (OBF_20116)
			{
				OBF_9686 = 200;
			}
			OBF_14243 OBF_1830 = OBF_4748.OBF_26940(OBF_24232.OBF_29454, OBF_9686);
			OBF_11670.OBF_9851.OBF_20965(OBF_1830);
		}
		if (OBF_24419.OBF_14188 != null)
		{
			OBF_14243 OBF_1831 = OBF_24419.OBF_14188.OBF_2644(OBF_24232.OBF_3415);
			OBF_11670.OBF_3415.OBF_20965(OBF_1831);
		}
		OBF_11670.OBF_15330(OBF_24232);
		OBF_11670.OBF_3289(OBF_24232);
		OBF_34026 OBF_34027 = OBF_24419.OBF_26746;
		if (OBF_34027 != null && OBF_24232.OBF_5359 > 1)
		{
			OBF_14243 OBF_1832 = OBF_34027.OBF_2644(OBF_24232.OBF_5359);
			OBF_11670.OBF_4914.OBF_20965(OBF_1832);
		}
		OBF_11670.OBF_6584.OBF_20965(OBF_2156(OBF_24232, OBF_24419, OBF_11611.OBF_22077.NST_PASSIVE));
		OBF_11670.OBF_10244.OBF_20965(OBF_2156(OBF_24232, OBF_24419, OBF_11611.OBF_22077.NST_UNIQUE_PASSIVE));
		return OBF_11670;
	}

	public static OBF_14243 OBF_9952(OBF_11874 OBF_24232, OBF_24418 OBF_30729)
	{
		OBF_14243 OBF_14244 = new OBF_14243();
		OBF_9721 OBF_9722 = OBF_30729.OBF_8623;
		if (OBF_30729.OBF_29388 == OBF_28026.R || OBF_9722 == null)
		{
			return OBF_14244;
		}
		foreach (OBF_11611.OBF_18829 value in EnumUtil<OBF_11611.OBF_18829>.GetValues())
		{
			int num = OBF_24232.OBF_13679.get_Item((int)value).Clamp(0, 1500);
			foreach (OBF_26925.OBF_17053.OBF_19533 item in OBF_26925.OBF_13679.OBF_9833[(int)value])
			{
				OBF_14244.OBF_20965(OBF_20577: (int)((!item.OBF_31765.OBF_17011()) ? ((double)num * item.OBF_18418 * OBF_9722.OBF_24666[(int)value].OBF_3998.OBF_28933()) : ((double)num * item.OBF_18418 * (double)OBF_9722.OBF_24666[(int)value].OBF_3998)), OBF_26324: item.OBF_31765);
			}
		}
		return OBF_14244;
	}

	private static OBF_14243 OBF_2156(OBF_11874 OBF_24232, OBF_24418 OBF_30729, OBF_11611.OBF_22077 OBF_9047)
	{
		OBF_14243 OBF_14244 = new OBF_14243();
		foreach (OBF_11611.OBF_20984 value in EnumUtil<OBF_11611.OBF_20984>.GetValues())
		{
			OBF_4283 OBF_4284 = OBF_30729.OBF_29680(value);
			if (OBF_4284 != null && OBF_4284.OBF_29878 == OBF_9047)
			{
				int OBF_5708 = OBF_24232.OBF_11564.ElementAtOrDefault((int)value);
				OBF_14244.OBF_20965(OBF_4284.OBF_11748(OBF_5708));
			}
		}
		return OBF_14244;
	}

	private void OBF_19687(OBF_11874 OBF_24232, OBF_24418 OBF_30729)
	{
		OBF_5216 OBF_5217 = OBF_30729.OBF_14189;
		if (OBF_5217 == null)
		{
			Log.Error($"[MakeFinalStat] statTemplet is null. UnitId:{ഌഅഌഉഌഈഉഅഋഇഅഅഅഊആ.അഊഇഉഋആആഇഊഈഅഊഈഇഇ} UnitStrId:{ഌഅഌഉഌഈഉഅഋഇഅഅഅഊആ.ആഉഅആഊഊഊഋഅഉആഋആഈഈ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\Stat\\StatFactorBundle.cs", 159);
			return;
		}
		OBF_31866.OBF_20965(OBF_5217.OBF_14449);
		OBF_14243 OBF_1830 = OBF_5217.OBF_16596();
		for (int i = 1; i < OBF_24232.OBF_21963; i++)
		{
			if (i < 200)
			{
				OBF_29735.OBF_20965(OBF_1830);
			}
			else
			{
				OBF_11744.OBF_20965(OBF_1830);
			}
		}
	}

	private void OBF_15330(OBF_11874 OBF_24232)
	{
		global::OBF_23658<OBF_24451> instance = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_24451>>();
		foreach (OBF_14766 item in OBF_24232.OBF_19490)
		{
			OBF_24451 OBF_24452 = instance.OBF_10454(item.OBF_17769);
			if (OBF_24452 != null)
			{
				IReadOnlyList<OBF_3750> readOnlyList = OBF_24452.OBF_26305(item.OBF_11558);
				if (readOnlyList.Count > 0)
				{
					OBF_17966.OBF_20965(readOnlyList);
				}
			}
		}
	}

	private void OBF_3289(OBF_11874 OBF_24232)
	{
		global::OBF_23658<OBF_26089> instance = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_26089>>();
		Dictionary<OBF_27033, int> dictionary = new Dictionary<OBF_27033, int>();
		foreach (OBF_24507 item in OBF_24232.OBF_23895)
		{
			if (item == null)
			{
				continue;
			}
			OBF_26089 OBF_26090 = instance.OBF_10454(item.OBF_5412);
			if (OBF_26090 == null)
			{
				Log.Error($"[MakeEquipStat] EquipTemplet Null. equipId:{item.ആആഌഊഊഌഋഇഌഌഇഉഇഅഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\Stat\\StatFactorBundle.cs", 219);
				continue;
			}
			OBF_17650.OBF_20965(item.OBF_5223);
			foreach (OBF_30005 item2 in item.OBF_11055)
			{
				OBF_17650.OBF_20965(item2);
			}
			if (OBF_26090.OBF_22020 == null)
			{
				continue;
			}
			if (dictionary.TryGetValue(OBF_26090.OBF_22020, out var value))
			{
				value = (dictionary[OBF_26090.OBF_22020] = value + 1);
				if (OBF_26090.OBF_22020.OBF_14857 == value)
				{
					OBF_17650.OBF_20965(OBF_26090.OBF_22020.OBF_4580);
					dictionary[OBF_26090.OBF_22020] = 0;
				}
			}
			else
			{
				dictionary.Add(OBF_26090.OBF_22020, 1);
			}
		}
	}
}
public class OBF_30634 : IEquatable<OBF_30634>
{
	public enum OBF_27680
	{
		Default,
		Pvp,
		RankingRaid
	}

	public static readonly OBF_30634 OBF_13537 = new OBF_30634(OBF_27680.Default, 10000, 10000, 10000, 10000, 10000);

	public static readonly OBF_30634 OBF_31830 = new OBF_30634(OBF_27680.Pvp, 1000, 0, 0, 1000, 1000);

	private readonly OBF_27680 OBF_4562;

	private readonly int OBF_10871;

	private readonly int OBF_22809;

	private readonly int OBF_4485;

	private readonly int OBF_11773;

	private readonly int OBF_11139;

	[CompilerGenerated]
	protected virtual Type OBF_29899
	{
		[CompilerGenerated]
		get
		{
			return typeof(OBF_30634);
		}
	}

	public OBF_30634(OBF_27680 OBF_4562, int OBF_10871, int OBF_22809, int OBF_4485, int OBF_11773, int OBF_11139)
	{
		this.OBF_4562 = OBF_4562;
		this.OBF_10871 = OBF_10871;
		this.OBF_22809 = OBF_22809;
		this.OBF_4485 = OBF_4485;
		this.OBF_11773 = OBF_11773;
		this.OBF_11139 = OBF_11139;
	}

	public int OBF_2128(OBF_11611.OBF_27739 OBF_20499)
	{
		if (OBF_20499 == OBF_11611.OBF_27739.NST_HP || (uint)(OBF_20499 - 2) <= 1u)
		{
			return OBF_10871;
		}
		return 10000;
	}

	public int OBF_17953(OBF_11611.OBF_27739 OBF_20499)
	{
		OBF_27680 OBF_27680 = OBF_4562;
		if (OBF_20499 != OBF_11611.OBF_27739.NST_HP && (uint)(OBF_20499 - 2) > 1u)
		{
			if ((uint)(OBF_27680 - 1) <= 1u)
			{
				return 0;
			}
			return 10000;
		}
		return OBF_22809;
	}

	public int OBF_22025(OBF_11611.OBF_27739 OBF_20499)
	{
		OBF_27680 OBF_27680 = OBF_4562;
		if (OBF_20499 != OBF_11611.OBF_27739.NST_HP && (uint)(OBF_20499 - 2) > 1u)
		{
			if ((uint)(OBF_27680 - 1) <= 1u)
			{
				return 0;
			}
			return 10000;
		}
		return OBF_4485;
	}

	public int OBF_26855(OBF_11611.OBF_27739 OBF_20499)
	{
		_ = OBF_4562;
		if (OBF_20499 == OBF_11611.OBF_27739.NST_HP || (uint)(OBF_20499 - 2) <= 1u)
		{
			return OBF_11773;
		}
		return 10000;
	}

	public int OBF_0211(OBF_11611.OBF_27739 OBF_20499)
	{
		_ = OBF_4562;
		if (OBF_20499 == OBF_11611.OBF_27739.NST_HP || (uint)(OBF_20499 - 2) <= 1u)
		{
			return OBF_11139;
		}
		return 10000;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("StatScaleFactorBundle");
		stringBuilder.Append(" { ");
		if (OBF_2986(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	protected virtual bool OBF_2986(StringBuilder OBF_9298)
	{
		return false;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<Type>.Default.GetHashCode(OBF_29899) * -1521134295 + EqualityComparer<OBF_27680>.Default.GetHashCode(OBF_4562)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(OBF_10871)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(OBF_22809)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(OBF_4485)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(OBF_11773)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(OBF_11139);
	}

	[CompilerGenerated]
	public override bool Equals(object? OBF_28845)
	{
		return Equals(OBF_28845 as OBF_30634);
	}

	[CompilerGenerated]
	public virtual bool Equals(OBF_30634? OBF_20822)
	{
		if (this != OBF_20822)
		{
			if (OBF_20822 != null && OBF_29899 == OBF_20822.OBF_29899 && EqualityComparer<OBF_27680>.Default.Equals(OBF_4562, OBF_20822.OBF_4562) && EqualityComparer<int>.Default.Equals(OBF_10871, OBF_20822.OBF_10871) && EqualityComparer<int>.Default.Equals(OBF_22809, OBF_20822.OBF_22809) && EqualityComparer<int>.Default.Equals(OBF_4485, OBF_20822.OBF_4485) && EqualityComparer<int>.Default.Equals(OBF_11773, OBF_20822.OBF_11773))
			{
				return EqualityComparer<int>.Default.Equals(OBF_11139, OBF_20822.OBF_11139);
			}
			return false;
		}
		return true;
	}
}
public static class OBF_16117
{
	public static OBF_14243 OBF_9980(OBF_26513 OBF_12392, OBF_11611.OBF_27492 OBF_7780, OBF_11611.OBF_6635 OBF_27296)
	{
		OBF_14243 OBF_14244 = new OBF_14243();
		try
		{
			OBF_13586 OBF_13587 = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_13586>>().OBF_10454(4);
			if (OBF_13587 == null)
			{
				throw new Exception("CentralFacilityTemplet에 FACILITY_TACTICS가 없습니다.");
			}
			OBF_14244.OBF_20965(OBF_13587.OBF_21283(OBF_12392.OBF_18483));
			global::OBF_23658<OBF_17437> instance = DiContainer.Instance.GetInstance<global::OBF_23658<OBF_17437>>();
			OBF_17437 OBF_17438 = instance.OBF_10454(OBF_4163.OBF_7730(OBF_11611.OBF_2749.TG_COMMON, OBF_11611.OBF_31649.MAIN));
			if (OBF_17438 == null)
			{
				throw new Exception("TG_COMMON_MAIN 템플릿이 없습니다.");
			}
			OBF_14244.OBF_20965(OBF_17438.OBF_2644(OBF_12392.OBF_7547));
			foreach (OBF_20214 item in OBF_12392.OBF_24499)
			{
				if (item.OBF_3079 != OBF_11611.OBF_2749.TG_ARCANA && !OBF_4960(OBF_27296, item.OBF_3079) && !OBF_11603(OBF_7780, item.OBF_3079))
				{
					continue;
				}
				int[] array = new int[4] { 0, item.OBF_4779, item.OBF_18168, item.OBF_11082 };
				foreach (OBF_11611.OBF_31649 item2 in EnumUtil<OBF_11611.OBF_31649>.GetValues().Skip(1))
				{
					OBF_17437 OBF_17439 = instance.OBF_10454(OBF_4163.OBF_7730(item.OBF_3079, item2));
					if (OBF_17439 != null)
					{
						OBF_14244.OBF_20965(OBF_17439.OBF_2644(array[(int)item2]));
						continue;
					}
					throw new Exception($"[{item.അഊഋആഇഉആഅആഉഅഋഉഌഉ}_{item2}] 템플릿이 없습니다.");
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error(ex.Message, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\Stat\\TacticsStatCalculator.cs", 75);
		}
		return OBF_14244;
	}

	private static bool OBF_4960(OBF_11611.OBF_6635 OBF_27296, OBF_11611.OBF_2749 OBF_24433)
	{
		return OBF_27296 switch
		{
			OBF_11611.OBF_6635.NUAT_SUN => OBF_24433 == OBF_11611.OBF_2749.TG_SUN, 
			OBF_11611.OBF_6635.NUAT_MOON => OBF_24433 == OBF_11611.OBF_2749.TG_MOON, 
			OBF_11611.OBF_6635.NUAT_STAR => OBF_24433 == OBF_11611.OBF_2749.TG_STAR, 
			OBF_11611.OBF_6635.NUAT_ORDER => OBF_24433 == OBF_11611.OBF_2749.TG_ORDER, 
			OBF_11611.OBF_6635.NUAT_CHAOS => OBF_24433 == OBF_11611.OBF_2749.TG_CHAOS, 
			_ => false, 
		};
	}

	private static bool OBF_11603(OBF_11611.OBF_27492 OBF_7780, OBF_11611.OBF_2749 OBF_24433)
	{
		return OBF_7780 switch
		{
			OBF_11611.OBF_27492.NURT_DEFENDER => OBF_24433 == OBF_11611.OBF_2749.TG_DEFENDER, 
			OBF_11611.OBF_27492.NURT_STRIKER => OBF_24433 == OBF_11611.OBF_2749.TG_STRIKER, 
			OBF_11611.OBF_27492.NURT_RANGER => OBF_24433 == OBF_11611.OBF_2749.TG_RANGER, 
			OBF_11611.OBF_27492.NURT_CASTER => OBF_24433 == OBF_11611.OBF_2749.TG_CASTER, 
			OBF_11611.OBF_27492.NURT_ASSASSIN => OBF_24433 == OBF_11611.OBF_2749.TG_ASSASSIN, 
			OBF_11611.OBF_27492.NURT_SUPPORTER => OBF_24433 == OBF_11611.OBF_2749.TG_SUPPORTER, 
			_ => false, 
		};
	}
}
public static class OBF_23426
{
	public static OBF_30145 OBF_18645(ref string OBF_22839)
	{
		return OBF_22013(4, 16, OBF_21008: false, OBF_11960: false, OBF_27926: true, OBF_34031.NAME, ref OBF_22839);
	}

	public static OBF_30145 OBF_16636(ref string OBF_22839)
	{
		return OBF_22013(1, 80, OBF_21008: true, OBF_11960: true, OBF_27926: true, OBF_34031.MESSAGE, ref OBF_22839);
	}

	public static OBF_30145 OBF_15564(ref string OBF_22839)
	{
		return OBF_22013(1, 16, OBF_21008: false, OBF_11960: false, OBF_27926: true, OBF_34031.NAME, ref OBF_22839);
	}

	public static OBF_30145 OBF_28920(ref string OBF_22839)
	{
		return OBF_22013(1, 16, OBF_21008: false, OBF_11960: false, OBF_27926: true, OBF_34031.NAME, ref OBF_22839);
	}

	public static OBF_30145 OBF_28834(ref string OBF_22839)
	{
		return OBF_22013(1, 16, OBF_21008: false, OBF_11960: false, OBF_27926: true, OBF_34031.NAME, ref OBF_22839);
	}

	public static OBF_30145 OBF_32304(ref string OBF_22839)
	{
		return OBF_22013(4, 16, OBF_21008: false, OBF_11960: false, OBF_27926: true, OBF_34031.NAME, ref OBF_22839);
	}

	public static OBF_30145 OBF_13849(ref string OBF_22839)
	{
		return OBF_22013(1, 80, OBF_21008: true, OBF_11960: true, OBF_27926: true, OBF_34031.MESSAGE, ref OBF_22839);
	}

	public static OBF_30145 OBF_4383(ref string OBF_22839)
	{
		return OBF_22013(1, 80, OBF_21008: true, OBF_11960: true, OBF_27926: true, OBF_34031.MESSAGE, ref OBF_22839);
	}

	public static OBF_30145 OBF_14087(ref string OBF_22839)
	{
		return OBF_22013(1, 80, OBF_21008: true, OBF_11960: true, OBF_27926: true, OBF_34031.MESSAGE, ref OBF_22839);
	}

	public static OBF_30145 OBF_29462(ref string OBF_22839)
	{
		return OBF_22013(1, 30, OBF_21008: true, OBF_11960: true, OBF_27926: true, OBF_34031.MESSAGE, ref OBF_22839);
	}

	public static OBF_30145 OBF_31985(ref string OBF_22839)
	{
		return OBF_22013(4, 16, OBF_21008: false, OBF_11960: false, OBF_27926: true, OBF_34031.NAME, ref OBF_22839);
	}

	public static OBF_30145 OBF_22403(ref string OBF_22839)
	{
		return OBF_22013(4, 2147483647, OBF_21008: true, OBF_11960: true, OBF_27926: true, OBF_34031.ALL, ref OBF_22839);
	}

	public static OBF_30145 OBF_4553(ref string OBF_22839)
	{
		return OBF_17942(4, 4, ref OBF_22839);
	}

	public static void OBF_22945(ref string OBF_22839)
	{
		string text = OBF_22839.Trim();
		if (text.Length != OBF_22839.Length && !string.IsNullOrEmpty(text))
		{
			OBF_22839 = text;
		}
	}

	private static OBF_30145 OBF_22013(int OBF_22492, int OBF_24793, bool OBF_21008, bool OBF_11960, bool OBF_27926, OBF_34031 OBF_0167, ref string OBF_22839)
	{
		if (string.IsNullOrEmpty(OBF_22839))
		{
			return OBF_30145.NEC_FAIL_STRING_IS_EMPTY;
		}
		if (OBF_27926)
		{
			string text = Regex.Replace(OBF_22839, "<[^>]*>", string.Empty);
			OBF_22839 = text;
		}
		OBF_22945(ref OBF_22839);
		if (!OBF_21008 && OBF_22839.Any(OBF_17178.OBF_23948))
		{
			return OBF_30145.NEC_FAIL_STRING_HAS_WHITE_SPACE;
		}
		int num = OBF_17178.OBF_24806(OBF_22839);
		if (num < OBF_22492 || num > OBF_24793)
		{
			return OBF_30145.NEC_FAIL_STRING_INVALID_LENGTH;
		}
		if (!OBF_11421.OBF_28300(OBF_11960, OBF_22839))
		{
			return OBF_30145.NEC_FAIL_STRING_INVALID_CHARACTER;
		}
		if (OBF_7795.OBF_34015.OBF_4010(OBF_22839, OBF_0167))
		{
			return OBF_30145.NEC_FAIL_STRING_HAS_BANNED_WORD;
		}
		return OBF_30145.NEC_OK;
	}

	private static OBF_30145 OBF_17942(int OBF_22492, int OBF_24793, ref string OBF_22839)
	{
		string text = OBF_22839.Trim();
		if (text.Length != OBF_22839.Length)
		{
			OBF_22839 = text;
		}
		if (string.IsNullOrEmpty(OBF_22839))
		{
			return OBF_30145.NEC_FAIL_STRING_IS_EMPTY;
		}
		if (OBF_22839.Any((char c) => c < '0' || c > '9'))
		{
			return OBF_30145.NEC_FAIL_STRING_INVALID_CHARACTER;
		}
		int length = text.Length;
		if (length < OBF_22492 || length > OBF_24793)
		{
			return OBF_30145.NEC_FAIL_STRING_INVALID_LENGTH;
		}
		return OBF_30145.NEC_OK;
	}
}
public sealed class OBF_7795
{
	private sealed class OBF_23640
	{
		private sealed class OBF_20691 : IEqualityComparer<char>
		{
			public static OBF_20691 OBF_34015 = new OBF_20691();

			public bool Equals(char OBF_24825, char OBF_9262)
			{
				return char.ToUpper(OBF_24825) == char.ToUpper(OBF_9262);
			}

			public int GetHashCode(char OBF_28845)
			{
				return char.ToUpper(OBF_28845);
			}
		}

		private readonly Dictionary<char, OBF_23640> OBF_22811 = new Dictionary<char, OBF_23640>(OBF_20691.OBF_34015);

		private OBF_34031? OBF_2351;

		[CompilerGenerated]
		private readonly char <OBF_13857>k__BackingField;

		public OBF_23640(char OBF_6830)
		{
			<OBF_13857>k__BackingField = OBF_6830;
		}

		public void OBF_33359(IReadOnlyList<char> OBF_13799, OBF_34031 OBF_26324, int OBF_23581)
		{
			if (OBF_13799.Count == OBF_23581)
			{
				OBF_2351 = OBF_26324;
				return;
			}
			char OBF_6830 = OBF_13799[OBF_23581];
			OBF_31103(OBF_6830).OBF_33359(OBF_13799, OBF_26324, OBF_23581 + 1);
		}

		public bool OBF_12740(IReadOnlyList<char> OBF_13799, int OBF_23581, OBF_34031 OBF_0167)
		{
			int OBF_7589;
			return OBF_12740(OBF_13799, OBF_23581, OBF_0167, out OBF_7589);
		}

		public bool OBF_12740(IReadOnlyList<char> OBF_13799, int OBF_23581, OBF_34031 OBF_0167, out int OBF_7589)
		{
			OBF_7589 = OBF_23581;
			bool flag = OBF_5329(OBF_2351, OBF_0167);
			if (OBF_23581 >= OBF_13799.Count)
			{
				return flag;
			}
			if (flag)
			{
				return true;
			}
			char c = OBF_13799[OBF_23581];
			while (OBF_17178.OBF_23948(c) && OBF_23581 < OBF_13799.Count - 1)
			{
				OBF_23581++;
				c = OBF_13799[OBF_23581];
			}
			if (!OBF_22811.TryGetValue(c, out OBF_23640 value))
			{
				return OBF_5329(OBF_2351, OBF_0167);
			}
			return value.OBF_12740(OBF_13799, OBF_23581 + 1, OBF_0167, out OBF_7589);
		}

		private OBF_23640 OBF_31103(char OBF_6830)
		{
			if (!OBF_22811.TryGetValue(OBF_6830, out OBF_23640 value))
			{
				value = new OBF_23640(OBF_6830);
				OBF_22811.Add(OBF_6830, value);
			}
			return value;
		}

		[CompilerGenerated]
		internal static bool OBF_5329(OBF_34031? OBF_1609, OBF_34031 OBF_0167)
		{
			return OBF_1609 switch
			{
				OBF_34031.ALL => true, 
				OBF_34031.NAME => OBF_0167 == OBF_34031.ALL || OBF_0167 == OBF_34031.NAME, 
				OBF_34031.MESSAGE => OBF_0167 == OBF_34031.ALL || OBF_0167 == OBF_34031.MESSAGE, 
				_ => false, 
			};
		}
	}

	private readonly OBF_23640 OBF_14713 = new OBF_23640('\0');

	public static OBF_7795 OBF_34015 => Singleton<OBF_7795>.Instance;

	public void OBF_14852(string OBF_8393)
	{
		foreach (JToken item in OBF_7089.OBF_6772(OBF_8393))
		{
			string text = item.GetString("WORD");
			OBF_34031 OBF_26324 = item.GetEnum("FilterTarget", OBF_34031.ALL, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\String\\NKMStringFilter.cs", 19);
			OBF_14713.OBF_33359(text.ToCharArray(), OBF_26324, 0);
		}
	}

	public bool OBF_4010(string? OBF_18356, OBF_34031 OBF_0167)
	{
		if (string.IsNullOrEmpty(OBF_18356))
		{
			return false;
		}
		char[] array = OBF_18356.Trim().ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (OBF_14713.OBF_12740(array, i, OBF_0167))
			{
				return true;
			}
		}
		return false;
	}

	public string OBF_21930(string OBF_18356, char OBF_33574, OBF_34031 OBF_0167)
	{
		char[] array = OBF_18356.Trim().ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (!OBF_17178.OBF_23948(array[i]) && OBF_14713.OBF_12740(array, i, OBF_0167, out var OBF_7589))
			{
				for (int j = i; j < OBF_7589; j++)
				{
					array[j] = OBF_33574;
				}
				i = OBF_7589 - 1;
			}
		}
		return new string(array);
	}
}
public sealed class OBF_17178
{
	public static int OBF_24806(string OBF_22839)
	{
		if (string.IsNullOrEmpty(OBF_22839))
		{
			return 0;
		}
		int num = 0;
		foreach (char OBF_5936 in OBF_22839)
		{
			num += OBF_24806(OBF_5936);
		}
		return num;
	}

	public static int OBF_24806(char OBF_5936)
	{
		if (OBF_5936 > 'ÿ')
		{
			return 2;
		}
		return 1;
	}

	public static bool OBF_23948(char OBF_6830)
	{
		return OBF_6830 <= ' ';
	}
}
public static class OBF_11421
{
	public static bool OBF_28300(bool OBF_11960, string OBF_22839)
	{
		foreach (char item in OBF_22839.Where((char e) => !OBF_17178.OBF_23948(e)))
		{
			if (!OBF_27688(item, OBF_11960))
			{
				return false;
			}
		}
		return true;
	}

	private static bool OBF_24369(char OBF_16293)
	{
		return OBF_2323(OBF_16293, 44032, 55203);
	}

	private static bool OBF_21340(char OBF_16293)
	{
		return OBF_2323(OBF_16293, 12352, 12543);
	}

	private static bool OBF_4268(char OBF_16293)
	{
		return OBF_2323(OBF_16293, 19968, 40959);
	}

	private static bool OBF_24402(char OBF_16293)
	{
		return OBF_2323(OBF_16293, 48, 57);
	}

	private static bool OBF_29319(char OBF_16293)
	{
		if (!OBF_2323(OBF_16293, 65, 90))
		{
			return OBF_2323(OBF_16293, 97, 122);
		}
		return true;
	}

	private static bool OBF_3523(char OBF_16293, bool OBF_10646)
	{
		if (OBF_16293 == '\\')
		{
			return false;
		}
		if (!OBF_10646)
		{
			if (!OBF_24402(OBF_16293))
			{
				return OBF_29319(OBF_16293);
			}
			return true;
		}
		return OBF_2323(OBF_16293, 32, 126);
	}

	private static bool OBF_2323(char OBF_16293, int OBF_4715, int OBF_31840)
	{
		if (OBF_4715 <= OBF_16293)
		{
			return OBF_16293 <= OBF_31840;
		}
		return false;
	}

	[CompilerGenerated]
	internal static bool OBF_27688(char OBF_6830, bool OBF_11960)
	{
		if (!OBF_3523(OBF_6830, OBF_11960) && !OBF_24369(OBF_6830) && !OBF_21340(OBF_6830))
		{
			return OBF_4268(OBF_6830);
		}
		return true;
	}
}
public interface OBF_22818
{
	IEnumerable<JToken> OBF_12922(Stream OBF_8703, string OBF_8393);

	IReadOnlyList<T> OBF_14852<T>(Stream OBF_8703) where T : class;
}
public static class OBF_19759
{
	public static JsonSerializerSettings OBF_11468 { get; }

	public static IEnumerable<T> OBF_6916<T>(JsonReader OBF_15476) where T : class
	{
		while (OBF_15476.Read() && OBF_15476.TokenType != JsonToken.StartArray)
		{
			if (OBF_15476.TokenType == JsonToken.PropertyName && OBF_15476.Value?.ToString() == "Data")
			{
				OBF_15476.Read();
				break;
			}
		}
		while (OBF_15476.Read() && OBF_15476.TokenType != JsonToken.EndArray)
		{
			if (OBF_15476.TokenType != JsonToken.StartObject)
			{
				continue;
			}
			using StringWriter stringWriter = new StringWriter();
			using JsonTextWriter jsonWriter = new JsonTextWriter(stringWriter);
			jsonWriter.WriteStartObject();
			int num = 1;
			while (num > 0 && OBF_15476.Read())
			{
				switch (OBF_15476.TokenType)
				{
				case JsonToken.StartObject:
					jsonWriter.WriteStartObject();
					num++;
					break;
				case JsonToken.EndObject:
					jsonWriter.WriteEndObject();
					num--;
					break;
				case JsonToken.StartArray:
					jsonWriter.WriteStartArray();
					num++;
					break;
				case JsonToken.EndArray:
					jsonWriter.WriteEndArray();
					num--;
					break;
				case JsonToken.PropertyName:
					jsonWriter.WritePropertyName(OBF_15476.Value.ToString());
					break;
				case JsonToken.Integer:
				case JsonToken.Float:
				case JsonToken.String:
				case JsonToken.Boolean:
				case JsonToken.Null:
				case JsonToken.Date:
					jsonWriter.WriteValue(OBF_15476.Value);
					break;
				}
			}
			yield return JsonConvert.DeserializeObject<T>(stringWriter.ToString(), OBF_11468);
		}
	}

	static OBF_19759()
	{
		<OBF_15338>k__BackingField = new JsonSerializerSettings();
	}
}
internal sealed class OBF_8950 : OBF_22818
{
	public IEnumerable<JToken> OBF_12922(Stream OBF_8703, string OBF_8393)
	{
		using Stream decompressed = Lz4Util.DecompressAsStream(OBF_8703);
		using BsonReader reader = new BsonReader(decompressed);
		while (reader.Read() && reader.TokenType != JsonToken.StartArray)
		{
			if (reader.TokenType == JsonToken.PropertyName && reader.Value?.ToString() == "Data")
			{
				reader.Read();
				break;
			}
		}
		while (reader.Read() && reader.TokenType != JsonToken.EndArray)
		{
			JToken jToken;
			try
			{
				jToken = JToken.ReadFrom(reader);
			}
			catch (Exception ex)
			{
				Log.Error(ex.Message + " - " + OBF_8393, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\System\\TextPacking\\Strategies\\PackType0.cs", 45);
				break;
			}
			yield return jToken;
		}
	}

	public IReadOnlyList<T> OBF_14852<T>(Stream OBF_8703) where T : class
	{
		using Stream stream = Lz4Util.DecompressAsStream(OBF_8703);
		using BsonReader OBF_15476 = new BsonReader(stream);
		return OBF_19759.OBF_6916<T>(OBF_15476).ToArray();
	}
}
internal sealed class OBF_10224 : OBF_22818
{
	public IEnumerable<JToken> OBF_12922(Stream OBF_8703, string OBF_8393)
	{
		using Stream decompressed = Lz4Util.DecompressAsStream(OBF_8703);
		using StreamReader streamReader = new StreamReader(decompressed);
		using JsonTextReader jsonReader = new JsonTextReader(streamReader);
		while (jsonReader.Read() && jsonReader.TokenType != JsonToken.StartArray)
		{
			if (jsonReader.TokenType == JsonToken.PropertyName && jsonReader.Value?.ToString() == "Data")
			{
				jsonReader.Read();
				break;
			}
		}
		while (jsonReader.Read() && jsonReader.TokenType != JsonToken.EndArray)
		{
			JToken jToken;
			try
			{
				jToken = JToken.ReadFrom(jsonReader);
			}
			catch (Exception ex)
			{
				Log.Error(ex.Message + " - " + OBF_8393, "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\System\\TextPacking\\Strategies\\PackType1.cs", 43);
				break;
			}
			yield return jToken;
		}
	}

	public IReadOnlyList<T> OBF_14852<T>(Stream OBF_8703) where T : class
	{
		using Stream stream = Lz4Util.DecompressAsStream(OBF_8703);
		using StreamReader reader = new StreamReader(stream);
		using JsonTextReader OBF_15476 = new JsonTextReader(reader);
		return OBF_19759.OBF_6916<T>(OBF_15476).ToArray();
	}
}
internal sealed class OBF_31177 : OBF_22818
{
	private readonly IBitBlendingStrategy OBF_11896;

	public OBF_31177(string OBF_8393)
	{
		OBF_11896 = new FileNameMasking(OBF_8393);
	}

	public IEnumerable<JToken> OBF_12922(Stream OBF_8703, string OBF_8393)
	{
		BitBlendReadStream source = new BitBlendReadStream(OBF_8703, OBF_11896);
		using Stream decompressed = Lz4Util.DecompressAsStream(source);
		using StreamReader streamReader = new StreamReader(decompressed);
		using JsonTextReader jsonReader = new JsonTextReader(streamReader);
		while (jsonReader.Read() && jsonReader.TokenType != JsonToken.StartArray)
		{
			if (jsonReader.TokenType == JsonToken.PropertyName && jsonReader.Value?.ToString() == "Data")
			{
				jsonReader.Read();
				break;
			}
		}
		while (jsonReader.Read() && jsonReader.TokenType != JsonToken.EndArray)
		{
			yield return JToken.ReadFrom(jsonReader);
		}
	}

	public IReadOnlyList<T> OBF_14852<T>(Stream OBF_8703) where T : class
	{
		using Stream stream = Lz4Util.DecompressAsStream(new BitBlendReadStream(OBF_8703, OBF_11896));
		using StreamReader reader = new StreamReader(stream);
		using JsonTextReader OBF_15476 = new JsonTextReader(reader);
		return OBF_19759.OBF_6916<T>(OBF_15476).ToArray();
	}
}
public static class OBF_1552
{
	public static IEnumerable<JToken> OBF_12922(Stream OBF_8703, string OBF_32316)
	{
		if (OBF_8703.Length <= 4)
		{
			throw new Exception($"stream length is too short. length:{ഇഅആഇഋഅഇഇഊആഋഌഌഉഅ.Length}");
		}
		int num = OBF_9771(OBF_8703);
		OBF_22818 OBF_22819;
		if ((num & 0xFFFFFF00u) != 723639808)
		{
			OBF_8703.Seek(0L, SeekOrigin.Begin);
			OBF_22819 = new OBF_8950();
		}
		else
		{
			string fileName = Path.GetFileName(OBF_32316);
			byte b = (byte)(num & 0xFF);
			OBF_22819 = b switch
			{
				0 => new OBF_8950(), 
				1 => new OBF_10224(), 
				2 => new OBF_31177(fileName), 
				_ => throw new Exception($"unknown version. version:{b}"), 
			};
		}
		foreach (JToken item in OBF_22819.OBF_12922(OBF_8703, OBF_32316))
		{
			yield return item;
		}
	}

	public static IReadOnlyList<T> OBF_14852<T>(Stream OBF_8703, string OBF_32316) where T : class
	{
		if (OBF_8703.Length <= 4)
		{
			throw new Exception($"stream length is too short. length:{ഇഅആഇഋഅഇഇഊആഋഌഌഉഅ.Length}");
		}
		OBF_22818 OBF_22819 = null;
		int num = OBF_9771(OBF_8703);
		if ((num & 0xFFFFFF00u) != 723639808)
		{
			OBF_8703.Seek(0L, SeekOrigin.Begin);
			OBF_22819 = new OBF_8950();
		}
		else
		{
			string fileName = Path.GetFileName(OBF_32316);
			byte b = (byte)(num & 0xFF);
			OBF_22819 = b switch
			{
				0 => new OBF_8950(), 
				1 => new OBF_10224(), 
				2 => new OBF_31177(fileName), 
				_ => throw new Exception($"unknown version. version:{b}"), 
			};
		}
		return OBF_22819.OBF_14852<T>(OBF_8703);
	}

	private static int OBF_9771(Stream OBF_8703)
	{
		Span<byte> buffer = stackalloc byte[4];
		OBF_8703.Read(buffer);
		return buffer.DirectToInt32(0);
	}
}
public readonly struct OBF_25919
{
	private readonly IDesignLogger OBF_24864;

	private readonly OBF_3025 OBF_8111;

	private readonly OBF_14880 OBF_4462;

	private readonly OBF_26401 OBF_29694;

	public OBF_25919(OBF_3025 OBF_8111, OBF_14880 OBF_4462, OBF_26401 OBF_29694, IDesignLogger OBF_24864)
	{
		this.OBF_8111 = OBF_8111;
		this.OBF_4462 = OBF_4462;
		this.OBF_29694 = OBF_29694;
		this.OBF_24864 = OBF_24864;
	}

	public OBF_30145 OBF_29971(OBF_29274 OBF_7939)
	{
		if (OBF_7939.OBF_10450 && !OBF_7939.OBF_6192)
		{
			OBF_24864.WriteLine($"{ആഌഅഉഅഊഈഉഅഉഋഋഈഊഇ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 효과적중을 계산하지 않는 buff입니다.(EffectHitCheck는 overwrite되었음) target:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\Detail\\EffectHitChecker.cs", 34);
			return OBF_30145.NEC_OK;
		}
		if (!OBF_8111.OBF_6192)
		{
			OBF_24864.WriteLine($"{ആഌഅഉഅഊഈഉഅഉഋഋഈഊഇ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 효과적중을 계산하지 않는 buff입니다. target:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\Detail\\EffectHitChecker.cs", 40);
			return OBF_30145.NEC_OK;
		}
		if (OBF_4462 == null)
		{
			OBF_24864.WriteLine(OBF_8111.OBF_6032 + " caster가 없어 효과적중 계산이 불가합니다.", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\Detail\\EffectHitChecker.cs", 46);
			return OBF_30145.NEC_EFFECT_HIT_CHECK_NO_CASTER;
		}
		if (OBF_29694.OBF_18697(OBF_4462))
		{
			OBF_24864.WriteLine($"{ആഌഅഉഅഊഈഉഅഉഋഋഈഊഇ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 아군 유닛에게는 효과적중 계산없이 바로적용. target:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\Detail\\EffectHitChecker.cs", 52);
			return OBF_30145.NEC_OK;
		}
		int num = 0;
		if (OBF_8665.OBF_11522(OBF_4462.OBF_22162, OBF_29694.OBF_22162))
		{
			num = 3000;
		}
		if (OBF_8665.OBF_6671(OBF_4462.OBF_22162, OBF_29694.OBF_22162))
		{
			num = -3000;
		}
		int num2 = OBF_4462.OBF_14897(OBF_11611.OBF_27739.NST_RATE_EFFECT_HIT);
		int num3 = OBF_29694.OBF_14897(OBF_11611.OBF_27739.NST_RATE_EFFECT_EVADE);
		int num4 = num2 - num3 + num;
		OBF_24864.WriteLine(OBF_8111.OBF_6032 + " 효과 적중 확률:" + num4.OBF_12213() + " 공격자 효과 적중률:" + num2.OBF_12213() + " - 방어자 효과 회피율:" + num3.OBF_12213() + " + 상성 증감 효과 적중률:" + num.OBF_12213(), "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\Detail\\EffectHitChecker.cs", 72);
		int num5 = 0;
		if (OBF_8665.OBF_6671(OBF_4462.OBF_22162, OBF_29694.OBF_22162))
		{
			num5 = OBF_29694.OBF_14897(OBF_11611.OBF_27739.NST_RATE_ADJUST_DEFINITE_EFFECT_EVADE);
			OBF_24864.WriteLine($"{ആഌഅഉഅഊഈഉഅഉഋഋഈഊഇ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 역상성 절대저항을 적용합니다. {new BasisPointOld(num5)} target:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\Detail\\EffectHitChecker.cs", 79);
		}
		int num6 = OBF_4462.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DEFINITE_EFFECT_HIT) - (OBF_29694.OBF_14897(OBF_11611.OBF_27739.NST_RATE_DEFINITE_EFFECT_EVADE) + num5);
		if ((num4 > 0 && num6 > num4) || (num4 < 0 && num6 > 0))
		{
			OBF_24864.WriteLine($"{ആഌഅഉഅഊഈഉഅഉഋഋഈഊഇ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 절대적중/저항 계산. 적중률:{new BasisPointOld(num4)} 절대적중/저항:{new BasisPointOld(num6)} target:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\Detail\\EffectHitChecker.cs", 91);
			num4 = num6;
		}
		else if (num4 > 0 && num6 < 0)
		{
			int num7 = 10000 - Math.Abs(num6);
			if (num4 > num7)
			{
				OBF_24864.WriteLine($"{ആഌഅഉഅഊഈഉഅഉഋഋഈഊഇ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 절대적중/저항 계산. 적중률:{new BasisPointOld(num4)} 절대적중/저항:{new BasisPointOld(num6)} 절대수치에 의해 계산된 적중률:{new BasisPointOld(num7)} target:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\Detail\\EffectHitChecker.cs", 100);
				num4 = num7;
			}
		}
		BasisPointOld basisPointOld = new BasisPointOld(num4);
		if (!RandomGenerator.RollDice(num4, 10000))
		{
			OBF_24864.WriteLine($"{ആഌഅഉഅഊഈഉഅഉഋഋഈഊഇ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 효과적중 계산 통과 실패. 적중률:{basisPointOld} target:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\Detail\\EffectHitChecker.cs", 109);
			return OBF_30145.NEC_EFFECT_HIT_DICE_FAILED;
		}
		OBF_24864.WriteLine($"{ആഌഅഉഅഊഈഉഅഉഋഋഈഊഇ.ആഈആഈഋഉഇആഈആഋആഈഋഅ} 효과적중 계산 통과. 적중률:{basisPointOld} target:{ഋഌഅഉഋഌഈഋഅഌഊഋഋഊഇ}", "C:\\BuildAgent\\work\\83b54914b75a8016\\ProjectSTAR\\CODE\\StarClient\\Assets\\Code\\NKM\\BattleSystem\\Buff\\Detail\\EffectHitChecker.cs", 113);
		return OBF_30145.NEC_OK;
	}
}
