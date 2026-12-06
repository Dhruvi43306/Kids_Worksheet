
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function SolveOrganFunctionBasedQuestions({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: string;
    questions?: {
      question?: string;
      options?: string[];
    }[];
  };

  const questions = Array.isArray(questionData.questions)
    ? questionData.questions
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
    <div className="organ-function">
      <p className="organ-function-instruction">
        {questionData.instruction ||
          "Read each question and select the correct answer."}
      </p>

      <div className="organ-function-list">
        {questions.map((item, index) => {
          const selectedAnswer = answers[index] || "";
          const correctAnswer = correctAnswers[index] || "";

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="organ-function-card" key={index}>
              <div className="organ-function-heading">
                <span className="organ-function-number">
                  {index + 1}
                </span>

                <p className="organ-function-question">
                  {item.question}
                </p>
              </div>

              <div className="organ-function-options">
                {(item.options || []).map((option, optionIndex) => (
                  <label
                    className={`organ-function-option ${
                      selectedAnswer === option
                        ? "organ-function-selected"
                        : ""
                    } ${
                      showAnswers && option === correctAnswer
                        ? "organ-function-correct"
                        : ""
                    }`}
                    key={optionIndex}
                  >
                    <input
                      type="radio"
                      name={`organ-function-${index}`}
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
                  className={`organ-function-feedback ${
                    isCorrect
                      ? "organ-function-feedback-correct"
                      : "organ-function-feedback-wrong"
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
