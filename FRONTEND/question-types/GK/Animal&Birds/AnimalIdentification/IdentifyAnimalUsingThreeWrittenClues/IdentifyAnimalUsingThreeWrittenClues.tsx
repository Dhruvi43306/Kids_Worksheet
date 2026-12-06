
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function IdentifyAnimalUsingThreeWrittenClues({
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

  const clues = Array.isArray(questionData.clues)
    ? questionData.clues
    : [];

  const answer = typeof userAnswer === "string"
    ? userAnswer
    : "";

  const correctAnswer = correctAnswers?.[0] ?? "";

  return (
    <div className="three-clues-wrapper">
      <div className="three-clues-instruction">
        <span>🔍</span>
        <p>
          {String(
            questionData.instruction ||
              "Read all three clues and identify the animal."
          )}
        </p>
      </div>

      <div className="three-clues-heading">
        <span className="three-clues-heading-icon">🐾</span>
        <div>
          <strong>Who am I?</strong>
          <p>Read the clues carefully and guess the animal!</p>
        </div>
      </div>

      <div className="three-clues-list">
        {clues.map((clue, index) => (
          <div className="three-clues-card" key={index}>
            <span className="three-clues-number">
              Clue {index + 1}
            </span>
            <p>{String(clue)}</p>
          </div>
        ))}
      </div>

      <div className="three-clues-answer-section">
        <label htmlFor="three-clues-answer">
          🐘 Which animal am I?
        </label>

        {showAnswers ? (
          <div className="three-clues-correct-answer">
            🌟 {String(correctAnswer)}
          </div>
        ) : (
          <input
            id="three-clues-answer"
            type="text"
            value={answer}
            onChange={(e) => onAnswerChange(e.target.value)}
            placeholder="Write the animal name here..."
            className="three-clues-answer-input"
          />
        )}
      </div>
    </div>
  );
}
