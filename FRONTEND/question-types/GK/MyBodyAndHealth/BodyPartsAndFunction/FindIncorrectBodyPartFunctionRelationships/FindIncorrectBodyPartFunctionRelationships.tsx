
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type BodyPartPair = {
  bodyPart: string;
  function: string;
};

export default function FindIncorrectBodyPartFunctionRelationships({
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
      : "Read each body part and its function. Choose Correct or Incorrect.";

  const pairs: BodyPartPair[] = Array.isArray(questionData.pairs)
    ? (questionData.pairs as unknown[]).filter(
        (item): item is BodyPartPair =>
          typeof item === "object" &&
          item !== null &&
          typeof (item as BodyPartPair).bodyPart === "string" &&
          typeof (item as BodyPartPair).function === "string"
      )
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  return (
    <div className="body-function-container">
      <p className="body-function-instruction">{instruction}</p>

      <div className="body-function-list">
        {pairs.map((pair, index) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";

          return (
            <div className="body-function-card" key={index}>
              <div className="body-function-number">{index + 1}</div>

              <div className="body-function-content">
                <h3 className="body-function-name">{pair.bodyPart}</h3>
                <p className="body-function-description">
                  {pair.function}
                </p>

                <div className="body-function-options">
                  {["Correct", "Incorrect"].map((option) => {
                    const isSelected = selectedAnswer === option;
                    const isCorrectOption =
                      showAnswers && correctAnswer === option;
                    const isWrongSelection =
                      showAnswers && isSelected && option !== correctAnswer;

                    return (
                      <button
                        key={option}
                        type="button"
                        className={`body-function-option ${
                          isSelected ? "selected" : ""
                        } ${
                          isCorrectOption ? "answer-correct" : ""
                        } ${
                          isWrongSelection ? "answer-wrong" : ""
                        }`}
                        onClick={() => {
                          if (showAnswers) return;

                          onAnswerChange({
                            ...answers,
                            [index]: option,
                          });
                        }}
                        disabled={showAnswers}
                      >
                        <span className="body-function-radio">
                          {isSelected ? "●" : "○"}
                        </span>
                        {option}
                      </button>
                    );
                  })}
                </div>

                {showAnswers && (
                  <p className="body-function-feedback">
                    Correct answer: <strong>{correctAnswer}</strong>
                  </p>
                )}
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}
