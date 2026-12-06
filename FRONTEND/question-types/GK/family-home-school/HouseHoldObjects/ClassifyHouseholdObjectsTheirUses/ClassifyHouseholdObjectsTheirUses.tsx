import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function ClassifyHouseholdObjectsTheirUses({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    objects?: unknown;
    categories?: unknown;
  };

  const objects = Array.isArray(questionData.objects)
    ? questionData.objects.filter(
        (item): item is string => typeof item === "string"
      )
    : [];

  const categories = [
    "Cooking",
    "Cleaning",
    "Furniture",
    "Electrical Appliances",
    "Personal Care",
    "Storage",
  ];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  const handleAnswer = (index: number, value: string) => {
    onAnswerChange({
      ...answers,
      [index]: value,
    });
  };

  return (
    <div className="household-use-container">
      <p className="household-use-instruction">
        {typeof questionData.instruction === "string"
          ? questionData.instruction
          : "Choose the correct use category for each household object."}
      </p>

      <div className="household-use-list">
        {objects.map((object, index) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";
          const isCorrect = selectedAnswer === correctAnswer;

          return (
            <div className="household-use-card" key={index}>
              <div className="household-use-object">
                <span className="household-use-number">
                  {index + 1}
                </span>
                <span className="household-use-name">{object}</span>
              </div>

              <select
                className={`household-use-select ${
                  showAnswers
                    ? isCorrect
                      ? "correct"
                      : "incorrect"
                    : ""
                }`}
                value={selectedAnswer}
                onChange={(event) =>
                  handleAnswer(index, event.target.value)
                }
                disabled={showAnswers}
              >
                <option value="">Select use category</option>

                {categories.map((category) => (
                  <option key={category} value={category}>
                    {category}
                  </option>
                ))}
              </select>

              {showAnswers && (
                <div
                  className={`household-use-feedback ${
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