
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function CompleteMissingAnimalHome({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    items?: unknown;
  };

  const items = Array.isArray(questionData.items)
    ? questionData.items
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object"
      ? userAnswer
      : {};

  const handleAnswerChange = (index: number, value: string) => {
    onAnswerChange({
      ...answers,
      [index]: value,
    });
  };

  return (
    <div className="missing-home-wrapper">
      <div className="missing-home-instruction">
        <span>🏡</span>
        <p>
          {String(
            questionData.instruction ||
              "Complete each sentence with the correct animal home."
          )}
        </p>
      </div>

      <div className="missing-home-list">
        {items.map((item: any, index: number) => {
          const correctAnswer = String(correctAnswers[index] ?? "");
          const selectedAnswer = String(answers[index] ?? "");

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="missing-home-card" key={index}>
              <div className="missing-home-animal">
                <span>🐾</span>
                <strong>{String(item.animal ?? "")}</strong>
              </div>

              <p className="missing-home-sentence">
                {String(item.sentence ?? "")}
              </p>

              {showAnswers ? (
                <div className="missing-home-result">
                  <strong>{correctAnswer || "Not available"}</strong>

                  {selectedAnswer && (
                    <small>
                      Your answer: {selectedAnswer}{" "}
                      {isCorrect ? "✓" : "✗"}
                    </small>
                  )}
                </div>
              ) : (
                <input
                  type="text"
                  className="missing-home-input"
                  placeholder="Enter animal home..."
                  value={selectedAnswer}
                  onChange={(e) =>
                    handleAnswerChange(index, e.target.value)
                  }
                />
              )}
            </div>
          );
        })}
      </div>

      <div className="missing-home-footer">
        🌟 Every animal has a special place to live!
      </div>
    </div>
  );
}
