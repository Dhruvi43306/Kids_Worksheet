
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function CompleteMissingOrganInBodySystem({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: string;
    wordBank?: string[];
    questions?: {
      system?: string;
      description?: string;
    }[];
  };

  const wordBank = Array.isArray(questionData.wordBank)
    ? questionData.wordBank
    : [];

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
    <div className="missing-organ">
      <p className="missing-organ-instruction">
        {questionData.instruction ||
          "Complete each body system using the correct organ."}
      </p>

      <div className="missing-organ-wordbank">
        <h4>Word Bank</h4>

        <div className="missing-organ-words">
          {wordBank.map((word, index) => (
            <span className="missing-organ-word" key={index}>
              {word}
            </span>
          ))}
        </div>
      </div>

      <div className="missing-organ-list">
        {questions.map((item, index) => {
          const selectedAnswer = answers[index] || "";
          const correctAnswer = correctAnswers[index] || "";

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="missing-organ-item" key={index}>
              <div className="missing-organ-heading">
                <span className="missing-organ-number">
                  {index + 1}
                </span>

                <span className="missing-organ-system">
                  {item.system}
                </span>
              </div>

              <p className="missing-organ-description">
                {item.description}
              </p>

              <select
                className={`missing-organ-select ${
                  showAnswers
                    ? isCorrect
                      ? "missing-organ-correct"
                      : "missing-organ-wrong"
                    : ""
                }`}
                value={selectedAnswer}
                onChange={(event) =>
                  handleChange(index, event.target.value)
                }
                disabled={showAnswers}
              >
                <option value="">Choose an organ</option>

                {wordBank.map((word, wordIndex) => (
                  <option value={word} key={wordIndex}>
                    {word}
                  </option>
                ))}
              </select>

              {showAnswers && (
                <span className="missing-organ-feedback">
                  {isCorrect
                    ? "✓ Correct"
                    : `Correct answer: ${correctAnswer}`}
                </span>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}
