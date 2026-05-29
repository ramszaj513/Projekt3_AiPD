using System;
using System.Collections.Generic;
using System.Numerics;
using MathNet.Numerics;
using MathNet.Numerics.IntegralTransforms;

namespace projekt3_aipd.Services
{

    public class MfccExtractor
    {

        private readonly int _numCoefficients;

        private readonly double _frameDurationSec;

        private readonly double _frameStepSec;

        private readonly int _numMelFilters;

        private readonly double _preEmphasisCoeff;

        public double LowFreq { get; set; }

        private readonly double? _highFreq;

        private readonly bool _skipC0;

        private readonly bool _applyCmvn;

        public bool AppendDeltas { get; set; }

        public bool ApplyVad { get; set; }

        private readonly double _vadThresholdRatio;

        private readonly int _deltaWindow;

        public MfccExtractor(
            int numCoefficients = 13,
            double frameDurationSec = 0.025,
            double frameStepSec = 0.010,
            int numMelFilters = 26,
            double preEmphasisCoeff = 0.97,
            double lowFreq = 80.0,
            double? highFreq = null,
            bool skipC0 = true,
            bool applyCmvn = true,
            bool appendDeltas = true,
            bool applyVad = true,
            double vadThresholdRatio = 0.02,
            int deltaWindow = 2)
        {
            _numCoefficients = numCoefficients;
            _frameDurationSec = frameDurationSec;
            _frameStepSec = frameStepSec;
            _numMelFilters = numMelFilters;
            _preEmphasisCoeff = preEmphasisCoeff;
            LowFreq = lowFreq;
            _highFreq = highFreq;
            _skipC0 = skipC0;
            _applyCmvn = applyCmvn;
            AppendDeltas = appendDeltas;
            ApplyVad = applyVad;
            _vadThresholdRatio = vadThresholdRatio;
            _deltaWindow = deltaWindow;
        }

        public double[,] ExtractMfcc(float[] samples, int sampleRate)
        {

            double highFreq = _highFreq ?? sampleRate / 2.0;

            double[] signal = ApplyPreEmphasis(samples);

            int frameLength = (int)(sampleRate * _frameDurationSec);
            int frameStep = (int)(sampleRate * _frameStepSec);

            int fftSize = NextPowerOfTwo(frameLength);

            double[][] frames = FrameSignal(signal, frameLength, frameStep);

            if (frames.Length == 0)
            {

                int totalCoeffs = AppendDeltas ? _numCoefficients * 3 : _numCoefficients;
                return new double[0, totalCoeffs];
            }

            double[] hammingWindow = CreateHammingWindow(frameLength);

            double[,] melFilterBank = CreateMelFilterBank(sampleRate, fftSize, _numMelFilters, LowFreq, highFreq);

            int numFrames = frames.Length;
            double[,] mfccMatrix = new double[numFrames, _numCoefficients];
            double[] frameEnergies = new double[numFrames];

            for (int i = 0; i < numFrames; i++)
            {

                double[] windowedFrame = ApplyWindow(frames[i], hammingWindow, frameLength);

                frameEnergies[i] = ComputeFrameRmsEnergy(windowedFrame);

                double[] powerSpectrum = ComputePowerSpectrum(windowedFrame, fftSize);

                double[] melEnergies = ApplyMelFilterBank(powerSpectrum, melFilterBank);

                for (int j = 0; j < melEnergies.Length; j++)
                {
                    melEnergies[j] = Math.Log(melEnergies[j] + 1e-10);
                }

                int dctCount = _skipC0 ? _numCoefficients + 1 : _numCoefficients;
                double[] mfcc = ApplyDct(melEnergies, dctCount);
                int startIdx = _skipC0 ? 1 : 0;

                for (int j = 0; j < _numCoefficients; j++)
                {
                    mfccMatrix[i, j] = mfcc[startIdx + j];
                }
            }

            if (ApplyVad && numFrames > 0)
            {
                mfccMatrix = RemoveSilenceFrames(mfccMatrix, frameEnergies, numFrames, _numCoefficients);
                numFrames = mfccMatrix.GetLength(0);
            }

            if (numFrames == 0)
            {
                int totalCoeffs = AppendDeltas ? _numCoefficients * 3 : _numCoefficients;
                return new double[0, totalCoeffs];
            }

            if (AppendDeltas && numFrames > 2)
            {
                mfccMatrix = AppendDeltaFeatures(mfccMatrix, numFrames, _numCoefficients);
            }

            if (_applyCmvn && numFrames > 1)
            {
                int currentCoeffs = AppendDeltas ? _numCoefficients * 3 : _numCoefficients;
                mfccMatrix = ApplyCmvn(mfccMatrix, numFrames, currentCoeffs);
            }

            return mfccMatrix;
        }

