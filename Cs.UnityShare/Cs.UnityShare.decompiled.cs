using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Cs.Core.Core;
using Cs.Core.IoC.Detail;
using Cs.Core.IoC.Factory;
using Cs.Core.Util;
using Cs.Logging;
using Cs.Logging.Detail;
using Cs.Logging.Providers;
using Microsoft.CodeAnalysis;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations | DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints | DebuggableAttribute.DebuggingModes.EnableEditAndContinue)]
[assembly: TargetFramework(".NETStandard,Version=v2.1", FrameworkDisplayName = ".NET Standard 2.1")]
[assembly: AssemblyCompany("Cs.UnityShare")]
[assembly: AssemblyConfiguration("Debug")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0")]
[assembly: AssemblyProduct("Cs.UnityShare")]
[assembly: AssemblyTitle("Cs.UnityShare")]
[assembly: AssemblyVersion("1.0.0.0")]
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
namespace Cs.GameLog.GameLog
{
	public interface IGameLog
	{
		void Write(string type, long userUid, string playerType, object gameLog);
	}
	public sealed class GameLogNull : IGameLog
	{
		public void Write(string type, long userUid, string playerType, object gameLog)
		{
		}
	}
}
namespace Cs.Backend.Contents.Time
{
	public static class TimeReset
	{
		public static readonly TimeSpan ResetHourSpan = TimeSpan.FromHours(4.0);
	}
	public static class DailyReset
	{
		public static bool IsOutOfDate(DateTime current, DateTime dateTime)
		{
			return IsOutOfDate(current, dateTime, TimeReset.ResetHourSpan);
		}

		public static bool IsOutOfDate(DateTime current, DateTime dateTime, TimeSpan resetHourSpan)
		{
			if (current == dateTime)
			{
				return false;
			}
			return dateTime < CalcLastReset(current, resetHourSpan);
		}

		public static DateTime CalcNextReset(DateTime current)
		{
			return CalcLastReset(current).AddDays(1.0);
		}

		public static DateTime CalcLastReset(DateTime current)
		{
			return CalcLastReset(current, TimeReset.ResetHourSpan);
		}

		public static DateTime GetDateExpression(DateTime current)
		{
			DateTime date = current.Date;
			if (current.TimeOfDay < TimeReset.ResetHourSpan)
			{
				date -= TimeSpan.FromDays(1.0);
			}
			return date;
		}

		public static DayOfWeek GetDayOfWeek(DateTime current)
		{
			return GetDateExpression(current).DayOfWeek;
		}

		internal static DateTime CalcLastReset(DateTime current, TimeSpan resetHourSpan)
		{
			DateTime result = current.Date + resetHourSpan;
			if (current.TimeOfDay < resetHourSpan)
			{
				result -= TimeSpan.FromDays(1.0);
			}
			return result;
		}
	}
	public static class WeeklyReset
	{
		public static DateTime CalcNextReset(DateTime current, DayOfWeek dayOfWeek)
		{
			return CalcNextReset(current, dayOfWeek, TimeReset.ResetHourSpan);
		}

		public static DateTime CalcNextReset(DateTime current, DayOfWeek dayOfWeek, TimeSpan resetHourSpan)
		{
			return CalcLastReset(current, dayOfWeek, resetHourSpan).AddDays(7.0);
		}

		internal static DateTime CalcLastReset(DateTime current, DayOfWeek dayOfWeek, TimeSpan resetHourSpan)
		{
			DateTime dateTime = current.Date + resetHourSpan;
			int num = (dayOfWeek - dateTime.DayOfWeek + 7) % 7;
			DateTime dateTime2 = dateTime.AddDays(num);
			if (current < dateTime2)
			{
				return dateTime2.AddDays(-7.0);
			}
			return dateTime2;
		}
	}
}
namespace Cs.ByteToolkit.BitBlending
{
	public sealed class BitBlendReadStream : Stream
	{
		private readonly Stream baseStream;

		private readonly IBitBlendingStrategy strategy;

		private readonly long skipBytes;

		public override bool CanRead => baseStream.CanRead;

		public override bool CanSeek => baseStream.CanSeek;

		public override bool CanWrite => false;

		public override long Length => baseStream.Length;

		public override long Position
		{
			get
			{
				return baseStream.Position;
			}
			set
			{
				baseStream.Position = value;
			}
		}

		public BitBlendReadStream(Stream baseStream, IBitBlendingStrategy strategy)
		{
			this.baseStream = baseStream ?? throw new ArgumentNullException("baseStream");
			this.strategy = strategy ?? throw new ArgumentNullException("strategy");
			skipBytes = baseStream.Position;
		}

		public override void Flush()
		{
			baseStream.Flush();
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			long position = baseStream.Position;
			int num = baseStream.Read(buffer, offset, count);
			if (num > 0)
			{
				strategy.Encrypt(buffer, offset, num, position - skipBytes);
			}
			return num;
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return baseStream.Seek(offset, origin);
		}

		public override void SetLength(long value)
		{
			baseStream.SetLength(value);
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}
	}
	public interface IBitBlendingStrategy
	{
		void Encrypt(byte[] buffer, int offset, int size, long filePosition);
	}
}
namespace Cs.ByteToolkit.BitBlending.Strategies
{
	public sealed class FileNameMasking : IBitBlendingStrategy
	{
		private readonly byte[] maskBytes;

		private readonly ulong[] maskLongs;

		public FileNameMasking(string fileName)
		{
			if (string.IsNullOrEmpty(fileName))
			{
				throw new ArgumentNullException("fileName", "파일명은 비어 있을 수 없습니다.");
			}
			if (!fileName.EndsWith(".bytes"))
			{
				fileName += ".bytes";
			}
			maskBytes = ComputeMd5Hash(fileName);
			maskLongs = new ulong[2];
			maskLongs[0] = BitConverter.ToUInt64(maskBytes, 0);
			maskLongs[1] = BitConverter.ToUInt64(maskBytes, 8);
		}

		public void Encrypt(byte[] buffer, int offset, int size, long filePosition)
		{
			int num = 0;
			if (filePosition % 8 == 0)
			{
				while (num < size)
				{
					int num2 = (int)((filePosition + num) / 8 % maskLongs.Length);
					ulong num3 = maskLongs[num2];
					int num4 = offset + num;
					int num5 = size - num;
					if (num5 >= 8 && num4 % 8 == 0)
					{
						ulong num6 = buffer.DirectToUint64(num4);
						ulong data = num6 ^ num3;
						data.DirectWriteTo(buffer, num4);
						num += 8;
						continue;
					}
					int val = System.Math.Min(num5, 8 - num4 % 8);
					val = System.Math.Min(val, num5);
					for (int i = 0; i < val; i++)
					{
						int num7 = (int)((filePosition + num + i) % maskBytes.Length);
						buffer[num4 + i] ^= maskBytes[num7];
					}
					num += val;
				}
			}
			else
			{
				for (int j = 0; j < size; j++)
				{
					int num8 = (int)((filePosition + j) % maskBytes.Length);
					buffer[offset + j] ^= maskBytes[num8];
				}
			}
		}

		private static byte[] ComputeMd5Hash(string input)
		{
			using MD5 mD = MD5.Create();
			byte[] bytes = Encoding.UTF8.GetBytes(input);
			return mD.ComputeHash(bytes);
		}
	}
}
namespace Cs.Logging
{
	public static class ErrorContainer
	{
		private static int errorCount;

		public static void Add(string message, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			Log.Error(message, file, line);
			errorCount++;
		}
	}
	public enum LogLevelConfig
	{
		All,
		Negative,
		Error
	}
	public interface ILogProvider
	{
		void Info(string message);

		void Debug(string message);

		void DebugBold(string message);

		void Warn(string message);

		void Error(string message);

		[DoesNotReturn]
		void ErrorAndExit(string message);

		string BuildTag(string file, int line);
	}
	public static class Log
	{
		[Flags]
		public enum LogLevel
		{
			Info = 1,
			Debug = 2,
			Warn = 4,
			Error = 8,
			All = 0xF
		}

		private static LogLevel writeType = LogLevel.All;

		public static bool WriteFileLine { get; set; } = true;

		public static ILogProvider Provider { get; internal set; } = new ConsoleLogProvider();

		public static void Initialize(ILogProvider? logProvider, LogLevelConfig levelConfig)
		{
			if (logProvider != null)
			{
				Provider = logProvider;
			}
			SetLogLevel(levelConfig);
		}

		public static void SetLogLevel(LogLevelConfig levelConfig)
		{
			switch (levelConfig)
			{
			case LogLevelConfig.All:
				writeType = LogLevel.All;
				break;
			case LogLevelConfig.Negative:
				writeType = LogLevel.Warn | LogLevel.Error;
				break;
			case LogLevelConfig.Error:
				writeType = LogLevel.Error;
				break;
			}
		}

		public static void Info(string message)
		{
			if (writeType.HasFlag(LogLevel.Info))
			{
				Provider.Info(message ?? "");
			}
		}

		public static void Debug(string message, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			if (writeType.HasFlag(LogLevel.Debug))
			{
				Provider.Debug(BuildMessage(message, file, line));
			}
		}

		public static void DebugBold(string message, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			if (writeType.HasFlag(LogLevel.Debug))
			{
				Provider.DebugBold(BuildMessage(message, file, line));
			}
		}

		public static void Warn(string message, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			if (writeType.HasFlag(LogLevel.Warn))
			{
				Provider.Warn(BuildMessage(message, file, line));
			}
		}

		public static void Error(string message, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			if (writeType.HasFlag(LogLevel.Error))
			{
				Provider.Error(message + " (" + Provider.BuildTag(file, line) + ")");
			}
		}

		public static string BuildHead(string message)
		{
			return ("-- [" + message + "] --").PadRight(70, '-');
		}

		[DoesNotReturn]
		public static void ErrorAndExit(string message, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			Provider.ErrorAndExit(message + " (" + Provider.BuildTag(file, line) + ")");
		}

		private static string BuildMessage(string message, string file, int line)
		{
			if (WriteFileLine)
			{
				return message + " (" + Provider.BuildTag(file, line) + ")";
			}
			return message;
		}
	}
	public interface IDesignLogger
	{
		public struct Indentation : IDisposable
		{
			private readonly IDesignLogger logger;

			private readonly bool addTailNewLine;

			private bool disposed;

			public Indentation(IDesignLogger logger)
			{
				disposed = false;
				this.logger = logger;
				this.logger.IncreaseIndent();
				addTailNewLine = true;
			}

			public void Dispose()
			{
				if (!disposed)
				{
					disposed = true;
					logger.DecreaseIndent();
					if (addTailNewLine)
					{
						logger.WriteLine();
					}
				}
			}
		}

		IDesignLogger WriteHead(string message, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0);

		IDesignLogger WriteTail(string message);

		IDesignLogger WriteLine(string message, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0);

		IDesignLogger WriteLine();

		void IncreaseIndent();

		void DecreaseIndent();
	}
}
namespace Cs.Logging.Detail
{
	internal static class ConsoleWriter
	{
		public static void PutLog(Log.LogLevel level, string message, ConsoleColor? color = null)
		{
			if (color.HasValue)
			{
				Console.ForegroundColor = color.Value;
			}
			else
			{
				switch (level)
				{
				case Log.LogLevel.Info:
					Console.ForegroundColor = ConsoleColor.White;
					break;
				case Log.LogLevel.Debug:
					Console.ForegroundColor = ConsoleColor.Gray;
					break;
				case Log.LogLevel.Warn:
					Console.ForegroundColor = ConsoleColor.Yellow;
					break;
				case Log.LogLevel.Error:
					Console.ForegroundColor = ConsoleColor.Red;
					Console.Error.WriteLine(message);
					Console.ResetColor();
					return;
				}
			}
			Console.WriteLine(message);
			Console.ResetColor();
		}
	}
}
namespace Cs.Logging.DesignLoggers
{
	public sealed class LoggerToNull : IDesignLogger
	{
		public static LoggerToNull Instance { get; } = new LoggerToNull();

		public IDesignLogger WriteHead(string message, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			return this;
		}

		public IDesignLogger WriteTail(string message)
		{
			return this;
		}

		public IDesignLogger WriteLine(string message, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			return this;
		}

		public IDesignLogger WriteLine()
		{
			return this;
		}

		public void IncreaseIndent()
		{
		}

		public void DecreaseIndent()
		{
		}
	}
}
namespace Cs.Logging.Providers
{
	public sealed class ConsoleLogProvider : ILogProvider
	{
		public void Debug(string message)
		{
			ConsoleWriter.PutLog(Log.LogLevel.Debug, message);
		}

		public void DebugBold(string message)
		{
			ConsoleWriter.PutLog(Log.LogLevel.Debug, message, ConsoleColor.Cyan);
		}

		public void Info(string message)
		{
			ConsoleWriter.PutLog(Log.LogLevel.Info, message);
		}

		public void Warn(string message)
		{
			ConsoleWriter.PutLog(Log.LogLevel.Warn, message);
		}

		public void Error(string message)
		{
			ConsoleWriter.PutLog(Log.LogLevel.Error, message);
		}

		[DoesNotReturn]
		public void ErrorAndExit(string message)
		{
			Error(message);
			Process.GetCurrentProcess().Kill();
			throw new Exception(message);
		}

		public string BuildTag(string file, int line)
		{
			return string.Intern($"{Path.GetFileName(file)}:{line}");
		}
	}
}
namespace Cs.Core
{
	public class Singleton<T> where T : new()
	{
		private static readonly Lazy<T> Lazy = new Lazy<T>(() => new T());

		public static T Instance => Lazy.Value;
	}
}
namespace Cs.Core.Util
{
	[AttributeUsage(AttributeTargets.Assembly)]
	public class BuildDateAttribute : Attribute
	{
		public DateTime DateTime { get; }
	}
	public static class DateTimeExt
	{
		public static bool IsBetween(this DateTime self, DateTime start, DateTime end)
		{
			return start <= self && self < end;
		}

		public static string ToDefaultString(this DateTime self)
		{
			return self.ToString("yyyy-MM-dd HH:mm:ss.fff");
		}

		public static string ToDateString(this DateTime self)
		{
			return self.ToString("yyyy-MM-dd");
		}

		public static string ToFileString(this DateTime self)
		{
			return self.ToString("yyyyMMdd-HHmmss.fff");
		}

		public static int GetDateId(this DateTime self)
		{
			return self.Year * 10000 + self.Month * 100 + self.Day;
		}
	}
	public static class DevOps
	{
		public enum P4StreamType
		{
			Dev = 1,
			Alpha = 2,
			Sandbox = 3,
			Next = 4,
			Next2 = 5,
			Extern = 10,
			Review = 11,
			Live = 12
		}

		public readonly struct StreamInfo
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly int <Id>k__BackingField;

			public string Name { get; }

			public StreamInfo(int id, string name)
			{
				Name = name;
				<Id>k__BackingField = id;
			}
		}

		public readonly struct BuildInfo
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly string <AssemblyName>k__BackingField;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly DateTime <BuildTime>k__BackingField;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly int <Revision>k__BackingField;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly sbyte <StreamId>k__BackingField;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly string <StreamName>k__BackingField;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly int <Protocol>k__BackingField;

			internal BuildInfo(string assemblyName, DateTime buildTime, int revision, sbyte streamId, string streamName, int protocol)
			{
				<AssemblyName>k__BackingField = assemblyName;
				<BuildTime>k__BackingField = buildTime;
				<Revision>k__BackingField = revision;
				<StreamId>k__BackingField = streamId;
				<StreamName>k__BackingField = streamName;
				<Protocol>k__BackingField = protocol;
			}
		}

		public sealed class P4ClientInfo
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly string <Client>k__BackingField;

			public string Root { get; }

			public string StreamLiteral { get; }

			public StreamInfo StreamInfo { get; internal set; }

			public P4ClientInfo(string client, string root, string streamLiteral)
			{
				<Client>k__BackingField = client;
				Root = root;
				StreamLiteral = streamLiteral;
			}
		}

		private static readonly Lazy<BuildInfo> BuildInfoValue = new Lazy<BuildInfo>(CreateBuildInfo);

		public static bool IsRunningInLinux()
		{
			return RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
		}

		public static P4ClientInfo? GetP4ClientInfoForDev()
		{
			string hostName = Dns.GetHostName();
			if (string.IsNullOrEmpty(hostName))
			{
				Log.Error("get hostname failed.", "C:\\ADMIN_rohjongwon.dev\\ProjectSTAR\\CODE\\StarServer\\Engine\\Cs.Core\\Util\\DevOps.cs", 86);
				return null;
			}
			Dictionary<string, P4ClientInfo[]> dictionary = (from e in GetP4DataForDev(new string[4] { "Host", "Client", "Root", "Stream" }, "clients")
				group e by e[0]).ToDictionary((IGrouping<string, string[]> e) => e.Key, (IGrouping<string, string[]> e) => e.Select((string[] arr) => new P4ClientInfo(arr[1], arr[2], arr[3])).ToArray());
			if (dictionary.Count == 0)
			{
				return null;
			}
			string currentDirectory = Directory.GetCurrentDirectory();
			P4ClientInfo p4ClientInfo = null;
			if (dictionary.TryGetValue(hostName, out var value))
			{
				p4ClientInfo = FindClient(currentDirectory, value);
			}
			if (p4ClientInfo == null)
			{
				p4ClientInfo = FindClient(currentDirectory, dictionary.SelectMany((KeyValuePair<string, P4ClientInfo[]> e) => e.Value));
			}
			if (p4ClientInfo == null)
			{
				Log.Error($"matched client not found. #target clients:{dictionary.Sum((KeyValuePair<string, P4ClientInfo[]> e) => e.Value.Length)}", "C:\\ADMIN_rohjongwon.dev\\ProjectSTAR\\CODE\\StarServer\\Engine\\Cs.Core\\Util\\DevOps.cs", 116);
				return null;
			}
			string text = p4ClientInfo.StreamLiteral;
			Dictionary<string, (string, string)> dictionary2 = GetP4DataForDev(new string[3] { "Stream", "Type", "Parent" }, "streams").ToDictionary((string[] e) => e[0], (string[] e) => (Type: e[1], Parent: e[2]));
			(string, string) value2;
			while (dictionary2.TryGetValue(text, out value2) && value2.Item1 == "virtual")
			{
				text = value2.Item2;
			}
			string text2 = text.Replace("//stream/", string.Empty);
			if (!Enum.TryParse<P4StreamType>(text2, ignoreCase: true, out var result))
			{
				Log.Error("not registered stream name:" + text2, "C:\\ADMIN_rohjongwon.dev\\ProjectSTAR\\CODE\\StarServer\\Engine\\Cs.Core\\Util\\DevOps.cs", 142);
				return null;
			}
			p4ClientInfo.StreamInfo = new StreamInfo((int)result, result.ToString());
			return p4ClientInfo;
		}

		private static P4ClientInfo? FindClient(string workingDirectory, IEnumerable<P4ClientInfo> clients)
		{
			P4ClientInfo result = null;
			int num = 0;
			foreach (P4ClientInfo client in clients)
			{
				if (!string.IsNullOrEmpty(client.Root) && workingDirectory.StartsWith(client.Root, StringComparison.OrdinalIgnoreCase) && num < client.Root.Length)
				{
					num = client.Root.Length;
					result = client;
				}
			}
			return result;
		}

		private static BuildInfo CreateBuildInfo()
		{
			Assembly entryAssembly = Assembly.GetEntryAssembly();
			if (entryAssembly == null)
			{
				throw new Exception("[BuildInfo] get entryAssembly failed.");
			}
			DateTime buildDate = BuildTime.GetBuildDate(entryAssembly);
			AssemblyName name = entryAssembly.GetName();
			if (name.Name == null)
			{
				throw new Exception("[BuildInfo] get assemblyName.Name failed.");
			}
			int customRevision = name.Version.GetCustomRevision();
			sbyte b = (sbyte)name.Version.GetStreamId();
			int protocolVersion = name.Version.GetProtocolVersion();
			string streamName = "sourceBuild";
			if (protocolVersion > 0)
			{
				P4StreamType p4StreamType = (P4StreamType)b;
				streamName = p4StreamType.ToString();
			}
			else
			{
				P4ClientInfo p4ClientInfoForDev = GetP4ClientInfoForDev();
				if (p4ClientInfoForDev != null)
				{
					streamName = p4ClientInfoForDev.StreamInfo.Name;
				}
			}
			return new BuildInfo(name.Name, buildDate, customRevision, b, streamName, protocolVersion);
		}

		private static IReadOnlyList<string[]> GetP4DataForDev(string[] variables, string command)
		{
			string processName = (IsRunningInLinux() ? "p4.exe" : "p4");
			string args = "-F \"" + string.Join("@@", variables.Select((string e) => "%" + e + "%")) + "\" -ztag " + command;
			if (!OutProcess.Run(processName, args, out string result))
			{
				Log.Error("running p4 process failed.", "C:\\ADMIN_rohjongwon.dev\\ProjectSTAR\\CODE\\StarServer\\Engine\\Cs.Core\\Util\\DevOps.cs", 224);
				return Array.Empty<string[]>();
			}
			List<string[]> list = new List<string[]>();
			string[] array = result.Split(Environment.NewLine);
			foreach (string text in array)
			{
				string[] array2 = text.Split("@@", variables.Length);
				if (array2.Length >= variables.Length)
				{
					list.Add(array2);
				}
			}
			return list;
		}
	}
	public static class StringExt
	{
		public static string ToByteFormat(this long bytes)
		{
			string[] array = new string[9] { "b", "Kb", "Mb", "Gb", "Tb", "Pb", "Eb", "Zb", "Yb" };
			long num = 0L;
			long num2 = bytes;
			int num3 = 0;
			while (num2 > 1024)
			{
				num = num2 & 0x3FF;
				num2 >>= 10;
				num3++;
			}
			if (num > 100)
			{
				return $"{num2}.{num / 10:##}{array[num3]}";
			}
			return $"{num2}{array[num3]}";
		}

		public static string AppendToURL(this string baseURL, params string[] segments)
		{
			return string.Join("/", new string[1] { baseURL.TrimEnd('/') }.Concat(segments.Select((string s) => s.Trim('/'))));
		}
	}
	public static class JsonUtil
	{
		private sealed class LowercaseContractResolver : DefaultContractResolver
		{
			protected override string ResolvePropertyName(string propertyName)
			{
				return propertyName.ToLower();
			}
		}

		private static readonly JsonSerializerSettings JsonSerializerSettings = new JsonSerializerSettings
		{
			ContractResolver = new LowercaseContractResolver(),
			NullValueHandling = NullValueHandling.Ignore,
			Converters = { (JsonConverter)new StringEnumConverter() }
		};

		public static string ToLowerCaseKeyJson(object target)
		{
			return JsonConvert.SerializeObject(target, JsonSerializerSettings);
		}
	}
	public static class JTokenExt
	{
		public static string GetString(this JToken self, string key)
		{
			return self.GetString(key, string.Empty);
		}

		public static string GetString(this JToken self, string key, string defValue)
		{
			return self.Value<string>(key) ?? defValue;
		}

		public static bool GetBool(this JToken self, string key)
		{
			return self.Value<bool>(key);
		}

		public static bool GetBool(this JToken self, string key, bool defValue)
		{
			if (self[key] == null)
			{
				return defValue;
			}
			return self.Value<bool>(key);
		}

		public static bool GetBool(this JToken self, string key, out bool result)
		{
			if (self[key] == null)
			{
				result = false;
				return false;
			}
			result = self.Value<bool>(key);
			return true;
		}

		public static byte GetByte(this JToken self, string key)
		{
			return self.Value<byte>(key);
		}

		public static sbyte GetInt8(this JToken self, string key)
		{
			return self.Value<sbyte>(key);
		}

		public static sbyte GetInt8(this JToken self, string key, sbyte defValue)
		{
			if (self[key] == null)
			{
				return defValue;
			}
			return self.Value<sbyte>(key);
		}

		public static int GetInt32(this JToken self, string key, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			if (self[key] == null)
			{
				ErrorContainer.Add("[JTokenExt] invalid key:" + key, file, line);
			}
			return self.Value<int>(key);
		}

		public static int GetInt32(this JToken self, string key, int defValue)
		{
			JToken jToken = self[key];
			if (jToken == null || string.IsNullOrEmpty(jToken.Value<string>()))
			{
				return defValue;
			}
			return jToken.Value<int>();
		}

		public static bool GetInt32(this JToken self, string key, out int result)
		{
			if (self[key] == null)
			{
				result = 0;
				return false;
			}
			result = self.Value<int>(key);
			return true;
		}

		public static long GetInt64(this JToken self, string key)
		{
			return self.Value<long>(key);
		}

		public static long GetInt64(this JToken self, string key, long defValue)
		{
			if (self[key] == null)
			{
				return defValue;
			}
			return self.Value<long>(key);
		}

		public static float GetFloat(this JToken self, string key, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			if (self[key] == null)
			{
				ErrorContainer.Add("[JTokenExt] invalid key:" + key, file, line);
			}
			return self.Value<float>(key);
		}

		public static float GetFloat(this JToken self, string key, float defValue)
		{
			if (self[key] == null)
			{
				return defValue;
			}
			return self.Value<float>(key);
		}

		public static bool GetFloat(this JToken self, string key, out float result)
		{
			if (self[key] == null)
			{
				result = 0f;
				return false;
			}
			result = self.Value<float>(key);
			return true;
		}

		public static T GetEnum<T>(this JToken self, string key, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0) where T : struct, Enum
		{
			string text = self.GetString(key);
			if (string.IsNullOrEmpty(text))
			{
				ErrorContainer.Add("[JTokenExt] invalid data key:" + key + " type:" + typeof(T).Name, file, line);
				return default(T);
			}
			if (!Enum.TryParse<T>(text, ignoreCase: true, out var result))
			{
				ErrorContainer.Add("[JTokenExt] invalid enum value:" + text + " type:" + typeof(T).Name, file, line);
				return default(T);
			}
			return result;
		}

		public static T GetEnum<T>(this JToken self, string key, T defValue, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0) where T : struct, Enum
		{
			string text = self.GetString(key);
			if (string.IsNullOrEmpty(text))
			{
				return defValue;
			}
			if (!Enum.TryParse<T>(text, ignoreCase: true, out var result))
			{
				ErrorContainer.Add("[JTokenExt] invalid enum value:" + text + " type:" + typeof(T).Name, file, line);
				return defValue;
			}
			return result;
		}

		public static bool TryGetEnum<T>(this JToken self, string key, out T result) where T : struct, Enum
		{
			string value = self.GetString(key, string.Empty);
			return Enum.TryParse<T>(value, ignoreCase: true, out result);
		}

		public static bool GetArray<T>(this JToken self, string key, in IList<T> result, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			if (!self.TryGetArray(key, in result, file, line))
			{
				ErrorContainer.Add("[JTokenExt] get array failed. key:" + key + " type:" + typeof(T).Name, file, line);
				return false;
			}
			return true;
		}

		public static bool GetArray<T>(this JToken self, string key, in IList<T> result, Func<JToken, int, T?> factory, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			if (!self.TryGetArray(key, in result, factory))
			{
				ErrorContainer.Add("[JTokenExt] get array failed. key:" + key + " type:" + typeof(T).Name, file, line);
				return false;
			}
			return true;
		}

		public static bool TryGetArray<T>(this JToken self, string key, in IList<T> result, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			if (!(self[key] is JArray jArray))
			{
				return false;
			}
			foreach (JToken item in jArray)
			{
				if (typeof(T).IsEnum)
				{
					string text = item.ToString();
					if (!Enum.TryParse(typeof(T), text, ignoreCase: true, out var result2))
					{
						ErrorContainer.Add("[JTokenExt] invalid enum value:" + text + " type:" + typeof(T).Name, file, line);
					}
					else if (result2 != null)
					{
						result.Add((T)result2);
					}
				}
				else
				{
					T val = item.Value<T>();
					if (val != null)
					{
						result.Add(val);
					}
				}
			}
			return true;
		}

		public static bool TryGetArray<T>(this JToken self, string key, in IList<T> result, Func<JToken, int, T?> factory)
		{
			if (!(self[key] is JArray jArray))
			{
				return false;
			}
			int num = 0;
			foreach (JToken item in jArray)
			{
				T val = factory(item, num);
				if (val != null)
				{
					result.Add(val);
				}
				num++;
			}
			return true;
		}

		public static bool TryGetArray<T>(this JToken self, string key, in T[] result, Func<JToken, int, T?> factory, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
		{
			if (!(self[key] is JArray jArray))
			{
				return false;
			}
			if (jArray.Count > result.Length)
			{
				ErrorContainer.Add($"[JTokenExt] array size aren't enough. key:{key} arraySize:{result.Length} dataSize:{jArray.Count}", file, line);
				return false;
			}
			int num = 0;
			foreach (JToken item in jArray)
			{
				T val = factory(item, num);
				if (val != null)
				{
					result[num] = val;
				}
				num++;
			}
			return true;
		}

		public static bool TryGetString(this JToken self, string key, out string result)
		{
			JToken jToken = self[key];
			if (jToken == null)
			{
				result = string.Empty;
				return false;
			}
			string text = jToken.Value<string>();
			if (text == null)
			{
				result = string.Empty;
				return false;
			}
			result = text;
			return true;
		}

		public static bool TryGetInt32(this JToken self, string key, out int result)
		{
			JToken jToken = self[key];
			if (jToken == null)
			{
				result = 0;
				return false;
			}
			result = jToken.Value<int>();
			return true;
		}

		public static bool TryGetChild(this JToken self, string key, [MaybeNullWhen(false)] out JToken child)
		{
			if (self == null)
			{
				child = null;
				return false;
			}
			child = self[key];
			return child != null;
		}
	}
	public static class BuildTime
	{
		public static DateTime GetBuildDate(Assembly? assembly)
		{
			if (assembly == null)
			{
				return default(DateTime);
			}
			return assembly.GetCustomAttribute<BuildDateAttribute>()?.DateTime ?? default(DateTime);
		}
	}
	public static class NumericExt
	{
		public static int Clamp(this int val, int min, int max)
		{
			return System.Math.Min(System.Math.Max(val, min), max);
		}

		public static float ToRadian(this float degree)
		{
			return degree * ((float)System.Math.PI / 180f);
		}

		public static bool SafeCast(this long original, out int result)
		{
			if (original < -2147483648 || original > 2147483647)
			{
				result = 0;
				return false;
			}
			result = (int)original;
			return true;
		}

		public static int DirectToInt32(this Span<byte> buffer, int startIndex)
		{
			return MemoryMarshal.Read<int>(buffer.Slice(startIndex, buffer.Length - startIndex));
		}

		public static ulong DirectToUint64(this byte[] buffer, int startIndex)
		{
			return MemoryMarshal.Read<ulong>(MemoryExtensions.AsSpan(buffer).Slice(startIndex));
		}

		public static void DirectWriteTo(this ulong data, byte[] buffer, int position)
		{
			Span<byte> destination = new Span<byte>(buffer).Slice(position);
			MemoryMarshal.Write(destination, ref data);
		}
	}
	public sealed class OutProcess : IDisposable
	{
		private readonly Process process = new Process();

		private readonly StringBuilder error = new StringBuilder();

		private OutProcess()
		{
			process.ErrorDataReceived += delegate(object sender, DataReceivedEventArgs args)
			{
				if (args.Data != null)
				{
					error.AppendLine(args.Data);
				}
			};
		}

		public static bool Run(string processName, string args, out string result)
		{
			using OutProcess outProcess = new OutProcess();
			try
			{
				return outProcess.Execute(processName, args, 30000, out result);
			}
			catch (Exception ex)
			{
				result = ex.Message;
				return false;
			}
		}

		public void Dispose()
		{
			process.Dispose();
		}

		private bool Execute(string processName, string args, int waitMsec, out string result)
		{
			ProcessStartInfo startInfo = new ProcessStartInfo(processName, args)
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true
			};
			process.StartInfo = startInfo;
			process.Start();
			process.BeginErrorReadLine();
			result = process.StandardOutput.ReadToEnd();
			if (!process.WaitForExit(waitMsec))
			{
				process.Kill();
				result = "Timeout";
				return false;
			}
			string text = error.ToString();
			if (!string.IsNullOrEmpty(text))
			{
				result = text;
				return false;
			}
			return process.ExitCode == 0;
		}
	}
	public static class ServiceTime
	{
		private static AtomicFlag recentUpdateFlag = new AtomicFlag(initialValue: false);

		private static volatile int lastRecentTicks = -1;

		private static DateTime lastRecentDateTime = DateTime.MinValue;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static readonly DateTime <Forever>k__BackingField = DateTime.Parse("9000-1-1");

		public static DateTime Now => DateTime.UtcNow + UtcOffset + DebugOffset + AdjustOffset;

		public static DateTime UtcNow => DateTime.UtcNow + DebugOffset;

		public static DateTime Epoch => TimeHelper.UtcEpoch;

		public static TimeSpan UtcOffset { get; private set; } = TimeZoneInfo.Local.GetUtcOffset(DateTime.Now);

		public static TimeSpan DebugOffset { get; private set; } = TimeSpan.Zero;

		public static TimeSpan AdjustOffset { get; private set; } = TimeSpan.Zero;

		public static TimeZoneInfo TimezoneInfo { get; } = TimeZoneInfo.Local;

		public static DateTime Recent => GetRecentTime();

		public static void Initialize(DateTime serverUtc, TimeSpan utcOffSet, TimeSpan debugOffSet)
		{
			UtcOffset = utcOffSet;
			DebugOffset = debugOffSet;
			AdjustOffset = serverUtc - DateTime.UtcNow;
			Log.Info($"[ServiceTime] initialized to {TimezoneInfo}. serverUtc:{serverUtc} utcOffSet:{UtcOffset} debugOffSet:{DebugOffset} AdjustOffSet:{AdjustOffset}");
		}

		public static void SetDebugOffset(TimeSpan span)
		{
			DebugOffset = span;
			lastRecentTicks = 0;
		}

		public static void UpdateNowFromServer(DateTime serverUtc, TimeSpan utcOffSet, TimeSpan debugOffSet)
		{
			if (utcOffSet.Ticks >= 0 && UtcOffset != utcOffSet)
			{
				UtcOffset = utcOffSet;
				lastRecentTicks = 0;
			}
			if (debugOffSet.Ticks >= 0 && DebugOffset != debugOffSet)
			{
				debugOffSet = DebugOffset;
				lastRecentTicks = 0;
			}
			if (serverUtc.Ticks >= 0)
			{
				AdjustOffset = serverUtc - DateTime.UtcNow;
				lastRecentTicks = 0;
			}
		}

		private static DateTime GetRecentTime()
		{
			for (int num = Environment.TickCount >> 5; num != lastRecentTicks; num = Environment.TickCount >> 5)
			{
				if (recentUpdateFlag.On())
				{
					lastRecentTicks = num;
					lastRecentDateTime = Now;
					recentUpdateFlag.Off();
					break;
				}
			}
			return lastRecentDateTime;
		}
	}
	public static class TimeHelper
	{
		private static DateTime utcEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		private static DateTime localEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local);

		public static DateTime UtcEpoch => utcEpoch;
	}
	public static class VersionExt
	{
		public static int GetStreamId(this Version? self)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			return self.Major;
		}

		public static int GetCustomRevision(this Version? self)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			return self.Minor * 10000 + self.Build;
		}

		public static int GetProtocolVersion(this Version? self)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			return self.Revision;
		}
	}
	public static class EnumerableExt
	{
		public static IEnumerable<TKey> GetDuplicatedKeys<TKey, TElement>(this IEnumerable<TElement> source, Func<TElement, TKey> keySelector)
		{
			return from e in source.GroupBy(keySelector)
				where e.Count() > 1
				select e.Key;
		}

		public static IEnumerable<T> WhereNotNull<T>(this IEnumerable<T?> source) where T : class
		{
			return from e in source
				where e != null
				select (e);
		}
	}
	public static class EnumExt
	{
		public static bool TryParse<T>(this string data, out T @enum) where T : struct, Enum
		{
			return Enum.TryParse<T>(data, ignoreCase: true, out @enum);
		}

		public static string GetDescription<T>(this T enumValue) where T : Enum
		{
			FieldInfo field = enumValue.GetType().GetField(enumValue.ToString());
			if (field == null)
			{
				return enumValue.ToString();
			}
			if (field.GetCustomAttributes(typeof(DescriptionAttribute), inherit: false) is DescriptionAttribute[] source && source.Any())
			{
				return source.Where((DescriptionAttribute e) => !string.IsNullOrEmpty(e.Description)).First().Description;
			}
			return enumValue.ToString();
		}
	}
	public static class EnumUtil<T> where T : Enum
	{
		private static readonly T[] Values = (T[])Enum.GetValues(typeof(T));

		public static int Count => Values.Length;

		public static IEnumerable<T> GetValues()
		{
			return Values;
		}

		public static bool IsDefined(T value)
		{
			return Enum.IsDefined(typeof(T), value);
		}
	}
	public static class TagBuilder
	{
		public static string Build(string file, int line)
		{
			return string.Intern(Path.GetFileName(file) + ":" + line);
		}
	}
	public readonly struct ReEnterGuard : IDisposable
	{
		private readonly AtomicFlag flag;

		private ReEnterGuard(AtomicFlag flag)
		{
			this.flag = flag;
		}

		public static ReEnterGuard? TryEnter(AtomicFlag flag)
		{
			if (!flag.On())
			{
				return null;
			}
			return new ReEnterGuard(flag);
		}

		public void Dispose()
		{
			flag.Off();
		}
	}
}
namespace Cs.Core.IoC
{
	public sealed class DiContainer
	{
		private readonly List<ITypeFactory> instances = new List<ITypeFactory>();

