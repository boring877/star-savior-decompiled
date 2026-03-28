using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using K4os.Compression.LZ4.Encoders;
using K4os.Compression.LZ4.Internal;
using K4os.Compression.LZ4.Streams.Abstractions;
using K4os.Compression.LZ4.Streams.Adapters;
using K4os.Compression.LZ4.Streams.Frames;
using K4os.Compression.LZ4.Streams.Internal;
using K4os.Hash.xxHash;
using Microsoft.CodeAnalysis;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: TargetFramework(".NETStandard,Version=v2.1", FrameworkDisplayName = "")]
[assembly: AssemblyCompany("Milosz Krajewski")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyCopyright("Milosz Krajewski")]
[assembly: AssemblyDescription("Port of LZ4 compression algorithm for .NET")]
[assembly: AssemblyFileVersion("1.3.8.0")]
[assembly: AssemblyInformationalVersion("1.3.8")]
[assembly: AssemblyProduct("K4os.Compression.LZ4")]
[assembly: AssemblyTitle("K4os.Compression.LZ4.Streams")]
[assembly: AssemblyMetadata("RepositoryUrl", "https://github.com/MiloszKrajewski/K4os.Compression.LZ4")]
[assembly: AssemblyVersion("1.3.8.0")]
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
namespace K4os.Compression.LZ4.Streams
{
	public static class Extensions
	{
		private static int ExtraBlocks(int blockSize, int extraMemory)
		{
			return Math.Max((extraMemory > 0) ? blockSize : 0, extraMemory) / blockSize;
		}

		public static ILZ4Encoder CreateEncoder(this ILZ4Descriptor descriptor, LZ4EncoderSettings settings)
		{
			return LZ4Encoder.Create(descriptor.Chaining, settings.CompressionLevel, descriptor.BlockSize, ExtraBlocks(descriptor.BlockSize, settings.ExtraMemory));
		}

		public static ILZ4Decoder CreateDecoder(this ILZ4Descriptor descriptor, LZ4DecoderSettings settings)
		{
			return LZ4Decoder.Create(descriptor.Chaining, descriptor.BlockSize, ExtraBlocks(descriptor.BlockSize, settings.ExtraMemory));
		}

		public static ILZ4Descriptor CreateDescriptor(this LZ4EncoderSettings settings)
		{
			return new LZ4Descriptor(settings.ContentLength, settings.ContentChecksum, settings.ChainBlocks, settings.BlockChecksum, settings.Dictionary, settings.BlockSize);
		}
	}
	public interface ILZ4Descriptor
	{
		long? ContentLength { get; }

		bool ContentChecksum { get; }

		bool Chaining { get; }

		bool BlockChecksum { get; }

		uint? Dictionary { get; }

		int BlockSize { get; }
	}
	public class LZ4DecoderSettings
	{
		internal static LZ4DecoderSettings Default { get; } = new LZ4DecoderSettings();

		public int ExtraMemory { get; }
	}
	public class LZ4DecoderStream : LZ4StreamOnStreamEssentials
	{
		private readonly StreamLZ4FrameReader _reader;

		private readonly bool _interactive;

		public override bool CanWrite => false;

		public override long Length => _reader.GetFrameLength() ?? (-1);

		public override long Position => _reader.GetBytesRead();

		public LZ4DecoderStream(Stream inner, Func<ILZ4Descriptor, ILZ4Decoder> decoderFactory, bool leaveOpen = false, bool interactive = false)
			: base(inner, leaveOpen)
		{
			_reader = new StreamLZ4FrameReader(inner, leaveOpen: true, decoderFactory);
			_interactive = interactive;
		}

