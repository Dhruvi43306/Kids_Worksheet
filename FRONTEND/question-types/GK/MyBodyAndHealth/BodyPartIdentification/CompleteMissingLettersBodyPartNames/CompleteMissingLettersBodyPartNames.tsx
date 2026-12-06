
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type BodyPartQuestion = {
  wordWithMissingLetters: string;
  hint: string;
};

export default function CompleteMissingLettersBodyPartNames({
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
      : "Complete each body-part name using the hint.";

  const questions: BodyPartQuestion[] = Array.isArray(
    questionData.questions
  )
    ? questionData.questions.filter(
        (item): item is BodyPartQuestion =>
          typeof item === "object" &&
          item !== null &&
          typeof (item as BodyPartQuestion).wordWithMissingLetters ===
            "string" &&
          typeof (item as BodyPartQuestion).hint === "string"
      )
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  return (
    <div className="body-missing-container">
      <p className="body-missing-instruction">{instruction}</p>

      <div className="body-missing-list">
        {questions.map((item, index) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";

          const isCorrect =
            selectedAnswer.trim().toUpperCase() ===
            correctAnswer.trim().toUpperCase();

          return (
            <div className="body-missing-card" key={index}>
              <div className="body-missing-heading">
                <span className="body-missing-number">
                  {index + 1}
                </span>
                <span className="body-missing-word">
                  {item.wordWithMissingLetters}
                </span>
              </div>

              <p className="body-missing-hint">
                <span className="body-missing-hint-label">Hint:</span>{" "}
                {item.hint}
              </p>

              <input
                type="text"
                className={`body-missing-input ${
                  showAnswers
                    ? isCorrect
                      ? "body-missing-correct"
                      : "body-missing-wrong"
                    : ""
                }`}
                placeholder="Write the complete word"
                value={selectedAnswer}
                disabled={showAnswers}
                onChange={(event) =>
                  onAnswerChange({
                    ...answers,
                    [index]: event.target.value,
                  })
                }
              />

              {showAnswers && (
                <p
                  className={`body-missing-feedback ${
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