		private readonly List<IScopedFactory> scopedFactories = new List<IScopedFactory>();

		public static DiContainer Instance => Singleton<DiContainer>.Instance;

		public DiContainer AddSingleton<T>(T instance) where T : class
		{
			Type typeFromHandle = typeof(T);
			if (TryGet(typeFromHandle, out ITypeFactory _))
			{
				throw new Exception("instance already exist. type:" + typeFromHandle.Name);
			}
			instances.Add(new SingletonHolder<T>(instance));
			return this;
		}

		public DiContainer AddSingleton<T>(string key, T instance) where T : class
		{
			Type typeFromHandle = typeof(T);
			if (TryGet(key, typeFromHandle, out ITypeFactory _))
			{
				throw new Exception("instance already exist. key:" + key + " type:" + typeFromHandle.Name);
			}
			instances.Add(new SingletonHolder<T>(key, instance));
			return this;
		}

		public T GetInstance<T>() where T : class
		{
			if (!TryGet(typeof(T), out ITypeFactory instance))
			{
				throw new Exception($"instance not exist. #instance:{instances.Count} type:{typeof(T).Name}");
			}
			return instance.GetInstance<T>();
		}

		public T GetInstance<T>(string key) where T : class
		{
			if (!TryGet(key, typeof(T), out ITypeFactory instance))
			{
				throw new Exception($"instance not exist. #instance:{instances.Count} type:{typeof(T).Name}");
			}
			return instance.GetInstance<T>();
		}

