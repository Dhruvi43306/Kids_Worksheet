
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type SenseOrganItem = {
  senseOrgan: string;
  options: string[];
};

export default function MatchSenseOrganswithTheirFunctions({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    items?: unknown;
  };

  const instruction =
    typeof questionData.instruction === "string"
      ? questionData.instruction
      : "Match each sense organ with its correct function.";

  const items: SenseOrganItem[] = Array.isArray(questionData.items)
    ? questionData.items.filter(
        (item): item is SenseOrganItem =>
          typeof item === "object" &&
          item !== null &&
          typeof (item as SenseOrganItem).senseOrgan === "string" &&
          Array.isArray((item as SenseOrganItem).options)
      )
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  return (
    <div className="sense-match-container">
      <p className="sense-match-instruction">{instruction}</p>

      <div className="sense-match-list">
        {items.map((item, index) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";
          const isCorrect = selectedAnswer === correctAnswer;

          return (
            <div className="sense-match-card" key={index}>
              <div className="sense-match-organ">
                <span className="sense-match-number">{index + 1}</span>
                <span className="sense-match-organ-name">
                  {item.senseOrgan}
                </span>
              </div>

              <div className="sense-match-answer">
                <select
                  className={`sense-match-select ${
                    showAnswers
                      ? isCorrect
                        ? "sense-match-correct"
                        : "sense-match-wrong"
                      : ""
                  }`}
                  value={selectedAnswer}
                  disabled={showAnswers}
                  onChange={(event) =>
                    onAnswerChange({
                      ...answers,
                      [index]: event.target.value,
                    })
                  }
                >
                  <option value="">Choose a function</option>

                  {item.options.map((option, optionIndex) => (
                    <option value={option} key={optionIndex}>
                      {option}
                    </option>
                  ))}
                </select>

                {showAnswers && (
                  <p
                    className={`sense-match-feedback ${
                      isCorrect ? "feedback-correct" : "feedback-wrong"
                    }`}
                  >
                    {isCorrect
                      ? "Correct!"
                      : `Correct answer: ${correctAnswer}`}
                  </p>
                )}
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}
