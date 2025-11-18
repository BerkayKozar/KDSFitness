// Fitness Program Generator using TOPSIS

// Exercise database with criteria for TOPSIS evaluation
const exerciseDatabase = {
    weight_loss: [
        { name: "HIIT Kardiyovasküler", intensity: 9, duration: 30, calories: 400, difficulty: 7, equipment: 1 },
        { name: "Koşu", intensity: 8, duration: 45, calories: 350, difficulty: 6, equipment: 0 },
        { name: "Bisiklet", intensity: 7, duration: 60, calories: 300, difficulty: 5, equipment: 2 },
        { name: "Yürüyüş", intensity: 5, duration: 60, calories: 200, difficulty: 3, equipment: 0 },
        { name: "Yüzme", intensity: 8, duration: 45, calories: 350, difficulty: 7, equipment: 2 },
        { name: "Dans", intensity: 6, duration: 45, calories: 250, difficulty: 4, equipment: 0 },
        { name: "Jump Rope", intensity: 8, duration: 20, calories: 250, difficulty: 6, equipment: 1 }
    ],
    muscle_gain: [
        { name: "Bench Press", intensity: 8, duration: 45, calories: 200, difficulty: 7, equipment: 3 },
        { name: "Squat", intensity: 9, duration: 45, calories: 250, difficulty: 8, equipment: 2 },
        { name: "Deadlift", intensity: 9, duration: 45, calories: 280, difficulty: 9, equipment: 3 },
        { name: "Pull-ups", intensity: 8, duration: 30, calories: 150, difficulty: 8, equipment: 1 },
        { name: "Push-ups", intensity: 7, duration: 30, calories: 120, difficulty: 6, equipment: 0 },
        { name: "Dumbbell Rows", intensity: 7, duration: 40, calories: 180, difficulty: 6, equipment: 2 },
        { name: "Overhead Press", intensity: 8, duration: 35, calories: 160, difficulty: 7, equipment: 2 },
        { name: "Lunges", intensity: 7, duration: 30, calories: 140, difficulty: 6, equipment: 0 }
    ],
    endurance: [
        { name: "Uzun Mesafe Koşu", intensity: 7, duration: 60, calories: 400, difficulty: 7, equipment: 0 },
        { name: "Bisiklet (Uzun)", intensity: 6, duration: 90, calories: 450, difficulty: 6, equipment: 2 },
        { name: "Yüzme (Uzun)", intensity: 7, duration: 60, calories: 400, difficulty: 7, equipment: 2 },
        { name: "Kürek Çekme", intensity: 8, duration: 45, calories: 350, difficulty: 8, equipment: 2 },
        { name: "Yürüyüş (Uzun)", intensity: 4, duration: 120, calories: 300, difficulty: 4, equipment: 0 },
        { name: "Circuit Training", intensity: 7, duration: 50, calories: 350, difficulty: 7, equipment: 1 }
    ],
    strength: [
        { name: "Powerlifting", intensity: 10, duration: 60, calories: 300, difficulty: 10, equipment: 3 },
        { name: "Olympic Lifts", intensity: 10, duration: 60, calories: 320, difficulty: 10, equipment: 3 },
        { name: "Strongman Training", intensity: 9, duration: 75, calories: 400, difficulty: 9, equipment: 3 },
        { name: "Calisthenics", intensity: 8, duration: 45, calories: 200, difficulty: 8, equipment: 0 },
        { name: "Kettlebell Training", intensity: 8, duration: 45, calories: 250, difficulty: 7, equipment: 2 }
    ],
    flexibility: [
        { name: "Yoga", intensity: 4, duration: 60, calories: 150, difficulty: 5, equipment: 0 },
        { name: "Pilates", intensity: 5, duration: 45, calories: 180, difficulty: 6, equipment: 1 },
        { name: "Stretching", intensity: 3, duration: 30, calories: 80, difficulty: 3, equipment: 0 },
        { name: "Tai Chi", intensity: 3, duration: 45, calories: 100, difficulty: 4, equipment: 0 },
        { name: "Barre", intensity: 5, duration: 45, calories: 200, difficulty: 6, equipment: 1 }
    ],
    general: [
        { name: "CrossFit", intensity: 9, duration: 60, calories: 400, difficulty: 9, equipment: 2 },
        { name: "Functional Training", intensity: 7, duration: 45, calories: 250, difficulty: 7, equipment: 1 },
        { name: "Full Body Circuit", intensity: 7, duration: 40, calories: 280, difficulty: 6, equipment: 1 },
        { name: "Bodyweight Training", intensity: 6, duration: 35, calories: 200, difficulty: 5, equipment: 0 },
        { name: "TRX Training", intensity: 7, duration: 45, calories: 220, difficulty: 7, equipment: 1 }
    ]
};