		public override int ReadByte()
		{
			return _reader.ReadOneByte();
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			return _reader.ReadManyBytes(MemoryExtensions.AsSpan(buffer, offset, count), _interactive);
		}

		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken token)
		{
			return _reader.ReadManyBytesAsync(token, MemoryExtensions.AsMemory(buffer, offset, count), _interactive);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				_reader.Dispose();
			}
			base.Dispose(disposing);
		}

		public override int Read(Span<byte> buffer)
		{
			return _reader.ReadManyBytes(buffer, _interactive);
		}

		public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default(CancellationToken))
		{
			return new ValueTask<int>(_reader.ReadManyBytesAsync(token, buffer, _interactive));
		}

		public override async ValueTask DisposeAsync()
		{
			await _reader.DisposeAsync().Weave();
			await base.DisposeAsync().Weave();
		}
	}
	public class LZ4Descriptor : ILZ4Descriptor
	{
		public long? ContentLength { get; }

		public bool ContentChecksum { get; }

		public bool Chaining { get; }

		public bool BlockChecksum { get; }

		public uint? Dictionary { get; }

		public int BlockSize { get; }

		public LZ4Descriptor(long? contentLength, bool contentChecksum, bool chaining, bool blockChecksum, uint? dictionary, int blockSize)
		{
			ContentLength = contentLength;
			ContentChecksum = contentChecksum;
			Chaining = chaining;
			BlockChecksum = blockChecksum;
			Dictionary = dictionary;
			BlockSize = blockSize;
		}
	}
	public class LZ4EncoderSettings
	{
		internal static LZ4EncoderSettings Default { get; } = new LZ4EncoderSettings();

		public long? ContentLength { get; }

		public bool ChainBlocks { get; set; } = true;

		public int BlockSize { get; set; } = 65536;

		public bool ContentChecksum { get; }

		public bool BlockChecksum { get; }

		public uint? Dictionary => null;

		public LZ4Level CompressionLevel { get; set; }

		public int ExtraMemory { get; set; }
	}
	public class LZ4EncoderStream : LZ4StreamOnStreamEssentials
	{
		private readonly StreamLZ4FrameWriter _writer;

		public override bool CanRead => false;

		public override long Length => _writer.GetBytesWritten();

		public override long Position => _writer.GetBytesWritten();

		public LZ4EncoderStream(Stream inner, ILZ4Descriptor descriptor, Func<ILZ4Descriptor, ILZ4Encoder> encoderFactory, bool leaveOpen = false)
			: base(inner, leaveOpen)
		{
			_writer = new StreamLZ4FrameWriter(inner, leaveOpen: true, encoderFactory, descriptor);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				_writer.Dispose();
			}
			base.Dispose(disposing);
		}

		public override void WriteByte(byte value)
		{
			_writer.WriteOneByte(value);
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			_writer.WriteManyBytes(MemoryExtensions.AsSpan(buffer, offset, count));
		}

		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken token)
		{
			return _writer.WriteManyBytesAsync(token, MemoryExtensions.AsMemory(buffer, offset, count));
		}

		public override async ValueTask DisposeAsync()
		{
			await _writer.DisposeAsync().Weave();
			await base.DisposeAsync().Weave();
		}

		public override void Write(ReadOnlySpan<byte> buffer)
		{
			_writer.WriteManyBytes(buffer);
		}

		public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken token = default(CancellationToken))
		{
			return new ValueTask(_writer.WriteManyBytesAsync(token, buffer));
		}
	}
	public static class LZ4Stream
	{
		public static LZ4EncoderStream Encode(Stream stream, LZ4EncoderSettings? settings = null, bool leaveOpen = false)
		{
			if (settings == null)
			{
				settings = LZ4EncoderSettings.Default;
			}
			ILZ4Descriptor descriptor = settings.CreateDescriptor();
			return new LZ4EncoderStream(stream, descriptor, (ILZ4Descriptor i) => i.CreateEncoder(settings), leaveOpen);
		}

		public static LZ4EncoderStream Encode(Stream stream, LZ4Level level, int extraMemory = 0, bool leaveOpen = false)
		{
			LZ4EncoderSettings settings = new LZ4EncoderSettings
			{
				ChainBlocks = true,
				ExtraMemory = extraMemory,
				BlockSize = 65536,
				CompressionLevel = level
			};
			return Encode(stream, settings, leaveOpen);
		}

		public static LZ4DecoderStream Decode(Stream stream, LZ4DecoderSettings? settings = null, bool leaveOpen = false, bool interactive = false)
		{
			if (settings == null)
			{
				settings = LZ4DecoderSettings.Default;
			}
			return new LZ4DecoderStream(stream, (ILZ4Descriptor i) => i.CreateDecoder(settings), leaveOpen, interactive);
		}
	}
}
namespace K4os.Compression.LZ4.Streams.Internal
{
	internal readonly struct BlockInfo
	{
		private readonly byte[] _buffer;

		private readonly int _length;

		public byte[] Buffer => _buffer;

		public int Offset => 0;

		public int Length => Math.Abs(_length);

		public bool Compressed => _length > 0;

		public bool Ready => _length != 0;

		public BlockInfo(byte[] buffer, EncoderAction action, int length)
		{
			_buffer = buffer;
			_length = action switch
			{
				EncoderAction.Encoded => length, 
				EncoderAction.Copied => -length, 
				_ => 0, 
			};
		}
	}
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal readonly struct EmptyToken
	{
		public static readonly EmptyToken Value;
	}
	internal static class Extensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ConfiguredTaskAwaitable<T> Weave<T>(this Task<T> task)
		{
			return task.ConfigureAwait(continueOnCapturedContext: false);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ConfiguredTaskAwaitable Weave(this Task task)
		{
			return task.ConfigureAwait(continueOnCapturedContext: false);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ConfiguredValueTaskAwaitable Weave(this ValueTask task)
		{
			return task.ConfigureAwait(continueOnCapturedContext: false);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ReadOnlySpan<byte> ToSpan(this ReadOnlySpan<byte> span)
		{
			return span;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ReadOnlySpan<byte> ToSpan(this ReadOnlyMemory<byte> span)
		{
			return span.Span;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Span<byte> ToSpan(this Span<byte> span)
		{
			return span;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Span<byte> ToSpan(this Memory<byte> span)
		{
			return span.Span;
		}
	}
	public abstract class LZ4StreamEssentials<T> : Stream
	{
		private readonly T _innerResource;

		private readonly bool _doNotDispose;

		private bool _alreadyDisposed;

		protected T InnerResource => _innerResource;

		public override bool CanRead => false;

		public override bool CanWrite => false;

		public override bool CanTimeout => false;

		public override int ReadTimeout
		{
			get
			{
				throw NotImplemented("ReadTimeout");
			}
			set
			{
				throw NotImplemented("ReadTimeout");
			}
		}

		public override int WriteTimeout
		{
			get
			{
				throw NotImplemented("WriteTimeout");
			}
			set
			{
				throw NotImplemented("WriteTimeout");
			}
		}

		public override bool CanSeek => false;

		public override long Position
		{
			get
			{
				throw NotImplemented("GetPosition");
			}
			set
			{
				Seek(value, SeekOrigin.Begin);
			}
		}

		public override long Length
		{
			get
			{
				throw NotImplemented("GetLength");
			}
		}

		protected LZ4StreamEssentials(T innerResource, bool doNotDispose)
		{
			_innerResource = innerResource;
			_doNotDispose = doNotDispose;
		}

		private protected NotImplementedException NotImplemented(string operation)
		{
			return new NotImplementedException("Feature " + operation + " has not been implemented in " + GetType().Name);
		}

		private protected InvalidOperationException InvalidOperation(string operation)
		{
			return new InvalidOperationException("Operation " + operation + " is not allowed for " + GetType().Name);
		}

		public override void Flush()
		{
		}

		public override Task FlushAsync(CancellationToken token)
		{
			return Task.CompletedTask;
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			throw InvalidOperation("Seek");
		}

		public override void SetLength(long value)
		{
			throw InvalidOperation("SetLength");
		}

		public override int ReadByte()
		{
			throw InvalidOperation("ReadByte");
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			throw InvalidOperation("Read");
		}

		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken token)
		{
			throw InvalidOperation("ReadAsync");
		}

		protected override void Dispose(bool disposing)
		{
			if (ShouldDisposeInner(disposing))
			{
				if (_innerResource is IDisposable disposable)
				{
					disposable.Dispose();
				}
				_alreadyDisposed = true;
			}
			base.Dispose(disposing);
		}

		public override void WriteByte(byte value)
		{
			throw InvalidOperation("WriteByte");
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			throw InvalidOperation("Write");
		}

		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken token)
		{
			throw InvalidOperation("WriteAsync");
		}

		public override int Read(Span<byte> buffer)
		{
			throw InvalidOperation("Read");
		}

		public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default(CancellationToken))
		{
			throw InvalidOperation("ReadAsync");
		}

		public override void Write(ReadOnlySpan<byte> buffer)
		{
			throw InvalidOperation("Write");
		}

		public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken token = default(CancellationToken))
		{
			throw InvalidOperation("WriteAsync");
		}

		public override async ValueTask DisposeAsync()
		{
			if (ShouldDisposeInner())
			{
				if (_innerResource is IAsyncDisposable asyncDisposable)
				{
					await asyncDisposable.DisposeAsync().Weave();
				}
				else if (_innerResource is IDisposable disposable)
				{
					disposable.Dispose();
				}
				_alreadyDisposed = true;
			}
			await base.DisposeAsync().Weave();
		}

		private bool ShouldDisposeInner(bool disposing = true)
		{
			if (disposing && !_doNotDispose)
			{
				return !_alreadyDisposed;
			}
			return false;
		}
	}
	public abstract class LZ4StreamOnStreamEssentials : LZ4StreamEssentials<Stream>
	{
		public override bool CanRead => base.InnerResource.CanRead;

