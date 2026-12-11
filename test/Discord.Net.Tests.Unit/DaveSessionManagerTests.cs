using Discord.Audio;
using Xunit;

namespace Discord
{
    /// <summary>
    ///     Tests for parsing DAVE binary voice gateway messages in <see cref="DaveSessionManager"/>.
    /// </summary>
    public class DaveSessionManagerTests
    {
        /// <summary>
        ///     The transition id of opcodes 29 and 30 is a big-endian uint16, the same as the sequence number.
        /// </summary>
        [Theory]
        [InlineData(new byte[] { 0x00, 0x01 }, 1)]
        [InlineData(new byte[] { 0x01, 0x00 }, 256)]
        [InlineData(new byte[] { 0x12, 0x34, 0xFF }, 0x1234)]
        public void ReadTransitionIdIsBigEndian(byte[] data, ushort expected)
        {
            Assert.Equal(expected, DaveSessionManager.ReadTransitionId(data));
        }
    }
}
