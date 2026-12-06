
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function ClassifyNaturalManMadeResources({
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
    : ["Natural", "Man-Made"];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  const handleChange = (index: number, value: string) => {
    onAnswerChange({
      ...answers,
      [index]: value,
    });
  };

  return (
    <div className="resource-classify">
      <p className="resource-classify-instruction">
        {questionData.instruction ||
          "Classify each resource as Natural or Man-Made."}
      </p>

      <div className="resource-classify-list">
        {resources.map((resource, index) => {
          const selectedAnswer = answers[index] || "";
          const correctAnswer = correctAnswers[index] || "";

          const isCorrect =
            selectedAnswer.toLowerCase() ===
            correctAnswer.toLowerCase();

          return (
            <div className="resource-classify-item" key={index}>
              <div className="resource-classify-number">
                {index + 1}
              </div>

              <div className="resource-classify-name">
                {resource}
              </div>

              <select
                className={`resource-classify-select ${
                  showAnswers
                    ? isCorrect
                      ? "resource-classify-correct"
                      : "resource-classify-wrong"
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
                <span className="resource-classify-feedback">
                  {isCorrect
                    ? "✓"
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
