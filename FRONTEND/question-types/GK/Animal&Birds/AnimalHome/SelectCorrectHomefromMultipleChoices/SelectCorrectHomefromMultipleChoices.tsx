
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function SelectCorrectHomefromMultipleChoices({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    items?: unknown;
  };

  const items = Array.isArray(questionData.items)
    ? questionData.items
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object"
      ? userAnswer
      : {};

  const homeIcons: Record<string, string> = {
    Nest: "🪺",
    Den: "🦁",
    Hive: "🐝",
    Burrow: "🕳️",
    Kennel: "🏠",
    Stable: "🐴",
    Pond: "🌊",
    Cave: "⛰️",
    Coop: "🐔",
    Web: "🕸️",
  };

  const handleAnswerChange = (
    index: number,
    value: string
  ) => {
    const updatedAnswers = {
      ...answers,
      [index]: value,
    };

    onAnswerChange(updatedAnswers);
  };

  return (
    <div className="select-home-wrapper">
      {/* Instruction */}
      <div className="select-home-instruction">
        <span>🏡</span>
        <p>
          {String(
            questionData.instruction ||
              "Choose the correct home for each animal."
          )}
        </p>
      </div>

      {/* Animal Questions */}
      <div className="select-home-list">
        {items.map((item: any, index: number) => {
          const correctAnswer = String(correctAnswers[index] ?? "");
          const selectedAnswer = String(answers[index] ?? "");

          const options = Array.isArray(item.options)
            ? item.options.map(String)
            : [];

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="select-home-card" key={index}>
              <div className="select-home-card-header">
                <span className="select-home-number">
                  {index + 1}
                </span>

                <div className="select-home-animal">
                  <span>🐾</span>
                  <strong>{String(item.animal ?? "")}</strong>
                </div>
              </div>

              <p className="select-home-question">
                Where does this animal live?
              </p>

              <div className="select-home-options">
                {options.map((option: string, optionIndex: number) => {
                  const isSelected = selectedAnswer === option;
                  const isCorrectOption =
                    option.toLowerCase() ===
                    correctAnswer.toLowerCase();

                  let optionClass = "";

                  if (showAnswers && isCorrectOption) {
                    optionClass = "select-home-correct";
                  } else if (
                    showAnswers &&
                    isSelected &&
                    !isCorrectOption
                  ) {
                    optionClass = "select-home-wrong";
                  } else if (!showAnswers && isSelected) {
                    optionClass = "select-home-selected";
                  }

                  return (
                    <button
                      type="button"
                      key={optionIndex}
                      className={`select-home-option ${optionClass}`}
                      disabled={showAnswers}
                      onClick={() =>
                        handleAnswerChange(index, option)
                      }
                    >
                      <span className="select-home-option-icon">
                        {homeIcons[option] ?? "🏡"}
                      </span>

                      <span>{option}</span>

                      {showAnswers && isCorrectOption && (
                        <span className="select-home-option-status">
                          ✓
                        </span>
                      )}

                      {showAnswers &&
                        isSelected &&
                        !isCorrectOption && (
                          <span className="select-home-option-status">
                            ✗
                          </span>
                        )}
                    </button>
                  );
                })}
              </div>

              {showAnswers && (
                <div className="select-home-result">
                  <strong>
                    {isCorrect
                      ? "Excellent! Correct answer 🎉"
                      : "Correct Answer"}
                  </strong>

                  <p>
                    {correctAnswer || "Answer not available"}
                  </p>

                  {selectedAnswer && (
                    <small>
                      Your answer: {selectedAnswer}{" "}
                      {isCorrect ? "✓" : "✗"}
                    </small>
                  )}
                </div>
              )}
            </div>
          );
        })}
      </div>

      <div className="select-home-footer">
        🌟 Every animal has a special home!
      </div>
    </div>
  );
}
