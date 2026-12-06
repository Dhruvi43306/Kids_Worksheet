
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function IdentifyFlowersUsingTheirFeatures({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    features?: unknown;
  };

  const instruction =
    typeof questionData.instruction === "string"
      ? questionData.instruction
      : "Read the features and identify the flower.";

  const features = Array.isArray(questionData.features)
    ? questionData.features.filter(
        (item): item is string => typeof item === "string"
      )
    : [];

  const correctAnswer = correctAnswers[0] || "";

  const studentAnswer =
    typeof userAnswer === "string" ? userAnswer : "";

  const isCorrect =
    studentAnswer.trim().toLowerCase() ===
    correctAnswer.trim().toLowerCase();

  return (
    <div className="flower-features-container">
      <p className="flower-features-instruction">
        {instruction}
      </p>

      <div className="flower-features-list">
        {features.map((feature, index) => (
          <div className="flower-features-item" key={index}>
            <span className="flower-features-number">
              {index + 1}
            </span>
            <span>{feature}</span>
          </div>
        ))}
      </div>

      <label className="flower-features-label">
        Which flower am I?
      </label>

      <input
        type="text"
        className="flower-features-input"
        placeholder="Enter flower name"
        value={studentAnswer}
        disabled={showAnswers}
        onChange={(event) =>
          onAnswerChange(event.target.value)
        }
      />

      {showAnswers && (
        <div
          className={`flower-features-result ${
            isCorrect ? "correct" : "incorrect"
          }`}
        >
          <strong>
            {isCorrect ? "✓ Correct!" : "✗ Incorrect!"}
          </strong>

          <span>Correct answer: {correctAnswer}</span>
        </div>
      )}
    </div>
  );
}