		public bool TryGetInstance<T>([MaybeNullWhen(false)] out T instance) where T : class
		{
			if (TryGet(typeof(T), out ITypeFactory instance2))
			{
				instance = instance2.GetInstance<T>();
				return true;
			}
			instance = null;
			return false;
		}

		private bool TryGet(Type type, [MaybeNullWhen(false)] out ITypeFactory instance)
		{
			foreach (ITypeFactory instance2 in instances)
			{
				if (instance2.Type == type && string.IsNullOrEmpty(instance2.Key))
				{
					instance = instance2;
					return true;
				}
			}
			instance = null;
			return false;
		}

		private bool TryGet(string key, Type type, [MaybeNullWhen(false)] out ITypeFactory instance)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new Exception("invalid useage: key is empty.");
			}
			foreach (ITypeFactory instance2 in instances)
			{
				if (instance2.Type == type && instance2.Key.Equals(key))
				{
					instance = instance2;
					return true;
				}
			}
			instance = null;
			return false;
		}
	}
}
namespace Cs.Core.IoC.Factory
{
	internal class SingletonHolder<TInstance> : ITypeFactory where TInstance : class
	{
		private readonly TInstance instance;

		public Type Type { get; }

		public string Key { get; } = string.Empty;

		public SingletonHolder(TInstance instance)
			: this(string.Empty, instance)
		{
		}

