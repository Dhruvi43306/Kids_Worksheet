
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
    clues?: unknown;
    instruction?: unknown;
  };

  const clues = Array.isArray(questionData.clues)
    ? questionData.clues
    : [];

  const correctAnswer = String(correctAnswers[0] ?? "");
  const selectedAnswer = String(userAnswer ?? "").trim();

  const isCorrect =
    selectedAnswer.toLowerCase() === correctAnswer.trim().toLowerCase();

  return (
    <div className="animal-clues-wrapper">
      {/* Instruction */}
      <div className="animal-clues-instruction">
        <span className="animal-clues-instruction-icon">💡</span>

        <p>
          {String(
            questionData.instruction ||
              "Read all three clues carefully and identify the animal."
          )}
        </p>
      </div>

      {/* Clues */}
      <div className="animal-clues-list">
        {clues.map((clue, index) => (
          <div className="animal-clue-card" key={index}>
            <div className="animal-clue-number">
              {index + 1}
            </div>

            <div className="animal-clue-content">
              <span className="animal-clue-label">
                CLUE {index + 1}
              </span>

              <p>{String(clue)}</p>
            </div>
          </div>
        ))}
      </div>

      {/* Answer */}
      <div className="animal-clues-answer-section">
        <label
          htmlFor="animal-clues-answer"
          className="animal-clues-answer-label"
        >
          🐾 Your Answer
        </label>

        <input
          id="animal-clues-answer"
          type="text"
          value={selectedAnswer}
          onChange={(e) => onAnswerChange(e.target.value)}
          placeholder="Enter animal name..."
          className="animal-clues-answer-input"
          disabled={showAnswers}
        />

        {!showAnswers && (
          <p className="animal-clues-helper">
            Think carefully about the clues!
          </p>
        )}
      </div>

      {/* Result */}
      {showAnswers && (
        <div className="animal-clues-result">
          <span className="animal-clues-result-icon">
            {isCorrect ? "🎉" : "📖"}
          </span>

          <div>
            <p className="animal-clues-result-title">
              {isCorrect ? "Correct Answer!" : "Correct Answer"}
            </p>

            <p className="animal-clues-result-answer">
              {correctAnswer || "Answer not available"}
            </p>

            {selectedAnswer && (
              <p className="animal-clues-helper">
                Your answer: {selectedAnswer} {isCorrect ? "✓" : "✗"}
              </p>
            )}
          </div>
        </div>
      )}
    </div>
  );
}
