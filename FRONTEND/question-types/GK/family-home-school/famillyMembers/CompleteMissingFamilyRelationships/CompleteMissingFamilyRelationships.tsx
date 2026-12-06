
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type FamilyQuestion = {
  sentence: string;
  hint: string;
};

export default function CompleteMissingFamilyRelationships({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    wordBank?: unknown;
    questions?: unknown;
  };

  const instruction =
    typeof questionData.instruction === "string"
      ? questionData.instruction
      : "Complete each sentence using the correct family relationship.";

  const wordBank: string[] = Array.isArray(questionData.wordBank)
    ? questionData.wordBank.filter(
        (word): word is string => typeof word === "string"
      )
    : [];

  const questions: FamilyQuestion[] = Array.isArray(
    questionData.questions
  )
    ? questionData.questions.filter(
        (item): item is FamilyQuestion =>
          typeof item === "object" &&
          item !== null &&
          typeof (item as FamilyQuestion).sentence === "string" &&
          typeof (item as FamilyQuestion).hint === "string"
      )
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  return (
    <div className="family-missing-container">
      <p className="family-missing-instruction">{instruction}</p>

      <div className="family-missing-wordbank">
        <span className="family-missing-wordbank-title">
          Word Bank
        </span>

        <div className="family-missing-wordbank-items">
          {wordBank.map((word, index) => (
            <span className="family-missing-word" key={index}>
              {word}
            </span>
          ))}
        </div>
      </div>

      <div className="family-missing-list">
        {questions.map((item, index) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="family-missing-card" key={index}>
              <div className="family-missing-heading">
                <span className="family-missing-number">
                  {index + 1}
                </span>
                <span className="family-missing-label">
                  Complete the sentence
                </span>
              </div>

              <p className="family-missing-sentence">
                {item.sentence}
              </p>

              <p className="family-missing-hint">
                <strong>Hint:</strong> {item.hint}
              </p>

              <select
                className={`family-missing-select ${
                  showAnswers
                    ? isCorrect
                      ? "family-missing-correct"
                      : "family-missing-wrong"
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
                <option value="">Choose a relationship</option>

                {wordBank.map((word, wordIndex) => (
                  <option value={word} key={wordIndex}>
                    {word}
                  </option>
                ))}
              </select>

              {showAnswers && (
                <p
                  className={`family-missing-feedback ${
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
