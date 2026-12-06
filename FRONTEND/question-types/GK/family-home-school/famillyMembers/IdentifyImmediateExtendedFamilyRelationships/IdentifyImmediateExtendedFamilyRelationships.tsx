import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function IdentifyImmediateExtendedFamilyRelationships({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    members?: unknown;
    categories?: unknown;
  };

  const members = Array.isArray(questionData.members)
    ? questionData.members.filter(
        (member): member is string => typeof member === "string"
      )
    : [];

  const categories = ["Immediate Family", "Extended Family"];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  const handleAnswer = (index: number, answer: string) => {
    onAnswerChange({
      ...answers,
      [index]: answer,
    });
  };

  return (
    <div className="family-type-container">
      <p className="family-type-instruction">
        {typeof questionData.instruction === "string"
          ? questionData.instruction
          : "Choose the correct family group for each person."}
      </p>

      <div className="family-type-legend">
        <div className="family-type-legend-item immediate">
          <span className="family-type-dot" />
          Immediate Family
        </div>

        <div className="family-type-legend-item extended">
          <span className="family-type-dot" />
          Extended Family
        </div>
      </div>

      <div className="family-type-list">
        {members.map((member, index) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";

          const isCorrect = selectedAnswer === correctAnswer;

          return (
            <div className="family-type-card" key={index}>
              <div className="family-type-member">
                <span className="family-type-number">{index + 1}</span>
                <span className="family-type-name">{member}</span>
              </div>

              <div className="family-type-options">
                {categories.map((category) => {
                  const isSelected = selectedAnswer === category;
                  const isCorrectOption =
                    showAnswers && correctAnswer === category;

                  let className = "family-type-option";

                  if (isSelected) className += " selected";

                  if (showAnswers && isCorrectOption) {
                    className += " correct";
                  } else if (
                    showAnswers &&
                    isSelected &&
                    !isCorrect
                  ) {
                    className += " incorrect";
                  }

                  return (
                    <button
                      type="button"
                      key={category}
                      className={className}
                      onClick={() => handleAnswer(index, category)}
                      disabled={showAnswers}
                    >
                      {category}
                    </button>
                  );
                })}
              </div>

              {showAnswers && (
                <div
                  className={`family-type-feedback ${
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