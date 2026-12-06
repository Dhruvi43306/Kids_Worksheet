import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function IdentifyVegetablesUsingWrittenClues({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    clues?: unknown;
  };

  const instruction =
    typeof questionData.instruction === "string"
      ? questionData.instruction
      : "Read the three clues and identify the vegetable.";

  const clues = Array.isArray(questionData.clues)
    ? questionData.clues.filter(
        (clue): clue is string => typeof clue === "string"
      )
    : [];

  const correctAnswer = correctAnswers[0] ?? "";

  const studentAnswer =
    typeof userAnswer === "string" ? userAnswer : "";

  const isCorrect =
    studentAnswer.trim().toLowerCase() ===
    correctAnswer.trim().toLowerCase();

  return (
    <div className="vegetable-clues-container">
      <div className="vegetable-clues-header">
        <span className="vegetable-clues-icon">🥕</span>

        <div>
          <h3 className="vegetable-clues-title">
            Guess the Vegetable
          </h3>

          <p className="vegetable-clues-instruction">
            {instruction}
          </p>
        </div>
      </div>

      <div className="vegetable-clues-list">
        {clues.length > 0 ? (
          clues.map((clue, index) => (
            <div className="vegetable-clues-item" key={index}>
              <span className="vegetable-clues-number">
                {index + 1}
              </span>

              <p>{clue}</p>
            </div>
          ))
        ) : (
          <p className="vegetable-clues-empty">
            No clues are available for this question.
          </p>
        )}
      </div>

      <div className="vegetable-clues-question">
        <span>🤔</span>
        <p>Which vegetable am I?</p>
      </div>

      <div className="vegetable-clues-answer">
        <label htmlFor="vegetable-clues-input">
          Your answer
        </label>

        <input
          id="vegetable-clues-input"
          type="text"
          value={studentAnswer}
          onChange={(event) => onAnswerChange(event.target.value)}
          placeholder="Write the vegetable name..."
          disabled={showAnswers}
        />
      </div>

      {showAnswers && (
        <div
          className={`vegetable-clues-result ${
            isCorrect
              ? "vegetable-clues-correct"
              : "vegetable-clues-wrong"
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