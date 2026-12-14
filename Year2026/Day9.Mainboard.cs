using System.Runtime.Versioning;

using ComputeSharp;

using static ComputeSharp.Hlsl;

namespace AdventOfCode.Year2026;

[SupportedOSPlatform("windows")]
public partial record Day9
{
    public sealed partial class Mainboard : IDisposable
    {
        private readonly Tile[,] _board;

        private static readonly GraphicsDevice Device = GraphicsDevice.GetDefault();
        private readonly ReadWriteBuffer<uint> _bufferA;
        private readonly ReadWriteBuffer<uint> _bufferB;
        private ReadWriteBuffer<uint> _readBuffer;
        private ReadWriteBuffer<uint> _writeBuffer;

        public Mainboard(string board)
        {
            string[] lines = board.Split("\n");

            uint[] basePrintMicroseconds = [
                .. lines
                    .SelectMany(line => line.Select(Tile.FromChar))
                    .Select(tile => (uint) tile.BasePrintMicroseconds)
            ];

            _board = lines
                .Select(line => line.Select(Tile.FromChar).ToArray())
                .ToArray()
                .To2D();

            _bufferA = Device.AllocateReadWriteBuffer<uint>(basePrintMicroseconds.Length);
            _bufferB = Device.AllocateReadWriteBuffer<uint>(basePrintMicroseconds.Length);
            _bufferA.CopyFrom(basePrintMicroseconds);
            _readBuffer = _bufferA;
            _writeBuffer = _bufferB;
        }

        public void Deduce()
        {
            using var changedBuffer = Device.AllocateReadWriteBuffer<uint>(1);
            Span<uint> changed = [0];

            do
            {
                changed[0] = 0u;
                changedBuffer.CopyFrom(changed);
                Device.For(_board.Width, _board.Height, 1, new DeductionShader(_readBuffer, _writeBuffer, changedBuffer));
                changedBuffer.CopyTo(changed);
                (_readBuffer, _writeBuffer) = (_writeBuffer, _readBuffer);
            } while (changed[0] != 0u);
        }

        public long TotalPrintMicroseconds()
        {
            long micros = 0;
            _board.ForEachCell((trace, x, y) => micros += trace.BasePrintMicroseconds * PositionFactor(x, y));
            return micros;
        }

        public uint TotalPrintMicrosecondsGpu()
        {
            using var sumBuffer = Device.AllocateReadWriteBuffer<uint>(1);
            Span<uint> sum = [0];
            sumBuffer.CopyFrom(sum);
            Device.For(_board.Width, _board.Height, 1, new ReductionShader(_readBuffer, sumBuffer));
            sumBuffer.CopyTo(sum);
            return sum[0];
        }

        private static int PositionFactor(int x, int y) => 1 + 1000 * x + y;

        [ThreadGroupSize(DefaultThreadGroupSizes.XY)]
        [GeneratedComputeShaderDescriptor]
        public readonly partial struct DeductionShader(
            ReadWriteBuffer<uint> readableGrid,
            ReadWriteBuffer<uint> writableGrid,
            ReadWriteBuffer<uint> changed) : IComputeShader
        {
            public void Execute()
            {
                int idx = ThreadIds.X + ThreadIds.Y * DispatchSize.X;
                uint oldVal = readableGrid[idx];
                uint newVal = 42;
                writableGrid[idx] = newVal;

                if (newVal != oldVal)
                {
                    changed[0] = 1;
                }
            }
        }

        [ThreadGroupSize(16, 16, 1)]
        [GeneratedComputeShaderDescriptor]
        public readonly partial struct ReductionShader(
            ReadWriteBuffer<uint> grid,
            ReadWriteBuffer<uint> sum) : IComputeShader
        {
            [GroupShared] private static readonly uint[] SharedSums = new uint[GroupSize.X * GroupSize.Y];

            public void Execute()
            {
                int idx = ThreadIds.X + ThreadIds.Y * DispatchSize.X;
                int localIdx = GroupIds.X + GroupIds.Y * GroupSize.X;

                SharedSums[localIdx] = idx < grid.Length
                    ? grid[idx] * (uint) PositionFactor(ThreadIds.X, ThreadIds.Y)
                    : 0u;

                GroupMemoryBarrierWithGroupSync();

                for (int stride = (GroupSize.X * GroupSize.Y) >> 1; stride > 0; stride >>= 1)
                {
                    if (localIdx < stride)
                    {
                        SharedSums[localIdx] += SharedSums[localIdx + stride];
                    }

                    GroupMemoryBarrierWithGroupSync();
                }

                if (localIdx == 0)
                {
                    InterlockedAdd(ref sum[0], SharedSums[0]);
                }
            }
        }

        public void Dispose()
        {
            _bufferA.Dispose();
            _bufferB.Dispose();
        }
    }
}