// Experience level multipliers
const experienceMultipliers = {
    beginner: { intensity: 0.7, difficulty: 0.6, duration: 0.8 },
    intermediate: { intensity: 1.0, difficulty: 1.0, duration: 1.0 },
    advanced: { intensity: 1.3, difficulty: 1.4, duration: 1.2 }
};

// Equipment mapping
const equipmentMapping = {
    none: 0,      // Bodyweight only
    basic: 1,     // Basic equipment (dumbbells, resistance bands)
    gym: 3        // Full gym equipment
};

function resetForm() {
    document.getElementById('fitnessForm').reset();
    document.getElementById('outputSection').style.display = 'none';
    document.getElementById('programOutput').innerHTML = '';
}

function getEquipmentScore(equipment, exercise) {
    // Match user equipment with exercise requirements
    const userEquipment = equipmentMapping[equipment] || 0;
    const exerciseEquipment = exercise.equipment;
    
    // Higher score if exercise matches user's equipment level
    if (exerciseEquipment <= userEquipment) {
        return 10 - (userEquipment - exerciseEquipment);
    } else {
        return Math.max(0, 10 - (exerciseEquipment - userEquipment) * 3);
    }
}

function generateProgram(userPreferences) {
    const goal = userPreferences.goal;
    const experience = userPreferences.experience;
    const equipment = userPreferences.equipment;
    const weeklyHours = parseFloat(userPreferences.duration);
    const constraints = userPreferences.constraints.toLowerCase();
    
    // Get exercises for the goal
    let exercises = exerciseDatabase[goal] || exerciseDatabase.general;
    
    // Filter exercises based on constraints
    if (constraints.includes('sırt') || constraints.includes('bel')) {
        exercises = exercises.filter(e => !e.name.toLowerCase().includes('deadlift'));
    }
    if (constraints.includes('diz') || constraints.includes('knee')) {
        exercises = exercises.filter(e => !e.name.toLowerCase().includes('squat') && 
                                          !e.name.toLowerCase().includes('lunge'));
    }
    
    // Build decision matrix for TOPSIS
    // Criteria: [intensity, calories, equipment_match, difficulty_match, duration_match]
    const decisionMatrix = [];
    const exerciseNames = [];
    
    exercises.forEach(exercise => {
        const multiplier = experienceMultipliers[experience];
        const adjustedIntensity = exercise.intensity * multiplier.intensity;
        const adjustedDifficulty = exercise.difficulty * multiplier.difficulty;
        const adjustedDuration = exercise.duration * multiplier.duration;
        const equipmentScore = getEquipmentScore(equipment, exercise);
        
        // Calculate duration match (closer to available time is better)
        const availableMinutes = (weeklyHours / 3) * 60; // Assume 3 sessions per week
        const durationMatch = 10 - Math.abs(adjustedDuration - availableMinutes) / 10;
        
        decisionMatrix.push([
            adjustedIntensity,           // Criterion 1: Intensity (beneficial)
            exercise.calories,           // Criterion 2: Calories (beneficial)
            equipmentScore,              // Criterion 3: Equipment match (beneficial)
            10 - adjustedDifficulty,     // Criterion 4: Ease of difficulty (beneficial, inverted)
            Math.max(0, durationMatch)   // Criterion 5: Duration match (beneficial)
        ]);
        
        exerciseNames.push(exercise);
    });
    
    // Weights for criteria [intensity, calories, equipment, difficulty, duration]
    // Adjust weights based on goal
    let weights;
    switch(goal) {
        case 'weight_loss':
            weights = [0.2, 0.4, 0.1, 0.1, 0.2]; // Emphasize calories
            break;
        case 'muscle_gain':
            weights = [0.3, 0.2, 0.2, 0.2, 0.1]; // Emphasize intensity
            break;
        case 'endurance':
            weights = [0.2, 0.2, 0.1, 0.2, 0.3]; // Emphasize duration
            break;
        case 'strength':
            weights = [0.4, 0.1, 0.2, 0.2, 0.1]; // Emphasize intensity
            break;
        default:
            weights = [0.25, 0.25, 0.15, 0.15, 0.2]; // Balanced
    }
    
    // All criteria are beneficial (higher is better)
    const isBeneficial = [true, true, true, true, true];
    
    // Run TOPSIS
    const scores = TOPSIS.solve(decisionMatrix, weights, isBeneficial);
    const rankings = TOPSIS.rankAlternatives(scores);
    
    // Select top exercises for the program
    const sessionsPerWeek = 3;
    const exercisesPerSession = experience === 'beginner' ? 4 : experience === 'intermediate' ? 5 : 6;
    const totalExercises = sessionsPerWeek * exercisesPerSession;
    
    const selectedExercises = [];
    const usedIndices = new Set();
    
    // Distribute top exercises across sessions
    for (let session = 0; session < sessionsPerWeek; session++) {
        const sessionExercises = [];
        let count = 0;
        
        for (const ranking of rankings) {
            if (count >= exercisesPerSession) break;
            if (usedIndices.has(ranking.index)) continue;
            
            const exercise = exerciseNames[ranking.index];
            const multiplier = experienceMultipliers[experience];
            
            sessionExercises.push({
                name: exercise.name,
                sets: experience === 'beginner' ? 3 : experience === 'intermediate' ? 4 : 5,
                reps: experience === 'beginner' ? '8-10' : experience === 'intermediate' ? '10-12' : '12-15',
                rest: experience === 'beginner' ? '60-90 sn' : experience === 'intermediate' ? '45-60 sn' : '30-45 sn',
                duration: Math.round(exercise.duration * multiplier.duration),
                score: (ranking.score * 100).toFixed(1)
            });
            
            usedIndices.add(ranking.index);
            count++;
        }
        
        selectedExercises.push(sessionExercises);
    }
    
    return {
        goal,
        experience,
        equipment,
        weeklyHours,
        sessionsPerWeek,
        exercisesPerSession,
        sessions: selectedExercises,
        topScore: (rankings[0].score * 100).toFixed(1)
    };
}

