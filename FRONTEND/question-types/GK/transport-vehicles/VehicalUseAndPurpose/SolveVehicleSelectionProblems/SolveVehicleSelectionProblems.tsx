import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type VehicleProblemData = {
  instruction?: string;
  questions?: {
    problem: string;
    options: string[];
  }[];
};

export default function SolveVehicleSelectionProblems({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as VehicleProblemData;

  const questions = Array.isArray(questionData.questions)
    ? questionData.questions
    : [];

  const selectedAnswers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  const handleSelect = (index: number, answer: string) => {
    onAnswerChange({
      ...selectedAnswers,
      [index]: answer,
    });
  };

  return (
    <div className="vehicle-problem-container">
      <div className="vehicle-problem-heading">
        <span className="vehicle-problem-icon">🚌</span>
        <p>
          {questionData.instruction ||
            "Read each problem and choose the most suitable vehicle."}
        </p>
      </div>

      <div className="vehicle-problem-list">
        {questions.map((item, index) => {
          const selected = selectedAnswers[index];
          const correctAnswer = correctAnswers[index];

          return (
            <div className="vehicle-problem-card" key={index}>
              <div className="vehicle-problem-question">
                <span className="vehicle-problem-number">
                  {index + 1}
                </span>
                <p>{item.problem}</p>
              </div>

              <div className="vehicle-problem-options">
                {item.options.map((option, optionIndex) => {
                  const isSelected = selected === option;
                  const isCorrect = correctAnswer === option;

                  let optionClass = "";

                  if (isSelected) optionClass = "selected";

                  if (showAnswers && isCorrect) {
                    optionClass = "correct";
                  } else if (showAnswers && isSelected && !isCorrect) {
                    optionClass = "incorrect";
                  }

                  return (
                    <button
                      type="button"
                      key={optionIndex}
                      className={`vehicle-problem-option ${optionClass}`}
                      onClick={() => handleSelect(index, option)}
                      disabled={showAnswers}
                    >
                      <span className="vehicle-problem-letter">
                        {String.fromCharCode(65 + optionIndex)}
                      </span>

                      <span>{option}</span>

                      {showAnswers && isCorrect && (
                        <span className="vehicle-problem-result">✓</span>
                      )}

                      {showAnswers && isSelected && !isCorrect && (
                        <span className="vehicle-problem-result">✕</span>
                      )}
                    </button>
                  );
                })}
              </div>

              {showAnswers && (
                <div className="vehicle-problem-feedback">
                  Correct answer: <strong>{correctAnswer}</strong>
                </div>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}