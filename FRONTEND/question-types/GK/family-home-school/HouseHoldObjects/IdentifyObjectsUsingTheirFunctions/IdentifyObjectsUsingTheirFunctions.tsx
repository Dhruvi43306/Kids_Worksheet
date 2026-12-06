import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function IdentifyObjectsUsingTheirFunctions({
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
    <div className="object-function-container">
      <p className="object-function-instruction">
        {typeof questionData.instruction === "string"
          ? questionData.instruction
          : "Read the clues and identify the household object."}
      </p>

      <div className="object-function-list">
        {questions.map((item: any, index: number) => {
          const clues = Array.isArray(item?.clues)
            ? item.clues.filter(
                (clue: unknown): clue is string =>
                  typeof clue === "string"
              )
            : [];

          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="object-function-card" key={index}>
              <div className="object-function-heading">
                <span className="object-function-number">
                  {index + 1}
                </span>
                <span>Guess the household object</span>
              </div>

              <div className="object-function-clues">
                {clues.map((clue: string, clueIndex: number) => (
                  <div
                    className="object-function-clue"
                    key={clueIndex}
                  >
                    <span className="object-function-bullet">✦</span>
                    {clue}
                  </div>
                ))}
              </div>

              <input
                type="text"
                className="object-function-input"
                placeholder="Write the object name..."
                value={selectedAnswer}
                onChange={(event) =>
                  handleAnswer(index, event.target.value)
                }
                disabled={showAnswers}
              />

              {showAnswers && (
                <div
                  className={`object-function-feedback ${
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