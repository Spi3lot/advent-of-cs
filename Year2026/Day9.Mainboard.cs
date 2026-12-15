using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

using ComputeSharp;

namespace AdventOfCode.Year2026;

using TracePosition = (Day9.Trace Trace, Vector2I Position);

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
                changed[0] = 0;
                changedBuffer.CopyFrom(changed);
                var shader = new DeductionShader(_readBuffer, _writeBuffer, changedBuffer);
                Device.For(_board.Width, _board.Height, 1, shader);
                changedBuffer.CopyTo(changed);
                (_readBuffer, _writeBuffer) = (_writeBuffer, _readBuffer);
            } while (changed[0] != 0);

            Span<Trace> boardSpan = MemoryMarshal.CreateSpan(ref _board[0, 0], _board.Length);
            _readBuffer.CopyTo(MemoryMarshal.Cast<Trace, uint>(boardSpan));
        }

        public void Repair()
        {
            while (!IsRepaired())
            {
                // Guess();
                Deduce();
            }
        }

        public bool IsRepaired()
        {
            var start = new TracePosition(default, new Vector2I(-1, -1));

            outer: for (int j = 0; j < _board.Height; j++)
            {
                for (int i = 0; i < _board.Width; i++)
                {
                    var trace = _board[j, i];

                    if (trace == Trace.Damaged)
                    {
                        return false;
                    }

                    if (BitOperations.PopCount((uint) trace) == 2)
                    {
                        start = (trace, new Vector2I(i, j));
                        break outer;
                    }
                }
            }

            if (start.Position is (-1, -1))
            {
                return false;
            }

            var visited = new HashSet<Vector2I>();
            var current = start;

            do
            {
                // TODO: Exclude direction we came from
                if (current.Position.Y > 0 && ((uint) current.Trace & DirectionBits.Above) != 0)
                {
                    var nextPos = current.Position with { Y = current.Position.Y - 1 };
                    current = (_board.At(nextPos),  nextPos);
                }
                else if (current.Position.Y < _board.Height - 1 && ((uint) current.Trace & DirectionBits.Below) != 0)
                {
                    var nextPos = current.Position with { Y = current.Position.Y + 1 };
                    current = (_board.At(nextPos), nextPos);
                }
                else if (current.Position.X > 0 && ((uint) current.Trace & DirectionBits.Left) != 0)
                {
                    var nextPos = current.Position with { X = current.Position.X - 1 };
                    current = (_board.At(nextPos), nextPos);
                }
                else if (current.Position.X < _board.Width - 1 && ((uint) current.Trace & DirectionBits.Right) != 0)
                {
                    var nextPos = current.Position with { X = current.Position.X + 1 };
                    current = (_board.At(nextPos), nextPos);
                }

                if (current.Trace == Trace.Damaged || BitOperations.PopCount((uint) current.Trace) != 2)
                {
                    return false;
                }

                visited.Add(current.Position);
            } while (current.Position != start.Position);

            return visited.Count == _board.Length; // TODO: Exclude obstructions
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
                int x = ThreadIds.X;
                int y = ThreadIds.Y;
                int width = DispatchSize.X;
                int height = DispatchSize.Y;
                int idx = x + y * width;

                uint current = readableTraces[idx];
                uint next = current;

                if (current == TraceBits.Damaged)
                {
                    uint above = y > 0 ? readableTraces[idx - width] : TraceBits.Obstruction;
                    uint below = y < height - 1 ? readableTraces[idx + width] : TraceBits.Obstruction;
                    uint left = x > 0 ? readableTraces[idx - 1] : TraceBits.Obstruction;
                    uint right = x < width - 1 ? readableTraces[idx + 1] : TraceBits.Obstruction;

                    uint required = EvalRequired(above, DirectionBits.Below, DirectionBits.Above)
                                    | EvalRequired(below, DirectionBits.Above, DirectionBits.Below)
                                    | EvalRequired(left, DirectionBits.Right, DirectionBits.Left)
                                    | EvalRequired(right, DirectionBits.Left, DirectionBits.Right);

                    uint possible = EvalPossible(above, DirectionBits.Below, DirectionBits.Above)
                                    | EvalPossible(below, DirectionBits.Above, DirectionBits.Below)
                                    | EvalPossible(left, DirectionBits.Right, DirectionBits.Left)
                                    | EvalPossible(right, DirectionBits.Left, DirectionBits.Right);

                    if (Hlsl.CountBits(required) == 2)
                    {
                        next = required;
                        changed[0] = 1;
                    }
                    else if (Hlsl.CountBits(possible) == 2)
                    {
                        next = possible;
                        changed[0] = 1;
                    }
                }

                writableTraces[idx] = next;
            }

            private static uint EvalRequired(uint neighbor, uint incomingBit, uint outgoingBit)
            {
                return (neighbor & incomingBit) != 0 ? outgoingBit : 0u;
            }

            private static uint EvalPossible(uint neighbor, uint incomingBit, uint outgoingBit)
            {
                return (neighbor & incomingBit) != 0 || neighbor == TraceBits.Damaged ? outgoingBit : 0u;
            }
        }
    }
}
