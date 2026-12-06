
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type BodyPartRiddle = {
  riddle: string;
  hint: string;
};

export default function SolveBodyPartRiddles({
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
      : "Read each riddle and guess the correct body part.";

  const questions: BodyPartRiddle[] = Array.isArray(
    questionData.questions
  )
    ? questionData.questions.filter(
        (item): item is BodyPartRiddle =>
          typeof item === "object" &&
          item !== null &&
          typeof (item as BodyPartRiddle).riddle === "string" &&
          typeof (item as BodyPartRiddle).hint === "string"
      )
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  return (
    <div className="body-riddle-container">
      <p className="body-riddle-instruction">{instruction}</p>

      <div className="body-riddle-list">
        {questions.map((item, index) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="body-riddle-card" key={index}>
              <div className="body-riddle-heading">
                <span className="body-riddle-number">
                  {index + 1}
                </span>
                <span className="body-riddle-title">
                  Body Part Riddle
                </span>
              </div>

              <div className="body-riddle-content">
                <p className="body-riddle-question">{item.riddle}</p>

                <div className="body-riddle-hint">
                  <span className="body-riddle-hint-label">
                    Hint:
                  </span>
                  <span>{item.hint}</span>
                </div>
              </div>

              <input
                type="text"
                className={`body-riddle-input ${
                  showAnswers
                    ? isCorrect
                      ? "body-riddle-correct"
                      : "body-riddle-wrong"
                    : ""
                }`}
                placeholder="Guess the body part..."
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
                  className={`body-riddle-feedback ${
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
