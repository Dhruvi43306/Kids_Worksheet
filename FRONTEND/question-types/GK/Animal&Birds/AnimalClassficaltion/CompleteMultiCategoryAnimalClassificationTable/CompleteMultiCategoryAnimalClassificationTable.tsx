
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function CompleteMultiCategoryAnimalClassificationTable({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    animals?: unknown;
    categories?: unknown;
  };

  const animals = Array.isArray(questionData.animals)
    ? questionData.animals
    : [];

  const categories = Array.isArray(questionData.categories)
    ? questionData.categories.map(String)
    : [
        "Animal Group",
        "Habitat",
        "Body Covering",
        "Food Habit",
      ];

  const answers =
    userAnswer && typeof userAnswer === "object"
      ? userAnswer
      : {};

  // Reconstruct the nested correct-answer table.
  const correctTable = correctAnswers.map((answer) => {
    try {
      const parsed = JSON.parse(String(answer));

      return Array.isArray(parsed)
        ? parsed.map(String)
        : String(answer).split(",").map((item) => item.trim());
    } catch {
      return String(answer).split(",").map((item) => item.trim());
    }
  });

  const categoryOptions: Record<string, string[]> = {
    "Animal Group": [
      "Mammal",
      "Bird",
      "Reptile",
      "Amphibian",
      "Fish",
    ],
    Habitat: [
      "Land",
      "Water",
      "Both Land and Water",
    ],
    "Body Covering": [
      "Fur / Hair",
      "Feathers",
      "Scales",
      "Smooth Skin",
      "Shell",
    ],
    "Food Habit": [
      "Herbivore",
      "Carnivore",
      "Omnivore",
    ],
  };

  const getOptions = (category: string) =>
    categoryOptions[category] ?? [];

  const getCorrectAnswer = (
    animalIndex: number,
    categoryIndex: number
  ) =>
    correctTable[animalIndex]?.[categoryIndex] ?? "";

  const getUserAnswer = (
    animalIndex: number,
    categoryIndex: number
  ) =>
    answers[`${animalIndex}-${categoryIndex}`] ?? "";

  const handleAnswerChange = (
    animalIndex: number,
    categoryIndex: number,
    value: string
  ) => {
    const updatedAnswers = {
      ...answers,
      [`${animalIndex}-${categoryIndex}`]: value,
    };

    console.log("UPDATED ANIMAL CLASSIFICATION:", updatedAnswers);

    onAnswerChange(updatedAnswers);
  };

  console.log("MULTI CATEGORY USER ANSWERS:", userAnswer);
  console.log("MULTI CATEGORY CORRECT ANSWERS:", correctAnswers);
  console.log("MULTI CATEGORY PARSED TABLE:", correctTable);

  return (
    <div className="multi-animal-wrapper">
      <div className="multi-animal-instruction">
        <span className="multi-animal-instruction-icon">💡</span>
        <p>
          {String(
            questionData.instruction ||
              "Complete the classification table for each animal."
          )}
        </p>
      </div>

      <div className="multi-animal-category-guide">
        {categories.map((category, index) => (
          <div className="multi-animal-guide-card" key={category}>
            <span className="multi-animal-guide-number">
              {index + 1}
            </span>
            <strong>{category}</strong>
          </div>
        ))}
      </div>

      {animals.length === 0 ? (
        <div className="multi-animal-empty">
          No animal data available for this question.
        </div>
      ) : (
        <div className="multi-animal-table-container">
          <table className="multi-animal-table">
            <thead>
              <tr>
                <th>Animal</th>

                {categories.map((category) => (
                  <th key={category}>{category}</th>
                ))}
              </tr>
            </thead>

            <tbody>
              {animals.map((animal, animalIndex) => (
                <tr key={animalIndex}>
                  <td className="multi-animal-name-cell">
                    <span className="multi-animal-paw">🐾</span>
                    <strong>{String(animal)}</strong>
                  </td>

                  {categories.map((category, categoryIndex) => {
                    const correctAnswer = getCorrectAnswer(
                      animalIndex,
                      categoryIndex
                    );

                    const selectedAnswer = String(
                      getUserAnswer(animalIndex, categoryIndex)
                    );

                    const isCorrect =
                      selectedAnswer.trim().toLowerCase() ===
                      correctAnswer.trim().toLowerCase();

                    return (
                      <td key={categoryIndex}>
                        {showAnswers ? (
                          <div className="multi-animal-correct">
                            <strong>
                              {correctAnswer || "Not available"}
                            </strong>

                            {selectedAnswer && (
                              <small>
                                Your answer: {selectedAnswer}
                                {isCorrect ? " ✓" : " ✗"}
                              </small>
                            )}
                          </div>
                        ) : (
                          <select
                            className="multi-animal-select"
                            value={selectedAnswer}
                            onChange={(e) =>
                              handleAnswerChange(
                                animalIndex,
                                categoryIndex,
                                e.target.value
                              )
                            }
                          >
                            <option value="">Choose</option>

                            {getOptions(category).map((option) => (
                              <option value={option} key={option}>
                                {option}
                              </option>
                            ))}
                          </select>
                        )}
                      </td>
                    );
                  })}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      <div className="multi-animal-footer">
        <span>🐾</span>
        Classify each animal carefully!
      </div>
    </div>
  );
}