function displayProgram(program) {
    const outputDiv = document.getElementById('programOutput');
    const outputSection = document.getElementById('outputSection');
    
    let html = `
        <div class="program-header">
            <div class="program-info">
                <span class="info-badge">Hedef: ${getGoalName(program.goal)}</span>
                <span class="info-badge">Seviye: ${getExperienceName(program.experience)}</span>
                <span class="info-badge">Ekipman: ${getEquipmentName(program.equipment)}</span>
                <span class="info-badge">Haftalık: ${program.weeklyHours} saat</span>
            </div>
            <div class="topsis-score">
                <span class="score-label">TOPSIS Skoru</span>
                <span class="score-value">${program.topScore}%</span>
            </div>
        </div>
        
        <div class="program-sessions">
    `;
    
    program.sessions.forEach((session, index) => {
        html += `
            <div class="session-card">
                <h3 class="session-title">Antrenman ${index + 1}</h3>
                <div class="exercises-list">
        `;
        
        session.forEach((exercise, exIndex) => {
            html += `
                <div class="exercise-item">
                    <div class="exercise-header">
                        <span class="exercise-number">${exIndex + 1}</span>
                        <span class="exercise-name">${exercise.name}</span>
                        <span class="exercise-score">${exercise.score}%</span>
                    </div>
                    <div class="exercise-details">
                        <span class="detail-item">${exercise.sets} Set</span>
                        <span class="detail-item">${exercise.reps} Tekrar</span>
                        <span class="detail-item">${exercise.rest} Dinlenme</span>
                        <span class="detail-item">~${exercise.duration} dk</span>
                    </div>
                </div>
            `;
        });
        
        html += `
                </div>
            </div>
        `;
    });
    
    html += `</div>`;
    
    outputDiv.innerHTML = html;
    outputSection.style.display = 'block';
    outputSection.scrollIntoView({ behavior: 'smooth', block: 'start' });
}

