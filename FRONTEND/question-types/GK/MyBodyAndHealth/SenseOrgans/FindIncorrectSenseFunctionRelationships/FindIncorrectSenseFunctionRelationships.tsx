
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type SenseFunctionPair = {
  senseOrgan: string;
  function: string;
};

export default function FindIncorrectSenseFunctionRelationships({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    pairs?: unknown;
  };

  const instruction =
    typeof questionData.instruction === "string"
      ? questionData.instruction
      : "Read each sense organ and function. Choose Correct or Incorrect.";

  const rawPairs: unknown = questionData.pairs;
  const pairs: SenseFunctionPair[] = Array.isArray(rawPairs)
    ? rawPairs.filter(
        (item): item is SenseFunctionPair =>
          typeof item === "object" &&
          item !== null &&
          typeof (item as SenseFunctionPair).senseOrgan === "string" &&
          typeof (item as SenseFunctionPair).function === "string"
      )
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  return (
    <div className="sense-function-container">
      <p className="sense-function-instruction">{instruction}</p>

      <div className="sense-function-list">
        {pairs.map((pair, index) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";
          const isCorrect = selectedAnswer === correctAnswer;

          return (
            <div className="sense-function-card" key={index}>
              <div className="sense-function-heading">
                <span className="sense-function-number">
                  {index + 1}
                </span>
                <span className="sense-function-organ">
                  {pair.senseOrgan}
                </span>
              </div>

              <p className="sense-function-description">
                {pair.function}
              </p>

              <div className="sense-function-options">
                {["Correct", "Incorrect"].map((option) => {
                  const isSelected = selectedAnswer === option;
                  const isCorrectOption =
                    showAnswers && correctAnswer === option;
                  const isWrongSelection =
                    showAnswers && isSelected && !isCorrect;

                  return (
                    <button
                      type="button"
                      key={option}
                      disabled={showAnswers}
                      onClick={() =>
                        onAnswerChange({
                          ...answers,
                          [index]: option,
                        })
                      }
                      className={`sense-function-option ${
                        isSelected ? "selected" : ""
                      } ${
                        isCorrectOption ? "answer-correct" : ""
                      } ${
                        isWrongSelection ? "answer-wrong" : ""
                      }`}
                    >
                      <span className="sense-function-radio">
                        {isSelected ? "●" : "○"}
                      </span>
                      {option}
                    </button>
                  );
                })}
              </div>

              {showAnswers && (
                <p
                  className={`sense-function-feedback ${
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
