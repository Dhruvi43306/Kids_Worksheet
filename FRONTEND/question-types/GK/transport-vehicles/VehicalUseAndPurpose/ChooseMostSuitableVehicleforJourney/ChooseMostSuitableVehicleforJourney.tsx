import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type VehicleJourneyData = {
  instruction?: string;
  questions?: {
    journey: string;
    options: string[];
  }[];
};

export default function ChooseMostSuitableVehicleforJourney({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as VehicleJourneyData;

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
    <div className="vehicle-journey-container">
      <div className="vehicle-journey-heading">
        <span className="vehicle-journey-icon">🚗</span>
        <p>
          {questionData.instruction ||
            "Read each journey and choose the most suitable vehicle."}
        </p>
      </div>

      <div className="vehicle-journey-list">
        {questions.map((item, index) => {
          const selected = selectedAnswers[index];
          const correctAnswer = correctAnswers[index];

          return (
            <div className="vehicle-journey-card" key={index}>
              <div className="vehicle-journey-question">
                <span className="vehicle-journey-number">
                  {index + 1}
                </span>
                <p>{item.journey}</p>
              </div>

              <div className="vehicle-journey-options">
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
                      className={`vehicle-journey-option ${optionClass}`}
                      onClick={() => handleSelect(index, option)}
                      disabled={showAnswers}
                    >
                      <span className="vehicle-journey-letter">
                        {String.fromCharCode(65 + optionIndex)}
                      </span>

                      <span>{option}</span>

                      {showAnswers && isCorrect && (
                        <span className="vehicle-journey-result">✓</span>
                      )}

                      {showAnswers && isSelected && !isCorrect && (
                        <span className="vehicle-journey-result">✕</span>
                      )}
                    </button>
                  );
                })}
              </div>

              {showAnswers && (
                <div className="vehicle-journey-feedback">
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