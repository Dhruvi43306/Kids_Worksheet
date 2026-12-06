
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function CompleteMissingFlowerAndTreeNames({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    wordWithMissingLetters?: unknown;
    hint?: unknown;
    plantType?: unknown;
    missingLetterCount?: unknown;
  };

  const instruction =
    typeof questionData.instruction === "string"
      ? questionData.instruction
      : "Complete the missing letters.";

  const word =
    typeof questionData.wordWithMissingLetters === "string"
      ? questionData.wordWithMissingLetters.toUpperCase()
      : "";

  const hint =
    typeof questionData.hint === "string"
      ? questionData.hint
      : "";

  const plantType =
    typeof questionData.plantType === "string"
      ? questionData.plantType
      : "Plant";

  const correctAnswer = correctAnswers[0] || "";

  const studentAnswer =
    typeof userAnswer === "string" ? userAnswer : "";

  const isCorrect =
    studentAnswer.trim().toUpperCase() ===
    correctAnswer.trim().toUpperCase();

  return (
    <div className="plant-missing-container">
      <p className="plant-missing-instruction">
        {instruction}
      </p>

      <div className="plant-missing-type">
        {plantType}
      </div>

      <div className="plant-missing-letters">
        {word.split("").map((letter, index) => (
          <div
            key={index}
            className={`plant-missing-letter ${
              letter === "_" ? "empty" : ""
            }`}
          >
            {letter === "_" ? "?" : letter}
          </div>
        ))}
      </div>

      {hint && (
        <div className="plant-missing-hint">
          <strong>Hint:</strong> {hint}
        </div>
      )}

      <label className="plant-missing-label">
        Complete the name
      </label>

      <input
        type="text"
        className="plant-missing-input"
        placeholder="Enter complete name"
        value={studentAnswer}
        disabled={showAnswers}
        onChange={(event) =>
          onAnswerChange(event.target.value.toUpperCase())
        }
      />

      {showAnswers && (
        <div
          className={`plant-missing-result ${
            isCorrect ? "correct" : "incorrect"
          }`}
        >
          <strong>
            {isCorrect ? "✓ Correct!" : "✗ Incorrect!"}
          </strong>

          <span>Correct answer: {correctAnswer}</span>
        </div>
      )}
    </div>
  );
}
