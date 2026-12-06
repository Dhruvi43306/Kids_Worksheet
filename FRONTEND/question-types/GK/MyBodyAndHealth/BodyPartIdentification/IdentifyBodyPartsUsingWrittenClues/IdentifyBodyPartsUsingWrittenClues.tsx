
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type BodyPartQuestion = {
  clues: string[];
};

export default function IdentifyBodyPartsUsingWrittenClues({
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
      : "Read all three clues and identify the body part.";

  const questions: BodyPartQuestion[] = Array.isArray(
    questionData.questions
  )
    ? questionData.questions.filter(
        (item): item is BodyPartQuestion =>
          typeof item === "object" &&
          item !== null &&
          Array.isArray((item as BodyPartQuestion).clues) &&
          (item as BodyPartQuestion).clues.every(
            (clue) => typeof clue === "string"
          )
      )
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  return (
    <div className="body-clues-container">
      <p className="body-clues-instruction">{instruction}</p>

      <div className="body-clues-list">
        {questions.map((item, index) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";
          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="body-clues-card" key={index}>
              <div className="body-clues-heading">
                <span className="body-clues-number">{index + 1}</span>
                <span className="body-clues-title">
                  Guess the body part
                </span>
              </div>

              <div className="body-clues-items">
                {item.clues.map((clue, clueIndex) => (
                  <div className="body-clues-item" key={clueIndex}>
                    <span className="body-clues-bullet">
                      {clueIndex + 1}
                    </span>
                    <span>{clue}</span>
                  </div>
                ))}
              </div>

              <input
                type="text"
                className={`body-clues-input ${
                  showAnswers
                    ? isCorrect
                      ? "body-clues-correct"
                      : "body-clues-wrong"
                    : ""
                }`}
                placeholder="Write the body part..."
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
                  className={`body-clues-feedback ${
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
