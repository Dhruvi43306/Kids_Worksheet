
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type FamilyQuestion = {
  question: string;
  options: string[];
};

export default function SolveFamilyRelationshipQuestions({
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
      : "Read each question and choose the correct family relationship.";

  const questions: FamilyQuestion[] = Array.isArray(
    questionData.questions
  )
    ? questionData.questions.filter(
        (item): item is FamilyQuestion =>
          typeof item === "object" &&
          item !== null &&
          typeof (item as FamilyQuestion).question === "string" &&
          Array.isArray((item as FamilyQuestion).options) &&
          (item as FamilyQuestion).options.every(
            (option) => typeof option === "string"
          )
      )
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  return (
    <div className="family-solve-container">
      <p className="family-solve-instruction">{instruction}</p>

      <div className="family-solve-list">
        {questions.map((item, index) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="family-solve-card" key={index}>
              <div className="family-solve-heading">
                <span className="family-solve-number">{index + 1}</span>
                <span className="family-solve-label">
                  Family relationship
                </span>
              </div>

              <p className="family-solve-question">{item.question}</p>

              <div className="family-solve-options">
                {item.options.map((option, optionIndex) => {
                  const isSelected = selectedAnswer === option;
                  const isCorrectOption =
                    option.toLowerCase() === correctAnswer.toLowerCase();

                  return (
                    <button
                      type="button"
                      key={optionIndex}
                      className={`family-solve-option ${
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
                      <span className="family-solve-option-letter">
                        {String.fromCharCode(65 + optionIndex)}
                      </span>
                      <span>{option}</span>
                    </button>
                  );
                })}
              </div>

              {showAnswers && (
                <p
                  className={`family-solve-feedback ${
                    isCorrect ? "feedback-correct" : "feedback-wrong"
                  }`}
                >
                  {isCorrect
                    ? "Correct! Well done!"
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