		public override bool CanWrite => base.InnerResource.CanWrite;

		public override bool CanTimeout => base.InnerResource.CanTimeout;

		public override int ReadTimeout
		{
			get
			{
				return base.InnerResource.ReadTimeout;
			}
			set
			{
				base.InnerResource.ReadTimeout = value;
			}
		}

		public override int WriteTimeout
		{
			get
			{
				return base.InnerResource.WriteTimeout;
			}
			set
			{
				base.InnerResource.WriteTimeout = value;
			}
		}

		private protected LZ4StreamOnStreamEssentials(Stream innerStream, bool leaveOpen)
			: base(innerStream, leaveOpen)
		{
		}

		public override void Flush()
		{
			base.InnerResource.Flush();
		}

		public override Task FlushAsync(CancellationToken token)
		{
			return base.InnerResource.FlushAsync(token);
		}
	}
	internal static class ReaderExtensions
	{
		private static EndOfStreamException EndOfStream()
		{
			return new EndOfStreamException("Unexpected end of stream. Data might be corrupted.");
		}

		public static int TryReadBlock<TStreamReader, TStreamState>(this TStreamReader stream, ref TStreamState state, byte[] buffer, int offset, int count, bool optional) where TStreamReader : IStreamReader<TStreamState>
		{
			int num = 0;
			while (count > 0)
			{
				int num2 = stream.Read(ref state, buffer, offset + num, count);
				if (num2 == 0)
				{
					if (!(num == 0 && optional))
					{
						throw EndOfStream();
					}
					return 0;
				}
				num += num2;
				count -= num2;
			}
			return num;
		}

		public static async Task<ReadResult<TStreamState>> TryReadBlockAsync<TStreamReader, TStreamState>(this TStreamReader stream, TStreamState state, byte[] buffer, int offset, int count, bool optional, CancellationToken token) where TStreamReader : IStreamReader<TStreamState>
		{
			int progress = 0;
			while (count > 0)
			{
				int num2;
				(state, num2) = (ReadResult<TStreamState>)(ref await stream.ReadAsync(state, buffer, offset + progress, count, token).Weave());
				if (num2 == 0)
				{
					if (!(progress == 0 && optional))
					{
						throw EndOfStream();
					}
					return ReadResult.Create(state);
				}
				progress += num2;
				count -= num2;
			}
			return ReadResult.Create(state, progress);
		}
	}
	internal struct Stash
	{
		private byte[] _buffer;

		private readonly int _size;

		private int _head;

		public byte[] Data
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return _buffer;
			}
		}

