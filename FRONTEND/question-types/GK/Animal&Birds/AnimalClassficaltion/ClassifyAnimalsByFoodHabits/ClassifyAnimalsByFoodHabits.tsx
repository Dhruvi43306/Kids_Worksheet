
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function ClassifyAnimalsByFoodHabits({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    animals?: unknown;
  };

  const animals = Array.isArray(questionData.animals)
    ? questionData.animals
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object"
      ? userAnswer
      : {};

  const foodHabits = ["Herbivore", "Carnivore", "Omnivore"];

  console.log("FOOD HABITS USER ANSWERS:", userAnswer);
  console.log("FOOD HABITS CORRECT ANSWERS:", correctAnswers);

  return (
    <div className="food-habits-wrapper">
      <div className="food-habits-instruction">
        <span className="food-habits-instruction-icon">💡</span>
        <p>
          {String(
            questionData.instruction ||
              "Classify each animal according to what it eats."
          )}
        </p>
      </div>

      <div className="food-habits-options">
        <div className="food-habit-option herbivore">
          <span>🌿</span>
          <div>
            <strong>Herbivore</strong>
            <small>Eats plants</small>
          </div>
        </div>

        <div className="food-habit-option carnivore">
          <span>🥩</span>
          <div>
            <strong>Carnivore</strong>
            <small>Eats other animals</small>
          </div>
        </div>

        <div className="food-habit-option omnivore">
          <span>🍎</span>
          <div>
            <strong>Omnivore</strong>
            <small>Eats plants and animals</small>
          </div>
        </div>
      </div>

      <div className="food-habits-list">
        {animals.map((animal, index) => {
          const animalName = String(animal);
          const correctAnswer = String(correctAnswers[index] ?? "");
          const selectedAnswer = String(answers[index] ?? "");

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="food-habit-card" key={index}>
              <div className="food-habit-animal">
                <span className="food-habit-number">{index + 1}</span>
                <span className="food-habit-animal-icon">🐾</span>
                <strong>{animalName}</strong>
              </div>

              <div className="food-habit-select-wrapper">
                <label htmlFor={`food-habit-${index}`}>
                  Food habit
                </label>

                {showAnswers ? (
                  <div className="food-habit-correct-answer">
                    🌟 Correct Answer: {correctAnswer || "Not available"}

                    {selectedAnswer && (
                      <p>
                        Your Answer: {selectedAnswer}
                        {isCorrect ? " ✓ Correct" : " ✗ Incorrect"}
                      </p>
                    )}
                  </div>
                ) : (
                  <select
                    id={`food-habit-${index}`}
                    value={selectedAnswer}
                    onChange={(e) => {
                      const updatedAnswers = {
                        ...answers,
                        [index]: e.target.value,
                      };

                      console.log(
                        "UPDATED FOOD HABIT ANSWERS:",
                        updatedAnswers
                      );

                      onAnswerChange(updatedAnswers);
                    }}
                    className="food-habit-select"
                  >
                    <option value="">Choose food habit</option>

                    {foodHabits.map((habit) => (
                      <option value={habit} key={habit}>
                        {habit}
                      </option>
                    ))}
                  </select>
                )}
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}