		public SingletonHolder(string key, TInstance instance)
		{
			Key = key;
			this.instance = instance;
			Type = typeof(TInstance);
		}

		public T GetInstance<T>() where T : class
		{
			T val = instance as T;
			if (typeof(T) != Type || val == null)
			{
				throw new Exception("invalid type. required:" + typeof(T).Name + " instance:" + Type.Name);
			}
			return val;
		}
	}
}
namespace Cs.Core.IoC.Detail
{
	internal interface IScopedFactory
	{
	}
	internal interface ITypeFactory
	{
		Type Type { get; }

		string Key { get; }

		T GetInstance<T>() where T : class;
	}
}
namespace Cs.Core.Core
{
	[DebuggerDisplay("value = {value}")]
	public sealed class AtomicFlag
	{
		private volatile int value = 1;

		public bool IsOn => value == 1;

		public AtomicFlag(bool initialValue)
		{
			value = (initialValue ? 1 : 0);
		}

		public bool On()
		{
			int num = Interlocked.CompareExchange(ref value, 1, 0);
			return num == 0;
		}

		public bool Off()
		{
			int num = Interlocked.CompareExchange(ref value, 0, 1);
			return num == 1;
		}
	}
	public sealed class CircularBuffer<T>
	{
		private readonly long kMask = 0L;

