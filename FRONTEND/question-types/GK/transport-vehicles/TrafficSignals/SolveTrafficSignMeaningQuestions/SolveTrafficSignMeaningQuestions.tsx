import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type TrafficSignData = {
  instruction?: string;
  questions?: {
    signName: string;
    question: string;
    options: string[];
  }[];
};

export default function SolveTrafficSignMeaningQuestions({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as TrafficSignData;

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
    <div className="traffic-meaning-container">
      <div className="traffic-meaning-heading">
        <span className="traffic-meaning-icon">🚸</span>
        <p>
          {questionData.instruction ||
            "Read each question and choose the correct meaning of the traffic sign."}
        </p>
      </div>

      <div className="traffic-meaning-list">
        {questions.map((item, index) => {
          const selected = selectedAnswers[index];
          const correctAnswer = correctAnswers[index];

          return (
            <div className="traffic-meaning-card" key={index}>
              <div className="traffic-meaning-sign">
                <span className="traffic-meaning-sign-icon">🚦</span>
                <strong>{item.signName}</strong>
              </div>

              <div className="traffic-meaning-question">
                <span className="traffic-meaning-number">
                  {index + 1}
                </span>
                <p>{item.question}</p>
              </div>

              <div className="traffic-meaning-options">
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
                      className={`traffic-meaning-option ${optionClass}`}
                      onClick={() => handleSelect(index, option)}
                      disabled={showAnswers}
                    >
                      <span className="traffic-meaning-letter">
                        {String.fromCharCode(65 + optionIndex)}
                      </span>

                      <span>{option}</span>

                      {showAnswers && isCorrect && (
                        <span className="traffic-meaning-result">✓</span>
                      )}

                      {showAnswers && isSelected && !isCorrect && (
                        <span className="traffic-meaning-result">✕</span>
                      )}
                    </button>
                  );
                })}
              </div>

              {showAnswers && (
                <div className="traffic-meaning-feedback">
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