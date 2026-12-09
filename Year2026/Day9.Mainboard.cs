using System.Runtime.Versioning;

using ComputeSharp;

using static ComputeSharp.Hlsl;

namespace AdventOfCode.Year2026;

[SupportedOSPlatform("windows")]
public partial record Day9
{
    public partial class Mainboard
    {
        private readonly Tile[,] _board;

        public Mainboard(string board)
        {
            _board = board.Split("\n")
                .Select(line => line.Select(Tile.FromChar).ToArray())
                .ToArray()
                .To2D();
        }

        public void Deduce()
        {
            using var device = GraphicsDevice.GetDefault();
            using var bufferA = device.AllocateReadWriteBuffer<uint>(_board.Length);
            using var bufferB = device.AllocateReadWriteBuffer<uint>(_board.Length);
            var readBuffer = bufferA;
            var writeBuffer = bufferB;

            while (false)
            {
                device.For(_board.Width, _board.Height, 1, new DeductionShader(readBuffer, writeBuffer));
                (readBuffer, writeBuffer) = (writeBuffer, readBuffer);
            }

            uint[] uints = new uint[_board.Length];
            readBuffer.CopyTo(uints);

            // Do something
        }

        public int TotalPrintMicroseconds()
        {
            int micros = 0;
            _board.ForEachCell((trace, x, y) => micros += trace.BasePrintMicroseconds * PositionFactor(x, y));
            return micros;
        }

        private static int PositionFactor(int x, int y) => 1 + 1000 * x + y;

        [ThreadGroupSize(DefaultThreadGroupSizes.XY)]
        [GeneratedComputeShaderDescriptor]
        public readonly partial struct DeductionShader(
            ReadWriteBuffer<uint> readBuffer,
            ReadWriteBuffer<uint> writeBuffer) : IComputeShader
        {
            public void Execute()
            {
                writeBuffer[ThreadIds.X + ThreadIds.Y * DispatchSize.X] = 42;
            }
        }
    }
}