function getGoalName(goal) {
    const names = {
        weight_loss: 'Kilo Verme',
        muscle_gain: 'Kas Kazanma',
        endurance: 'Dayanıklılık',
        strength: 'Güç Artırma',
        flexibility: 'Esneklik',
        general: 'Genel Fitness'
    };
    return names[goal] || goal;
}

function getExperienceName(experience) {
    const names = {
        beginner: 'Başlangıç',
        intermediate: 'Orta Seviye',
        advanced: 'İleri Seviye'
    };
    return names[experience] || experience;
}

function getEquipmentName(equipment) {
    const names = {
        none: 'Ekipman Yok',
        basic: 'Temel Ekipman',
        gym: 'Tam Donanımlı Salon'
    };
    return names[equipment] || equipment;
}

// Backend API kullanarak program oluştur
async function generateProgramFromAPI(userPreferences) {
    try {
        const response = await fetch('/api/fitness/generate', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                goal: userPreferences.goal,
                experience: userPreferences.experience,
                equipment: userPreferences.equipment,
                weeklyHours: parseFloat(userPreferences.duration),
                constraints: userPreferences.constraints || ''
            })
        });

        if (!response.ok) {
            const error = await response.json();
            throw new Error(error.message || 'Program oluşturulurken bir hata oluştu');
        }

        const result = await response.json();
        if (result.success && result.program) {
            return result.program;
        } else {
            throw new Error(result.message || 'Program oluşturulamadı');
        }
    } catch (error) {
        console.error('API Error:', error);
        throw error;
    }
}

// Backend'den gelen programı frontend formatına dönüştür
function convertBackendProgramToFrontend(backendProgram) {
    return {
        goal: backendProgram.goal,
        experience: backendProgram.experience,
        equipment: backendProgram.equipment,
        weeklyHours: backendProgram.weeklyHours,
        sessionsPerWeek: backendProgram.sessionsPerWeek,
        exercisesPerSession: backendProgram.exercisesPerSession,
        sessions: backendProgram.sessions.map(session => 
            session.exercises.map(ex => ({
                name: ex.name,
                sets: ex.sets,
                reps: ex.reps,
                rest: ex.rest,
                duration: ex.duration,
                score: ex.score
            }))
        ),
        topScore: backendProgram.topScore
    };
}

// Form submission handler
document.addEventListener('DOMContentLoaded', function() {
    const form = document.getElementById('fitnessForm');
    
    form.addEventListener('submit', async function(e) {
        e.preventDefault();
        
        const formData = new FormData(form);
        const userPreferences = {
            goal: formData.get('goal'),
            experience: formData.get('experience'),
            equipment: formData.get('equipment'),
            duration: formData.get('duration'),
            constraints: formData.get('constraints') || ''
        };
        
        // Validate
        if (!userPreferences.goal || !userPreferences.experience || !userPreferences.equipment) {
            alert('Lütfen tüm zorunlu alanları doldurun.');
            return;
        }
        
        // Show loading state
        const outputDiv = document.getElementById('programOutput');
        outputDiv.innerHTML = '<div class="loading">Program oluşturuluyor...</div>';
        document.getElementById('outputSection').style.display = 'block';
        
        try {
            // Önce backend API'yi dene
            const backendProgram = await generateProgramFromAPI(userPreferences);
            const program = convertBackendProgramToFrontend(backendProgram);
            displayProgram(program);
        } catch (error) {
            // Backend başarısız olursa frontend'deki fallback'i kullan
            console.warn('Backend API kullanılamadı, frontend fallback kullanılıyor:', error);
            setTimeout(() => {
                const program = generateProgram(userPreferences);
                displayProgram(program);
            }, 800);
        }
    });
});

