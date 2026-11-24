using System.Security.Cryptography;

namespace BlackwaterSoftware.TextTrace.Core.Helpers
{
    internal sealed class DeterministicRandom
    {
        private readonly byte[] _key;
        private uint _counter;
        private byte[] _buffer = [];
        private int _position;

        public DeterministicRandom(byte[] seed)
        {
            _key = seed;
        }

        private void Refill()
        {
            byte[] counterBytes = BitConverter.GetBytes(_counter++);

            _buffer = HMACSHA256.HashData(
                _key, counterBytes);

            _position = 0;
        }

        public int Next(int maximum)
        {
            if (maximum <= 0)
                throw new ArgumentOutOfRangeException(nameof(maximum));

            // Rejection sampling avoids modulo bias.
            uint limit = uint.MaxValue - (uint.MaxValue % (uint)maximum);

            while (true)
            {
                if (_position + 4 > _buffer.Length)
                    Refill();

                uint value = BitConverter.ToUInt32(
                    _buffer, _position);

                _position += 4;

                if (value < limit)
                    return (int)(value % (uint)maximum);
            }
        }
    }
}
