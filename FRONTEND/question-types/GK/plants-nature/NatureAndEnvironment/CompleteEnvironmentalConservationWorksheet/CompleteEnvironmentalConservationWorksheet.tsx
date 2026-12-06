
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function CompleteEnvironmentalConservationWorksheet({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: string;
    wordBank?: string[];
    sentences?: string[];
  };

  const wordBank = Array.isArray(questionData.wordBank)
    ? questionData.wordBank
    : [];

  const sentences = Array.isArray(questionData.sentences)
    ? questionData.sentences
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  const handleChange = (index: number, value: string) => {
    onAnswerChange({
      ...answers,
      [index]: value,
    });
  };

  return (
    <div className="environment-conservation">
      <p className="environment-conservation-instruction">
        {questionData.instruction ||
          "Complete each sentence using a word from the word bank."}
      </p>

      <div className="environment-conservation-wordbank">
        <h4>Word Bank</h4>

        <div className="environment-conservation-words">
          {wordBank.map((word, index) => (
            <span
              className="environment-conservation-word"
              key={index}
            >
              {word}
            </span>
          ))}
        </div>
      </div>

      <div className="environment-conservation-sentences">
        {sentences.map((sentence, index) => {
          const selectedAnswer = answers[index] || "";
          const correctAnswer = correctAnswers[index] || "";

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div
              className="environment-conservation-item"
              key={index}
            >
              <span className="environment-conservation-number">
                {index + 1}.
              </span>

              <div className="environment-conservation-content">
                <p>{sentence}</p>

                <select
                  className={`environment-conservation-select ${
                    showAnswers
                      ? isCorrect
                        ? "environment-conservation-correct"
                        : "environment-conservation-wrong"
                      : ""
                  }`}
                  value={selectedAnswer}
                  onChange={(event) =>
                    handleChange(index, event.target.value)
                  }
                  disabled={showAnswers}
                >
                  <option value="">Choose a word</option>

                  {wordBank.map((word, wordIndex) => (
                    <option value={word} key={wordIndex}>
                      {word}
                    </option>
                  ))}
                </select>

                {showAnswers && (
                  <span className="environment-conservation-feedback">
                    {isCorrect
                      ? "✓ Correct"
                      : `Correct answer: ${correctAnswer}`}
                  </span>
                )}
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}
