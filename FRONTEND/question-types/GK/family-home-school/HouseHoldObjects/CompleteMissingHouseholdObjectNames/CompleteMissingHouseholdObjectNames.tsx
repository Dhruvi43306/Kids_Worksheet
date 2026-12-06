import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function CompleteMissingHouseholdObjectNames({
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

  const handleAnswer = (index: number, value: string) => {
    onAnswerChange({
      ...answers,
      [index]: value,
    });
  };

  return (
    <div className="household-missing-container">
      <p className="household-missing-instruction">
        {typeof questionData.instruction === "string"
          ? questionData.instruction
          : "Complete each household object name using the hint."}
      </p>

      <div className="household-missing-list">
        {questions.map((item: any, index: number) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";

          const isCorrect =
            selectedAnswer.trim().toUpperCase() ===
            correctAnswer.trim().toUpperCase();

          return (
            <div className="household-missing-card" key={index}>
              <div className="household-missing-heading">
                <span className="household-missing-number">
                  {index + 1}
                </span>
                <span>Complete the word</span>
              </div>

              <div className="household-missing-word">
                {typeof item?.wordWithMissingLetters === "string"
                  ? item.wordWithMissingLetters
                  : ""}
              </div>

              <div className="household-missing-hint">
                <span className="household-missing-hint-icon">💡</span>
                <span>
                  {typeof item?.hint === "string" ? item.hint : ""}
                </span>
              </div>

              <input
                type="text"
                className="household-missing-input"
                placeholder="Enter complete object name"
                value={selectedAnswer}
                onChange={(event) =>
                  handleAnswer(index, event.target.value)
                }
                disabled={showAnswers}
              />

              {showAnswers && (
                <div
                  className={`household-missing-feedback ${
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