import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type TrafficSignalData = {
  instruction?: string;
  questions?: {
    situation: string;
    options: string[];
  }[];
};

export default function IdentifyCorrectTrafficSignalGivenSituation({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as TrafficSignalData;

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

  const signalColor = (option: string) => {
    if (option === "Red Light") return "red";
    if (option === "Yellow Light") return "yellow";
    if (option === "Green Light") return "green";
    return "";
  };

  return (
    <div className="traffic-signal-container">
      <div className="traffic-signal-heading">
        <span className="traffic-signal-icon">🚦</span>
        <p>
          {questionData.instruction ||
            "Read each situation and choose the correct traffic signal."}
        </p>
      </div>

      <div className="traffic-signal-list">
        {questions.map((item, index) => {
          const selected = selectedAnswers[index];
          const correctAnswer = correctAnswers[index];

          return (
            <div className="traffic-signal-card" key={index}>
              <div className="traffic-signal-question">
                <span className="traffic-signal-number">
                  {index + 1}
                </span>
                <p>{item.situation}</p>
              </div>

              <div className="traffic-signal-options">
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
                      className={`traffic-signal-option ${optionClass}`}
                      onClick={() => handleSelect(index, option)}
                      disabled={showAnswers}
                    >
                      <span
                        className={`traffic-signal-dot ${signalColor(option)}`}
                      />
                      <span>{option}</span>

                      {showAnswers && isCorrect && (
                        <span className="traffic-signal-result">✓</span>
                      )}

                      {showAnswers && isSelected && !isCorrect && (
                        <span className="traffic-signal-result">✕</span>
                      )}
                    </button>
                  );
                })}
              </div>

              {showAnswers && (
                <div className="traffic-signal-feedback">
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