		private T[] buffer;

		public int MaxSize => buffer.Length;

		public T this[long index]
		{
			get
			{
				return buffer[index & kMask];
			}
			set
			{
				buffer[index & kMask] = value;
			}
		}

		public CircularBuffer(int exponent)
		{
			int num = 1 << exponent;
			kMask = num - 1;
			buffer = new T[num];
		}

		public void Regulate(long decrement)
		{
			T[] array = new T[MaxSize];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this[i + decrement];
			}
			buffer = array;
		}
	}
}
namespace Cs.Math
{
	public readonly struct BasisPointOld : IEquatable<BasisPointOld>
	{
		public static BasisPointOld Zero => new BasisPointOld(0);

		public int Value { get; }

		public bool HasValue => Value > 0;

		public BasisPointOld(int value)
		{
			Value = value;
		}

		public static bool operator ==(BasisPointOld left, BasisPointOld right)
		{
			return left.Value == right.Value;
		}

		public static long operator *(BasisPointOld b, long targetValue)
		{
			return targetValue * b.Value / 10000;
		}

		public static bool operator >(BasisPointOld left, BasisPointOld right)
		{
			return left.Value > right.Value;
		}

		public static bool operator <(BasisPointOld left, BasisPointOld right)
		{
			return left.Value < right.Value;
		}

		public static bool operator >=(BasisPointOld left, BasisPointOld right)
		{
			return left.Value >= right.Value;
		}

		public static bool operator <=(BasisPointOld left, BasisPointOld right)
		{
			return left.Value <= right.Value;
		}

		public override string ToString()
		{
			return $"{Value} bp ({(double)Value / 100.0:0.##}%)";
		}

		public bool HasValidRange()
		{
			return Value >= 0 && Value <= 10000;
		}

		public override bool Equals(object obj)
		{
			return obj is BasisPointOld other && Equals(other);
		}

		public bool Equals(BasisPointOld other)
		{
			return Value == other.Value;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(Value);
		}

		public double ToDouble()
		{
			return (double)Value / 10000.0;
		}

		public string ToPercentString()
		{
			return $"{(double)Value / 100.0:0.##}%";
		}
	}
	public static class FloatExt
	{
		public static bool IsNearlyEqual(this float self, float operand, float epsilon = 1E-05f)
		{
			return System.Math.Abs(self - operand) < epsilon;
		}

