import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function SolveHouseholdObjectRiddles({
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
    <div className="household-riddle-container">
      <p className="household-riddle-instruction">
        {typeof questionData.instruction === "string"
          ? questionData.instruction
          : "Read each riddle and write the correct household object."}
      </p>

      <div className="household-riddle-list">
        {questions.map((item: any, index: number) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="household-riddle-card" key={index}>
              <div className="household-riddle-heading">
                <span className="household-riddle-number">
                  {index + 1}
                </span>
                <span>Solve the riddle</span>
              </div>

              <div className="household-riddle-question">
                <span className="household-riddle-symbol">❝</span>
                <p>
                  {typeof item?.riddle === "string"
                    ? item.riddle
                    : ""}
                </p>
              </div>

              <div className="household-riddle-hint">
                <span>💡 Hint:</span>
                {typeof item?.hint === "string" ? item.hint : ""}
              </div>

              <input
                type="text"
                className="household-riddle-input"
                placeholder="Write your answer..."
                value={selectedAnswer}
                onChange={(event) =>
                  handleAnswer(index, event.target.value)
                }
                disabled={showAnswers}
              />

              {showAnswers && (
                <div
                  className={`household-riddle-feedback ${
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