        private double[] ApplyPreEmphasis(float[] samples)
        {
            double[] result = new double[samples.Length];
            result[0] = samples[0];

            for (int i = 1; i < samples.Length; i++)
            {
                result[i] = samples[i] - _preEmphasisCoeff * samples[i - 1];
            }

            return result;
        }

        private double[][] FrameSignal(double[] signal, int frameLength, int frameStep)
        {
            if (signal.Length < frameLength)
                return new double[0][];

            int numFrames = 1 + (signal.Length - frameLength) / frameStep;
            double[][] frames = new double[numFrames][];

            for (int i = 0; i < numFrames; i++)
            {
                frames[i] = new double[frameLength];
                int startIndex = i * frameStep;

                Array.Copy(signal, startIndex, frames[i], 0, frameLength);
            }

            return frames;
        }

        private double[] CreateHammingWindow(int length)
        {
            double[] window = new double[length];

            for (int n = 0; n < length; n++)
            {
                window[n] = 0.54 - 0.46 * Math.Cos(2.0 * Math.PI * n / (length - 1));
            }

            return window;
        }

        private double[] ApplyWindow(double[] frame, double[] window, int frameLength)
        {
            double[] result = new double[frameLength];

            for (int i = 0; i < frameLength; i++)
            {
                result[i] = frame[i] * window[i];
            }

            return result;
        }

        private double[] ComputePowerSpectrum(double[] frame, int fftSize)
        {

            Complex[] complexFrame = new Complex[fftSize];
            for (int i = 0; i < frame.Length; i++)
            {
                complexFrame[i] = new Complex(frame[i], 0);
            }

            Fourier.Forward(complexFrame, FourierOptions.Matlab);

            int spectrumSize = fftSize / 2 + 1;
            double[] powerSpectrum = new double[spectrumSize];

            for (int k = 0; k < spectrumSize; k++)
            {
                double real = complexFrame[k].Real;
                double imag = complexFrame[k].Imaginary;
                powerSpectrum[k] = (real * real + imag * imag) / fftSize;
            }

            return powerSpectrum;
        }

        private double HzToMel(double hz)
        {
            return 2595.0 * Math.Log10(1.0 + hz / 700.0);
        }

        private double MelToHz(double mel)
        {
            return 700.0 * (Math.Pow(10.0, mel / 2595.0) - 1.0);
        }

        private double[,] CreateMelFilterBank(int sampleRate, int fftSize, int numFilters, double lowFreq, double highFreq)
        {
            int spectrumSize = fftSize / 2 + 1;

            double lowMel = HzToMel(lowFreq);
            double highMel = HzToMel(highFreq);

            double[] melPoints = new double[numFilters + 2];
            double melStep = (highMel - lowMel) / (numFilters + 1);
            for (int i = 0; i < numFilters + 2; i++)
            {
                melPoints[i] = lowMel + i * melStep;
            }

            int[] binIndices = new int[numFilters + 2];
            for (int i = 0; i < numFilters + 2; i++)
            {
                double freqHz = MelToHz(melPoints[i]);
                binIndices[i] = (int)Math.Floor((fftSize + 1) * freqHz / sampleRate);

                if (binIndices[i] >= spectrumSize) binIndices[i] = spectrumSize - 1;
                if (binIndices[i] < 0) binIndices[i] = 0;
            }

            double[,] filterBank = new double[numFilters, spectrumSize];

            for (int m = 0; m < numFilters; m++)
            {
                int fLeft = binIndices[m];
                int fCenter = binIndices[m + 1];
                int fRight = binIndices[m + 2];

                for (int k = fLeft; k <= fCenter; k++)
                {
                    if (fCenter != fLeft)
                    {
                        filterBank[m, k] = (double)(k - fLeft) / (fCenter - fLeft);
                    }
                }

                for (int k = fCenter; k <= fRight; k++)
                {
                    if (fRight != fCenter)
                    {
                        filterBank[m, k] = (double)(fRight - k) / (fRight - fCenter);
                    }
                }
            }

            return filterBank;
        }

        private double[] ApplyMelFilterBank(double[] powerSpectrum, double[,] melFilterBank)
        {
            int numFilters = melFilterBank.GetLength(0);
            int spectrumSize = melFilterBank.GetLength(1);
            double[] melEnergies = new double[numFilters];

            for (int m = 0; m < numFilters; m++)
            {
                double sum = 0;
                int limit = Math.Min(spectrumSize, powerSpectrum.Length);
                for (int k = 0; k < limit; k++)
                {
                    sum += melFilterBank[m, k] * powerSpectrum[k];
                }
                melEnergies[m] = sum;
            }

            return melEnergies;
        }

