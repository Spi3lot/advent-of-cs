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
            using var wroteBuffer = device.AllocateReadWriteBuffer<Bool>(1);
            var readBuffer = bufferA;
            var writeBuffer = bufferB;
            Span<Bool> wrote = stackalloc Bool[1];
            int i = 0;

            do
            {
                i++;
                wrote[0] = false;
                wroteBuffer.CopyFrom(wrote);
                device.For(_board.Width, _board.Height, 1, new DeductionShader(readBuffer, writeBuffer, wroteBuffer));
                wroteBuffer.CopyTo(wrote);
                (readBuffer, writeBuffer) = (writeBuffer, readBuffer);
                Console.WriteLine(wrote[0]);
            } while (wrote[0]);

            uint[] uints = new uint[_board.Length];
            readBuffer.CopyTo(uints);

            // Do something
            Console.WriteLine(wrote[0]);
            Console.WriteLine(i);
        }

        public int TotalPrintMicroseconds()
        {
            int micros = 0;
            _board.ForEachCell((trace, x, y) => micros += trace.BasePrintMicroseconds * PositionFactor(x, y));
            return micros;
        }

        private static int PositionFactor(int x, int y) => 1 + 1000 * x + y;

        [ThreadGroupSize(16, 16, 1)]
        [GeneratedComputeShaderDescriptor]
        public readonly partial struct DeductionShader(
            ReadWriteBuffer<uint> readBuffer,
            ReadWriteBuffer<uint> writeBuffer,
            ReadWriteBuffer<Bool> wrote) : IComputeShader
        {
            public void Execute()
            {
                int idx = ThreadIds.X + ThreadIds.Y * DispatchSize.X;
                uint oldVal = readBuffer[idx];
                uint newVal = 42;
                writeBuffer[idx] = newVal;

                if (newVal != oldVal)
                {
                    wrote[0] = true;
                }
            }
        }
    }
}
