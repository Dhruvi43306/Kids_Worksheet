
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type BodyPartQuestion = {
  description: string;
  options: string[];
};

export default function IdentifyCorrectBodyPartfromDescription({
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

  const instruction =
    typeof questionData.instruction === "string"
      ? questionData.instruction
      : "Read each description and choose the correct body part.";

  const questions: BodyPartQuestion[] = Array.isArray(
    questionData.questions
  )
    ? questionData.questions.filter(
        (item): item is BodyPartQuestion =>
          typeof item === "object" &&
          item !== null &&
          typeof (item as BodyPartQuestion).description === "string" &&
          Array.isArray((item as BodyPartQuestion).options) &&
          (item as BodyPartQuestion).options.every(
            (option) => typeof option === "string"
          )
      )
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  return (
    <div className="body-description-container">
      <p className="body-description-instruction">{instruction}</p>

      <div className="body-description-list">
        {questions.map((item, index) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="body-description-card" key={index}>
              <div className="body-description-heading">
                <span className="body-description-number">
                  {index + 1}
                </span>
                <span className="body-description-label">
                  Choose the correct body part
                </span>
              </div>

              <p className="body-description-question">
                {item.description}
              </p>

              <div className="body-description-options">
                {item.options.map((option, optionIndex) => {
                  const isSelected = selectedAnswer === option;
                  const isCorrectOption =
                    option.toLowerCase() === correctAnswer.toLowerCase();

                  return (
                    <button
                      type="button"
                      key={optionIndex}
                      className={`body-description-option ${
                        isSelected ? "selected" : ""
                      } ${
                        showAnswers && isCorrectOption
                          ? "correct-option"
                          : ""
                      } ${
                        showAnswers && isSelected && !isCorrect
                          ? "wrong-option"
                          : ""
                      }`}
                      disabled={showAnswers}
                      onClick={() =>
                        onAnswerChange({
                          ...answers,
                          [index]: option,
                        })
                      }
                    >
                      <span className="body-description-option-letter">
                        {String.fromCharCode(65 + optionIndex)}
                      </span>
                      <span>{option}</span>
                    </button>
                  );
                })}
              </div>

              {showAnswers && (
                <p
                  className={`body-description-feedback ${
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
