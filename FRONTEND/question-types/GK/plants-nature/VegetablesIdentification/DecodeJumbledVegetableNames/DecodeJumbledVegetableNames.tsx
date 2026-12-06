
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function DecodeJumbledVegetableNames({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    jumbledLetters?: unknown;
    hint?: unknown;
  };

  const instruction =
    typeof questionData.instruction === "string"
      ? questionData.instruction
      : "Rearrange the letters to find the vegetable.";

  const jumbledLetters =
    typeof questionData.jumbledLetters === "string"
      ? questionData.jumbledLetters.toUpperCase()
      : "";

  const hint =
    typeof questionData.hint === "string"
      ? questionData.hint
      : "";

  const correctAnswer = correctAnswers[0] || "";
  const studentAnswer =
    typeof userAnswer === "string" ? userAnswer : "";

  const isCorrect =
    studentAnswer.trim().toUpperCase() ===
    correctAnswer.trim().toUpperCase();

  return (
    <div className="vegetable-jumbled-container">
      <p className="vegetable-jumbled-instruction">
        {instruction}
      </p>

      <div className="vegetable-jumbled-letters">
        {jumbledLetters.split("").map((letter, index) => (
          <div
            className="vegetable-jumbled-letter"
            key={index}
          >
            {letter}
          </div>
        ))}
      </div>

      {hint && (
        <div className="vegetable-jumbled-hint">
          <span>💡 Hint:</span> {hint}
        </div>
      )}

      <label className="vegetable-jumbled-label">
        Your Answer
      </label>

      <input
        type="text"
        className="vegetable-jumbled-input"
        placeholder="Enter vegetable name"
        value={studentAnswer}
        disabled={showAnswers}
        onChange={(event) =>
          onAnswerChange(event.target.value.toUpperCase())
        }
      />

      {showAnswers && (
        <div
          className={`vegetable-jumbled-result ${
            isCorrect ? "correct" : "incorrect"
          }`}
        >
          <strong>
            {isCorrect ? "✓ Correct Answer!" : "✗ Incorrect Answer"}
          </strong>

          <span>Correct answer: {correctAnswer}</span>
        </div>
      )}
    </div>
  );
}
