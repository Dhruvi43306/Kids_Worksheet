
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type SenseOrganSituation = {
  situation: string;
  hint: string;
};

export default function CompleteMissingSenseOrganInSituation({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    wordBank?: unknown;
    situations?: unknown;
  };

  const instruction =
    typeof questionData.instruction === "string"
      ? questionData.instruction
      : "Choose the correct sense organ to complete each sentence.";

  const wordBank: string[] = Array.isArray(questionData.wordBank)
    ? questionData.wordBank.filter(
        (word): word is string => typeof word === "string"
      )
    : [];

  const situations: SenseOrganSituation[] = Array.isArray(
    questionData.situations
  )
    ? questionData.situations.filter(
        (item): item is SenseOrganSituation =>
          typeof item === "object" &&
          item !== null &&
          typeof (item as SenseOrganSituation).situation === "string" &&
          typeof (item as SenseOrganSituation).hint === "string"
      )
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  return (
    <div className="sense-complete-container">
      <p className="sense-complete-instruction">{instruction}</p>

      <div className="sense-complete-wordbank">
        <span className="sense-complete-wordbank-title">Word Bank</span>

        <div className="sense-complete-words">
          {wordBank.map((word, index) => (
            <span className="sense-complete-word" key={index}>
              {word}
            </span>
          ))}
        </div>
      </div>

      <div className="sense-complete-list">
        {situations.map((item, index) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";
          const isCorrect = selectedAnswer === correctAnswer;

          return (
            <div className="sense-complete-card" key={index}>
              <div className="sense-complete-heading">
                <span className="sense-complete-number">{index + 1}</span>
                <p>{item.situation}</p>
              </div>

              <p className="sense-complete-hint">
                Hint: {item.hint}
              </p>

              <select
                className={`sense-complete-select ${
                  showAnswers
                    ? isCorrect
                      ? "sense-complete-correct"
                      : "sense-complete-wrong"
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
                <option value="">Choose a sense organ</option>

                {wordBank.map((word, wordIndex) => (
                  <option value={word} key={wordIndex}>
                    {word}
                  </option>
                ))}
              </select>

              {showAnswers && (
                <p
                  className={`sense-complete-feedback ${
                    isCorrect ? "feedback-correct" : "feedback-wrong"
                  }`}
                >
                  {isCorrect
                    ? "Correct!"
                    : `Correct answer: ${correctAnswer}`}
                </p>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}
