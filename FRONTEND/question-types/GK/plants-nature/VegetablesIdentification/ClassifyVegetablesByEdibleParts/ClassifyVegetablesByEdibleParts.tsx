import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function ClassifyVegetablesByEdibleParts({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    categories?: unknown;
    vegetables?: unknown;
  };

  const instruction =
    typeof questionData.instruction === "string"
      ? questionData.instruction
      : "Classify each vegetable by its edible plant part.";

  const categories = Array.isArray(questionData.categories)
    ? questionData.categories.filter(
        (item): item is string => typeof item === "string"
      )
    : [];

  const vegetables = Array.isArray(questionData.vegetables)
    ? questionData.vegetables.filter(
        (item): item is string => typeof item === "string"
      )
    : [];

  const answers: Record<number, string> =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  return (
    <div className="vegetable-edible-container">
      <p className="vegetable-edible-instruction">{instruction}</p>

      <div className="vegetable-edible-list">
        {vegetables.map((vegetable, index) => {
          const selectedAnswer = answers[index] || "";
          const correctAnswer = correctAnswers[index] || "";

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="vegetable-edible-item" key={index}>
              <div className="vegetable-edible-number">
                {index + 1}
              </div>

              <div className="vegetable-edible-name">
                {vegetable}
              </div>

              <select
                className="vegetable-edible-select"
                value={selectedAnswer}
                onChange={(event) =>
                  onAnswerChange({
                    ...answers,
                    [index]: event.target.value,
                  })
                }
                disabled={showAnswers}
              >
                <option value="">Choose plant part</option>

                {categories.map((category) => (
                  <option key={category} value={category}>
                    {category}
                  </option>
                ))}
              </select>

              {showAnswers && (
                <div
                  className={`vegetable-edible-result ${
                    isCorrect ? "correct" : "incorrect"
                  }`}
                >
                  <span>
                    {isCorrect ? "✓ Correct" : "✗ Incorrect"}
                  </span>

                  <strong>Answer: {correctAnswer}</strong>
                </div>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}