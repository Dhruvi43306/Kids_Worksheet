import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function InterpretRoadSignsUsingWrittenSituations({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    questions?: unknown;
  };

  const questions = Array.isArray(questionData.questions)
    ? questionData.questions
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  const handleAnswer = (index: number, answer: string) => {
    onAnswerChange({
      ...answers,
      [index]: answer,
    });
  };

  return (
    <div className="road-situation-container">
      <p className="road-situation-instruction">
        {typeof questionData.instruction === "string"
          ? questionData.instruction
          : "Read each road situation and choose the correct road sign."}
      </p>

      <div className="road-situation-list">
        {questions.map((item: any, index: number) => {
          const options = Array.isArray(item?.options)
            ? item.options.filter(
                (option: unknown): option is string =>
                  typeof option === "string"
              )
            : [];

          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";
          const isCorrect = selectedAnswer === correctAnswer;

          return (
            <div className="road-situation-card" key={index}>
              <div className="road-situation-heading">
                <span className="road-situation-number">{index + 1}</span>
                <span>Road Situation</span>
              </div>

              <p className="road-situation-question">
                {typeof item?.situation === "string"
                  ? item.situation
                  : ""}
              </p>

              <div className="road-situation-options">
                {options.map((option: string, optionIndex: number) => {
                  const isSelected = selectedAnswer === option;
                  const isCorrectOption =
                    showAnswers && correctAnswer === option;

                  let className = "road-situation-option";

                  if (isSelected) className += " selected";
                  if (isCorrectOption) className += " correct";
                  else if (showAnswers && isSelected) {
                    className += " incorrect";
                  }

                  return (
                    <button
                      type="button"
                      key={optionIndex}
                      className={className}
                      onClick={() => handleAnswer(index, option)}
                      disabled={showAnswers}
                    >
                      <span className="road-situation-option-letter">
                        {String.fromCharCode(65 + optionIndex)}
                      </span>
                      {option}
                    </button>
                  );
                })}
              </div>

              {showAnswers && (
                <div
                  className={`road-situation-feedback ${
                    isCorrect ? "correct" : "incorrect"
                  }`}
                >
                  {isCorrect
                    ? "Correct!"
                    : `Correct answer: ${correctAnswer}`}
                </div>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}