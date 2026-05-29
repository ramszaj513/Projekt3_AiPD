using System;
using System.Collections.Generic;
using NAudio.Wave;

namespace projekt3_aipd.Services
{

    public class WavReaderService
    {

        public float[] ReadWavFile(string filePath, out int sampleRate)
        {

            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Ścieżka pliku nie może być pusta.", nameof(filePath));

            if (!System.IO.File.Exists(filePath))
                throw new System.IO.FileNotFoundException("Nie znaleziono pliku WAV.", filePath);

            using (var reader = new AudioFileReader(filePath))
            {
                sampleRate = reader.WaveFormat.SampleRate;
                int channels = reader.WaveFormat.Channels;

                var allSamples = new List<float>();
                float[] buffer = new float[reader.WaveFormat.SampleRate * channels];
                int samplesRead;

                while ((samplesRead = reader.Read(buffer, 0, buffer.Length)) > 0)
                {
                    for (int i = 0; i < samplesRead; i++)
                    {
                        allSamples.Add(buffer[i]);
                    }
                }

                float[] rawSamples = allSamples.ToArray();

                if (channels == 1)
                {

                    return rawSamples;
                }
                else
                {

                    return ConvertToMono(rawSamples, channels);
                }
            }
        }

        private float[] ConvertToMono(float[] interleavedSamples, int channels)
        {
            int monoLength = interleavedSamples.Length / channels;
            float[] monoSamples = new float[monoLength];

            for (int i = 0; i < monoLength; i++)
            {
                float sum = 0f;
                for (int ch = 0; ch < channels; ch++)
                {
                    sum += interleavedSamples[i * channels + ch];
                }
                monoSamples[i] = sum / channels;
            }

            return monoSamples;
        }
    }
}
