import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type EmergencyVehicleData = {
  instruction?: string;
  questions?: {
    function: string;
    options: string[];
  }[];
};

export default function IdentifyEmergencyVehiclesfromTheirFunctions({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as EmergencyVehicleData;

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
    <div className="emergency-vehicle-container">
      <div className="emergency-vehicle-heading">
        <span className="emergency-vehicle-icon">🚨</span>
        <p>
          {questionData.instruction ||
            "Read each function and identify the correct emergency vehicle."}
        </p>
      </div>

      <div className="emergency-vehicle-list">
        {questions.map((item, index) => {
          const selected = selectedAnswers[index];
          const correctAnswer = correctAnswers[index];

          return (
            <div className="emergency-vehicle-card" key={index}>
              <div className="emergency-vehicle-question">
                <span className="emergency-vehicle-number">
                  {index + 1}
                </span>
                <p>{item.function}</p>
              </div>

              <div className="emergency-vehicle-options">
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
                      className={`emergency-vehicle-option ${optionClass}`}
                      onClick={() => handleSelect(index, option)}
                      disabled={showAnswers}
                    >
                      <span className="emergency-vehicle-letter">
                        {String.fromCharCode(65 + optionIndex)}
                      </span>

                      <span>{option}</span>

                      {showAnswers && isCorrect && (
                        <span className="emergency-vehicle-result">✓</span>
                      )}

                      {showAnswers && isSelected && !isCorrect && (
                        <span className="emergency-vehicle-result">✕</span>
                      )}
                    </button>
                  );
                })}
              </div>

              {showAnswers && (
                <div className="emergency-vehicle-feedback">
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