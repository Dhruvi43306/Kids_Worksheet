
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function ClassifyPlantsTheirCharacteristics({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    categories?: unknown;
    plants?: unknown;
  };

  const instruction =
    typeof questionData.instruction === "string"
      ? questionData.instruction
      : "Classify each plant according to its growth habit.";

  const categories = Array.isArray(questionData.categories)
    ? questionData.categories.filter(
        (item): item is string => typeof item === "string"
      )
    : [];

  const plants = Array.isArray(questionData.plants)
    ? questionData.plants.filter(
        (item): item is string => typeof item === "string"
      )
    : [];

  const answers: Record<number, string> =
    userAnswer && typeof userAnswer === "object"
      ? userAnswer
      : {};

  return (
    <div className="plant-classify-container">
      <p className="plant-classify-instruction">
        {instruction}
      </p>

      <div className="plant-classify-list">
        {plants.map((plant, index) => {
          const selectedAnswer = answers[index] || "";
          const correctAnswer = correctAnswers[index] || "";

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="plant-classify-item" key={index}>
              <div className="plant-classify-number">
                {index + 1}
              </div>

              <div className="plant-classify-name">
                {plant}
              </div>

              <select
                className="plant-classify-select"
                value={selectedAnswer}
                disabled={showAnswers}
                onChange={(event) =>
                  onAnswerChange({
                    ...answers,
                    [index]: event.target.value,
                  })
                }
              >
                <option value="">Choose category</option>

                {categories.map((category) => (
                  <option key={category} value={category}>
                    {category}
                  </option>
                ))}
              </select>

              {showAnswers && (
                <div
                  className={`plant-classify-result ${
                    isCorrect ? "correct" : "incorrect"
                  }`}
                >
                  <strong>
                    {isCorrect ? "✓ Correct" : "✗ Incorrect"}
                  </strong>

                  <span>Answer: {correctAnswer}</span>
                </div>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}