        private double[] ApplyDct(double[] input, int numCoefficients)
        {
            int inputLength = input.Length;
            double[] dctResult = new double[numCoefficients];

            for (int n = 0; n < numCoefficients; n++)
            {
                double sum = 0;
                for (int k = 0; k < inputLength; k++)
                {
                    sum += input[k] * Math.Cos(Math.PI * n * (k + 0.5) / inputLength);
                }
                dctResult[n] = sum;
            }

            return dctResult;
        }

        private double ComputeFrameRmsEnergy(double[] frame)
        {
            double sum = 0;
            for (int i = 0; i < frame.Length; i++)
            {
                sum += frame[i] * frame[i];
            }
            return Math.Sqrt(sum / frame.Length);
        }

        private double[,] RemoveSilenceFrames(double[,] mfccMatrix, double[] frameEnergies, int numFrames, int numCoeffs)
        {

            double maxEnergy = 0;
            for (int i = 0; i < numFrames; i++)
            {
                if (frameEnergies[i] > maxEnergy)
                    maxEnergy = frameEnergies[i];
            }

            if (maxEnergy <= 0)
                return mfccMatrix;

            double threshold = _vadThresholdRatio * maxEnergy;

            var activeIndices = new List<int>();
            for (int i = 0; i < numFrames; i++)
            {
                if (frameEnergies[i] >= threshold)
                {
                    activeIndices.Add(i);
                }
            }

            if (activeIndices.Count == 0)
                return mfccMatrix;

            if (activeIndices.Count == numFrames)
                return mfccMatrix;

            double[,] filtered = new double[activeIndices.Count, numCoeffs];
            for (int i = 0; i < activeIndices.Count; i++)
            {
                int srcIdx = activeIndices[i];
                for (int j = 0; j < numCoeffs; j++)
                {
                    filtered[i, j] = mfccMatrix[srcIdx, j];
                }
            }

            return filtered;
        }

        private double[,] ApplyCmvn(double[,] mfccMatrix, int numFrames, int numCoeffs)
        {
            double[,] normalized = new double[numFrames, numCoeffs];

            for (int j = 0; j < numCoeffs; j++)
            {

                double sum = 0;
                for (int i = 0; i < numFrames; i++)
                {
                    sum += mfccMatrix[i, j];
                }
                double mean = sum / numFrames;

                double varianceSum = 0;
                for (int i = 0; i < numFrames; i++)
                {
                    double diff = mfccMatrix[i, j] - mean;
                    varianceSum += diff * diff;
                }
                double std = Math.Sqrt(varianceSum / numFrames);

                if (std < 1e-10)
                    std = 1e-10;

                for (int i = 0; i < numFrames; i++)
                {
                    normalized[i, j] = (mfccMatrix[i, j] - mean) / std;
                }
            }

            return normalized;
        }

        private double[,] ComputeDeltas(double[,] matrix, int numFrames, int numCoeffs)
        {
            double[,] deltas = new double[numFrames, numCoeffs];
            int N = _deltaWindow;

            double denominator = 0;
            for (int n = 1; n <= N; n++)
            {
                denominator += n * n;
            }
            denominator *= 2;

            for (int t = 0; t < numFrames; t++)
            {
                for (int j = 0; j < numCoeffs; j++)
                {
                    double numerator = 0;
                    for (int n = 1; n <= N; n++)
                    {

                        int tPlusN = Math.Min(t + n, numFrames - 1);
                        int tMinusN = Math.Max(t - n, 0);

                        numerator += n * (matrix[tPlusN, j] - matrix[tMinusN, j]);
                    }
                    deltas[t, j] = numerator / denominator;
                }
            }

            return deltas;
        }

        private double[,] AppendDeltaFeatures(double[,] mfccMatrix, int numFrames, int numCoeffs)
        {
            int totalCoeffs = numCoeffs * 3;

            double[,] delta = ComputeDeltas(mfccMatrix, numFrames, numCoeffs);

            double[,] deltaDelta = ComputeDeltas(delta, numFrames, numCoeffs);

            double[,] combined = new double[numFrames, totalCoeffs];

            for (int i = 0; i < numFrames; i++)
            {

                for (int j = 0; j < numCoeffs; j++)
                {
                    combined[i, j] = mfccMatrix[i, j];
                }

                for (int j = 0; j < numCoeffs; j++)
                {
                    combined[i, numCoeffs + j] = delta[i, j];
                }

                for (int j = 0; j < numCoeffs; j++)
                {
                    combined[i, 2 * numCoeffs + j] = deltaDelta[i, j];
                }
            }

            return combined;
        }

        private int NextPowerOfTwo(int n)
        {
            int power = 1;
            while (power < n)
                power *= 2;
            return power;
        }
    }
}
