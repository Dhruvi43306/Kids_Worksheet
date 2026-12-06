
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function IdentifyRenewableNonRenewableResources({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: string;
    categories?: string[];
    resources?: string[];
  };

  const resources = Array.isArray(questionData.resources)
    ? questionData.resources
    : [];

  const categories = Array.isArray(questionData.categories)
    ? questionData.categories
    : ["Renewable", "Non-Renewable"];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  const handleChange = (index: number, value: string) => {
    onAnswerChange({
      ...answers,
      [index]: value,
    });
  };

  return (
    <div className="renewable-resource">
      <p className="renewable-resource-instruction">
        {questionData.instruction ||
          "Identify whether each resource is Renewable or Non-Renewable."}
      </p>

      <div className="renewable-resource-list">
        {resources.map((resource, index) => {
          const selectedAnswer = answers[index] || "";
          const correctAnswer = correctAnswers[index] || "";

          const isCorrect =
            selectedAnswer.toLowerCase() ===
            correctAnswer.toLowerCase();

          return (
            <div className="renewable-resource-item" key={index}>
              <div className="renewable-resource-number">
                {index + 1}
              </div>

              <div className="renewable-resource-name">
                {resource}
              </div>

              <select
                className={`renewable-resource-select ${
                  showAnswers
                    ? isCorrect
                      ? "renewable-resource-correct"
                      : "renewable-resource-wrong"
                    : ""
                }`}
                value={selectedAnswer}
                onChange={(event) =>
                  handleChange(index, event.target.value)
                }
                disabled={showAnswers}
              >
                <option value="">Choose category</option>

                {categories.map((category) => (
                  <option key={category} value={category}>
                    {category}
                  </option>
                ))}
              </select>

              {showAnswers && (
                <span className="renewable-resource-feedback">
                  {isCorrect
                    ? "✓ Correct"
                    : `Correct: ${correctAnswer}`}
                </span>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}
