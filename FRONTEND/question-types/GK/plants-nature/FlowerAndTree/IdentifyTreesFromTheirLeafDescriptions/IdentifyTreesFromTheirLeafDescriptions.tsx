
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function IdentifyTreesFromTheirLeafDescriptions({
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
      : "Read the leaf descriptions and identify the tree.";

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
    <div className="tree-leaf-container">
      <p className="tree-leaf-instruction">
        {instruction}
      </p>

      <div className="tree-leaf-list">
        {features.map((feature, index) => (
          <div className="tree-leaf-item" key={index}>
            <span className="tree-leaf-number">
              {index + 1}
            </span>

            <span>{feature}</span>
          </div>
        ))}
      </div>

      <label className="tree-leaf-label">
        Which tree am I?
      </label>

      <input
        type="text"
        className="tree-leaf-input"
        placeholder="Enter tree name"
        value={studentAnswer}
        disabled={showAnswers}
        onChange={(event) =>
          onAnswerChange(event.target.value)
        }
      />

      {showAnswers && (
        <div
          className={`tree-leaf-result ${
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
