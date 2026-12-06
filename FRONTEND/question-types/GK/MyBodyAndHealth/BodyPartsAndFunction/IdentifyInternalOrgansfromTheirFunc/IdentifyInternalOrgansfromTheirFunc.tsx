
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function IdentifyInternalOrgansfromTheirFunc({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: string;
    clues?: string[];
  };

  const clues = Array.isArray(questionData.clues)
    ? questionData.clues
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  const handleChange = (index: number, value: string) => {
    onAnswerChange({
      ...answers,
      [index]: value,
    });
  };

  return (
    <div className="internal-organ">
      <p className="internal-organ-instruction">
        {questionData.instruction ||
          "Read each function and identify the internal organ."}
      </p>

      <div className="internal-organ-list">
        {clues.map((clue, index) => {
          const selectedAnswer = answers[index] || "";
          const correctAnswer = correctAnswers[index] || "";

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="internal-organ-item" key={index}>
              <div className="internal-organ-number">
                {index + 1}
              </div>

              <div className="internal-organ-content">
                <p className="internal-organ-clue">{clue}</p>

                <input
                  type="text"
                  className={`internal-organ-input ${
                    showAnswers
                      ? isCorrect
                        ? "internal-organ-correct"
                        : "internal-organ-wrong"
                      : ""
                  }`}
                  placeholder="Enter organ name"
                  value={selectedAnswer}
                  onChange={(event) =>
                    handleChange(index, event.target.value)
                  }
                  disabled={showAnswers}
                />

                {showAnswers && (
                  <span className="internal-organ-feedback">
                    {isCorrect
                      ? "✓ Correct"
                      : `Correct answer: ${correctAnswer}`}
                  </span>
                )}
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}