		public int Head
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return _head;
			}
		}

		public Stash()
			: this(32)
		{
		}

		public Stash(int size)
		{
			_buffer = BufferPool.Alloc(size);
			_size = _buffer.Length - 8;
			_head = 0;
		}

		public void Dispose()
		{
			if (_buffer != null)
			{
				BufferPool.Free(_buffer);
			}
			_buffer = null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int Flush()
		{
			int head = _head;
			_head = 0;
			return head;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Span<byte> AsSpan(int offset = 0)
		{
			return MemoryExtensions.AsSpan(_buffer, offset, Math.Max(0, _head - offset));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public byte OneByteValue()
		{
			return _buffer[_size];
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Span<byte> OneByteSpan()
		{
			return MemoryExtensions.AsSpan(_buffer, _size, 1);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Span<byte> OneByteSpan(byte value)
		{
			Span<byte> result = OneByteSpan();
			result[0] = value;
			return result;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Span<byte> OneByteBuffer(in EmptyToken _)
		{
			return OneByteSpan();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ulong Last8(int loaded = 0)
		{
			return BitConverter.ToUInt64(_buffer, (_head += loaded) - 8);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public uint Last4(int loaded = 0)
		{
			return BitConverter.ToUInt32(_buffer, (_head += loaded) - 4);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ushort Last2(int loaded = 0)
		{
			return BitConverter.ToUInt16(_buffer, (_head += loaded) - 2);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public byte Last1(int loaded = 0)
		{
			return _buffer[(_head += loaded) - 1];
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Poke1(byte value)
		{
			PokeN(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Poke2(ushort value)
		{
			PokeN(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Poke4(uint value)
		{
			PokeN(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void TryPoke4(uint? value)
		{
			if (value.HasValue)
			{
				Poke4(value.Value);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ValidateBuffer()
		{
			if (_head >= _size)
			{
				throw new InvalidOperationException($"Buffer too small ({_size})");
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe void PokeN<T>(T value) where T : struct
		{
			ValidateBuffer();
			Unsafe.CopyBlockUnaligned(ref _buffer[_head], ref *(byte*)Unsafe.AsPointer(ref value), (uint)Unsafe.SizeOf<T>());
			_head += Unsafe.SizeOf<T>();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public uint Digest(int offset = 0)
		{
			return XXH32.DigestOf(AsSpan(offset));
		}
	}
}
namespace K4os.Compression.LZ4.Streams.Frames
{
	public class LZ4FrameReader<TStreamReader, TStreamState> : IAsyncDisposable, IDisposable where TStreamReader : IStreamReader<TStreamState>
	{
		private readonly TStreamReader _reader;

		private TStreamState _stream;

		private Stash _stash = new Stash();

		private readonly Func<ILZ4Descriptor, ILZ4Decoder> _decoderFactory;

		private ILZ4Descriptor? _descriptor;

		private ILZ4Decoder? _decoder;

		private XXH32.State _contentChecksum;

		private byte[]? _buffer;

		private int _decoded;

		private long _bytesRead;

		private async Task<ulong> Peek8(CancellationToken token)
		{
			int loaded = await ReadMeta(token, 8).Weave();
			return _stash.Last8(loaded);
		}

		private async Task<uint?> TryPeek4(CancellationToken token)
		{
			int num = await ReadMeta(token, 4, optional: true).Weave();
			return (num <= 0) ? ((uint?)null) : new uint?(_stash.Last4(num));
		}

		private async Task<uint> Peek4(CancellationToken token)
		{
			int loaded = await ReadMeta(token, 4).Weave();
			return _stash.Last4(loaded);
		}

		private async Task<ushort> Peek2(CancellationToken token)
		{
			int loaded = await ReadMeta(token, 2).Weave();
			return _stash.Last2(loaded);
		}

		private async Task<byte> Peek1(CancellationToken token)
		{
			int loaded = await ReadMeta(token, 1).Weave();
			return _stash.Last1(loaded);
		}

		private async Task<bool> EnsureHeader(CancellationToken token)
		{
			bool flag = _decoder != null;
			if (!flag)
			{
				flag = await ReadHeader(token).Weave();
			}
			return flag;
		}

		private async Task<bool> ReadHeader(CancellationToken token)
		{
			_stash.Flush();
			uint? num = await TryPeek4(token).Weave();
			if (!num.HasValue)
			{
				return false;
			}
			if (num != 407708164)
			{
				throw MagicNumberExpected();
			}
			int headerOffset = _stash.Head;
			ushort num2 = await Peek2(token).Weave();
			int num3 = num2 & 0xFF;
			int num4 = (num2 >> 8) & 0xFF;
			int num5 = (num3 >> 6) & 0x11;
			if (num5 != 1)
			{
				throw UnknownFrameVersion(num5);
			}
			bool blockChaining = ((num3 >> 5) & 1) == 0;
			bool blockChecksum = ((num3 >> 4) & 1) != 0;
			bool num6 = ((num3 >> 3) & 1) != 0;
			bool contentChecksum = ((num3 >> 2) & 1) != 0;
			bool hasDictionary = (num3 & 1) != 0;
			int blockSizeCode = (num4 >> 4) & 7;
			long? num7 = ((!num6) ? ((long?)null) : new long?((long)(await Peek8(token).Weave())));
			long? contentLength = num7;
			uint? num8 = ((!hasDictionary) ? ((uint?)null) : new uint?(await Peek4(token).Weave()));
			uint? dictionaryId = num8;
			byte actualHC = (byte)(_stash.Digest(headerOffset) >> 8);
			if (actualHC != await Peek1(token).Weave())
			{
				throw InvalidHeaderChecksum();
			}
			int num9 = MaxBlockSize(blockSizeCode);
			if (hasDictionary)
			{
				throw NotImplemented("Predefined dictionaries feature is not implemented");
			}
			if (contentChecksum)
			{
				InitializeContentChecksum();
			}
			_descriptor = new LZ4Descriptor(contentLength, contentChecksum, blockChaining, blockChecksum, dictionaryId, num9);
			_decoder = CreateDecoder(_descriptor);
			_buffer = AllocBuffer(num9);
			return true;
		}

		private async Task<int> ReadBlock(CancellationToken token)
		{
			_stash.Flush();
			int blockLength = (int)(await Peek4(token).Weave());
			if (blockLength == 0)
			{
				if (_descriptor.ContentChecksum)
				{
					VerifyContentChecksum(await Peek4(token).Weave());
				}
				CloseFrame();
				return 0;
			}
			bool uncompressed = (blockLength & 0x80000000u) != 0;
			blockLength &= 0x7FFFFFFF;
			await ReadData(token, blockLength).Weave();
			if (_descriptor.BlockChecksum)
			{
				VerifyBlockChecksum(await Peek4(token).Weave(), blockLength);
			}
			int num = InjectOrDecode(blockLength, uncompressed);
			UpdateContentChecksum(num);
			return num;
		}

		private async Task<int> ReadManyBytes(CancellationToken token, Memory<byte> buffer, bool interactive = false)
		{
			if (!(await EnsureHeader(token).Weave()))
			{
				return 0;
			}
			int offset = 0;
			int count = buffer.Length;
			int read = 0;
			while (count > 0)
			{
				bool flag = _decoded <= 0;
				if (flag)
				{
					flag = (_decoded = await ReadBlock(token).Weave()) == 0;
				}
				if (flag || Drain(buffer.ToSpan(), ref offset, ref count, ref read) || interactive)
				{
					break;
				}
			}
			return read;
		}

		private ulong Peek8(EmptyToken token)
		{
			int loaded = ReadMeta(token, 8);
			return _stash.Last8(loaded);
		}

		private uint? TryPeek4(EmptyToken token)
		{
			int num = ReadMeta(token, 4, optional: true);
			if (num > 0)
			{
				return _stash.Last4(num);
			}
			return null;
		}

		private uint Peek4(EmptyToken token)
		{
			int loaded = ReadMeta(token, 4);
			return _stash.Last4(loaded);
		}

		private ushort Peek2(EmptyToken token)
		{
			int loaded = ReadMeta(token, 2);
			return _stash.Last2(loaded);
		}

		private byte Peek1(EmptyToken token)
		{
			int loaded = ReadMeta(token, 1);
			return _stash.Last1(loaded);
		}

		private bool EnsureHeader(EmptyToken token)
		{
			if (_decoder == null)
			{
				return ReadHeader(token);
			}
			return true;
		}

		private bool ReadHeader(EmptyToken token)
		{
			_stash.Flush();
			uint? num = TryPeek4(token);
			if (!num.HasValue)
			{
				return false;
			}
			if (num != 407708164)
			{
				throw MagicNumberExpected();
			}
			int head = _stash.Head;
			ushort num2 = Peek2(token);
			int num3 = num2 & 0xFF;
			int num4 = (num2 >> 8) & 0xFF;
			int num5 = (num3 >> 6) & 0x11;
			if (num5 != 1)
			{
				throw UnknownFrameVersion(num5);
			}
			bool chaining = ((num3 >> 5) & 1) == 0;
			bool blockChecksum = ((num3 >> 4) & 1) != 0;
			bool flag = ((num3 >> 3) & 1) != 0;
			bool flag2 = ((num3 >> 2) & 1) != 0;
			bool num6 = (num3 & 1) != 0;
			int blockSizeCode = (num4 >> 4) & 7;
			long? contentLength = (flag ? new long?((long)Peek8(token)) : ((long?)null));
			uint? dictionary = (num6 ? new uint?(Peek4(token)) : ((uint?)null));
			byte num7 = (byte)(_stash.Digest(head) >> 8);
			byte b = Peek1(token);
			if (num7 != b)
			{
				throw InvalidHeaderChecksum();
			}
			int num8 = MaxBlockSize(blockSizeCode);
			if (num6)
			{
				throw NotImplemented("Predefined dictionaries feature is not implemented");
			}
			if (flag2)
			{
				InitializeContentChecksum();
			}
			_descriptor = new LZ4Descriptor(contentLength, flag2, chaining, blockChecksum, dictionary, num8);
			_decoder = CreateDecoder(_descriptor);
			_buffer = AllocBuffer(num8);
			return true;
		}

		private int ReadBlock(EmptyToken token)
		{
			_stash.Flush();
			int num = (int)Peek4(token);
			if (num == 0)
			{
				if (_descriptor.ContentChecksum)
				{
					VerifyContentChecksum(Peek4(token));
				}
				CloseFrame();
				return 0;
			}
			bool uncompressed = (num & 0x80000000u) != 0;
			num &= 0x7FFFFFFF;
			ReadData(token, num);
			if (_descriptor.BlockChecksum)
			{
				VerifyBlockChecksum(Peek4(token), num);
			}
			int num2 = InjectOrDecode(num, uncompressed);
			UpdateContentChecksum(num2);
			return num2;
		}

		private long? GetFrameLength(EmptyToken token)
		{
			EnsureHeader(token);
			return _descriptor?.ContentLength;
		}

		private int ReadOneByte(EmptyToken token)
		{
			if (ReadManyBytes(token, _stash.OneByteBuffer(in token)) <= 0)
			{
				return -1;
			}
			return _stash.OneByteValue();
		}

		private int ReadManyBytes(EmptyToken token, Span<byte> buffer, bool interactive = false)
		{
			if (!EnsureHeader(token))
			{
				return 0;
			}
			int offset = 0;
			int count = buffer.Length;
			int read = 0;
			while (count > 0 && (_decoded > 0 || (_decoded = ReadBlock(token)) != 0) && !(Drain(buffer.ToSpan(), ref offset, ref count, ref read) || interactive))
			{
			}
			return read;
		}

		public LZ4FrameReader(TStreamReader reader, TStreamState stream, Func<ILZ4Descriptor, ILZ4Decoder> decoderFactory)
		{
			_decoderFactory = decoderFactory;
			_reader = reader;
			_stream = stream;
			_bytesRead = 0L;
		}

		private static int MaxBlockSize(int blockSizeCode)
		{
			return blockSizeCode switch
			{
				7 => 4194304, 
				6 => 1048576, 
				5 => 262144, 
				4 => 65536, 
				_ => 65536, 
			};
		}

		private ILZ4Decoder CreateDecoder(ILZ4Descriptor descriptor)
		{
			return _decoderFactory(descriptor);
		}

		public void CloseFrame()
		{
			if (_decoder == null)
			{
				return;
			}
			try
			{
				if (_buffer != null)
				{
					ReleaseBuffer(_buffer);
				}
				_decoder.Dispose();
			}
			finally
			{
				_descriptor = null;
				_buffer = null;
				_decoder = null;
			}
		}

		protected virtual byte[] AllocBuffer(int size)
		{
			return BufferPool.Alloc(size);
		}

		protected virtual void ReleaseBuffer(byte[] buffer)
		{
			BufferPool.Free(buffer);
		}

		private int InjectOrDecode(int blockLength, bool uncompressed)
		{
			if (!uncompressed)
			{
				return _decoder.Decode(_buffer, 0, blockLength);
			}
			return _decoder.Inject(_buffer, 0, blockLength);
		}

		private bool Drain(Span<byte> buffer, ref int offset, ref int count, ref int read)
		{
			if (_decoded <= 0)
			{
				return true;
			}
			int num = Math.Min(count, _decoded);
			_decoder.Drain(buffer.Slice(offset), -_decoded, num);
			_bytesRead += num;
			_decoded -= num;
			offset += num;
			count -= num;
			read += num;
			return false;
		}

		private void VerifyBlockChecksum(uint expected, int blockLength)
		{
			if (XXH32.DigestOf(_buffer, 0, blockLength) != expected)
			{
				throw InvalidChecksum("block");
			}
		}

		private void InitializeContentChecksum()
		{
			XXH32.Reset(ref _contentChecksum);
		}

		private unsafe void UpdateContentChecksum(int read)
		{
			XXH32.Update(bytes: new Span<byte>(_decoder.Peek(-read), read), state: ref _contentChecksum);
		}

		private void VerifyContentChecksum(uint expected)
		{
			uint num = XXH32.Digest(in _contentChecksum);
			if (expected != num)
			{
				throw InvalidChecksum("content");
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public long GetBytesRead()
		{
			return _bytesRead;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public long? GetFrameLength()
		{
			return GetFrameLength(EmptyToken.Value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int ReadOneByte()
		{
			return ReadOneByte(EmptyToken.Value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int ReadManyBytes(Span<byte> buffer, bool interactive = false)
		{
			return ReadManyBytes(EmptyToken.Value, buffer, interactive);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Task<int> ReadManyBytesAsync(CancellationToken token, Memory<byte> buffer, bool interactive = false)
		{
			return ReadManyBytes(token, buffer, interactive);
		}

		private static NotImplementedException NotImplemented(string feature)
		{
			return new NotImplementedException("Feature '" + feature + "' is not implemented");
		}

		private static InvalidDataException InvalidHeaderChecksum()
		{
			return new InvalidDataException("Invalid LZ4 frame header checksum");
		}

		private static InvalidDataException MagicNumberExpected()
		{
			return new InvalidDataException("LZ4 frame magic number expected");
		}

		private static InvalidDataException UnknownFrameVersion(int version)
		{
			return new InvalidDataException($"LZ4 frame version {version} is not supported");
		}

		private static InvalidDataException InvalidChecksum(string type)
		{
			return new InvalidDataException("Invalid " + type + " checksum");
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposing)
			{
				return;
			}
			try
			{
				CloseFrame();
			}
			finally
			{
				_stash.Dispose();
				ReleaseResources();
			}
		}

		protected virtual void ReleaseResources()
		{
		}

		protected virtual Task ReleaseResourcesAsync()
		{
			return Task.CompletedTask;
		}

		public void Dispose()
		{
			Dispose(disposing: true);
		}

		public virtual async ValueTask DisposeAsync()
		{
			object obj = null;
			try
			{
				CloseFrame();
			}
			catch (object obj2)
			{
				obj = obj2;
			}
			_stash.Dispose();
			await ReleaseResourcesAsync().Weave();
			object obj3 = obj;
			if (obj3 != null)
			{
				ExceptionDispatchInfo.Capture((obj3 as Exception) ?? throw obj3).Throw();
			}
		}

		private int ReadMeta(EmptyToken _, int length, bool optional = false)
		{
			byte[] data = _stash.Data;
			int head = _stash.Head;
			return _reader.TryReadBlock(ref _stream, data, head, length, optional);
		}

		private async Task<int> ReadMeta(CancellationToken token, int length, bool optional = false)
		{
			byte[] data = _stash.Data;
			int head = _stash.Head;
			int result;
			(_stream, result) = (ReadResult<TStreamState>)(ref await _reader.TryReadBlockAsync(_stream, data, head, length, optional, token).Weave());
			return result;
		}

		private void ReadData(EmptyToken _, int length)
		{
			_reader.TryReadBlock(ref _stream, _buffer, 0, length, optional: false);
		}

		private async Task ReadData(CancellationToken token, int length)
		{
			_stream = (await _reader.TryReadBlockAsync(_stream, _buffer, 0, length, optional: false, token).Weave()).Stream;
		}
	}
	public class StreamLZ4FrameReader : LZ4FrameReader<StreamAdapter, EmptyState>
	{
		private readonly Stream _stream;

		private readonly bool _leaveOpen;

		public StreamLZ4FrameReader(Stream stream, bool leaveOpen, Func<ILZ4Descriptor, ILZ4Decoder> decoderFactory)
			: base(new StreamAdapter(stream), default(EmptyState), decoderFactory)
		{
			_stream = stream;
			_leaveOpen = leaveOpen;
		}

		protected override void Dispose(bool disposing)
		{
			CloseFrame();
			if (disposing && !_leaveOpen)
			{
				_stream.Dispose();
			}
			base.Dispose(disposing);
		}

		public override async ValueTask DisposeAsync()
		{
			CloseFrame();
			if (!_leaveOpen)
			{
				await _stream.DisposeAsync().Weave();
			}
			await base.DisposeAsync().Weave();
		}
	}
	public class LZ4FrameWriter<TStreamWriter, TStreamState> : IAsyncDisposable, IDisposable where TStreamWriter : IStreamWriter<TStreamState>
	{
		private readonly TStreamWriter _writer;

		private TStreamState _stream;

		private Stash _stash = new Stash();

		private readonly Func<ILZ4Descriptor, ILZ4Encoder> _encoderFactory;

		private ILZ4Descriptor? _descriptor;

		private ILZ4Encoder? _encoder;

		private byte[]? _buffer;

		private long _bytesWritten;

		private XXH32.State _contentChecksum;

		private async Task WriteBlock(CancellationToken token, BlockInfo block)
		{
			if (block.Ready)
			{
				_stash.Poke4(BlockLengthCode(in block));
				await FlushMeta(token).Weave();
				await WriteData(token, block).Weave();
				_stash.TryPoke4(BlockChecksum(block));
				await FlushMeta(token, eof: true).Weave();
			}
		}

		private async Task WriteManyBytes(CancellationToken token, ReadOnlyMemory<byte> buffer)
		{
			if (TryStashFrame())
			{
				await FlushMeta(token).Weave();
			}
			if (_descriptor.ContentChecksum)
			{
				UpdateContentChecksum(buffer.ToSpan());
			}
			int offset = 0;
			int count = buffer.Length;
			while (count > 0)
			{
				BlockInfo block = TopupAndEncode(buffer.ToSpan(), ref offset, ref count);
				if (block.Ready)
				{
					await WriteBlock(token, block).Weave();
				}
			}
		}

		private async Task CloseFrame(CancellationToken token)
		{
			if (_encoder == null)
			{
				return;
			}
			try
			{
				await WriteFrameTail(token).Weave();
				if (_buffer != null)
				{
					ReleaseBuffer(_buffer);
				}
				_encoder.Dispose();
			}
			finally
			{
				_encoder = null;
				_descriptor = null;
				_buffer = null;
			}
		}

		private async Task WriteFrameTail(CancellationToken token)
		{
			BlockInfo block = FlushAndEncode();
			if (block.Ready)
			{
				await WriteBlock(token, block).Weave();
			}
			_stash.Poke4(0u);
			_stash.TryPoke4(ContentChecksum());
			await FlushMeta(token, eof: true).Weave();
		}

		private void WriteBlock(EmptyToken token, BlockInfo block)
		{
			if (block.Ready)
			{
				_stash.Poke4(BlockLengthCode(in block));
				FlushMeta(token);
				WriteData(token, block);
				_stash.TryPoke4(BlockChecksum(block));
				FlushMeta(token, eof: true);
			}
		}

		private void WriteOneByte(EmptyToken token, byte value)
		{
			WriteManyBytes(token, OneByteBuffer(in token, value));
		}

		private void WriteManyBytes(EmptyToken token, ReadOnlySpan<byte> buffer)
		{
			if (TryStashFrame())
			{
				FlushMeta(token);
			}
			if (_descriptor.ContentChecksum)
			{
				UpdateContentChecksum(buffer.ToSpan());
			}
			int offset = 0;
			int count = buffer.Length;
			while (count > 0)
			{
				BlockInfo block = TopupAndEncode(buffer.ToSpan(), ref offset, ref count);
				if (block.Ready)
				{
					WriteBlock(token, block);
				}
			}
		}

		private void CloseFrame(EmptyToken token)
		{
			if (_encoder == null)
			{
				return;
			}
			try
			{
				WriteFrameTail(token);
				if (_buffer != null)
				{
					ReleaseBuffer(_buffer);
				}
				_encoder.Dispose();
			}
			finally
			{
				_encoder = null;
				_descriptor = null;
				_buffer = null;
			}
		}

		private void WriteFrameTail(EmptyToken token)
		{
			BlockInfo block = FlushAndEncode();
			if (block.Ready)
			{
				WriteBlock(token, block);
			}
			_stash.Poke4(0u);
			_stash.TryPoke4(ContentChecksum());
			FlushMeta(token, eof: true);
		}

		public LZ4FrameWriter(TStreamWriter writer, TStreamState stream, Func<ILZ4Descriptor, ILZ4Encoder> encoderFactory, ILZ4Descriptor descriptor)
		{
			_writer = writer;
			_stream = stream;
			_descriptor = descriptor;
			_encoderFactory = encoderFactory;
			_bytesWritten = 0L;
		}

		private bool TryStashFrame()
		{
			if (_encoder != null)
			{
				return false;
			}
			_stash.Poke4(407708164u);
			int head = _stash.Head;
			bool chaining = _descriptor.Chaining;
			bool blockChecksum = _descriptor.BlockChecksum;
			bool contentChecksum = _descriptor.ContentChecksum;
			bool hasValue = _descriptor.ContentLength.HasValue;
			bool hasValue2 = _descriptor.Dictionary.HasValue;
			int num = (int)(0x40 | (((!chaining) ? 1u : 0u) << 5) | (uint)((blockChecksum ? 1 : 0) << 4) | (uint)((hasValue ? 1 : 0) << 3) | (uint)((contentChecksum ? 1 : 0) << 2)) | (hasValue2 ? 1 : 0);
			int blockSize = _descriptor.BlockSize;
			int num2 = MaxBlockSizeCode(blockSize) << 4;
			_stash.Poke2((ushort)((num & 0xFF) | ((num2 & 0xFF) << 8)));
			if (hasValue)
			{
				throw NotImplemented("ContentSize feature is not implemented");
			}
			if (hasValue2)
			{
				throw NotImplemented("Predefined dictionaries feature is not implemented");
			}
			if (contentChecksum)
			{
				InitializeContentChecksum();
			}
			byte value = (byte)(_stash.Digest(head) >> 8);
			_stash.Poke1(value);
			_encoder = CreateEncoder();
			_buffer = AllocateBuffer(LZ4Codec.MaximumOutputSize(blockSize));
			return true;
		}

		protected virtual byte[] AllocateBuffer(int size)
		{
			return BufferPool.Alloc(size);
		}

		protected virtual void ReleaseBuffer(byte[] buffer)
		{
			BufferPool.Free(buffer);
		}

		private ILZ4Encoder CreateEncoder()
		{
			ILZ4Encoder iLZ4Encoder = _encoderFactory(_descriptor);
			if (iLZ4Encoder.BlockSize > _descriptor.BlockSize)
			{
				throw InvalidValue("BlockSize is greater than declared");
			}
			return iLZ4Encoder;
		}

		private BlockInfo TopupAndEncode(ReadOnlySpan<byte> buffer, ref int offset, ref int count)
		{
			int loaded;
			int encoded;
			EncoderAction action = _encoder.TopupAndEncode(buffer.Slice(offset, count), MemoryExtensions.AsSpan(_buffer), forceEncode: false, allowCopy: true, out loaded, out encoded);
			_bytesWritten += loaded;
			offset += loaded;
			count -= loaded;
			return new BlockInfo(_buffer, action, encoded);
		}

		private BlockInfo FlushAndEncode()
		{
			int encoded;
			EncoderAction action = _encoder.FlushAndEncode(MemoryExtensions.AsSpan(_buffer), allowCopy: true, out encoded);
			return new BlockInfo(_buffer, action, encoded);
		}

		private static uint BlockLengthCode(in BlockInfo block)
		{
			return (uint)(block.Length | ((!block.Compressed) ? (-2147483648) : 0));
		}

		private void InitializeContentChecksum()
		{
			XXH32.Reset(ref _contentChecksum);
		}

		private void UpdateContentChecksum(ReadOnlySpan<byte> buffer)
		{
			XXH32.Update(ref _contentChecksum, buffer);
		}

		private uint? BlockChecksum(BlockInfo block)
		{
			if (!_descriptor.BlockChecksum)
			{
				return null;
			}
			return XXH32.DigestOf(block.Buffer, block.Offset, block.Length);
		}

		private uint? ContentChecksum()
		{
			if (!_descriptor.ContentChecksum)
			{
				return null;
			}
			return XXH32.Digest(in _contentChecksum);
		}

		private int MaxBlockSizeCode(int blockSize)
		{
			if (blockSize > 65536)
			{
				if (blockSize > 262144)
				{
					if (blockSize > 1048576)
					{
						if (blockSize > 4194304)
						{
							throw InvalidBlockSize(blockSize);
						}
						return 7;
					}
					return 6;
				}
				return 5;
			}
			return 4;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public long GetBytesWritten()
		{
			return _bytesWritten;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteOneByte(byte value)
		{
			WriteOneByte(EmptyToken.Value, value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteManyBytes(ReadOnlySpan<byte> buffer)
		{
			WriteManyBytes(EmptyToken.Value, buffer);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Task WriteManyBytesAsync(CancellationToken token, ReadOnlyMemory<byte> buffer)
		{
			return WriteManyBytes(token, buffer);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void CloseFrame()
		{
			CloseFrame(EmptyToken.Value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Task CloseFrameAsync(CancellationToken token = default(CancellationToken))
		{
			return CloseFrame(token);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposing)
			{
				return;
			}
			try
			{
				CloseFrame();
			}
			finally
			{
				_stash.Dispose();
				ReleaseResources();
			}
		}

		public void Dispose()
		{
			Dispose(disposing: true);
		}

		protected virtual void ReleaseResources()
		{
		}

		protected virtual Task ReleaseResourcesAsync()
		{
			return Task.CompletedTask;
		}

		public virtual async ValueTask DisposeAsync()
		{
			object obj = null;
			try
			{
				await CloseFrameAsync().Weave();
			}
			catch (object obj2)
			{
				obj = obj2;
			}
			_stash.Dispose();
			await ReleaseResourcesAsync().Weave();
			object obj3 = obj;
			if (obj3 != null)
			{
				ExceptionDispatchInfo.Capture((obj3 as Exception) ?? throw obj3).Throw();
			}
		}

		private void FlushMeta(EmptyToken _, bool eof = false)
		{
			int num = _stash.Flush();
			if (num > 0)
			{
				_writer.Write(ref _stream, _stash.Data, 0, num);
			}
			if (eof && _writer.CanFlush)
			{
				_writer.Flush(ref _stream);
			}
		}

		private async Task FlushMeta(CancellationToken token, bool eof = false)
		{
			int num = _stash.Flush();
			if (num > 0)
			{
				TStreamWriter writer = _writer;
				TStreamState stream = _stream;
				byte[] data = _stash.Data;
				_stream = await writer.WriteAsync(stream, data, 0, num, token).Weave();
			}
			if (eof && _writer.CanFlush)
			{
				TStreamWriter writer = _writer;
				TStreamState stream2 = _stream;
				_stream = await writer.FlushAsync(stream2, token).Weave();
			}
		}

		private void WriteData(EmptyToken _, BlockInfo block)
		{
			_writer.Write(ref _stream, block.Buffer, block.Offset, block.Length);
		}

		private async Task WriteData(CancellationToken token, BlockInfo block)
		{
			TStreamWriter writer = _writer;
			TStreamState stream = _stream;
			byte[] buffer = block.Buffer;
			int offset = block.Offset;
			int length = block.Length;
			_stream = await writer.WriteAsync(stream, buffer, offset, length, token).Weave();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private Span<byte> OneByteBuffer(in EmptyToken _, byte value)
		{
			return _stash.OneByteSpan(value);
		}

		private NotImplementedException NotImplemented(string operation)
		{
			return new NotImplementedException("Feature " + operation + " has not been implemented in " + GetType().Name);
		}

		private static ArgumentException InvalidValue(string description)
		{
			return new ArgumentException(description);
		}

		private protected ArgumentException InvalidBlockSize(int blockSize)
		{
			return InvalidValue($"Invalid block size ${blockSize} for {GetType().Name}");
		}
	}
	public class StreamLZ4FrameWriter : LZ4FrameWriter<StreamAdapter, EmptyState>
	{
		private readonly Stream _stream;

		private readonly bool _leaveOpen;

		public StreamLZ4FrameWriter(Stream stream, bool leaveOpen, Func<ILZ4Descriptor, ILZ4Encoder> encoderFactory, ILZ4Descriptor descriptor)
			: base(new StreamAdapter(stream), default(EmptyState), encoderFactory, descriptor)
		{
			_stream = stream;
			_leaveOpen = leaveOpen;
		}

		protected override void ReleaseResources()
		{
			if (!_leaveOpen)
			{
				_stream.Dispose();
			}
			base.ReleaseResources();
		}

		protected override async Task ReleaseResourcesAsync()
		{
			if (!_leaveOpen)
			{
				await _stream.DisposeAsync().Weave();
			}
			await base.ReleaseResourcesAsync().Weave();
		}
	}
}
namespace K4os.Compression.LZ4.Streams.Adapters
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public readonly struct EmptyState
	{
	}
	public readonly struct StreamAdapter : IStreamReader<EmptyState>, IStreamWriter<EmptyState>
	{
		private readonly Stream _stream;

		public bool CanFlush
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return false;
			}
		}

		public StreamAdapter(Stream stream)
		{
			_stream = stream;
		}

		public int Read(ref EmptyState state, byte[] buffer, int offset, int length)
		{
			return _stream.Read(buffer, offset, length);
		}

		public async Task<ReadResult<EmptyState>> ReadAsync(EmptyState state, byte[] buffer, int offset, int length, CancellationToken token)
		{
			return ReadResult.Create(state, await _stream.ReadAsync(buffer, offset, length, token).Weave());
		}

		public void Write(ref EmptyState state, byte[] buffer, int offset, int length)
		{
			_stream.Write(buffer, offset, length);
		}

		public async Task<EmptyState> WriteAsync(EmptyState state, byte[] buffer, int offset, int length, CancellationToken token)
		{
			await _stream.WriteAsync(buffer, offset, length, token).Weave();
			return state;
		}

		public void Flush(ref EmptyState state)
		{
		}

		public Task<EmptyState> FlushAsync(EmptyState state, CancellationToken token)
		{
			return Task.FromResult(state);
		}
	}
}
namespace K4os.Compression.LZ4.Streams.Abstractions
{
	public interface IStreamReader<TStreamState>
	{
		int Read(ref TStreamState state, byte[] buffer, int offset, int length);

		Task<ReadResult<TStreamState>> ReadAsync(TStreamState state, byte[] buffer, int offset, int length, CancellationToken token);
	}
	public interface IStreamWriter<TStreamState>
	{
		bool CanFlush { get; }

		void Write(ref TStreamState state, byte[] buffer, int offset, int length);

		Task<TStreamState> WriteAsync(TStreamState state, byte[] buffer, int offset, int length, CancellationToken token);

		void Flush(ref TStreamState state);

		Task<TStreamState> FlushAsync(TStreamState state, CancellationToken token);
	}
	public struct ReadResult<TStreamState> : IEquatable<ReadResult<TStreamState>>
	{
		public TStreamState Stream { get; }

		public int Bytes { get; }

		public ReadResult(TStreamState Stream, int Bytes)
		{
			this.Stream = Stream;
			this.Bytes = Bytes;
		}

		[CompilerGenerated]
		public override readonly string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ReadResult");
			stringBuilder.Append(" { ");
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private readonly bool PrintMembers(StringBuilder builder)
		{
			builder.Append("Stream = ");
			builder.Append(Stream);
			builder.Append(", Bytes = ");
			builder.Append(Bytes.ToString());
			return true;
		}

		[CompilerGenerated]
		public override readonly int GetHashCode()
		{
			return EqualityComparer<TStreamState>.Default.GetHashCode(Stream) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Bytes);
		}

		[CompilerGenerated]
		public override readonly bool Equals(object obj)
		{
			if (obj is ReadResult<TStreamState>)
			{
				return Equals((ReadResult<TStreamState>)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public readonly bool Equals(ReadResult<TStreamState> other)
		{
			if (EqualityComparer<TStreamState>.Default.Equals(Stream, other.Stream))
			{
				return EqualityComparer<int>.Default.Equals(Bytes, other.Bytes);
			}
			return false;
		}

		[CompilerGenerated]
		public readonly void Deconstruct(out TStreamState Stream, out int Bytes)
		{
			Stream = this.Stream;
			Bytes = this.Bytes;
		}
	}
	public static class ReadResult
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ReadResult<TStreamState> Create<TStreamState>(TStreamState stream, int bytes = 0)
		{
			return new ReadResult<TStreamState>(stream, bytes);
		}
	}
}
