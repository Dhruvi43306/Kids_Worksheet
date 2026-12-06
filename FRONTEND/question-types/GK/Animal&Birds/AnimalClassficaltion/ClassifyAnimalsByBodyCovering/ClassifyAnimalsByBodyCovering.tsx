
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function ClassifyAnimalsByBodyCovering({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    animals?: unknown;
  };

  const animals = Array.isArray(questionData.animals)
    ? questionData.animals
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object"
      ? userAnswer
      : {};

  const bodyCoverings = [
    "Fur / Hair",
    "Feathers",
    "Scales",
    "Shell",
    "Smooth Skin",
  ];

  console.log("BODY COVERING USER ANSWERS:", userAnswer);
  console.log("BODY COVERING CORRECT ANSWERS:", correctAnswers);

  return (
    <div className="body-covering-wrapper">

      <div className="body-covering-instruction">
        <span>💡</span>
        <p>
          {String(
            questionData.instruction ||
              "Identify what covers each animal's body."
          )}
        </p>
      </div>

      <div className="body-covering-options">
        <div className="body-covering-option fur">
          <span>🐻</span>
          <strong>Fur / Hair</strong>
        </div>

        <div className="body-covering-option feathers">
          <span>🪶</span>
          <strong>Feathers</strong>
        </div>

        <div className="body-covering-option scales">
          <span>🐍</span>
          <strong>Scales</strong>
        </div>

        <div className="body-covering-option shell">
          <span>🐢</span>
          <strong>Shell</strong>
        </div>

        <div className="body-covering-option skin">
          <span>🐸</span>
          <strong>Smooth Skin</strong>
        </div>
      </div>

      <div className="body-covering-list">
        {animals.map((animal, index) => {
          const correctAnswer = correctAnswers[index] ?? "";
          const selectedAnswer = answers[index] ?? "";

          const isCorrect =
            String(selectedAnswer).trim().toLowerCase() ===
            String(correctAnswer).trim().toLowerCase();

          return (
            <div className="body-covering-card" key={index}>

              <div className="body-covering-animal">
                <span className="body-covering-number">
                  {index + 1}
                </span>

                <span className="body-covering-animal-icon">
                  🐾
                </span>

                <strong>{String(animal)}</strong>
              </div>

              <div className="body-covering-select-wrapper">
                <label htmlFor={`body-covering-${index}`}>
                  Body covering
                </label>

                {showAnswers ? (
                  <div className="body-covering-correct-answer">
                    🌟 Correct Answer: {String(correctAnswer || "Not available")}
                    {selectedAnswer && (
                      <p>
                        Your Answer: {String(selectedAnswer)}
                        {isCorrect ? " ✓ Correct" : " ✗ Incorrect"}
                      </p>
                    )}
                  </div>
                ) : (
                  <select
                    id={`body-covering-${index}`}
                    value={selectedAnswer}
                    onChange={(e) => {
                      const updatedAnswers = {
                        ...answers,
                        [index]: e.target.value,
                      };

                      console.log("UPDATED BODY COVERING ANSWERS:", updatedAnswers);

                      onAnswerChange(updatedAnswers);
                    }}
                    className="body-covering-select"
                  >
                    <option value="">Choose body covering</option>

                    {bodyCoverings.map((covering) => (
                      <option value={covering} key={covering}>
                        {covering}
                      </option>
                    ))}
                  </select>
                )}
              </div>

            </div>
          );
        })}
      </div>
    </div>
  );
}
