
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function SelectSuitableActionsSolveEnvironmentalProblems({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: string;
    situations?: {
      problem?: string;
      options?: string[];
    }[];
  };

  const situations = Array.isArray(questionData.situations)
    ? questionData.situations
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
    <div className="environment-action">
      <p className="environment-action-instruction">
        {questionData.instruction ||
          "Choose the best action for each environmental problem."}
      </p>

      <div className="environment-action-list">
        {situations.map((situation, index) => {
          const selectedAnswer = answers[index] || "";
          const correctAnswer = correctAnswers[index] || "";

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="environment-action-card" key={index}>
              <div className="environment-action-heading">
                <span className="environment-action-number">
                  {index + 1}
                </span>

                <p className="environment-action-problem">
                  {situation.problem}
                </p>
              </div>

              <div className="environment-action-options">
                {(situation.options || []).map((option, optionIndex) => (
                  <label
                    className={`environment-action-option ${
                      selectedAnswer === option
                        ? "environment-action-selected"
                        : ""
                    } ${
                      showAnswers && option === correctAnswer
                        ? "environment-action-correct"
                        : ""
                    }`}
                    key={optionIndex}
                  >
                    <input
                      type="radio"
                      name={`environment-action-${index}`}
                      value={option}
                      checked={selectedAnswer === option}
                      onChange={() => handleChange(index, option)}
                      disabled={showAnswers}
                    />

                    <span>{option}</span>
                  </label>
                ))}
              </div>

              {showAnswers && (
                <p
                  className={`environment-action-feedback ${
                    isCorrect
                      ? "environment-action-feedback-correct"
                      : "environment-action-feedback-wrong"
                  }`}
                >
                  {isCorrect
                    ? "✓ Correct answer!"
                    : `Correct answer: ${correctAnswer}`}
                </p>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}
