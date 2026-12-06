
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function CompareAnimals({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    animal1?: unknown;
    animal2?: unknown;
    comparisonQuestion?: unknown;
  };

  const animal1 = String(questionData.animal1 ?? "");
  const animal2 = String(questionData.animal2 ?? "");
  const correctAnswer = String(correctAnswers[0] ?? "");
  const selectedAnswer = String(userAnswer ?? "");

  const isCorrect =
    selectedAnswer.trim().toLowerCase() ===
    correctAnswer.trim().toLowerCase();

  return (
    <div className="compare-animals-wrapper">

      {/* Instruction */}
      <div className="compare-animals-instruction">
        <span>💡</span>
        <p>
          {String(
            questionData.instruction ||
              "Look at both animals and compare them carefully."
          )}
        </p>
      </div>

      {/* Animal Cards */}
      <div className="compare-animals-cards">

        <div className="compare-animal-card">
          <div className="compare-animal-icon">🦁</div>
          <span className="compare-animal-label">ANIMAL 1</span>
          <h3>{animal1 || "Animal 1"}</h3>
        </div>

        <div className="compare-animals-vs">VS</div>

        <div className="compare-animal-card">
          <div className="compare-animal-icon">🐘</div>
          <span className="compare-animal-label">ANIMAL 2</span>
          <h3>{animal2 || "Animal 2"}</h3>
        </div>

      </div>

      {/* Comparison Question */}
      <div className="compare-animals-question">
        <span>🤔</span>
        <p>
          {String(
            questionData.comparisonQuestion ||
              "How are these animals different?"
          )}
        </p>
      </div>

      {/* Student Answer */}
      <div className="compare-animals-answer">
        <label htmlFor="compare-animal-input">
          ✏️ Your Answer
        </label>

        <input
          id="compare-animal-input"
          type="text"
          placeholder="Write your answer here..."
          value={selectedAnswer}
          onChange={(e) => onAnswerChange(e.target.value)}
          disabled={showAnswers}
        />

        {!showAnswers && (
          <p className="compare-animals-hint">
            Think carefully before answering!
          </p>
        )}
      </div>

      {/* Correct Answer */}
      {showAnswers && (
        <div className="compare-animals-result">
          <span className="compare-animals-result-icon">
            {isCorrect ? "🎉" : "📖"}
          </span>

          <div>
            <strong>
              {isCorrect ? "Excellent! Correct answer." : "Correct Answer"}
            </strong>

            <p>{correctAnswer || "Answer not available"}</p>

            {selectedAnswer && (
              <small>
                Your answer: {selectedAnswer} {isCorrect ? "✓" : "✗"}
              </small>
            )}
          </div>
        </div>
      )}

    </div>
  );
}
