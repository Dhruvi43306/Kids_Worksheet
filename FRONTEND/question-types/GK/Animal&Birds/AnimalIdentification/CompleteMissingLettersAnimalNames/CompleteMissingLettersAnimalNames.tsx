
import type { QuestionRendererProps } from "../../../../../renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function CompleteMissingLettersAnimalNames({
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

  const word = String(
    questionData.wordWithMissingLetters ?? ""
  );

  const hint = String(questionData.hint ?? "");

  const correctAnswer = correctAnswers?.[0] ?? "";

  const answer = typeof userAnswer === "string"
    ? userAnswer
    : "";

  return (
    <div className="missing-animal-wrapper">
      <div className="missing-animal-instruction">
        <span>✏️</span>
        <p>
          {String(
            questionData.instruction ||
              "Complete the missing letters to form the animal name."
          )}
        </p>
      </div>

      <div className="missing-animal-heading">
        <span className="missing-animal-heading-icon">🐾</span>
        <div>
          <strong>Complete the Animal Name</strong>
          <p>Look carefully at the missing letters!</p>
        </div>
      </div>

      <div className="missing-animal-word-card">
        <span className="missing-animal-word-label">
          Complete this word
        </span>

        <div className="missing-animal-word">
          {word.split("").map((letter, index) => (
            <span
              key={index}
              className={
                letter === "_"
                  ? "missing-animal-letter empty"
                  : "missing-animal-letter filled"
              }
            >
              {letter === "_" ? "?" : letter}
            </span>
          ))}
        </div>

        <span className="missing-animal-letter-count">
          {Number(questionData.missingLetterCount) ||
            (word.match(/_/g) ?? []).length} missing letters
        </span>
      </div>

      {hint && (
        <div className="missing-animal-hint">
          <span>💡</span>
          <div>
            <strong>Hint</strong>
            <p>{hint}</p>
          </div>
        </div>
      )}

      <div className="missing-animal-answer-section">
        <label htmlFor="missing-animal-answer">
          📝 Write the complete animal name
        </label>

        {showAnswers ? (
          <div className="missing-animal-correct-answer">
            🌟 {String(correctAnswer)}
          </div>
        ) : (
          <input
            id="missing-animal-answer"
            type="text"
            value={answer}
            onChange={(e) => onAnswerChange(e.target.value)}
            placeholder="Enter animal name..."
            className="missing-animal-answer-input"
            autoComplete="off"
          />
        )}
      </div>
    </div>
  );
}
