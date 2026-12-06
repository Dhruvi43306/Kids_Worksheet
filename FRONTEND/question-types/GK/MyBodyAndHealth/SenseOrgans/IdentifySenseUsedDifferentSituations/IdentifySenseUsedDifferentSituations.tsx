
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type SenseSituation = {
  situation: string;
  options: string[];
};

export default function IdentifySenseUsedDifferentSituations({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    situations?: unknown;
  };

  const instruction =
    typeof questionData.instruction === "string"
      ? questionData.instruction
      : "Read each situation and choose the sense you use.";

  const situations: SenseSituation[] = Array.isArray(
    questionData.situations
  )
    ? questionData.situations.filter(
        (item): item is SenseSituation =>
          typeof item === "object" &&
          item !== null &&
          typeof (item as SenseSituation).situation === "string" &&
          Array.isArray((item as SenseSituation).options) &&
          (item as SenseSituation).options.every(
            (option) => typeof option === "string"
          )
      )
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  return (
    <div className="sense-situation-container">
      <p className="sense-situation-instruction">{instruction}</p>

      <div className="sense-situation-list">
        {situations.map((item, index) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";
          const isCorrect = selectedAnswer === correctAnswer;

          return (
            <div className="sense-situation-card" key={index}>
              <div className="sense-situation-heading">
                <span className="sense-situation-number">
                  {index + 1}
                </span>

                <p className="sense-situation-question">
                  {item.situation}
                </p>
              </div>

              <div className="sense-situation-options">
                {item.options.map((option, optionIndex) => {
                  const isSelected = selectedAnswer === option;
                  const isCorrectOption =
                    showAnswers && correctAnswer === option;
                  const isWrongSelection =
                    showAnswers && isSelected && !isCorrect;

                  return (
                    <button
                      type="button"
                      key={optionIndex}
                      disabled={showAnswers}
                      onClick={() =>
                        onAnswerChange({
                          ...answers,
                          [index]: option,
                        })
                      }
                      className={`sense-situation-option ${
                        isSelected ? "selected" : ""
                      } ${
                        isCorrectOption ? "answer-correct" : ""
                      } ${
                        isWrongSelection ? "answer-wrong" : ""
                      }`}
                    >
                      {option}
                    </button>
                  );
                })}
              </div>

              {showAnswers && (
                <p
                  className={`sense-situation-feedback ${
                    isCorrect ? "feedback-correct" : "feedback-wrong"
                  }`}
                >
                  {isCorrect
                    ? "Correct!"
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
