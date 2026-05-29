using System;

namespace projekt3_aipd.Models
{

    public class AudioFeatures
    {

        public double[,] MfccMatrix { get; set; }

        public int SampleRate { get; set; }

        public string FilePath { get; set; }

        public int FrameCount => MfccMatrix?.GetLength(0) ?? 0;

        public int CoefficientCount => MfccMatrix?.GetLength(1) ?? 0;

        public string FileName => string.IsNullOrEmpty(FilePath)
            ? "(brak)"
            : System.IO.Path.GetFileName(FilePath);

        public override string ToString()
        {
            return $"{FileName} | SR={SampleRate}Hz | Ramki={FrameCount} | MFCC={CoefficientCount}";
        }
    }
}
