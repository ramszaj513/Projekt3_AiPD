using System;

namespace projekt3_aipd.Services
{

    public class DtwAlgorithm
    {

        public double ComputeDistance(double[,] mfcc1, double[,] mfcc2, double[] weights = null)
        {

            int rows1 = mfcc1.GetLength(0);
            int rows2 = mfcc2.GetLength(0);
            int cols1 = mfcc1.GetLength(1);
            int cols2 = mfcc2.GetLength(1);

            if (cols1 != cols2)
                throw new ArgumentException(
                    $"Niezgodna liczba współczynników MFCC: sekwencja 1 ma {cols1}, sekwencja 2 ma {cols2}.");

            if (rows1 == 0 || rows2 == 0)
                return double.MaxValue;

            int numCoeffs = cols1;

            if (weights != null && weights.Length != numCoeffs)
                throw new ArgumentException(
                    $"Niezgodna liczba wag: tablica wag ma {weights.Length}, a współczynników jest {numCoeffs}.");

            double[,] D = new double[rows1, rows2];

            D[0, 0] = EuclideanDistance(mfcc1, 0, mfcc2, 0, numCoeffs, weights);

            for (int i = 1; i < rows1; i++)
            {
                D[i, 0] = D[i - 1, 0] + EuclideanDistance(mfcc1, i, mfcc2, 0, numCoeffs, weights);
            }

            for (int j = 1; j < rows2; j++)
            {
                D[0, j] = D[0, j - 1] + EuclideanDistance(mfcc1, 0, mfcc2, j, numCoeffs, weights);
            }

            for (int i = 1; i < rows1; i++)
            {
                for (int j = 1; j < rows2; j++)
                {
                    double cost = EuclideanDistance(mfcc1, i, mfcc2, j, numCoeffs, weights);
                    D[i, j] = cost + Math.Min(
                        D[i - 1, j - 1],
                        Math.Min(
                            D[i - 1, j],
                            D[i, j - 1]
                        )
                    );
                }
            }

            double normalizedDistance = D[rows1 - 1, rows2 - 1] / (rows1 + rows2);

            return normalizedDistance;
        }

        private double EuclideanDistance(double[,] seq1, int i, double[,] seq2, int j, int numCoeffs, double[] weights)
        {
            double sum = 0;

            for (int k = 0; k < numCoeffs; k++)
            {
                double diff = seq1[i, k] - seq2[j, k];
                double term = diff * diff;

                if (weights != null)
                {
                    term *= weights[k];
                }

                sum += term;
            }

            return Math.Sqrt(sum);
        }
    }
}
