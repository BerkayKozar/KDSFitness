// TOPSIS (Technique for Order Preference by Similarity to Ideal Solution) Implementation

class TOPSIS {
    /**
     * Normalize decision matrix
     * @param {Array<Array<number>>} matrix - Decision matrix
     * @returns {Array<Array<number>>} Normalized matrix
     */
    static normalizeMatrix(matrix) {
        const rows = matrix.length;
        const cols = matrix[0].length;
        const normalized = matrix.map(row => [...row]);
        
        // Calculate sum of squares for each column
        const columnSums = [];
        for (let j = 0; j < cols; j++) {
            let sum = 0;
            for (let i = 0; i < rows; i++) {
                sum += matrix[i][j] * matrix[i][j];
            }
            columnSums[j] = Math.sqrt(sum);
        }
        
        // Normalize each element
        for (let i = 0; i < rows; i++) {
            for (let j = 0; j < cols; j++) {
                normalized[i][j] = matrix[i][j] / columnSums[j];
            }
        }
        
        return normalized;
    }
    
    /**
     * Apply weights to normalized matrix
     * @param {Array<Array<number>>} normalizedMatrix - Normalized decision matrix
     * @param {Array<number>} weights - Weights for each criterion
     * @returns {Array<Array<number>>} Weighted normalized matrix
     */
    static applyWeights(normalizedMatrix, weights) {
        return normalizedMatrix.map(row => 
            row.map((value, index) => value * weights[index])
        );
    }
    
    /**
     * Determine ideal and negative ideal solutions
     * @param {Array<Array<number>>} weightedMatrix - Weighted normalized matrix
     * @param {Array<boolean>} isBeneficial - Whether each criterion is beneficial (true) or cost (false)
     * @returns {Object} Ideal and negative ideal solutions
     */
    static findIdealSolutions(weightedMatrix, isBeneficial) {
        const cols = weightedMatrix[0].length;
        const ideal = [];
        const negativeIdeal = [];
        
        for (let j = 0; j < cols; j++) {
            const column = weightedMatrix.map(row => row[j]);
            
            if (isBeneficial[j]) {
                ideal[j] = Math.max(...column);
                negativeIdeal[j] = Math.min(...column);
            } else {
                ideal[j] = Math.min(...column);
                negativeIdeal[j] = Math.max(...column);
            }
        }
        
        return { ideal, negativeIdeal };
    }
    
    /**
     * Calculate distances from ideal and negative ideal solutions
     * @param {Array<Array<number>>} weightedMatrix - Weighted normalized matrix
     * @param {Array<number>} ideal - Ideal solution
     * @param {Array<number>} negativeIdeal - Negative ideal solution
     * @returns {Object} Distances to ideal and negative ideal
     */
    static calculateDistances(weightedMatrix, ideal, negativeIdeal) {
        const distancesToIdeal = [];
        const distancesToNegativeIdeal = [];
        
        for (let i = 0; i < weightedMatrix.length; i++) {
            let distToIdeal = 0;
            let distToNegativeIdeal = 0;
            
            for (let j = 0; j < weightedMatrix[i].length; j++) {
                distToIdeal += Math.pow(weightedMatrix[i][j] - ideal[j], 2);
                distToNegativeIdeal += Math.pow(weightedMatrix[i][j] - negativeIdeal[j], 2);
            }
            
            distancesToIdeal[i] = Math.sqrt(distToIdeal);
            distancesToNegativeIdeal[i] = Math.sqrt(distToNegativeIdeal);
        }
        
        return { distancesToIdeal, distancesToNegativeIdeal };
    }
    
    /**
     * Calculate relative closeness to ideal solution
     * @param {Array<number>} distancesToIdeal - Distances to ideal solution
     * @param {Array<number>} distancesToNegativeIdeal - Distances to negative ideal solution
     * @returns {Array<number>} Relative closeness scores
     */
    static calculateRelativeCloseness(distancesToIdeal, distancesToNegativeIdeal) {
        return distancesToIdeal.map((distIdeal, i) => {
            const distNegative = distancesToNegativeIdeal[i];
            return distNegative / (distIdeal + distNegative);
        });
    }
    
    /**
     * Main TOPSIS method
     * @param {Array<Array<number>>} decisionMatrix - Decision matrix (alternatives x criteria)
     * @param {Array<number>} weights - Weights for each criterion (must sum to 1)
     * @param {Array<boolean>} isBeneficial - Whether each criterion is beneficial (true) or cost (false)
     * @returns {Array<number>} Relative closeness scores for each alternative
     */
    static solve(decisionMatrix, weights, isBeneficial) {
        // Validate inputs
        if (decisionMatrix.length === 0 || decisionMatrix[0].length === 0) {
            throw new Error('Decision matrix cannot be empty');
        }
        
        if (weights.length !== decisionMatrix[0].length) {
            throw new Error('Number of weights must match number of criteria');
        }
        
        if (isBeneficial.length !== decisionMatrix[0].length) {
            throw new Error('Number of beneficial flags must match number of criteria');
        }
        
        // Normalize the decision matrix
        const normalized = this.normalizeMatrix(decisionMatrix);
        
        // Apply weights
        const weighted = this.applyWeights(normalized, weights);
        
        // Find ideal solutions
        const { ideal, negativeIdeal } = this.findIdealSolutions(weighted, isBeneficial);
        
        // Calculate distances
        const { distancesToIdeal, distancesToNegativeIdeal } = 
            this.calculateDistances(weighted, ideal, negativeIdeal);
        
        // Calculate relative closeness
        const relativeCloseness = this.calculateRelativeCloseness(
            distancesToIdeal, 
            distancesToNegativeIdeal
        );
        
        return relativeCloseness;
    }
    
    /**
     * Rank alternatives based on TOPSIS scores
     * @param {Array<number>} scores - Relative closeness scores
     * @returns {Array<Object>} Ranked alternatives with scores
     */
    static rankAlternatives(scores) {
        return scores
            .map((score, index) => ({ index, score }))
            .sort((a, b) => b.score - a.score);
    }
}


