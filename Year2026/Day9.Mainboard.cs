using System.Runtime.InteropServices;
using System.Runtime.Versioning;

using ComputeSharp;

using static ComputeSharp.Hlsl;

namespace AdventOfCode.Year2026;

public partial record Day9
{
    [SupportedOSPlatform("windows")]
    public sealed partial class Mainboard : IDisposable
    {
        private readonly Trace[,] _board;

        private static readonly GraphicsDevice Device = GraphicsDevice.GetDefault();
        private readonly ReadWriteBuffer<uint> _bufferA;
        private readonly ReadWriteBuffer<uint> _bufferB;
        private ReadWriteBuffer<uint> _readBuffer;
        private ReadWriteBuffer<uint> _writeBuffer;

        public Mainboard(string board)
        {
            string[] lines = board.Split("\n");

            _board = lines
                .Select(line => line.Select(Trace.FromChar).ToArray())
                .ToArray()
                .To2D();

            _bufferA = Device.AllocateReadWriteBuffer<uint>(_board.Length);
            _bufferB = Device.AllocateReadWriteBuffer<uint>(_board.Length);
            _readBuffer = _bufferA;
            _writeBuffer = _bufferB;

            ReadOnlySpan<Trace> boardSpan = MemoryMarshal.CreateReadOnlySpan(ref _board[0, 0], _board.Length);
            _readBuffer.CopyFrom(MemoryMarshal.Cast<Trace, uint>(boardSpan));
        }

        public void Deduce()
        {
            using var changedBuffer = Device.AllocateReadWriteBuffer<uint>(1);
            Span<uint> changed = [0];

            do
            {
                changed[0] = 0u;
                changedBuffer.CopyFrom(changed);
                var shader = new DeductionShader(_readBuffer, _writeBuffer, changedBuffer);
                Device.For(_board.Width, _board.Height, 1, shader);
                changedBuffer.CopyTo(changed);
                (_readBuffer, _writeBuffer) = (_writeBuffer, _readBuffer);
            } while (changed[0] != 0u);

            Span<Trace> boardSpan = MemoryMarshal.CreateSpan(ref _board[0, 0], _board.Length);
            _readBuffer.CopyTo(MemoryMarshal.Cast<Trace, uint>(boardSpan));
        }

        public long TotalPrintMicroseconds()
        {
            long micros = 0;
            _board.ForEachCell((trace, x, y) => micros += trace.BasePrintMicroseconds * PositionFactor(x, y));
            return micros;
        }

        private static int PositionFactor(int x, int y) => 1 + 1000 * x + y;

        public override string ToString() => _board.ToString(trace => $"{trace.Representation}");

        public void Dispose()
        {
            _bufferA.Dispose();
            _bufferB.Dispose();
        }

        [ThreadGroupSize(DefaultThreadGroupSizes.XY)]
        [GeneratedComputeShaderDescriptor]
        public readonly partial struct DeductionShader(
            ReadWriteBuffer<uint> readableTraces,
            ReadWriteBuffer<uint> writableTraces,
            ReadWriteBuffer<uint> changed) : IComputeShader
        {
            public void Execute()
            {
                int idx = ThreadIds.X + ThreadIds.Y * DispatchSize.X;
                uint oldVal = readableTraces[idx];
                uint newVal = TraceBits.Horizontal;
                writableTraces[idx] = newVal;

                if (newVal != oldVal)
                {
                    changed[0] = 1;
                }
            }
        }
    }
}
