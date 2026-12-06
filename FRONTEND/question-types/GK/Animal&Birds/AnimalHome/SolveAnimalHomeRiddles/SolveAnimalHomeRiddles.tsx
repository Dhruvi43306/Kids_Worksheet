import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function SolveAnimalHomeRiddles({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    clues?: unknown;
    riddleQuestion?: unknown;
  };

  const instruction =
    typeof questionData.instruction === "string"
      ? questionData.instruction
      : "Read all three clues and write the correct animal home.";

  const clues = Array.isArray(questionData.clues)
    ? questionData.clues.filter(
        (clue): clue is string => typeof clue === "string"
      )
    : [];

  const riddleQuestion =
    typeof questionData.riddleQuestion === "string"
      ? questionData.riddleQuestion
      : "Which animal home am I?";

  const correctAnswer = correctAnswers[0] ?? "";
  const studentAnswer =
    typeof userAnswer === "string" ? userAnswer : "";

  const isCorrect =
    studentAnswer.trim().toLowerCase() ===
    correctAnswer.trim().toLowerCase();

  return (
    <div className="animal-home-riddle-container">
      <div className="animal-home-riddle-header">
        <span className="animal-home-riddle-icon">🧩</span>
        <div>
          <h3 className="animal-home-riddle-title">Animal Home Riddle</h3>
          <p className="animal-home-riddle-instruction">{instruction}</p>
        </div>
      </div>

      <div className="animal-home-riddle-clues">
        {clues.length > 0 ? (
          clues.map((clue, index) => (
            <div className="animal-home-riddle-clue" key={index}>
              <span className="animal-home-riddle-clue-number">
                {index + 1}
              </span>
              <p>{clue}</p>
            </div>
          ))
        ) : (
          <p className="animal-home-riddle-empty">
            No clues are available for this question.
          </p>
        )}
      </div>

      <div className="animal-home-riddle-question">
        <span>🤔</span>
        <p>{riddleQuestion}</p>
      </div>

      <div className="animal-home-riddle-answer">
        <label htmlFor="animal-home-riddle-input">
          Your answer
        </label>

        <input
          id="animal-home-riddle-input"
          type="text"
          value={studentAnswer}
          onChange={(event) => onAnswerChange(event.target.value)}
          placeholder="Type the animal home..."
          disabled={showAnswers}
        />
      </div>

      {showAnswers && (
        <div
          className={`animal-home-riddle-result ${
            isCorrect ? "animal-home-riddle-correct" : "animal-home-riddle-wrong"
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