		public static bool IsNearlyZero(this float self, float epsilon = 1E-05f)
		{
			return System.Math.Abs(self) < epsilon;
		}

		public static bool IsNearlyZero(this double self, double epsilon = 1E-05)
		{
			return System.Math.Abs(self) < epsilon;
		}
	}
	public static class RandomGenerator
	{
		private static class PerThreadRandom
		{
			private static readonly ThreadLocal<Random> Random = new ThreadLocal<Random>(() => new Random(Environment.TickCount));

			internal static Random Instance => Random.Value;
		}

		public static int Range(int min, int max)
		{
			return PerThreadRandom.Instance.Next(min, max);
		}

		public static int RangeIncludeMax(int min, int max)
		{
			return PerThreadRandom.Instance.Next(min, max + 1);
		}

		public static int Next(int maxValue)
		{
			return PerThreadRandom.Instance.Next(maxValue);
		}

		public static bool RollDice(int successRate, int totalRate)
		{
			return Next(totalRate) < successRate;
		}

		public static bool RollDice(int successRate, int totalRate, out int randomNumber)
		{
			randomNumber = Next(totalRate);
			return randomNumber < successRate;
		}

		public static int RandomInt()
		{
			return PerThreadRandom.Instance.Next();
		}

		public static double NextDouble()
		{
			return PerThreadRandom.Instance.NextDouble();
		}

