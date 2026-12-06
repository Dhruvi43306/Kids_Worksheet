
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function ClassifyAnimalsByHabitat({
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

  const habitats = [
    "Land",
    "Water",
    "Air",
    "Both Land and Water",
  ];

  const habitatDetails = [
    { name: "Land", icon: "🌳", description: "Lives on land" },
    { name: "Water", icon: "🌊", description: "Lives in water" },
    { name: "Air", icon: "☁️", description: "Flies in the air" },
    {
      name: "Both Land and Water",
      icon: "🐸",
      description: "Lives in both",
    },
  ];

  console.log("HABITAT USER ANSWERS:", userAnswer);
  console.log("HABITAT CORRECT ANSWERS:", correctAnswers);

  return (
    <div className="animal-habitat-wrapper">
      <div className="animal-habitat-instruction">
        <span>💡</span>
        <p>
          {String(
            questionData.instruction ||
              "Choose the correct habitat for each animal."
          )}
        </p>
      </div>

      <div className="animal-habitat-options">
        {habitatDetails.map((habitat) => (
          <div className="animal-habitat-option" key={habitat.name}>
            <span className="animal-habitat-option-icon">
              {habitat.icon}
            </span>
            <div>
              <strong>{habitat.name}</strong>
              <small>{habitat.description}</small>
            </div>
          </div>
        ))}
      </div>

      <div className="animal-habitat-list">
        {animals.map((animal, index) => {
          const correctAnswer = String(correctAnswers[index] ?? "");
          const selectedAnswer = String(answers[index] ?? "");

          const isCorrect =
            selectedAnswer.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div className="animal-habitat-card" key={index}>
              <div className="animal-habitat-animal">
                <span className="animal-habitat-number">
                  {index + 1}
                </span>
                <span className="animal-habitat-paw">🐾</span>
                <strong>{String(animal)}</strong>
              </div>

              <div className="animal-habitat-select-wrapper">
                <label htmlFor={`animal-habitat-${index}`}>
                  Where does it live?
                </label>

                {showAnswers ? (
                  <div className="animal-habitat-correct">
                    🌟 Correct Answer: {correctAnswer || "Not available"}

                    {selectedAnswer && (
                      <p>
                        Your Answer: {selectedAnswer}
                        {isCorrect ? " ✓ Correct" : " ✗ Incorrect"}
                      </p>
                    )}
                  </div>
                ) : (
                  <select
                    id={`animal-habitat-${index}`}
                    className="animal-habitat-select"
                    value={selectedAnswer}
                    onChange={(e) => {
                      const updatedAnswers = {
                        ...answers,
                        [index]: e.target.value,
                      };

                      console.log("UPDATED HABITAT ANSWERS:", updatedAnswers);

                      onAnswerChange(updatedAnswers);
                    }}
                  >
                    <option value="">Choose habitat</option>

                    {habitats.map((habitat) => (
                      <option value={habitat} key={habitat}>
                        {habitat}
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
