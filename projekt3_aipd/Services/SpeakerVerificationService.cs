using System;
using System.Collections.Generic;
using System.Linq;
using projekt3_aipd.Models;

namespace projekt3_aipd.Services
{

    public class SpeakerVerificationService
    {

        private readonly WavReaderService _wavReader;

        public MfccExtractor Extractor { get; private set; }

        private readonly DtwAlgorithm _dtwAlgorithm;

        private readonly List<AudioFeatures> _referenceDatabase;

        public IReadOnlyList<AudioFeatures> ReferenceDatabase => _referenceDatabase.AsReadOnly();

        public double StaticWeight { get; set; } = 1.0;

        public double DeltaWeight { get; set; } = 0.5;

        public double DeltaDeltaWeight { get; set; } = 0.2;

        public SpeakerVerificationService()
        {
            _wavReader = new WavReaderService();
            Extractor = new MfccExtractor(
                numCoefficients: 13,
                lowFreq: 80.0,
                appendDeltas: true,
                applyVad: true,
                applyCmvn: true
            );
            _dtwAlgorithm = new DtwAlgorithm();
            _referenceDatabase = new List<AudioFeatures>();
        }

        public AudioFeatures AddReferenceFile(string filePath)
        {
            AudioFeatures features = ProcessFile(filePath);
            _referenceDatabase.Add(features);
            return features;
        }

        public List<AudioFeatures> AddReferenceFiles(string[] filePaths)
        {
            var results = new List<AudioFeatures>();

            foreach (string path in filePaths)
            {
                AudioFeatures features = AddReferenceFile(path);
                results.Add(features);
            }

            return results;
        }

        public void ClearReferenceDatabase()
        {
            _referenceDatabase.Clear();
        }

        public void RefreshDatabase()
        {
            var paths = _referenceDatabase.Select(f => f.FilePath).ToList();
            _referenceDatabase.Clear();
            AddReferenceFiles(paths.ToArray());
        }

        public bool RemoveReferenceFile(string filePath)
        {
            var item = _referenceDatabase.FirstOrDefault(f => f.FilePath == filePath);
            if (item != null)
            {
                _referenceDatabase.Remove(item);
                return true;
            }
            return false;
        }

        public VerificationResult Verify(string testFilePath, double threshold)
        {

            if (_referenceDatabase.Count == 0)
                throw new InvalidOperationException(
                    "Baza referencyjna jest pusta. Dodaj co najmniej jeden plik referencyjny.");

            AudioFeatures testFeatures = ProcessFile(testFilePath);

            double bestDistance = double.MaxValue;
            string bestMatchFile = "";
            double[,] bestReferenceMatrix = null;

            double[] weights = GenerateWeightsArray();

            foreach (var reference in _referenceDatabase)
            {
                double distance = _dtwAlgorithm.ComputeDistance(
                    testFeatures.MfccMatrix, reference.MfccMatrix, weights);

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestMatchFile = reference.FileName;
                    bestReferenceMatrix = reference.MfccMatrix;
                }
            }

            double matchPercentage = CalculateMatchPercentage(bestDistance, threshold);

            bool isAccepted = bestDistance <= threshold;

            return new VerificationResult
            {
                DtwDistance = bestDistance,
                MatchPercentage = matchPercentage,
                IsAccepted = isAccepted,
                Threshold = threshold,
                BestMatchFileName = bestMatchFile,
                TestMfccMatrix = testFeatures.MfccMatrix,
                ReferenceMfccMatrix = bestReferenceMatrix
            };
        }

        private AudioFeatures ProcessFile(string filePath)
        {

            int sampleRate;
            float[] samples = _wavReader.ReadWavFile(filePath, out sampleRate);

            double[,] mfccMatrix = Extractor.ExtractMfcc(samples, sampleRate);

            return new AudioFeatures
            {
                MfccMatrix = mfccMatrix,
                SampleRate = sampleRate,
                FilePath = filePath
            };
        }

        private double[] GenerateWeightsArray()
        {

            int numBase = 13;
            double[] w;

            if (!Extractor.AppendDeltas)
            {
                w = new double[numBase];
                for (int i = 0; i < numBase; i++) w[i] = StaticWeight;
            }
            else
            {
                w = new double[numBase * 3];
                for (int i = 0; i < numBase; i++) w[i] = StaticWeight;
                for (int i = numBase; i < numBase * 2; i++) w[i] = DeltaWeight;
                for (int i = numBase * 2; i < numBase * 3; i++) w[i] = DeltaDeltaWeight;
            }

            double sum = w.Sum();
            if (sum > 0)
            {
                double factor = (double)numBase / sum;
                for (int i = 0; i < w.Length; i++)
                {
                    w[i] *= factor;
                }
            }

            return w;
        }

        private double CalculateMatchPercentage(double distance, double threshold)
        {
            if (threshold <= 0)
                return distance <= 0 ? 100.0 : 0.0;

            double ratio = distance / threshold;

            double percentage = 100.0 * Math.Pow(2.0, -(ratio * ratio));

            return Math.Max(0.0, Math.Min(100.0, percentage));
        }
    }
}