		public static float Range(float min, float max)
		{
			if (min > max)
			{
				throw new ArgumentException($"[RandomGenerator] min:{min} max:{max}");
			}
			float num = (float)PerThreadRandom.Instance.NextDouble();
			return num * (max - min) + min;
		}
	}
}
namespace Cs.Math.Lottery
{
	public sealed class RatioLottery<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
	{
		[DebuggerDisplay("{Value} {Ratio} {AccumulatedRatio}")]
		public readonly struct CaseData
		{
			public int AccumulatedRatio { get; }

			public T Value { get; }

			public CaseData(int ratio, int accumulatedRatio, T value)
			{
				<Ratio>k__BackingField = ratio;
				AccumulatedRatio = accumulatedRatio;
				Value = value;
			}
		}

		private readonly List<CaseData> cases = new List<CaseData>();

		private int totalRatio;

		public int TotalRatio => totalRatio;

		public int Count => cases.Count;

		public IEnumerable<T> CaseValues => cases.Select((CaseData e) => e.Value);

		public T this[int index] => cases[index].Value;

		public void AddCase(int ratio, T value)
		{
			if (ratio <= 0)
			{
				throw new Exception($"invalid ratio data. ratio:{ratio}");
			}
			totalRatio += ratio;
			cases.Add(new CaseData(ratio, totalRatio, value));
		}

		public T Decide()
		{
			int num = RandomGenerator.Next(TotalRatio);
			foreach (CaseData @case in cases)
			{
				if (num < @case.AccumulatedRatio)
				{
					return @case.Value;
				}
			}
			throw new Exception($"[RatioLottery] pick failed. randomValue:{num} totalRatio:{totalRatio}");
		}

		public IEnumerator<T> GetEnumerator()
		{
			return CaseValues.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)CaseValues).GetEnumerator();
		}
	}
}
