import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function CompleteFamilyRelationshipPuzzle({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    wordBank?: unknown;
    clues?: unknown;
  };

  const wordBank = Array.isArray(questionData.wordBank)
    ? questionData.wordBank.filter(
        (word): word is string => typeof word === "string"
      )
    : [];

  const clues = Array.isArray(questionData.clues)
    ? questionData.clues.filter(
        (clue): clue is string => typeof clue === "string"
      )
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  const handleAnswer = (index: number, answer: string) => {
    onAnswerChange({
      ...answers,
      [index]: answer,
    });
  };

  return (
    <div className="family-puzzle-container">
      <p className="family-puzzle-instruction">
        {typeof questionData.instruction === "string"
          ? questionData.instruction
          : "Read each clue and choose the correct family member."}
      </p>

      <div className="family-puzzle-wordbank">
        <div className="family-puzzle-wordbank-title">
          <span>Word Bank</span>
          <span className="family-puzzle-wordbank-icon">✦</span>
        </div>

        <div className="family-puzzle-words">
          {wordBank.map((word, index) => (
            <span className="family-puzzle-word" key={index}>
              {word}
            </span>
          ))}
        </div>
      </div>

      <div className="family-puzzle-clues">
        {clues.map((clue, index) => {
          const selectedAnswer = answers[index] ?? "";
          const correctAnswer = correctAnswers[index] ?? "";
          const isCorrect = selectedAnswer === correctAnswer;

          return (
            <div className="family-puzzle-card" key={index}>
              <div className="family-puzzle-clue">
                <span className="family-puzzle-number">
                  {index + 1}
                </span>

                <span>{clue}</span>
              </div>

              <select
                className={`family-puzzle-select ${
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
                <option value="">Choose family member</option>

                {wordBank.map((word, wordIndex) => (
                  <option value={word} key={wordIndex}>
                    {word}
                  </option>
                ))}
              </select>

              {showAnswers && (
                <div
                  className={`family-puzzle-feedback ${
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