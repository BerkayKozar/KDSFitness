using System;
using System.Collections.Generic;
using System.Linq;

namespace Kds1.Services
{
    /// <summary>
    /// TOPSIS (Technique for Order Preference by Similarity to Ideal Solution) servisi
    /// </summary>
    public class TOPSISService
    {
        /// <summary>
        /// Karar matrisini normalize eder
        /// </summary>
        private double[][] NormalizeMatrix(double[][] matrix)
        {
            int rows = matrix.Length;
            int cols = matrix[0].Length;
            double[][] normalized = matrix.Select(row => row.ToArray()).ToArray();

            // Her sütun için karelerin toplamının karekökünü hesapla
            double[] columnSums = new double[cols];
            for (int j = 0; j < cols; j++)
            {
                double sum = 0;
                for (int i = 0; i < rows; i++)
                {
                    sum += matrix[i][j] * matrix[i][j];
                }
                columnSums[j] = Math.Sqrt(sum);
            }

            // Her elemanı normalize et
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    normalized[i][j] = matrix[i][j] / columnSums[j];
                }
            }

            return normalized;
        }

        /// <summary>
        /// Normalize edilmiş matrise ağırlıkları uygular
        /// </summary>
        private double[][] ApplyWeights(double[][] normalizedMatrix, double[] weights)
        {
            return normalizedMatrix.Select((row, i) =>
                row.Select((value, j) => value * weights[j]).ToArray()
            ).ToArray();
        }

        /// <summary>
        /// İdeal ve negatif ideal çözümleri belirler
        /// </summary>
        private (double[] ideal, double[] negativeIdeal) FindIdealSolutions(
            double[][] weightedMatrix, bool[] isBeneficial)
        {
            int cols = weightedMatrix[0].Length;
            double[] ideal = new double[cols];
            double[] negativeIdeal = new double[cols];

            for (int j = 0; j < cols; j++)
            {
                double[] column = weightedMatrix.Select(row => row[j]).ToArray();

                if (isBeneficial[j])
                {
                    ideal[j] = column.Max();
                    negativeIdeal[j] = column.Min();
                }
                else
                {
                    ideal[j] = column.Min();
                    negativeIdeal[j] = column.Max();
                }
            }

            return (ideal, negativeIdeal);
        }

        /// <summary>
        /// İdeal ve negatif ideal çözümlere olan mesafeleri hesaplar
        /// </summary>
        private (double[] distancesToIdeal, double[] distancesToNegativeIdeal) CalculateDistances(
            double[][] weightedMatrix, double[] ideal, double[] negativeIdeal)
        {
            int rows = weightedMatrix.Length;
            double[] distancesToIdeal = new double[rows];
            double[] distancesToNegativeIdeal = new double[rows];

            for (int i = 0; i < rows; i++)
            {
                double distToIdeal = 0;
                double distToNegativeIdeal = 0;

                for (int j = 0; j < weightedMatrix[i].Length; j++)
                {
                    distToIdeal += Math.Pow(weightedMatrix[i][j] - ideal[j], 2);
                    distToNegativeIdeal += Math.Pow(weightedMatrix[i][j] - negativeIdeal[j], 2);
                }

                distancesToIdeal[i] = Math.Sqrt(distToIdeal);
                distancesToNegativeIdeal[i] = Math.Sqrt(distToNegativeIdeal);
            }

            return (distancesToIdeal, distancesToNegativeIdeal);
        }

        /// <summary>
        /// İdeal çözüme göreli yakınlığı hesaplar
        /// </summary>
        private double[] CalculateRelativeCloseness(
            double[] distancesToIdeal, double[] distancesToNegativeIdeal)
        {
            return distancesToIdeal.Select((distIdeal, i) =>
            {
                double distNegative = distancesToNegativeIdeal[i];
                return distNegative / (distIdeal + distNegative);
            }).ToArray();
        }

        /// <summary>
        /// TOPSIS yöntemi ile alternatifleri değerlendirir
        /// </summary>
        /// <param name="decisionMatrix">Karar matrisi (alternatifler x kriterler)</param>
        /// <param name="weights">Her kriter için ağırlıklar (toplamı 1 olmalı)</param>
        /// <param name="isBeneficial">Her kriterin faydalı (true) veya maliyet (false) olup olmadığı</param>
        /// <returns>Her alternatif için göreli yakınlık skorları</returns>
        public double[] Solve(double[][] decisionMatrix, double[] weights, bool[] isBeneficial)
        {
            if (decisionMatrix.Length == 0 || decisionMatrix[0].Length == 0)
                throw new ArgumentException("Karar matrisi boş olamaz");

            if (weights.Length != decisionMatrix[0].Length)
                throw new ArgumentException("Ağırlık sayısı kriter sayısı ile eşleşmeli");

            if (isBeneficial.Length != decisionMatrix[0].Length)
                throw new ArgumentException("Faydalılık bayrakları sayısı kriter sayısı ile eşleşmeli");

            // Matrisi normalize et
            double[][] normalized = NormalizeMatrix(decisionMatrix);

            // Ağırlıkları uygula
            double[][] weighted = ApplyWeights(normalized, weights);

            // İdeal çözümleri bul
            var (ideal, negativeIdeal) = FindIdealSolutions(weighted, isBeneficial);

            // Mesafeleri hesapla
            var (distancesToIdeal, distancesToNegativeIdeal) = 
                CalculateDistances(weighted, ideal, negativeIdeal);

            // Göreli yakınlığı hesapla
            double[] relativeCloseness = CalculateRelativeCloseness(
                distancesToIdeal, distancesToNegativeIdeal);

            return relativeCloseness;
        }

        /// <summary>
        /// Alternatifleri skorlarına göre sıralar
        /// </summary>
        public List<(int index, double score)> RankAlternatives(double[] scores)
        {
            return scores
                .Select((score, index) => (index, score))
                .OrderByDescending(x => x.score)
                .ToList();
        }
    }
}


