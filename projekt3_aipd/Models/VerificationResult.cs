using System;

namespace projekt3_aipd.Models
{

    public class VerificationResult
    {

        public double DtwDistance { get; set; }

        public double MatchPercentage { get; set; }

        public bool IsAccepted { get; set; }

        public double Threshold { get; set; }

        public string BestMatchFileName { get; set; }

        public double[,] TestMfccMatrix { get; set; }

        public double[,] ReferenceMfccMatrix { get; set; }

        public override string ToString()
        {
            string decision = IsAccepted ? "ZAAKCEPTOWANO" : "ODRZUCONO";
            return $"[{decision}] Dystans={DtwDistance:F2} | Dopasowanie={MatchPercentage:F1}% | Próg={Threshold:F2} | Najlepszy={BestMatchFileName}";
        }
    }
}
