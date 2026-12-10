using System;
using System.IO;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Each test gets its own temporary file, deleted afterwards (IDisposable)
    public class SignalFileTests : IDisposable
    {
        private readonly string _filePath;

        public SignalFileTests()
        {
            _filePath = Path.GetTempFileName();     // runs before each test
        }

        public void Dispose()
        {
            File.Delete(_filePath);                 // runs after each test
        }

        // Test 15
        [Fact]
        public void WriteThenRead_ReturnsSameFrequencyAndValues()
        {
            var signal = new SingleChannelSignal(new[] { 0.5f, -1.25f, 3f, 0.1f }, 250f);

            SingleChannelSignalWriter.Write(signal, _filePath);
            SingleChannelSignal result = SingleChannelSignalReader.Read(_filePath);

            Assert.Equal(250f, result.Frequency, 1e-5f);
            AssertSignal.Equal(signal.Data, result.Data);
        }

        // Test 16
        [Fact]
        public void Read_OnlyFrequencyLine_ReturnsSignalWithoutSamples()
        {
            File.WriteAllText(_filePath, "100\n");

            SingleChannelSignal result = SingleChannelSignalReader.Read(_filePath);

            Assert.Equal(100f, result.Frequency, 1e-5f);
            Assert.Empty(result.Data);
        }

        // Test 17
        [Theory]
        [InlineData("")]                    // empty file
        [InlineData("100\n1\nabc\n2\n")]    // "abc" among values
        [InlineData("0\n1\n2\n")]           // frequency 0
        public void Read_InvalidFile_ThrowsInvalidDataException(string content)
        {
            File.WriteAllText(_filePath, content);

            Assert.Throws<InvalidDataException>(() => SingleChannelSignalReader.Read(_filePath));
        }
    }
}