import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function CompleteMissingLettersVegetableNames({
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
    missingLetterCount?: unknown;
  };

  const instruction =
    typeof questionData.instruction === "string"
      ? questionData.instruction
      : "Complete the missing letters to form the vegetable name.";

  const word =
    typeof questionData.wordWithMissingLetters === "string"
      ? questionData.wordWithMissingLetters
      : "";

  const hint =
    typeof questionData.hint === "string"
      ? questionData.hint
      : "";

  const correctAnswer = correctAnswers[0] ?? "";

  const studentAnswer =
    typeof userAnswer === "string" ? userAnswer : "";

  const isCorrect =
    studentAnswer.trim().toUpperCase() ===
    correctAnswer.trim().toUpperCase();

  return (
    <div className="vegetable-missing-container">
      <div className="vegetable-missing-header">
        <span className="vegetable-missing-icon">🥦</span>

        <div>
          <h3 className="vegetable-missing-title">
            Complete the Vegetable Name
          </h3>

          <p className="vegetable-missing-instruction">
            {instruction}
          </p>
        </div>
      </div>

      <div className="vegetable-missing-word-section">
        <span className="vegetable-missing-label">
          Find the missing letters
        </span>

        <div className="vegetable-missing-word">
          {word.split("").map((letter, index) => (
            <span
              key={index}
              className={
                letter === "_"
                  ? "vegetable-missing-blank"
                  : "vegetable-missing-letter"
              }
            >
              {letter === "_" ? "?" : letter}
            </span>
          ))}
        </div>
      </div>

      {hint && (
        <div className="vegetable-missing-hint">
          <span>💡</span>
          <p>
            <strong>Hint:</strong> {hint}
          </p>
        </div>
      )}

      <div className="vegetable-missing-answer">
        <label htmlFor="vegetable-missing-input">
          Write the complete vegetable name
        </label>

        <input
          id="vegetable-missing-input"
          type="text"
          value={studentAnswer}
          onChange={(event) => onAnswerChange(event.target.value)}
          placeholder="Enter vegetable name..."
          disabled={showAnswers}
        />
      </div>

      {showAnswers && (
        <div
          className={`vegetable-missing-result ${
            isCorrect
              ? "vegetable-missing-correct"
              : "vegetable-missing-wrong"
          }`}
        >
          <span>{isCorrect ? "✓" : "✗"}</span>

          <div>
            <strong>
              {isCorrect ? "Excellent! Correct answer." : "Good try!"}
            </strong>

            {!isCorrect && (
              <p>
                Correct answer: <strong>{correctAnswer}</strong>
              </p>
            )}
          </div>
        </div>
      )}
    </div>
  );
}